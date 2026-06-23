using System.Collections.Generic;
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
public class RequestRecoverMainAttributeAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort MainAttributeType = 0;

		public const ushort ItemKey = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "MainAttributeType", "ItemKey" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte MainAttributeType;

	[SerializableGameDataField(FieldIndex = 1)]
	public ItemKey ItemKey;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		sbyte behaviorType = character.GetBehaviorType();
		DomainManager.Character.GetAiActionRateAdjust(character.GetId(), 6, -1);
		_ = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
		bool flag = !character.IsForbiddenToEatMeat();
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType != 7)
			{
				continue;
			}
			FoodItem foodItem = Config.Food.Instance[key.TemplateId];
			if (foodItem.MainAttributesRegen.Get(args.MainAttributeType) > 0 && !character.TryDetectAttachedPoisons(key))
			{
				if (foodItem.ItemSubType != 701)
				{
					return true;
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte behaviorType = targetChar.GetBehaviorType();
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		bool allowMeat = !character.IsForbiddenToEatMeat();
		actionData.Succeed = context.Random.CheckPercentProb(askForHelpRespondChance);
		ItemKey itemKey = ItemKey.Invalid;
		sbyte mainAttributeType = argGroup.MainAttributeType;
		context.AdvanceMonthRelatedData.CategorizedRegenItems(targetChar.GetInventory().Items);
		List<(GameData.Domains.Item.Food, int)> list = context.AdvanceMonthRelatedData.FoodsForMainAttributes.Get()[mainAttributeType];
		list.Sort(EatingItemComparer.FoodMainAttributes[mainAttributeType]);
		int num = character.SelectFoodIndexForMainAttributes(list, mainAttributeType, character.GetCurrMainAttribute(mainAttributeType), character.GetMaxMainAttribute(mainAttributeType), allowMeat);
		if (num >= 0)
		{
			itemKey = list[num].Item1.GetItemKey();
		}
		context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		MainAttributeType = mainAttributeType;
		ItemKey = itemKey;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		MainAttributes currMainAttributes = character.GetCurrMainAttributes();
		MainAttributes maxMainAttributes = character.GetMaxMainAttributes();
		if (currMainAttributes[MainAttributeType] < maxMainAttributes[MainAttributeType] && character.GetInventory().Items.ContainsKey(ItemKey))
		{
			return character.GetEatingItems().GetAvailableEatingSlotsCount(character.GetCurrMaxEatingSlotsCount()) > 0;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		ItemKey itemKey = ItemKey;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (actionData.Succeed)
		{
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			targetChar.RemoveInventoryItem(context, itemKey, 1, deleteItem: false);
			character.AddEatingItem(context, itemKey);
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, baseItem.GetFavorabilityChange() * 2);
			lifeRecordCollection.AddRequestFoodSucceed(id, currDate, targetCharId, location, itemKey.ItemType, itemKey.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestFood(targetCharId, id, (ulong)itemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestFoodFail(id, currDate, targetCharId, location, itemKey.ItemType, itemKey.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestFood(targetCharId, id, (ulong)itemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 3;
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
		*(short*)ptr = 2;
		ptr += 2;
		*ptr = (byte)MainAttributeType;
		ptr++;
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
			MainAttributeType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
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
