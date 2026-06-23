using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.CombatSkill;
using GameData.Domains.Item;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class GainExpByReadingAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort DurabilityReduction = 0;

		public const ushort ExpGain = 1;

		public const ushort ItemKey = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "DurabilityReduction", "ExpGain", "ItemKey" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short DurabilityReduction;

	[SerializableGameDataField(FieldIndex = 1)]
	public int ExpGain;

	[SerializableGameDataField(FieldIndex = 2)]
	public ItemKey ItemKey = ItemKey.Invalid;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		ItemKey = SelectBookToReadForExp(context, character);
		if (!ItemKey.IsValid())
		{
			return false;
		}
		sbyte grade = Config.SkillBook.Instance[ItemKey.TemplateId].Grade;
		short num = 3;
		short currDurability = DomainManager.Item.GetElement_SkillBooks(ItemKey.Id).GetCurrDurability();
		if (num > currDurability)
		{
			num = currDurability;
		}
		ExpGain = SkillGradeData.Instance[grade].ReadingExpGainPerPage * num;
		DurabilityReduction = num;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return character.GetInventory().Items.ContainsKey(ItemKey);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		character.ChangeExp(context, ExpGain);
		GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(ItemKey.Id);
		if (element_SkillBooks.GetCurrDurability() <= DurabilityReduction)
		{
			character.RemoveInventoryItem(context, ItemKey, 1, deleteItem: true);
		}
		else
		{
			element_SkillBooks.ChangeCurrDurability(context, -DurabilityReduction);
		}
		DomainManager.LifeRecord.GetLifeRecordCollection().AddGainExpByReadingOldBook(id, currDate, location, ItemKey.ItemType, ItemKey.TemplateId);
	}

	private ItemKey SelectBookToReadForExp(DataContext context, GameData.Domains.Character.Character character)
	{
		int id = character.GetId();
		Inventory inventory = character.GetInventory();
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(id);
		List<ItemKey> list = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		foreach (ItemKey key in inventory.Items.Keys)
		{
			if (key.ItemType != 10)
			{
				continue;
			}
			GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(key.Id);
			if (element_SkillBooks.GetCurrDurability() >= element_SkillBooks.GetMaxDurability())
			{
				continue;
			}
			if (element_SkillBooks.IsCombatSkillBook())
			{
				if (charCombatSkills.TryGetValue(element_SkillBooks.GetCombatSkillTemplateId(), out var value) && CombatSkillStateHelper.IsReadNormalPagesMeetConditionOfBreakout(value.GetReadingState()))
				{
					list.Add(key);
				}
				continue;
			}
			int num = character.FindLearnedLifeSkillIndex(element_SkillBooks.GetLifeSkillTemplateId());
			if (num >= 0 && character.GetLearnedLifeSkills()[num].IsAllPagesRead())
			{
				list.Add(key);
			}
		}
		if (list.Count <= 0)
		{
			return ItemKey.Invalid;
		}
		return list.GetRandom(context.Random);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 8;
		num += ItemKey.GetSerializedSize();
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
		*(short*)ptr = DurabilityReduction;
		ptr += 2;
		*(int*)ptr = ExpGain;
		ptr += 4;
		int num = ItemKey.Serialize(ptr);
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
			DurabilityReduction = *(short*)ptr;
			ptr += 2;
		}
		if (num > 1)
		{
			ExpGain = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			ptr += ItemKey.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
