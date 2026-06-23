using System;
using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class RequestDetoxPoisonItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemUsed = 0;

		public const ushort PoisonType = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "ItemUsed", "PoisonType", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey ItemUsed;

	[SerializableGameDataField(FieldIndex = 1)]
	public sbyte PoisonType;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		sbyte poisonType = args.PoisonType;
		sbyte b = PoisonsAndLevels.CalcPoisonedLevel(character.GetPoisoned().Get(poisonType));
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType == 8)
			{
				MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
				if (medicineItem.EffectType == EMedicineEffectType.DetoxPoison && medicineItem.EffectSubType.PoisonType() == poisonType && medicineItem.EffectThresholdValue >= b && !character.TryDetectAttachedPoisons(key))
				{
					return true;
				}
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte poisonType = argGroup.PoisonType;
		if (poisonType < 0)
		{
			return false;
		}
		int num = character.GetPoisoned().Get(poisonType);
		sbyte level = PoisonsAndLevels.CalcPoisonedLevel(num);
		ItemKey itemUsed = ItemKey.Invalid;
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		context.AdvanceMonthRelatedData.CategorizedRegenItems(actionData.TargetChar.GetInventory().Items);
		List<(GameData.Domains.Item.Medicine, int)> list = context.AdvanceMonthRelatedData.CategorizedMedicines.Get()[4];
		list.Sort(targetChar.CompareDetoxPoisonMedicines);
		int num2 = character.SelectMedicineIndexForDetoxPoison(list, poisonType, level, num);
		if (num2 >= 0)
		{
			itemUsed = list[num2].Item1.GetItemKey();
		}
		context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		if (!itemUsed.IsValid())
		{
			throw new Exception($"Fail to find valid medicine for detox {poisonType} in {targetChar}'s inventory to cure {this}.");
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		ItemUsed = itemUsed;
		PoisonType = poisonType;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		PoisonInts poisoned = character.GetPoisoned();
		if (poisoned.Get(PoisonType) > 0 && actionData.TargetChar.GetInventory().Items.ContainsKey(ItemUsed))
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
		monthlyEventCollection.AddRequestHealPoisonByItem(id, location, actionData.TargetCharId, (ulong)ItemUsed, PoisonType);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			if (ItemUsed.ItemType != 8)
			{
				throw new Exception($"Invalid item type {ItemUsed} to detox poison for {character.GetId()}");
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(ItemUsed);
			actionData.TargetChar.RemoveInventoryItem(context, ItemUsed, 1, deleteItem: false);
			character.AddEatingItem(context, ItemUsed);
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, actionData.TargetChar, baseItem.GetFavorabilityChange() * 5);
			lifeRecordCollection.AddRequestDetoxPoisonSucceed(id, currDate, targetCharId, location, ItemUsed.ItemType, ItemUsed.TemplateId, PoisonType);
			int dataOffset = secretInformationCollection.AddAcceptRequestDetoxPoison(targetCharId, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, actionData.TargetChar, -6000);
			lifeRecordCollection.AddRequestDetoxPoisonFail(id, currDate, targetCharId, location, ItemUsed.ItemType, ItemUsed.TemplateId, PoisonType);
			int dataOffset2 = secretInformationCollection.AddRefuseRequestDetoxPoison(targetCharId, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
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
		*(short*)ptr = 3;
		ptr += 2;
		int num = ItemUsed.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (byte)PoisonType;
		ptr++;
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
			PoisonType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 2)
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
