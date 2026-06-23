using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Combat;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class HuntFugitiveAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		if (!DomainManager.Organization.TryGetElement_Sects(organizationInfo.SettlementId, out var element))
		{
			return false;
		}
		SettlementBounty bounty = element.Prison.GetBounty(actionData.TargetCharId);
		if (bounty == null)
		{
			return false;
		}
		if (bounty.CurrentHunterId >= 0 && bounty.CurrentHunterId != selfChar.GetId())
		{
			return false;
		}
		if (!DomainManager.Character.TryGetElement_Objects(bounty.CharId, out var element2))
		{
			return false;
		}
		if (OrganizationDomain.IsLargeSect(element2.GetOrganizationInfo().OrgTemplateId))
		{
			return false;
		}
		return true;
	}

	public void OnStart(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		Sect element_Sects = DomainManager.Organization.GetElement_Sects(organizationInfo.SettlementId);
		SettlementBounty bounty = element_Sects.Prison.GetBounty(actionData.TargetCharId);
		if (bounty.CurrentHunterId < 0)
		{
			bounty.CurrentHunterId = id;
			DomainManager.Organization.SetSettlementPrison(context, organizationInfo.SettlementId, element_Sects.Prison);
			int leaderId = selfChar.GetLeaderId();
			if (leaderId >= 0 && leaderId != id)
			{
				DomainManager.Character.LeaveGroup(context, selfChar);
			}
			AdaptableLog.Info($"{selfChar} 开始追捕逃犯 {DomainManager.Character.GetElement_Objects(bounty.CharId)}.");
			Location location = selfChar.GetLocation();
			int currDate = DomainManager.World.GetCurrDate();
			DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToHuntFugitive(id, currDate, actionData.TargetCharId, location);
		}
	}

	public void OnInterrupt(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		sbyte fugitiveBountySect = DomainManager.Organization.GetFugitiveBountySect(actionData.TargetCharId);
		if (fugitiveBountySect >= 0)
		{
			Sect sect = (Sect)DomainManager.Organization.GetSettlementByOrgTemplateId(fugitiveBountySect);
			SettlementBounty bounty = sect.Prison.GetBounty(actionData.TargetCharId);
			if (bounty.CurrentHunterId == selfChar.GetId())
			{
				bounty.CurrentHunterId = -1;
				DomainManager.Organization.SetSettlementPrison(context, organizationInfo.SettlementId, sect.Prison);
			}
		}
		int id = selfChar.GetId();
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddFinishHuntFugitive(id, currDate, actionData.TargetCharId, location);
		AdaptableLog.Info($"{selfChar} 终止追捕逃犯.");
	}

	public bool OnExecutePhase(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		if (!DomainManager.Character.TryGetElement_Objects(actionData.TargetCharId, out var element))
		{
			return true;
		}
		int id = selfChar.GetId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (element.GetId() == taiwuCharId)
		{
			if (DomainManager.World.GetWorldFunctionsStatus(4))
			{
				DomainManager.World.GetMonthlyEventCollection().AddHuntCriminalTaiwu(id, actionData.TargetCharId, selfChar.GetLocation());
				CharacterDomain.AddLockMovementCharSet(id);
			}
			return false;
		}
		if (element.GetLeaderId() == taiwuCharId)
		{
			DomainManager.World.GetMonthlyEventCollection().AddHuntCriminal(taiwuCharId, id, actionData.TargetCharId);
			CharacterDomain.AddLockMovementCharSet(id);
			return false;
		}
		if (!element.GetLocation().IsValid() || !element.IsInteractableAsIntelligentCharacter())
		{
			return false;
		}
		OrganizationInfo organizationInfo = selfChar.GetOrganizationInfo();
		Sect element_Sects = DomainManager.Organization.GetElement_Sects(organizationInfo.SettlementId);
		SettlementPrison prison = element_Sects.Prison;
		SettlementBounty bounty = prison.GetBounty(actionData.TargetCharId);
		PunishmentSeverityItem punishmentSeverityItem = PunishmentSeverity.Instance[bounty.PunishmentSeverity];
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, selfChar, element, CombatType.Beat);
		if ((uint)npcCombatResultType <= 1u)
		{
			AdaptableLog.Info($"{selfChar} 成功捕获逃犯 {element}.");
			DomainManager.LifeRecord.GetLifeRecordCollection().AddArrestedSuccessfullyCaptor(id, currDate, actionData.TargetCharId, location, organizationInfo.SettlementId, 889);
			if (punishmentSeverityItem.PrisonTime > 0 || punishmentSeverityItem.Expel)
			{
				DomainManager.Character.CombatResultHandle_KidnapEnemy(context, selfChar, element, isInPublic: true);
			}
			else
			{
				DomainManager.Organization.PunishSectMember(context, element_Sects, element, bounty.PunishmentSeverity, bounty.PunishmentType, isArrested: true);
				element_Sects.RemoveBounty(context, element.GetId());
				selfChar.RecordFameAction(context, 83, element.GetId(), bounty.CaptorFameActionMultiplier);
			}
		}
		else
		{
			DomainManager.LifeRecord.GetLifeRecordCollection().AddArrestFailedCaptor(id, currDate, actionData.TargetCharId, location, organizationInfo.SettlementId, 886);
			bounty.CurrentHunterId = -1;
			if (bounty.RequiredConsummateLevel < 0)
			{
				bounty.RequiredConsummateLevel = element.GetConsummateLevel();
			}
			bounty.RequiredConsummateLevel++;
			AdaptableLog.Info($"{selfChar} 未能战胜逃犯 {element}.");
			DomainManager.Organization.SetSettlementPrison(context, organizationInfo.SettlementId, prison);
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
