using System;
using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SpendItemBySellItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort Amount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "TargetItem", "Amount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (!character.IsInRegularSettlementRange())
		{
			return false;
		}
		ItemKey itemKey = ActionHelper.SelectSpareableItem(context, character, 0, allowUsed: true);
		if (itemKey == ItemKey.Invalid)
		{
			return false;
		}
		TargetItem = itemKey;
		Amount = Math.Max(1, character.GetInventory().Items[itemKey] / 2);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (character.IsInRegularSettlementRange() && character.GetInventory().Items.TryGetValue(TargetItem, out var value))
		{
			return value >= Amount;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int price = DomainManager.Item.GetPrice(TargetItem);
		int delta = Amount * price / 5;
		character.RemoveInventoryItem(context, TargetItem, Amount, deleteItem: true);
		character.ChangeResource(context, 6, delta);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location validLocation = character.GetValidLocation();
		lifeRecordCollection.AddSellItem1(location: DomainManager.Map.GetBelongSettlementBlock(validLocation).GetLocation(), selfCharId: character.GetId(), date: currDate, itemType: TargetItem.ItemType, itemTemplateId: TargetItem.TemplateId);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 6;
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
		*(short*)ptr = 2;
		ptr += 2;
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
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
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
