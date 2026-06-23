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
public class SpendItemByGiveItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort Amount = 1;

		public const ushort RefusePoisonousItem = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "TargetItem", "Amount", "RefusePoisonousItem" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool RefusePoisonousItem;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (!character.IsInRegularSettlementRange())
		{
			return false;
		}
		sbyte interactionGrade = actionData.TargetChar.GetInteractionGrade();
		ItemKey itemKey = ActionHelper.SelectSpareableItem(context, character, interactionGrade, allowUsed: true);
		if (!itemKey.IsValid())
		{
			return false;
		}
		ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
		if (baseItem.GetCurrDurability() < baseItem.GetMaxDurability())
		{
			return false;
		}
		TargetItem = itemKey;
		Amount = 1;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (character.GetInventory().Items.TryGetValue(TargetItem, out var value))
		{
			return value >= Amount;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyNotificationCollection().AddGivePresentItem(id, location, TargetItem.ItemType, TargetItem.TemplateId, targetCharId);
		ApplyChanges(context, character, actionData);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData);
	}

	private void ApplyChanges(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		if (RefusePoisonousItem)
		{
			lifeRecordCollection.AddRefusePoisonousGift(id, currDate, targetCharId, location, TargetItem.ItemType, TargetItem.TemplateId);
			return;
		}
		lifeRecordCollection.AddGiveItem(id, currDate, targetCharId, location, TargetItem.ItemType, TargetItem.TemplateId);
		DomainManager.Character.TransferInventoryItem(context, character, targetChar, TargetItem, Amount);
		ItemBase baseItem = DomainManager.Item.GetBaseItem(TargetItem);
		int favorabilityChange = baseItem.GetFavorabilityChange();
		DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, favorabilityChange);
		targetChar.ChangeHappiness(context, baseItem.GetHappinessChange());
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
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
		*(short*)ptr = 3;
		ptr += 2;
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
		ptr += 4;
		*ptr = (RefusePoisonousItem ? ((byte)1) : ((byte)0));
		ptr++;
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
			RefusePoisonousItem = *ptr != 0;
			ptr++;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
