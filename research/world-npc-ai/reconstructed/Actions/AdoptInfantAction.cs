using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Information.Collection;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class AdoptInfantAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (DomainManager.Character.InfantHasPotentialAdopter(actionData.TargetCharId) && !DomainManager.Character.IsCharacterPotentialInfantAdopter(actionData.TargetCharId, selfChar.GetId()))
		{
			return false;
		}
		if (!DomainManager.Character.TryGetElement_Objects(actionData.TargetCharId, out var element))
		{
			return false;
		}
		if (element.GetAgeGroup() != 0)
		{
			return false;
		}
		if (selfChar.GetLocation().AreaId != element.GetLocation().AreaId)
		{
			return false;
		}
		if (element.GetLeaderId() >= 0)
		{
			return element.GetLeaderId() == selfChar.GetLeaderId();
		}
		return true;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		if (selfChar.GetLeaderId() != selfChar.GetId())
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToAdoptFoundling(selfChar.GetId(), DomainManager.World.GetCurrDate(), actionData.TargetCharId, selfChar.GetLocation());
		DomainManager.Character.AddPotentialAdopterToInfant(actionData.TargetCharId, selfChar.GetId());
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		if (DomainManager.Character.IsCharacterPotentialInfantAdopter(actionData.TargetCharId, selfChar.GetId()))
		{
			DomainManager.Character.RemovePotentialAdopterToInfant(actionData.TargetCharId);
		}
		DomainManager.LifeRecord.GetLifeRecordCollection().AddAdoptFoundlingFail(selfChar.GetId(), DomainManager.World.GetCurrDate(), actionData.TargetCharId, selfChar.GetLocation());
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int targetCharId = actionData.TargetCharId;
		DomainManager.Character.TryGetElement_Objects(targetCharId, out var element);
		int leaderId = element.GetLeaderId();
		if (leaderId >= 0 && leaderId == selfChar.GetLeaderId())
		{
			selfChar.DeactivateAdvanceMonthStatus(7);
			bool num = RelationTypeHelper.AllowAddingAdoptiveChildRelation(id, targetCharId);
			int currDate = DomainManager.World.GetCurrDate();
			Location location = selfChar.GetLocation();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset;
			if (num)
			{
				int aliveSpouse = DomainManager.Character.GetAliveSpouse(id);
				DomainManager.Character.AddAdoptiveParentRelations(context, targetCharId, id, currDate);
				if (aliveSpouse >= 0 && RelationTypeHelper.AllowAddingAdoptiveChildRelation(aliveSpouse, targetCharId))
				{
					DomainManager.Character.AddAdoptiveParentRelations(context, targetCharId, aliveSpouse, currDate);
				}
				lifeRecordCollection.AddAdoptFoundlingSucceed(id, currDate, targetCharId, location);
				dataOffset = secretInformationCollection.AddAdoptChild(id, targetCharId);
			}
			else
			{
				lifeRecordCollection.AddClaimFoundlingSucceed(id, currDate, targetCharId, location);
				dataOffset = secretInformationCollection.AddRetrieveChild(id, targetCharId);
			}
			DomainManager.Information.AddSecretInformation(context, dataOffset);
			DomainManager.Character.MarkInfantAsAdopted(targetCharId);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, selfChar, element, 12000);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, element, selfChar, 12000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[selfChar.GetBehaviorType()]);
			element.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[element.GetBehaviorType()]);
			return true;
		}
		element.SetHealth(element.GetLeftMaxHealth(), context);
		DomainManager.Character.JoinGroup(context, element, selfChar);
		selfChar.ActivateAdvanceMonthStatus(7);
		return false;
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
