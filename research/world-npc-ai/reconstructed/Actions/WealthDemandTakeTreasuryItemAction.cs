using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Item;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandTakeTreasuryItemAction : ICharacterActionImpl, ISerializableGameData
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
		if (!ActionHelper.CanInteractTreasury(character))
		{
			return false;
		}
		if (!context.Random.CheckPercentProb(AiHelper.GeneralActionConstants.TakeFromTreasuryChance[character.GetBehaviorType()]))
		{
			return false;
		}
		OrganizationInfo organizationInfo = character.GetOrganizationInfo();
		Settlement settlement = DomainManager.Organization.GetSettlement(organizationInfo.SettlementId);
		SettlementTreasury treasury = settlement.GetTreasury(organizationInfo.Grade);
		ItemKey itemInSameGroup = treasury.Inventory.GetItemInSameGroup(argGroup.ItemType, argGroup.ItemTemplateId, -2);
		if (!itemInSameGroup.IsValid())
		{
			return false;
		}
		int num = settlement.CalcItemContribution(itemInSameGroup, 1);
		if (organizationInfo.OrgTemplateId != 16 && treasury.GetMemberContribution(character) < num)
		{
			return false;
		}
		TargetItem = itemInSameGroup;
		Amount = 1;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = character.GetOrganizationInfo();
		if (organizationInfo.SettlementId < 0)
		{
			return false;
		}
		Settlement settlement = DomainManager.Organization.GetSettlement(organizationInfo.SettlementId);
		SettlementTreasury treasury = settlement.GetTreasury(organizationInfo.Grade);
		if (!treasury.Inventory.Items.TryGetValue(TargetItem, out var value) || value < Amount)
		{
			return false;
		}
		if (organizationInfo.OrgTemplateId == 16)
		{
			return true;
		}
		int memberContribution = treasury.GetMemberContribution(character);
		int num = settlement.CalcItemContribution(TargetItem, Amount);
		return memberContribution >= num;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		short settlementId = character.GetOrganizationInfo().SettlementId;
		DomainManager.Organization.GetSettlement(settlementId).TakeItemFromTreasury(context, character, TargetItem, Amount);
		character.AddInventoryItem(context, TargetItem, Amount);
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
