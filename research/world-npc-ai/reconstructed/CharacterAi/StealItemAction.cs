using System.Linq;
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
using GameData.Utilities;

namespace GameData.Domains.Character.Ai.GeneralAction.WealthDemand;

public class StealItemAction : IGeneralAction
{
	public ItemKey TargetItem;

	public int Amount;

	public sbyte Phase;

	public ItemKey[] PoisonsToAdd;

	public sbyte ActionEnergyType => 1;

	public bool CheckValid(Character selfChar, Character targetChar)
	{
		if (TargetItem.ItemType == 12 && TargetItem.TemplateId == 475)
		{
			KidnappedCharacterList kidnappedCharacters = DomainManager.Character.GetKidnappedCharacters(targetChar.GetId());
			return kidnappedCharacters.GetCollection().Count((KidnappedCharacter k) => k.CharId == TargetItem.Id) > 0;
		}
		return targetChar.GetInventory().Items.ContainsKey(TargetItem) || targetChar.GetEquipment().Contains(TargetItem);
	}

	public void ApplyInitialChangesForTaiwu(DataContext context, Character selfChar, Character targetChar)
	{
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		Location location = selfChar.GetLocation();
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (Phase <= 3)
		{
			monthlyNotificationCollection.AddStealItemFailure(id, location, id2, TargetItem.ItemType, TargetItem.TemplateId);
			ApplyChanges(context, selfChar, targetChar);
			return;
		}
		monthlyNotificationCollection.AddStealItemSuccess(id, location, id2, TargetItem.ItemType, TargetItem.TemplateId);
		if (Phase == 4)
		{
			if (ItemTemplateHelper.GetItemSubType(TargetItem.ItemType, TargetItem.TemplateId) == 1202)
			{
				monthlyEventCollection.AddStealLegendaryBookGotCaught(id, location, id2, (ulong)TargetItem, Phase);
			}
			else
			{
				monthlyEventCollection.AddStealItemButBeCaught(id, location, id2, (ulong)TargetItem);
			}
		}
		else
		{
			ApplyChanges(context, selfChar, targetChar);
		}
		CharacterDomain.AddLockMovementCharSet(id);
	}

	public void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id != taiwuCharId)
		{
			selfChar.ChangeCurrMainAttribute(context, 1, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (Phase >= 4)
		{
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddStealItem(id, id2, (ulong)TargetItem);
			SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		sbyte phase = Phase;
		if (phase > 0 && phase < 5 && id == taiwuCharId)
		{
			EventHelper.ChangeAlertnessOnStealItem(id2, TargetItem);
		}
		switch (Phase)
		{
		case 0:
			lifeRecordCollection.AddStealItemFail1(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			return;
		case 1:
			lifeRecordCollection.AddStealItemFail2(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			return;
		case 2:
			lifeRecordCollection.AddStealItemFail3(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			return;
		case 3:
			lifeRecordCollection.AddStealItemFail4(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			return;
		case 4:
		{
			lifeRecordCollection.AddStealItemSucceed(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			if (id2 == taiwuCharId)
			{
				return;
			}
			AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, targetChar, selfChar, CombatType.Beat);
			if ((uint)(npcCombatResultType - 2) <= 1u)
			{
				int num = targetChar.GetEquipment().IndexOf(TargetItem);
				if (num >= 0)
				{
					targetChar.ChangeEquipment(context, (sbyte)num, -1, ItemKey.Invalid);
				}
				if (TargetItem.ItemType == 12 && TargetItem.TemplateId == 475)
				{
					KidnappedCharacterList kidnappedCharacters = DomainManager.Character.GetKidnappedCharacters(id2);
					KidnappedCharacter kidnappedCharData = kidnappedCharacters.GetCollection().Find((KidnappedCharacter k) => k.CharId == TargetItem.Id);
					DomainManager.Character.TransferKidnappedCharacter(context, id, id2, kidnappedCharData);
					targetChar.ChangeHappiness(context, Config.Misc.Instance[(short)475].BaseHappinessChange);
				}
				else
				{
					DomainManager.Character.TransferInventoryItem(context, targetChar, selfChar, TargetItem, Amount);
					targetChar.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
				}
				DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, -40, -20, 0);
			}
			else
			{
				lifeRecordCollection.AddStealItemSucceedAndBeatenUp(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
				DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, -40, -20, 0);
			}
			return;
		}
		}
		if (PoisonsToAdd != null)
		{
			(TargetItem, _) = targetChar.AttachPoisonsToInventoryItem(context, TargetItem, PoisonsToAdd);
		}
		if (TargetItem.ItemType == 12 && TargetItem.TemplateId == 475)
		{
			KidnappedCharacterList kidnappedCharacters2 = DomainManager.Character.GetKidnappedCharacters(id2);
			KidnappedCharacter kidnappedCharData2 = kidnappedCharacters2.GetCollection().Find((KidnappedCharacter k) => k.CharId == TargetItem.Id);
			DomainManager.Character.TransferKidnappedCharacter(context, id, id2, kidnappedCharData2);
			targetChar.ChangeHappiness(context, Config.Misc.Instance[(short)475].BaseHappinessChange);
		}
		else
		{
			DomainManager.Character.TransferInventoryItem(context, targetChar, selfChar, TargetItem, Amount);
			targetChar.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
		}
		lifeRecordCollection.AddStealItemSucceedAndEscaped(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
	}
}
