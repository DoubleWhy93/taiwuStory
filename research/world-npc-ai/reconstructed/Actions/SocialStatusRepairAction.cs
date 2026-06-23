using System.Collections.Generic;
using System.Linq;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SocialStatusRepairAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ActionResourceType = 0;

		public const ushort Amount = 1;

		public const ushort ToolUsed = 2;

		public const ushort RepairedItem = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "ActionResourceType", "Amount", "ToolUsed", "RepairedItem" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte ActionResourceType;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public ItemKey ToolUsed;

	[SerializableGameDataField(FieldIndex = 3)]
	public ItemKey RepairedItem;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		if (!targetChar.GetInventory().Items.Keys.Any(NeedRepair))
		{
			return targetChar.GetEquipment().Any(NeedRepair);
		}
		return true;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		List<ItemKey> obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (NeedRepair(key))
			{
				obj.Add(key);
			}
		}
		ItemKey[] equipment = targetChar.GetEquipment();
		foreach (ItemKey itemKey in equipment)
		{
			if (NeedRepair(itemKey))
			{
				obj.Add(itemKey);
			}
		}
		ItemKey random = obj.GetRandom(context.Random);
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		short currDurability = DomainManager.Item.GetBaseItem(random).GetCurrDurability();
		sbyte b = 6;
		int repairNeedResourceCount = ItemTemplateHelper.GetRepairNeedResourceCount(DomainManager.Item.GetBaseEquipment(random).GetMaterialResources(), random, currDurability);
		if (!targetChar.CheckResources(context, b, repairNeedResourceCount))
		{
			return false;
		}
		sbyte craftRequiredLifeSkillType = ItemTemplateHelper.GetCraftRequiredLifeSkillType(random.ItemType, random.TemplateId);
		short repairRequiredAttainment = ItemTemplateHelper.GetRepairRequiredAttainment(random.ItemType, random.TemplateId, currDurability);
		short lifeSkillAttainment = character.GetLifeSkillAttainment(craftRequiredLifeSkillType);
		obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		foreach (ItemKey key2 in character.GetInventory().Items.Keys)
		{
			if (key2.ItemType == 6 && DomainManager.Item.GetBaseItem(key2).GetCurrDurability() > 0)
			{
				CraftToolItem craftToolItem = Config.CraftTool.Instance[key2.TemplateId];
				if (lifeSkillAttainment + craftToolItem.AttainmentBonus >= repairRequiredAttainment && craftToolItem.RequiredLifeSkillTypes.Contains(craftRequiredLifeSkillType))
				{
					obj.Add(key2);
				}
			}
		}
		ItemKey randomOrDefault = obj.GetRandomOrDefault(context.Random, ItemKey.Invalid);
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		if (!random.IsValid())
		{
			return false;
		}
		RepairedItem = random;
		ToolUsed = randomOrDefault;
		ActionResourceType = b;
		Amount = repairNeedResourceCount;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (character.GetResource(ActionResourceType) >= Amount && character.GetInventory().Items.ContainsKey(ToolUsed) && DomainManager.Item.GetBaseItem(ToolUsed).GetCurrDurability() > 0)
		{
			return actionData.TargetChar.GetInventory().Items.ContainsKey(RepairedItem);
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = actionData.TargetChar.GetLocation();
		monthlyEventCollection.AddAdviseRepairItem(id, location, actionData.TargetCharId, (ulong)RepairedItem, (ulong)ToolUsed, ActionResourceType, Amount);
		CharacterDomain.AddLockMovementCharSet(character.GetId());
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		character.ChangeResource(context, ActionResourceType, Amount);
		ItemBase baseItem = DomainManager.Item.GetBaseItem(RepairedItem);
		baseItem.SetCurrDurability(baseItem.GetMaxDurability(), context);
		DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, 3000);
		lifeRecordCollection.AddRepairItemSucceed(id, currDate, id2, location);
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddRepairItem(id, id2, (ulong)RepairedItem);
		DomainManager.Information.AddSecretInformation(context, dataOffset);
	}

	private static bool NeedRepair(ItemKey itemKey)
	{
		if (!itemKey.IsValid())
		{
			return false;
		}
		ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
		short currDurability = baseItem.GetCurrDurability();
		if (baseItem.GetRepairable() && currDurability > 0)
		{
			return currDurability < baseItem.GetMaxDurability() / 2;
		}
		return false;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
		num += ToolUsed.GetSerializedSize();
		num += RepairedItem.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 4;
		ptr += 2;
		*ptr = (byte)ActionResourceType;
		ptr++;
		*(int*)ptr = Amount;
		ptr += 4;
		int num = ToolUsed.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		int num2 = RepairedItem.Serialize(ptr);
		ptr += num2;
		Tester.Assert(num2 <= 65535);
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
			ActionResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			Amount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			ptr += ToolUsed.Deserialize(ptr);
		}
		if (num > 3)
		{
			ptr += RepairedItem.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
