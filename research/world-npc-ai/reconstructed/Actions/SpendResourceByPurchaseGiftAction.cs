using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SpendResourceByPurchaseGiftAction : ICharacterActionImpl, ISerializableGameData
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

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		if (targetChar.GetId() == DomainManager.Taiwu.GetTaiwuCharId())
		{
			return false;
		}
		IReadOnlyList<CharacterGoalData> goals = targetChar.GetGoals();
		for (int num = goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = goals[num];
			if (characterGoalData.Match(238))
			{
				sbyte itemType = characterGoalData.Args.ItemType;
				if (itemType != 11 && itemType != 3)
				{
					return true;
				}
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		IReadOnlyList<CharacterGoalData> goals = actionData.TargetChar.GetGoals();
		for (int num = goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = goals[num];
			if (characterGoalData.Match(238))
			{
				sbyte itemType = characterGoalData.Args.ItemType;
				short itemTemplateId = characterGoalData.Args.ItemTemplateId;
				if ((itemType != 3 && itemType != 11) || 1 == 0)
				{
					int moneyCost = ItemTemplateHelper.GetBaseValue(itemType, itemTemplateId) * 2 * OrganizationDomain.GetOrgMemberConfig(character.GetOrganizationInfo()).PurchaseItemDiscount / 100;
					PurchasedItem = new TemplateKey(itemType, itemTemplateId);
					ItemAmount = 1;
					MoneyCost = moneyCost;
					return true;
				}
			}
		}
		return false;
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
		Character targetChar = actionData.TargetChar;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location validLocation = character.GetValidLocation();
		Location location = DomainManager.Map.GetBelongSettlementBlock(validLocation).GetLocation();
		character.ChangeResource(context, 6, -MoneyCost);
		lifeRecordCollection.AddPurchaseItem1(id, currDate, location, PurchasedItem.ItemType, PurchasedItem.TemplateId);
		targetChar.CreateInventoryItem(context, PurchasedItem.ItemType, PurchasedItem.TemplateId, ItemAmount);
		lifeRecordCollection.AddGiveItem(id, currDate, targetChar.GetId(), location, PurchasedItem.ItemType, PurchasedItem.TemplateId);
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
