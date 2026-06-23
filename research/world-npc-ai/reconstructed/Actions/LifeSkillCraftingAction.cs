using System;
using System.Collections.Generic;
using Config;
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
public class LifeSkillCraftingAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ToolUsed = 0;

		public const ushort Material = 1;

		public const ushort RequiredMoney = 2;

		public const ushort TargetItemType = 3;

		public const ushort TargetItemTemplateId = 4;

		public const ushort ActionLifeSkillType = 5;

		public const ushort Count = 6;

		public static readonly string[] FieldId2FieldName = new string[6] { "ToolUsed", "Material", "RequiredMoney", "TargetItemType", "TargetItemTemplateId", "ActionLifeSkillType" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey ToolUsed;

	[SerializableGameDataField(FieldIndex = 1)]
	public ItemKey Material;

	[SerializableGameDataField(FieldIndex = 2)]
	public int RequiredMoney;

	[SerializableGameDataField(FieldIndex = 3)]
	public sbyte TargetItemType;

	[SerializableGameDataField(FieldIndex = 4)]
	public short TargetItemTemplateId;

	[SerializableGameDataField(FieldIndex = 5)]
	public sbyte ActionLifeSkillType;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (character.GetInventory().Items.Count <= 1)
		{
			return false;
		}
		if (!context.Random.CheckPercentProb(50 + character.GetPersonality(2)))
		{
			return false;
		}
		Span<sbyte> pArray = stackalloc sbyte[GameData.Domains.Character.LifeSkillType.CraftingTypes.Length];
		int num = 0;
		sbyte[] craftingTypes = GameData.Domains.Character.LifeSkillType.CraftingTypes;
		foreach (sbyte b in craftingTypes)
		{
			if (character.GetLifeSkillAttainment(b) >= 200)
			{
				pArray[num] = b;
				num++;
			}
		}
		if (num == 0)
		{
			return false;
		}
		CollectionUtils.Shuffle(context.Random, pArray, num);
		List<ItemKey> obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		for (int j = 0; j < num; j++)
		{
			sbyte b2 = pArray[j];
			character.GetInventory().GetCraftMaterials(b2, obj);
			if (obj.Count == 0)
			{
				continue;
			}
			ItemKey random = obj.GetRandom(context.Random);
			MaterialItem materialItem = Config.Material.Instance[random.TemplateId];
			short durabilityCost;
			ItemKey bestCraftTool = character.GetInventory().GetBestCraftTool(b2, materialItem.Grade, out durabilityCost);
			if (!bestCraftTool.IsValid())
			{
				continue;
			}
			short random2 = materialItem.CraftableItemTypes.GetRandom(context.Random);
			List<short> makeItemSubTypes = MakeItemType.Instance[random2].MakeItemSubTypes;
			short random3 = makeItemSubTypes.GetRandom(context.Random);
			MakeItemSubTypeItem makeItemSubTypeItem = MakeItemSubType.Instance[random3];
			int num2 = GetMakeItemRequiredResourceWorth(materialItem, makeItemSubTypeItem) * OrganizationDomain.GetOrgMemberConfig(character.GetOrganizationInfo()).PurchaseItemDiscount / 100;
			if (character.GetResource(6) >= num2)
			{
				int allPagesReadCookingSkillBookCount = character.GetAllPagesReadCookingSkillBookCount();
				short totalAttainment = (short)(character.GetLifeSkillAttainment(b2) + Config.CraftTool.Instance[bestCraftTool.TemplateId].AttainmentBonus);
				(sbyte, short) makeResultTargetItemGradeAndTemplateId = DomainManager.Building.GetMakeResultTargetItemGradeAndTemplateId(random.TemplateId, totalAttainment, b2, makeItemSubTypes, random3, allPagesReadCookingSkillBookCount, context.Random, upgradeMakeItem: false, 0);
				if (makeResultTargetItemGradeAndTemplateId.Item2 >= 0)
				{
					ToolUsed = bestCraftTool;
					Material = random;
					RequiredMoney = num2;
					ActionLifeSkillType = b2;
					TargetItemType = makeItemSubTypeItem.Result.ItemType;
					TargetItemTemplateId = makeResultTargetItemGradeAndTemplateId.Item2;
					break;
				}
			}
		}
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		Inventory inventory = character.GetInventory();
		if (inventory.Items.ContainsKey(ToolUsed) && inventory.Items.ContainsKey(Material))
		{
			return character.GetResource(6) >= RequiredMoney;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		int id = character.GetId();
		character.ChangeResource(context, 6, -RequiredMoney);
		character.RemoveInventoryItem(context, Material, 1, deleteItem: true);
		GameData.Domains.Item.CraftTool element_CraftTools = DomainManager.Item.GetElement_CraftTools(ToolUsed.Id);
		CraftToolItem craftToolItem = Config.CraftTool.Instance[ToolUsed.TemplateId];
		MaterialItem materialItem = Config.Material.Instance[Material.TemplateId];
		short num = craftToolItem.DurabilityCost[materialItem.Grade];
		if (element_CraftTools.GetCurrDurability() <= num)
		{
			character.RemoveInventoryItem(context, ToolUsed, 1, deleteItem: true);
		}
		else
		{
			element_CraftTools.ChangeCurrDurability(context, -num);
		}
		ItemKey itemKey = DomainManager.Item.CreateItem(context, TargetItemType, TargetItemTemplateId);
		character.AddInventoryItem(context, itemKey, 1);
		if (ItemTemplateHelper.GetGrade(TargetItemType, TargetItemTemplateId) >= 6)
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddMakeFamousItem(id, location, TargetItemType, TargetItemTemplateId);
			character.RecordFameAction(context, 77, -1, 1);
		}
		lifeRecordCollection.AddMakeItem(id, currDate, location, TargetItemType, TargetItemTemplateId);
	}

	private int GetMakeItemRequiredResourceWorth(MaterialItem materialCfg, MakeItemSubTypeItem makeItemSubTypeCfg)
	{
		return GlobalConfig.ResourcesWorth[materialCfg.ResourceType] * makeItemSubTypeCfg.ResourceTotalCount * materialCfg.RequiredResourceAmount;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 10;
		num += ToolUsed.GetSerializedSize();
		num += Material.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 6;
		ptr += 2;
		int num = ToolUsed.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		int num2 = Material.Serialize(ptr);
		ptr += num2;
		Tester.Assert(num2 <= 65535);
		*(int*)ptr = RequiredMoney;
		ptr += 4;
		*ptr = (byte)TargetItemType;
		ptr++;
		*(short*)ptr = TargetItemTemplateId;
		ptr += 2;
		*ptr = (byte)ActionLifeSkillType;
		ptr++;
		int num3 = (int)(ptr - pData);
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
			ptr += ToolUsed.Deserialize(ptr);
		}
		if (num > 1)
		{
			ptr += Material.Deserialize(ptr);
		}
		if (num > 2)
		{
			RequiredMoney = *(int*)ptr;
			ptr += 4;
		}
		if (num > 3)
		{
			TargetItemType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 4)
		{
			TargetItemTemplateId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 5)
		{
			ActionLifeSkillType = (sbyte)(*ptr);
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
