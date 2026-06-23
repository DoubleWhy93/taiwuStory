using GameData.ActionPlanning.ActionImpl.Helper;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Combat;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionJudgeRandomDuel : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort RewardItemKey = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "RewardItemKey" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	private ItemKey _rewardItemKey = ItemKey.Invalid;

	public bool OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		_rewardItemKey = ActionHelper.SelectTreasuryItemReward(context, character);
		return _rewardItemKey.IsValid();
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		int objectId = actionData.TargetCharIds[0];
		int objectId2 = actionData.TargetCharIds[1];
		Character element_Objects = DomainManager.Character.GetElement_Objects(objectId);
		Character element_Objects2 = DomainManager.Character.GetElement_Objects(objectId2);
		OrganizationInfo organizationInfo = element_Objects.GetOrganizationInfo();
		if (organizationInfo.Grade != element_Objects2.GetOrganizationInfo().Grade)
		{
			return false;
		}
		if (organizationInfo.Grade >= character.GetOrganizationInfo().Grade)
		{
			return false;
		}
		return DomainManager.Organization.GetTreasury(organizationInfo).Inventory.Items.ContainsKey(_rewardItemKey);
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int num = actionData.TargetCharIds[0];
		int num2 = actionData.TargetCharIds[1];
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		lifeRecordCollection.AddIdentityActionJieQing5(id, currDate, num, num2, location, _rewardItemKey.ItemType, _rewardItemKey.TemplateId);
		Character element_Objects = DomainManager.Character.GetElement_Objects(num);
		Character element_Objects2 = DomainManager.Character.GetElement_Objects(num2);
		OrganizationInfo organizationInfo = element_Objects.GetOrganizationInfo();
		DomainManager.Organization.RemoveTreasuryItem(context, organizationInfo.SettlementId, _rewardItemKey, 1);
		AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, element_Objects, element_Objects2, CombatType.Beat, isGroupCombat: false);
		if ((uint)npcCombatResultType <= 1u)
		{
			element_Objects.AddInventoryItem(context, _rewardItemKey, 1);
		}
		else
		{
			element_Objects2.AddInventoryItem(context, _rewardItemKey, 1);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 2;
		num += _rewardItemKey.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 1;
		ptr += 2;
		int num = _rewardItemKey.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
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
			ptr += _rewardItemKey.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
