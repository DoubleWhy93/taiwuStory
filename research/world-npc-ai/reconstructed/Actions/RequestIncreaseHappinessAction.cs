using System;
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
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class RequestIncreaseHappinessAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemUsed = 0;

		public const ushort AgreeToRequest = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "ItemUsed", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey ItemUsed;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		if (targetChar.GetAgeGroup() != 2)
		{
			return false;
		}
		sbyte behaviorType = character.GetBehaviorType();
		DomainManager.Character.GetAiActionRateAdjust(character.GetId(), 6, -1);
		_ = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
		bool flag = !character.IsForbiddenToDrinkingWines();
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType != 9)
			{
				continue;
			}
			TeaWineItem teaWineItem = Config.TeaWine.Instance[key.TemplateId];
			if (DomainManager.Item.GetBaseItem(key).GetHappinessChange() > 0 && !character.TryDetectAttachedPoisons(key))
			{
				if (teaWineItem.ItemSubType == 900)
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
		ItemKey itemUsed = ItemKey.Invalid;
		context.AdvanceMonthRelatedData.CategorizedRegenItems(actionData.TargetChar.GetInventory().Items);
		List<(GameData.Domains.Item.TeaWine, int)> list = context.AdvanceMonthRelatedData.TeaWinesForHappiness.Get();
		list.Sort(EatingItemComparer.TeaWineHappiness);
		bool allowWines = !character.IsForbiddenToDrinkingWines();
		int num = character.SelectTeaWineForHappiness(list, character.GetHappiness(), HappinessType.Ranges[3].min, allowWines);
		if (num >= 0)
		{
			itemUsed = list[num].Item1.GetItemKey();
		}
		context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		sbyte behaviorType = actionData.TargetChar.GetBehaviorType();
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(actionData.TargetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		ItemUsed = itemUsed;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (actionData.TargetChar.GetInventory().Items.ContainsKey(ItemUsed))
		{
			return character.GetEatingItems().GetAvailableEatingSlotsCount(character.GetCurrMaxEatingSlotsCount()) > 0;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = actionData.TargetChar.GetLocation();
		monthlyEventCollection.AddRequestTeaWine(id, location, actionData.TargetChar.GetId(), (ulong)ItemUsed);
		CharacterDomain.AddLockMovementCharSet(character.GetId());
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			if (ItemUsed.ItemType != 9)
			{
				throw new Exception($"Invalid item type {ItemUsed} to restore neili for {character.GetId()}");
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(ItemUsed);
			actionData.TargetChar.RemoveInventoryItem(context, ItemUsed, 1, deleteItem: false);
			character.AddEatingItem(context, ItemUsed);
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, actionData.TargetChar, baseItem.GetFavorabilityChange() * 2);
			lifeRecordCollection.AddRequestTeaWineSucceed(id, currDate, targetCharId, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestTeaWine(targetCharId, id, (ulong)ItemUsed);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, actionData.TargetChar, -3000);
			lifeRecordCollection.AddRequestTeaWineFail(id, currDate, targetCharId, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestTeaWine(targetCharId, id, (ulong)ItemUsed);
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
		num += ItemUsed.GetSerializedSize();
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
		int num = ItemUsed.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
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
			ptr += ItemUsed.Deserialize(ptr);
		}
		if (num > 1)
		{
			AgreeToRequest = *ptr != 0;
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
