using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.SpecialEffect;
using GameData.Domains.SpecialEffect.CombatSkill.Xuehoujiao.BreakBodyEffect;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionTestSectMembers : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemReward = 0;

		public const ushort FeatureId = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "ItemReward", "FeatureId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	private ItemKey _itemReward = ItemKey.Invalid;

	[SerializableGameDataField(FieldIndex = 1)]
	private short _featureId = -1;

	public bool OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte key = (sbyte)context.Random.Next(7);
		_featureId = (context.Random.NextBool() ? BreakFeatureHelper.BodyPart2CrashFeature[key] : BreakFeatureHelper.BodyPart2HurtFeature[key]);
		_itemReward = ActionHelper.SelectTreasuryItemReward(context, character);
		return _itemReward.IsValid();
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		return DomainManager.Organization.GetTreasury(character.GetOrganizationInfo()).Inventory.Items.ContainsKey(_itemReward);
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = targetChar.GetId();
		targetChar.AddFeature(context, _featureId);
		DomainManager.SpecialEffect.Add(context, id, SpecialEffectDomain.BreakBodyFeatureEffectClassName[_featureId]);
		OrganizationInfo organizationInfo = targetChar.GetOrganizationInfo();
		DomainManager.Organization.GetTreasury(organizationInfo).Inventory.OfflineRemove(_itemReward, 1);
		DomainManager.Item.RemoveOwner(_itemReward, ItemOwnerType.Treasury, organizationInfo.SettlementId);
		targetChar.AddInventoryItem(context, _itemReward, 1);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		int id2 = character.GetId();
		lifeRecordCollection.AddIdentityActionXveHou5(id2, currDate, id, location, _itemReward.ItemType, _itemReward.TemplateId);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
		num += _itemReward.GetSerializedSize();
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
		int num = _itemReward.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(short*)ptr = _featureId;
		ptr += 2;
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
			ptr += _itemReward.Deserialize(ptr);
		}
		if (num > 1)
		{
			_featureId = *(short*)ptr;
			ptr += 2;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
