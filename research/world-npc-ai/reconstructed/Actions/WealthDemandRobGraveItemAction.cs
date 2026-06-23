using System;
using System.Collections.Generic;
using System.Linq;
using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandRobGraveItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort Amount = 1;

		public const ushort Succeed = 2;

		public const ushort TargetGraveId = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "TargetItem", "Amount", "Succeed", "TargetGraveId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 3)]
	public int TargetGraveId;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		short itemTemplateId = argGroup.ItemTemplateId;
		if (itemType == 3)
		{
			return false;
		}
		int targetGraveId = ActionHelper.GetTargetGraveId(context, character, (Grave grave) => grave.GetInventory().Items.Any((KeyValuePair<ItemKey, int> pair) => pair.Key.ItemType == itemType && pair.Key.TemplateId == itemTemplateId), 0);
		if (targetGraveId < 0)
		{
			return false;
		}
		sbyte actionType = 4;
		ItemKey targetItem = ItemKey.Invalid;
		int amount = 1;
		Grave element_Graves = DomainManager.Character.GetElement_Graves(targetGraveId);
		Inventory inventory = element_Graves.GetInventory();
		int num = context.Random.Next(inventory.Items.Count);
		foreach (var (itemKey2, num3) in inventory.Items)
		{
			if (num <= 0)
			{
				targetItem = itemKey2;
				amount = num3;
				break;
			}
			num--;
		}
		if (!targetItem.IsValid())
		{
			throw new Exception($"Failed to find target item {itemType}, {itemTemplateId} in selected character {targetGraveId}'s inventory for {character} to request.");
		}
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(actionType, isSkill: false);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		int percentProb = element_Graves.GetInventory().Items.Count * (100 + character.GetPersonality(6) * 5) / 35;
		TargetItem = targetItem;
		Amount = amount;
		TargetGraveId = targetGraveId;
		Succeed = context.Random.CheckPercentProb(percentProb);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (DomainManager.Character.TryGetElement_Graves(TargetGraveId, out var element))
		{
			return element.GetInventory().Items.ContainsKey(TargetItem);
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id != taiwuCharId)
		{
			character.ChangeCurrMainAttribute(context, 3, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (DomainManager.Character.IsTaiwuPeople(TargetGraveId))
		{
			monthlyNotificationCollection.AddDigItem(id, location, TargetGraveId, TargetItem.ItemType, TargetItem.TemplateId);
		}
		if (Succeed)
		{
			DomainManager.Character.GetElement_Graves(TargetGraveId).RemoveInventoryItem(context, TargetItem, Amount);
			character.AddInventoryItem(context, TargetItem, Amount);
			lifeRecordCollection.AddRobItemFromGraveSucceed(id, currDate, TargetGraveId, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddRobGraveItem(id, TargetGraveId, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			lifeRecordCollection.AddRobItemFromGraveFail(id, currDate, TargetGraveId, location, TargetItem.ItemType, TargetItem.TemplateId);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 11;
		num += TargetItem.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 4;
		ptr += 2;
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
		ptr += 4;
		*ptr = (Succeed ? ((byte)1) : ((byte)0));
		ptr++;
		*(int*)ptr = TargetGraveId;
		ptr += 4;
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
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
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 3)
		{
			TargetGraveId = *(int*)ptr;
			ptr += 4;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
