using Config;
using GameData.Common;
using GameData.Domains.Combat;
using GameData.Domains.Information;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.TaiwuEvent.EventHelper;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;

namespace GameData.Domains.Character.Ai.GeneralAction.StudyDemand;

public class StealLifeSkillDemandAction : IGeneralAction
{
	public short BookTemplateId;

	public byte PageId;

	public sbyte Phase;

	public sbyte ActionEnergyType => 2;

	public bool CheckValid(Character selfChar, Character targetChar)
	{
		return selfChar.FindLearnedLifeSkillIndex(Config.SkillBook.Instance[BookTemplateId].LifeSkillTemplateId) < 0;
	}

	public void ApplyInitialChangesForTaiwu(DataContext context, Character selfChar, Character targetChar)
	{
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		Location location = selfChar.GetLocation();
		SkillBookItem skillBookItem = Config.SkillBook.Instance[BookTemplateId];
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (Phase <= 3)
		{
			monthlyNotificationCollection.AddStealLifeSkillFailure(id, location, id2, skillBookItem.LifeSkillTemplateId);
			ApplyChanges(context, selfChar, targetChar);
			return;
		}
		monthlyNotificationCollection.AddStealLifeSkillSuccess(id, location, id2, skillBookItem.LifeSkillTemplateId);
		if (Phase == 4)
		{
			monthlyEventCollection.AddStealLifeSkillButBeCaught(id, location, id2, 10, BookTemplateId, PageId + 1);
		}
		CharacterDomain.AddLockMovementCharSet(id);
	}

	public void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		SkillBookItem skillBookItem = Config.SkillBook.Instance[BookTemplateId];
		short lifeSkillTemplateId = skillBookItem.LifeSkillTemplateId;
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		if (id != taiwuCharId)
		{
			selfChar.ChangeCurrMainAttribute(context, 5, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (Phase >= 4)
		{
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddStealLifeSkill(id, id2, lifeSkillTemplateId);
			SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		sbyte phase = Phase;
		if (phase > 0 && phase < 5 && id == taiwuCharId)
		{
			EventHelper.ChangeAlertnessOnStealLifeSkill(id2, skillBookItem.Grade, skillBookItem.TemplateId);
		}
		switch (Phase)
		{
		case 0:
			lifeRecordCollection.AddStealLifeSkillFail1(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 1:
			lifeRecordCollection.AddStealLifeSkillFail2(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 2:
			lifeRecordCollection.AddStealLifeSkillFail3(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 3:
			lifeRecordCollection.AddStealLifeSkillFail4(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 4:
			if (id == taiwuCharId)
			{
				ItemKey itemKey2 = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, PageId, 0);
				selfChar.AddInventoryItem(context, itemKey2, 1);
			}
			selfChar.LearnNewLifeSkill(context, lifeSkillTemplateId, (byte)(1 << (int)PageId));
			lifeRecordCollection.AddStealLifeSkillSucceed(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			if (id2 != taiwuCharId)
			{
				AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, targetChar, selfChar, CombatType.Beat);
				if ((uint)(npcCombatResultType - 2) <= 1u)
				{
					DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, -40, -20, 0);
				}
				else
				{
					DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, -40, -20, 0);
				}
			}
			break;
		default:
			if (id == taiwuCharId)
			{
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, PageId, 0);
				selfChar.AddInventoryItem(context, itemKey, 1);
			}
			selfChar.LearnNewLifeSkill(context, lifeSkillTemplateId, (byte)(1 << (int)PageId));
			lifeRecordCollection.AddStealLifeSkillSucceedAndEscaped(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		}
	}
}
