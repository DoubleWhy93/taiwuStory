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
public class RequestKillWugItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemUsed = 0;

		public const ushort WugType = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "ItemUsed", "WugType", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey ItemUsed;

	[SerializableGameDataField(FieldIndex = 1)]
	public sbyte WugType;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		sbyte wugType = args.WugType;
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType == 8)
			{
				MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
				if (medicineItem.EffectType == EMedicineEffectType.DetoxWug && medicineItem.EffectValue == wugType)
				{
					return true;
				}
				if (medicineItem.EffectType == EMedicineEffectType.ApplyPoison && medicineItem.SideEffectValue == wugType)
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
		sbyte wugType = argGroup.WugType;
		if (wugType < 0)
		{
			return false;
		}
		EatingItems eatingItems = character.GetEatingItems();
		ItemKey itemUsed = ItemKey.Invalid;
		context.AdvanceMonthRelatedData.CategorizedRegenItems(targetChar.GetInventory().Items);
		List<(GameData.Domains.Item.Medicine item, int amount)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		List<(GameData.Domains.Item.Medicine, int)> list = array[5];
		List<(GameData.Domains.Item.Medicine, int)> list2 = array[6];
		list.Sort(EatingItemComparer.MedicineGrade);
		list2.Sort(EatingItemComparer.MedicineGrade);
		int index = eatingItems.IndexOfWug(wugType);
		int num = character.SelectMedicineIndexForWug(list, wugType, eatingItems.GetDuration(index));
		if (num >= 0)
		{
			itemUsed = list[num].Item1.GetItemKey();
		}
		else
		{
			num = GameData.Domains.Character.Character.SelectPoisonIndexForWug(list2, wugType, eatingItems.GetDuration(index));
			if (num >= 0)
			{
				itemUsed = list2[num].Item1.GetItemKey();
			}
		}
		context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		if (!itemUsed.IsValid())
		{
			throw new Exception($"Fail to find valid medicine for killing wug in {targetChar}'s inventory to help {this}.");
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		ItemUsed = itemUsed;
		WugType = wugType;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (character.GetEatingItems().IndexOfWug(WugType) >= 0 && actionData.TargetChar.GetInventory().Items.ContainsKey(ItemUsed))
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
		EatingItems eatingItems = character.GetEatingItems();
		monthlyEventCollection.AddRequestKillWug(itemKey1: (ulong)eatingItems.Get(eatingItems.IndexOfWug(WugType)), charId: id, location: location, charId1: actionData.TargetCharId, itemKey: (ulong)ItemUsed);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id2 = targetChar.GetId();
		EatingItems eatingItems = character.GetEatingItems();
		ItemKey itemKey = eatingItems.Get(eatingItems.IndexOfWug(WugType));
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			if (ItemUsed.ItemType != 8)
			{
				throw new Exception($"Invalid item type {ItemUsed} to kill wug {WugType} for {character.GetId()}");
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(ItemUsed);
			targetChar.RemoveInventoryItem(context, ItemUsed, 1, deleteItem: false);
			character.AddEatingItem(context, ItemUsed);
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, baseItem.GetFavorabilityChange() * 5);
			lifeRecordCollection.AddRequestKillWugSucceed(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId, itemKey.ItemType, itemKey.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestKillWug(id2, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -6000);
			lifeRecordCollection.AddRequestKillWugFail(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId, itemKey.ItemType, itemKey.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestKillWug(id2, id);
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
		*ptr = (byte)WugType;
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
			WugType = (sbyte)(*ptr);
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
