using System;
using System.Collections.Generic;
using System.Linq;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Combat;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandStealItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort Amount = 1;

		public const ushort Phase = 2;

		public const ushort PoisonsToAdd = 3;

		public const ushort HavePoisonsToAdd = 4;

		public const ushort Count = 5;

		public static readonly string[] FieldId2FieldName = new string[5] { "TargetItem", "Amount", "Phase", "PoisonsToAdd", "HavePoisonsToAdd" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public sbyte Phase;

	[SerializableGameDataField(FieldIndex = 3)]
	public ItemKey[] PoisonsToAdd = Array.Empty<ItemKey>();

	[Obsolete]
	[SerializableGameDataField(FieldIndex = 4)]
	public bool HavePoisonsToAdd;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		return targetChar.GetInventory().Items.Any((KeyValuePair<ItemKey, int> pair) => pair.Key.ItemType == args.ItemType && pair.Key.TemplateId == args.ItemTemplateId);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		short itemTemplateId = argGroup.ItemTemplateId;
		if (itemType == 3)
		{
			return false;
		}
		Character targetChar = actionData.TargetChar;
		sbyte actionType = 1;
		ItemKey itemKey = ItemKey.Invalid;
		int amount = 1;
		foreach (var (itemKey3, _) in targetChar.GetInventory().Items)
		{
			if (itemKey3.ItemType == itemType && itemKey3.TemplateId == itemTemplateId)
			{
				itemKey = itemKey3;
				amount = 1;
				break;
			}
		}
		if (!itemKey.IsValid())
		{
			throw new Exception($"Failed to find target item {itemType}, {itemTemplateId} in selected character {targetChar}'s inventory for {character} to request.");
		}
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(actionType, isSkill: false);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		int itemAlertFactor = targetChar.GetItemAlertFactor(itemKey, amount);
		sbyte stealActionPhase = character.GetStealActionPhase(context.Random, targetChar, itemAlertFactor);
		sbyte percentProb = AiHelper.GeneralActionConstants.AddPoisonOnTransferItemChance[targetChar.GetBehaviorType()];
		ItemKey[] array = ((stealActionPhase >= 5 && context.Random.CheckPercentProb(percentProb)) ? targetChar.SelectInventoryPoisonsToAdd(context.Random, itemKey) : null);
		TargetItem = itemKey;
		Amount = amount;
		Phase = stealActionPhase;
		if (array != null)
		{
			PoisonsToAdd = array;
		}
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (!actionData.TargetChar.GetInventory().Items.ContainsKey(TargetItem))
		{
			return actionData.TargetChar.GetEquipment().Contains(TargetItem);
		}
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (Phase <= 3)
		{
			monthlyNotificationCollection.AddStealItemFailure(id, location, id2, TargetItem.ItemType, TargetItem.TemplateId);
			ApplyChanges(context, character, targetChar);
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
			if (ItemTemplateHelper.GetItemSubType(TargetItem.ItemType, TargetItem.TemplateId) == 1202)
			{
				monthlyEventCollection.AddStealLegendaryBookAndEscape(id, location, id2, (ulong)TargetItem, Phase);
			}
			else
			{
				monthlyEventCollection.AddStealItemAndEscape(id, location, id2, (ulong)TargetItem);
			}
			ApplyChanges(context, character, targetChar);
		}
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData.TargetChar);
	}

	private void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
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
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddStealItem(id, id2, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		switch (Phase)
		{
		case 0:
			lifeRecordCollection.AddStealItemFail1(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			break;
		case 1:
			lifeRecordCollection.AddStealItemFail2(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			break;
		case 2:
			lifeRecordCollection.AddStealItemFail3(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			break;
		case 3:
			lifeRecordCollection.AddStealItemFail4(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			break;
		case 4:
		{
			lifeRecordCollection.AddStealItemSucceed(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			if (id2 == taiwuCharId)
			{
				break;
			}
			AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, targetChar, selfChar, CombatType.Beat);
			if ((uint)(npcCombatResultType - 2) <= 1u)
			{
				int num2 = targetChar.GetEquipment().IndexOf(TargetItem);
				if (num2 >= 0)
				{
					targetChar.ChangeEquipment(context, (sbyte)num2, -1, ItemKey.Invalid);
				}
				DomainManager.Character.TransferInventoryItem(context, targetChar, selfChar, TargetItem, Amount);
				targetChar.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
				DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, -40, -20, 0);
			}
			else
			{
				lifeRecordCollection.AddStealItemSucceedAndBeatenUp(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
				DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, -40, -20, 0);
			}
			break;
		}
		default:
		{
			int num = targetChar.GetEquipment().IndexOf(TargetItem);
			if (num >= 0)
			{
				targetChar.ChangeEquipment(context, (sbyte)num, -1, ItemKey.Invalid);
			}
			ItemKey[] poisonsToAdd = PoisonsToAdd;
			if (poisonsToAdd != null && poisonsToAdd.Length > 0)
			{
				(TargetItem, _) = targetChar.AttachPoisonsToInventoryItem(context, TargetItem, PoisonsToAdd);
			}
			DomainManager.Character.TransferInventoryItem(context, targetChar, selfChar, TargetItem, Amount);
			targetChar.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
			lifeRecordCollection.AddStealItemSucceedAndEscaped(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			break;
		}
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 8;
		num += TargetItem.GetSerializedSize();
		if (PoisonsToAdd != null)
		{
			num += 2;
			for (int i = 0; i < PoisonsToAdd.Length; i++)
			{
				num += PoisonsToAdd[i].GetSerializedSize();
			}
		}
		else
		{
			num += 2;
		}
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 5;
		ptr += 2;
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
		ptr += 4;
		*ptr = (byte)Phase;
		ptr++;
		if (PoisonsToAdd != null)
		{
			int num2 = PoisonsToAdd.Length;
			Tester.Assert(num2 <= 65535);
			*(ushort*)ptr = (ushort)num2;
			ptr += 2;
			for (int i = 0; i < num2; i++)
			{
				int num3 = PoisonsToAdd[i].Serialize(ptr);
				ptr += num3;
				Tester.Assert(num3 <= 65535);
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		*ptr = (HavePoisonsToAdd ? ((byte)1) : ((byte)0));
		ptr++;
		int num4 = (int)(ptr - pData);
		if (num4 > 4)
		{
			return (num4 + 3) / 4 * 4;
		}
		return num4;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ptr += TargetItem.Deserialize(ptr);
		}
		if (num > 1)
		{
			Amount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			Phase = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 3)
		{
			ushort num2 = *(ushort*)ptr;
			ptr += 2;
			if (num2 > 0)
			{
				if (PoisonsToAdd == null || PoisonsToAdd.Length != num2)
				{
					PoisonsToAdd = new ItemKey[num2];
				}
				for (int i = 0; i < num2; i++)
				{
					PoisonsToAdd[i] = default(ItemKey);
					ptr += PoisonsToAdd[i].Deserialize(ptr);
				}
			}
			else
			{
				PoisonsToAdd = null;
			}
		}
		if (num > 4)
		{
			HavePoisonsToAdd = *ptr != 0;
			ptr++;
		}
		int num3 = (int)(ptr - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}
}
