using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class EscortPrisonerAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		actionData.TargetLocation = DomainManager.Organization.GetSettlementByOrgTemplateId(argGroup.OrgTemplateId).GetLocation();
		return true;
	}

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (!selfChar.IsActiveExternalRelationState(2uL))
		{
			return false;
		}
		int id = selfChar.GetId();
		sbyte orgTemplateId = selfChar.GetOrganizationInfo().OrgTemplateId;
		foreach (KidnappedCharacter item in DomainManager.Character.GetKidnappedCharacters(id).GetCollection())
		{
			sbyte fugitiveBountySect = DomainManager.Organization.GetFugitiveBountySect(item.CharId);
			if (fugitiveBountySect >= 0 && fugitiveBountySect == orgTemplateId)
			{
				return true;
			}
		}
		return false;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		AdaptableLog.Info($"{selfChar} start escorting prisoner {DomainManager.Character.GetElement_Objects(actionData.TargetCharId)}.");
		int id = selfChar.GetId();
		int targetCharId = actionData.TargetCharId;
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		short settlementId = selfChar.GetOrganizationInfo().SettlementId;
		lifeRecordCollection.AddDecideToEscortPrisoner(id, currDate, targetCharId, location, settlementId);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		AdaptableLog.Info(DomainManager.Character.TryGetElement_Objects(actionData.TargetCharId, out var element) ? $"{selfChar} end escorting prisoner {element}." : $"{selfChar} end escorting prisoner {actionData.TargetCharId}.");
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		sbyte orgTemplateId = selfChar.GetOrganizationInfo().OrgTemplateId;
		KidnappedCharacterList kidnappedCharacters = DomainManager.Character.GetKidnappedCharacters(id);
		List<KidnappedCharacter> collection = kidnappedCharacters.GetCollection();
		for (int num = collection.Count - 1; num >= 0; num--)
		{
			KidnappedCharacter kidnappedCharacter = collection[num];
			sbyte fugitiveBountySect = DomainManager.Organization.GetFugitiveBountySect(kidnappedCharacter.CharId);
			if (fugitiveBountySect >= 0 && fugitiveBountySect == orgTemplateId)
			{
				int currDate = DomainManager.World.GetCurrDate();
				Sect sect = (Sect)DomainManager.Organization.GetSettlementByOrgTemplateId(fugitiveBountySect);
				SettlementBounty bounty = sect.Prison.GetBounty(kidnappedCharacter.CharId);
				Character element_Objects = DomainManager.Character.GetElement_Objects(kidnappedCharacter.CharId);
				DomainManager.Character.RemoveKidnappedCharacter(context, selfChar, kidnappedCharacters, num, isEscaped: false);
				DomainManager.Organization.PunishSectMember(context, sect, element_Objects, bounty.PunishmentSeverity, bounty.PunishmentType, isArrested: true);
				AdaptableLog.Info($"{selfChar} successfully escorted {element_Objects}.");
				int charId = kidnappedCharacter.CharId;
				Location location = selfChar.GetLocation();
				DomainManager.LifeRecord.GetLifeRecordCollection().AddEscortPrisonerSucceed(id, currDate, charId, location);
				selfChar.RecordFameAction(context, 83, charId, bounty.CaptorFameActionMultiplier);
			}
		}
		return true;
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
