using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Combat;
using GameData.Domains.Information;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class RescueFriendOrFamilyAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (!DomainManager.Character.TryGetElement_Objects(actionData.TargetCharId, out var element))
		{
			return false;
		}
		Location location = element.GetLocation();
		Location location2 = selfChar.GetLocation();
		int kidnapperId = element.GetKidnapperId();
		if (kidnapperId == selfChar.GetId())
		{
			return false;
		}
		if (kidnapperId < 0 && location2.IsValid() && location2.AreaId == location.AreaId)
		{
			byte areaSize = DomainManager.Map.GetAreaSize(location2.AreaId);
			ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(location2.BlockId, areaSize);
			ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(location.BlockId, areaSize);
			if (byteCoordinate.GetManhattanDistance(byteCoordinate2) <= 3)
			{
				return false;
			}
		}
		return FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(selfChar.GetId(), actionData.TargetCharId)) >= 2;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int leaderId = selfChar.GetLeaderId();
		if (leaderId >= 0 && leaderId != id)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToRescue(date: DomainManager.World.GetCurrDate(), location: selfChar.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
		if (DomainManager.Character.IsTaiwuPeople(id) || DomainManager.Character.IsTaiwuPeople(actionData.TargetCharId))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddGoToRescue(charId2: DomainManager.Character.GetElement_Objects(actionData.TargetCharId).GetKidnapperId(), charId: id, charId1: actionData.TargetCharId);
		}
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		DomainManager.LifeRecord.GetLifeRecordCollection().AddFinishRescue(date: DomainManager.World.GetCurrDate(), selfCharId: selfChar.GetId(), location: selfChar.GetLocation(), charId: actionData.TargetCharId);
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		if (CharacterDomain.IsLockMovementChar(actionData.TargetCharId))
		{
			return false;
		}
		sbyte behaviorType = selfChar.GetBehaviorType();
		sbyte[] obj = AiHelper.PrioritizedActionConstants.RescueFriendOrFamilyActionPriorities[behaviorType];
		sbyte b = -1;
		sbyte[] array = obj;
		foreach (sbyte b2 in array)
		{
			int percentProb = 60 + AiHelper.DemandActionType.ToPersonalityType[b2];
			if (context.Random.CheckPercentProb(percentProb))
			{
				b = b2;
				break;
			}
		}
		return b switch
		{
			1 => HandleSteal(context, selfChar, actionData.TargetChar), 
			2 => HandleScam(context, selfChar, actionData.TargetChar), 
			3 => HandleRob(context, selfChar, actionData.TargetChar), 
			_ => false, 
		};
	}

	private bool HandleSteal(DataContext context, Character selfChar, Character targetChar)
	{
		DomainManager.Taiwu.GetTaiwu();
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int kidnapperId = targetChar.GetKidnapperId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		int gradeAlertFactor = targetChar.GetGradeAlertFactor(targetChar.GetOrganizationInfo().Grade, 1);
		switch (selfChar.GetStealActionPhase(context.Random, targetChar, gradeAlertFactor))
		{
		case 0:
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlyFail1(id, currDate, kidnapperId, location, id2);
			break;
		case 1:
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlyFail2(id, currDate, kidnapperId, location, id2);
			break;
		case 2:
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlyFail3(id, currDate, kidnapperId, location, id2);
			break;
		case 3:
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlyFail4(id, currDate, kidnapperId, location, id2);
			break;
		case 4:
		{
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlySucceed(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			if (kidnapperId == taiwuCharId)
			{
				DomainManager.World.GetMonthlyEventCollection().AddRescueKidnappedCharacterSecretlyButBeCaught(id, location, kidnapperId, id2);
				return false;
			}
			AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, selfChar, targetChar, CombatType.Beat);
			if ((uint)npcCombatResultType <= 1u)
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, 20, 40, 60);
			}
			else
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, 20, 40, 60);
			}
			break;
		}
		default:
			lifeRecordCollection.AddRescueKidnappedCharacterSecretlySucceedAndEscaped(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			if (kidnapperId == taiwuCharId)
			{
				return false;
			}
			break;
		}
		return targetChar.GetKidnapperId() < 0;
	}

	private bool HandleScam(DataContext context, Character selfChar, Character targetChar)
	{
		DomainManager.Taiwu.GetTaiwu();
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int kidnapperId = targetChar.GetKidnapperId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		int gradeAlertFactor = targetChar.GetGradeAlertFactor(targetChar.GetOrganizationInfo().Grade, 1);
		sbyte scamActionPhase = selfChar.GetScamActionPhase(context.Random, targetChar, gradeAlertFactor);
		if (kidnapperId == taiwuCharId && scamActionPhase >= 3)
		{
			DomainManager.World.GetMonthlyEventCollection().AddRescueKidnappedCharacterWithWit(id, location, kidnapperId, id2);
			return false;
		}
		switch (scamActionPhase)
		{
		case 0:
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitFail1(id, currDate, kidnapperId, location, id2);
			break;
		case 1:
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitFail2(id, currDate, kidnapperId, location, id2);
			break;
		case 2:
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitFail3(id, currDate, kidnapperId, location, id2);
			break;
		case 3:
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitFail4(id, currDate, kidnapperId, location, id2);
			break;
		case 4:
		{
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitSucceed(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, selfChar, targetChar, CombatType.Beat);
			if ((uint)npcCombatResultType <= 1u)
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, 20, 40, 60);
			}
			else
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, 20, 40, 60);
			}
			break;
		}
		default:
			lifeRecordCollection.AddRescueKidnappedCharacterWithWitSucceedAndEscaped(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			break;
		}
		return targetChar.GetKidnapperId() < 0;
	}

	private bool HandleRob(DataContext context, Character selfChar, Character targetChar)
	{
		DomainManager.Taiwu.GetTaiwu();
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int kidnapperId = targetChar.GetKidnapperId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		int gradeAlertFactor = targetChar.GetGradeAlertFactor(targetChar.GetOrganizationInfo().Grade, 1);
		sbyte robActionPhase = selfChar.GetRobActionPhase(context.Random, targetChar, gradeAlertFactor);
		if (kidnapperId == taiwuCharId && robActionPhase >= 3)
		{
			DomainManager.World.GetMonthlyEventCollection().AddRescueKidnappedCharacterWithForce(id, location, kidnapperId, id2);
			return false;
		}
		switch (robActionPhase)
		{
		case 0:
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceFail1(id, currDate, kidnapperId, location, id2);
			break;
		case 1:
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceFail2(id, currDate, kidnapperId, location, id2);
			break;
		case 2:
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceFail3(id, currDate, kidnapperId, location, id2);
			break;
		case 3:
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceFail4(id, currDate, kidnapperId, location, id2);
			break;
		case 4:
		{
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceSucceed(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, selfChar, targetChar, CombatType.Beat);
			if ((uint)npcCombatResultType <= 1u)
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, 20, 40, 60);
			}
			else
			{
				DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, 20, 40, 60);
			}
			break;
		}
		default:
			lifeRecordCollection.AddRescueKidnappedCharacterWithForceSucceedAndEscaped(id, currDate, kidnapperId, location, id2);
			RescueSucceed(context, id, id2, kidnapperId);
			break;
		}
		return targetChar.GetKidnapperId() < 0;
	}

	private void RescueSucceed(DataContext context, int selfCharId, int targetCharId, int kidnapperId)
	{
		DomainManager.Character.RemoveKidnappedCharacter(context, targetCharId, kidnapperId, isEscaped: true);
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddRescueKidnappedCharacter(selfCharId, targetCharId, kidnapperId);
		SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		bool flag = DomainManager.Character.IsTaiwuPeople(selfCharId);
		bool flag2 = DomainManager.Character.IsTaiwuPeople(targetCharId);
		if (flag || flag2)
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddRescuePrisoner(selfCharId, targetCharId, kidnapperId);
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), flag ? selfCharId : targetCharId);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 2;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 0;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Deserialize(byte* pData)
	{
		_ = *(ushort*)pData;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}
}
