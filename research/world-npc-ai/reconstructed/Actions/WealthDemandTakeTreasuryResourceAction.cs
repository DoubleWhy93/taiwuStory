using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandTakeTreasuryResourceAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ResourceType = 0;

		public const ushort Amount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "ResourceType", "Amount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte ResourceType;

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
		sbyte resourceType = argGroup.ResourceType;
		int amount = argGroup.Amount;
		SettlementTreasury treasury = settlement.GetTreasury(organizationInfo.Grade);
		if (treasury.Resources[resourceType] < amount)
		{
			return false;
		}
		int num = DomainManager.Organization.CalcResourceContribution(organizationInfo.OrgTemplateId, resourceType, amount);
		if (treasury.GetMemberContribution(character) < num)
		{
			return false;
		}
		ResourceType = resourceType;
		Amount = amount;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		OrganizationInfo organizationInfo = character.GetOrganizationInfo();
		if (organizationInfo.SettlementId < 0)
		{
			return false;
		}
		SettlementTreasury treasury = DomainManager.Organization.GetSettlement(organizationInfo.SettlementId).GetTreasury(organizationInfo.Grade);
		int num = DomainManager.Organization.CalcResourceContribution(organizationInfo.OrgTemplateId, ResourceType, Amount);
		if (treasury.Resources[ResourceType] >= Amount)
		{
			return treasury.GetMemberContribution(character) >= num;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		short settlementId = character.GetOrganizationInfo().SettlementId;
		DomainManager.Organization.TakeResourceFromTreasury(context, settlementId, character, ResourceType, Amount, -1);
		character.ChangeResource(context, ResourceType, Amount);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 2;
		byte* num = pData + 2;
		*num = (byte)ResourceType;
		byte* num2 = num + 1;
		*(int*)num2 = Amount;
		int num3 = (int)(num2 + 4 - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ResourceType = (sbyte)(*ptr);
			ptr++;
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
