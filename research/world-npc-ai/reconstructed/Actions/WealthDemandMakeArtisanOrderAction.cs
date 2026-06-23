using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Filters;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandMakeArtisanOrderAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort LifeSkillType = 0;

		public const ushort ItemSubType = 1;

		public const ushort GiftTargetCharId = 2;

		public const ushort CraftsmanCharId = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "LifeSkillType", "ItemSubType", "GiftTargetCharId", "CraftsmanCharId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte LifeSkillType;

	[SerializableGameDataField(FieldIndex = 1)]
	public short ItemSubType;

	[SerializableGameDataField(FieldIndex = 2)]
	public int GiftTargetCharId = -1;

	[SerializableGameDataField(FieldIndex = 3)]
	public int CraftsmanCharId = -1;

	public bool OfflineInitActionData(DataContext context, Character selfChar, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		short itemTemplateId = argGroup.ItemTemplateId;
		if (!selfChar.GetLocation().IsValid())
		{
			return false;
		}
		if (!selfChar.IsInRegularSettlementRange())
		{
			return false;
		}
		if (!ItemTemplateHelper.CanMakeArtisanOrder(itemType, itemTemplateId))
		{
			return false;
		}
		sbyte craftRequiredLifeSkillType = ItemTemplateHelper.GetCraftRequiredLifeSkillType(itemType, itemTemplateId);
		if (craftRequiredLifeSkillType < 0)
		{
			return false;
		}
		short itemSubType = ItemTemplateHelper.GetItemSubType(itemType, itemTemplateId);
		List<Character> list = ObjectPool<List<Character>>.Instance.Get();
		MapCharacterFilter.Find((Character character) => character.IsInteractableAsIntelligentCharacter() && character.IdentifyCanCraftItem(itemType, itemTemplateId) && DomainManager.Extra.IsArtisanIdle(character.GetId()), list, selfChar.GetLocation().AreaId);
		Character randomOrDefault = list.GetRandomOrDefault(context.Random, null);
		ObjectPool<List<Character>>.Instance.Return(list);
		if (randomOrDefault == null)
		{
			return false;
		}
		ItemSubType = itemSubType;
		LifeSkillType = craftRequiredLifeSkillType;
		GiftTargetCharId = actionData.TargetCharId;
		CraftsmanCharId = randomOrDefault.GetId();
		return true;
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		if (DomainManager.Character.TryGetElement_Objects(CraftsmanCharId, out var element) && OrganizationDomain.GetOrgMemberConfig(element.GetOrganizationInfo()).CraftTypes.Exist(LifeSkillType))
		{
			return DomainManager.Extra.IsArtisanIdle(element.GetId());
		}
		return false;
	}

	public void PostExecute(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(CraftsmanCharId);
		int currDate = DomainManager.World.GetCurrDate();
		Location location = element_Objects.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		if (GiftTargetCharId >= 0 && DomainManager.Character.TryGetElement_Objects(GiftTargetCharId, out var element))
		{
			DomainManager.Extra.CreateArtisanOrderWithoutCost(context, element_Objects, element, LifeSkillType, ItemSubType);
			lifeRecordCollection.AddOrderProductForOthers(selfChar.GetId(), currDate, CraftsmanCharId, GiftTargetCharId, location);
		}
		else
		{
			DomainManager.Extra.CreateArtisanOrderWithoutCost(context, element_Objects, selfChar, LifeSkillType, ItemSubType);
			lifeRecordCollection.AddOrderProduct(selfChar.GetId(), currDate, CraftsmanCharId, location);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 13;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 4;
		byte* num = pData + 2;
		*num = (byte)LifeSkillType;
		byte* num2 = num + 1;
		*(short*)num2 = ItemSubType;
		byte* num3 = num2 + 2;
		*(int*)num3 = GiftTargetCharId;
		byte* num4 = num3 + 4;
		*(int*)num4 = CraftsmanCharId;
		int num5 = (int)(num4 + 4 - pData);
		if (num5 > 4)
		{
			return (num5 + 3) / 4 * 4;
		}
		return num5;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			LifeSkillType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			ItemSubType = *(short*)ptr;
			ptr += 2;
		}
		if (num > 2)
		{
			GiftTargetCharId = *(int*)ptr;
			ptr += 4;
		}
		if (num > 3)
		{
			CraftsmanCharId = *(int*)ptr;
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
