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
public class WealthDemandPurchaseItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort MoneyCost = 0;

		public const ushort PurchasedItem = 1;

		public const ushort ItemAmount = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "MoneyCost", "PurchasedItem", "ItemAmount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public int MoneyCost;

	[SerializableGameDataField(FieldIndex = 1)]
	public TemplateKey PurchasedItem;

	[SerializableGameDataField(FieldIndex = 2)]
	public int ItemAmount;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		short itemTemplateId = argGroup.ItemTemplateId;
		if ((itemType == 3 || itemType == 11) ? true : false)
		{
			return false;
		}
		int resource = character.GetResource(6);
		int num = ItemTemplateHelper.GetBaseValue(itemType, itemTemplateId) * 2 * character.GetOrganizationInfo().GetOrgMemberConfig().PurchaseItemDiscount / 100;
		if (num <= 0 || resource < num)
		{
			return false;
		}
		MoneyCost = num;
		PurchasedItem = new TemplateKey(itemType, itemTemplateId);
		ItemAmount = 1;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (character.IsInRegularSettlementRange())
		{
			return character.GetResource(6) >= MoneyCost;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location validLocation = character.GetValidLocation();
		Location location = DomainManager.Map.GetBelongSettlementBlock(validLocation).GetLocation();
		character.ChangeResource(context, 6, -MoneyCost);
		lifeRecordCollection.AddPurchaseItem1(id, currDate, location, PurchasedItem.ItemType, PurchasedItem.TemplateId);
		character.CreateInventoryItem(context, PurchasedItem.ItemType, PurchasedItem.TemplateId, ItemAmount);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 10;
		num += PurchasedItem.GetSerializedSize();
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
		*(int*)ptr = MoneyCost;
		ptr += 4;
		int num = PurchasedItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = ItemAmount;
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
			MoneyCost = *(int*)ptr;
			ptr += 4;
		}
		if (num > 1)
		{
			ptr += PurchasedItem.Deserialize(ptr);
		}
		if (num > 2)
		{
			ItemAmount = *(int*)ptr;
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
