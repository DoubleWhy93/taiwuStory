using System;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class WealthDemandRepairItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort AgreeToRequest = 1;

		public const ushort ToolUsed = 2;

		public const ushort ResourceType = 3;

		public const ushort ResourceAmount = 4;

		public const ushort ToolDurabilityCost = 5;

		public const ushort Count = 6;

		public static readonly string[] FieldId2FieldName = new string[6] { "TargetItem", "AgreeToRequest", "ToolUsed", "ResourceType", "ResourceAmount", "ToolDurabilityCost" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 2)]
	public ItemKey ToolUsed;

	[SerializableGameDataField(FieldIndex = 3)]
	public sbyte ResourceType;

	[SerializableGameDataField(FieldIndex = 4)]
	public int ResourceAmount;

	[SerializableGameDataField(FieldIndex = 5)]
	public short ToolDurabilityCost;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		sbyte itemType = args.ItemType;
		int itemId = args.ItemId;
		ItemBase baseItem = DomainManager.Item.GetBaseItem(new ItemKey(itemType, 0, 0, itemId));
		ItemKey itemKey = baseItem.GetItemKey();
		sbyte grade = baseItem.GetGrade();
		short currDurability = baseItem.GetCurrDurability();
		sbyte craftRequiredLifeSkillType = ItemTemplateHelper.GetCraftRequiredLifeSkillType(itemKey.ItemType, itemKey.TemplateId);
		short repairRequiredAttainment = ItemTemplateHelper.GetRepairRequiredAttainment(itemKey.ItemType, itemKey.TemplateId, currDurability);
		sbyte craftRequiredResourceType = ItemTemplateHelper.GetCraftRequiredResourceType(itemKey.ItemType, itemKey.TemplateId);
		int repairNeedResourceCount = ItemTemplateHelper.GetRepairNeedResourceCount(DomainManager.Item.GetBaseEquipment(itemKey).GetMaterialResources(), itemKey, currDurability);
		if (targetChar.GetResource(craftRequiredResourceType) < repairNeedResourceCount)
		{
			return false;
		}
		short lifeSkillAttainment = targetChar.GetLifeSkillAttainment(craftRequiredLifeSkillType);
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType == 6)
			{
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(key);
				CraftToolItem craftToolItem = Config.CraftTool.Instance[key.TemplateId];
				short num = craftToolItem.DurabilityCost[grade];
				if (baseItem2.GetCurrDurability() >= num && craftToolItem.RequiredLifeSkillTypes.Contains(craftRequiredLifeSkillType) && lifeSkillAttainment + craftToolItem.AttainmentBonus >= repairRequiredAttainment)
				{
					return true;
				}
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		int itemId = argGroup.ItemId;
		ItemBase baseItem = DomainManager.Item.GetBaseItem(new ItemKey(itemType, 0, 0, itemId));
		ItemKey itemKey = baseItem.GetItemKey();
		short currDurability = baseItem.GetCurrDurability();
		sbyte craftRequiredLifeSkillType = ItemTemplateHelper.GetCraftRequiredLifeSkillType(itemKey.ItemType, itemKey.TemplateId);
		short repairRequiredAttainment = ItemTemplateHelper.GetRepairRequiredAttainment(itemKey.ItemType, itemKey.TemplateId, currDurability);
		sbyte craftRequiredResourceType = ItemTemplateHelper.GetCraftRequiredResourceType(itemKey.ItemType, itemKey.TemplateId);
		int repairNeedResourceCount = ItemTemplateHelper.GetRepairNeedResourceCount(DomainManager.Item.GetBaseEquipment(itemKey).GetMaterialResources(), itemKey, currDurability);
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(targetChar.GetBehaviorType(), favorabilityType);
		short lifeSkillAttainment = targetChar.GetLifeSkillAttainment(craftRequiredLifeSkillType);
		short durabilityCost;
		ItemKey worstUsableCraftTool = targetChar.GetInventory().GetWorstUsableCraftTool(craftRequiredLifeSkillType, repairRequiredAttainment, lifeSkillAttainment, baseItem.GetGrade(), out durabilityCost);
		if (!worstUsableCraftTool.IsValid())
		{
			throw new Exception($"Failed to find target tool to repair {baseItem} in selected character {targetChar}'s inventory for {character}.");
		}
		TargetItem = itemKey;
		ToolUsed = worstUsableCraftTool;
		ResourceType = craftRequiredResourceType;
		ResourceAmount = repairNeedResourceCount;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		ToolDurabilityCost = durabilityCost;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (character.GetInventory().Items.ContainsKey(TargetItem) && actionData.TargetChar.GetInventory().Items.ContainsKey(ToolUsed))
		{
			return actionData.TargetChar.GetResource(ResourceType) >= ResourceAmount;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestRepairItem(id, location, id2, (ulong)TargetItem, (ulong)ToolUsed, ResourceAmount, ResourceType);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		if (AgreeToRequest)
		{
			GameData.Domains.Item.CraftTool element_CraftTools = DomainManager.Item.GetElement_CraftTools(ToolUsed.Id);
			ItemBase baseItem = DomainManager.Item.GetBaseItem(TargetItem);
			ItemBase.OfflineRepairItem(element_CraftTools, baseItem, baseItem.GetMaxDurability(), ToolDurabilityCost);
			baseItem.SetCurrDurability(baseItem.GetCurrDurability(), context);
			element_CraftTools.SetCurrDurability(element_CraftTools.GetCurrDurability(), context);
			targetChar.ChangeResource(context, ResourceType, -ResourceAmount);
			int favorabilityChange = baseItem.GetFavorabilityChange();
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, favorabilityChange);
			character.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
			lifeRecordCollection.AddRequestRepairItemSucceed(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestRepairItem(id2, id, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			character.ChangeHappiness(context, -3);
			lifeRecordCollection.AddRequestRepairItemFail(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestRepairItem(id2, id, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 10;
		num += TargetItem.GetSerializedSize();
		num += ToolUsed.GetSerializedSize();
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
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
		int num2 = ToolUsed.Serialize(ptr);
		ptr += num2;
		Tester.Assert(num2 <= 65535);
		*ptr = (byte)ResourceType;
		ptr++;
		*(int*)ptr = ResourceAmount;
		ptr += 4;
		*(short*)ptr = ToolDurabilityCost;
		ptr += 2;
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
			ptr += TargetItem.Deserialize(ptr);
		}
		if (num > 1)
		{
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		if (num > 2)
		{
			ptr += ToolUsed.Deserialize(ptr);
		}
		if (num > 3)
		{
			ResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 4)
		{
			ResourceAmount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 5)
		{
			ToolDurabilityCost = *(short*)ptr;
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
