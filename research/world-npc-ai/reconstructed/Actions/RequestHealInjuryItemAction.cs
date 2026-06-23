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
public class RequestHealInjuryItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemUsed = 0;

		public const ushort IsInnerInjury = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort TopicalBodyPart = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "ItemUsed", "IsInnerInjury", "AgreeToRequest", "TopicalBodyPart" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey ItemUsed;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool IsInnerInjury;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 3)]
	public sbyte TopicalBodyPart;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		sbyte injuryType = args.InjuryType;
		EMedicineEffectType eMedicineEffectType = ((injuryType == 1) ? EMedicineEffectType.RecoverInnerInjury : EMedicineEffectType.RecoverOuterInjury);
		sbyte b = sbyte.MaxValue;
		Injuries injuries = character.GetInjuries();
		for (sbyte b2 = 0; b2 < 7; b2++)
		{
			sbyte b3 = injuries.Get(b2, injuryType == 1);
			if (b3 > 0 && b3 < b)
			{
				b = b3;
			}
		}
		Inventory inventory = targetChar.GetInventory();
		MainAttributes currMainAttributes = character.GetCurrMainAttributes();
		EatingItems eatingItems = character.GetEatingItems();
		sbyte currMaxEatingSlotsCount = character.GetCurrMaxEatingSlotsCount();
		sbyte availableEatingSlot = eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
		foreach (ItemKey key in inventory.Items.Keys)
		{
			if (key.ItemType == 8)
			{
				MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
				if (medicineItem.EffectType == eMedicineEffectType && !character.TryDetectAttachedPoisons(key) && (medicineItem.RequiredMainAttributeType < 0 || currMainAttributes[medicineItem.RequiredMainAttributeType] >= medicineItem.RequiredMainAttributeValue) && (medicineItem.Duration <= 0 || availableEatingSlot >= 0))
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
		sbyte injuryType = argGroup.InjuryType;
		if (injuryType < 0)
		{
			return false;
		}
		bool flag = injuryType == 1;
		sbyte b = sbyte.MaxValue;
		sbyte topicalBodyPart = -1;
		sbyte b2 = 0;
		Injuries injuries = character.GetInjuries();
		for (sbyte b3 = 0; b3 < 7; b3++)
		{
			sbyte b4 = injuries.Get(b3, flag);
			b2 += b4;
			if (b4 > 0 && b4 < b)
			{
				b = b4;
				topicalBodyPart = b3;
			}
		}
		ItemKey itemUsed = ItemKey.Invalid;
		context.AdvanceMonthRelatedData.CategorizedRegenItems(targetChar.GetInventory().Items);
		List<(GameData.Domains.Item.Medicine, int)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		List<(GameData.Domains.Item.Medicine, int)> list = (flag ? array[1] : array[0]);
		list.Sort(EatingItemComparer.MedicineInjury);
		MainAttributes mainAttributes = character.GetCurrMainAttributes();
		int num = character.SelectTopicalMedicineIndex(list, b, ref mainAttributes);
		if (num >= 0)
		{
			itemUsed = list[num].Item1.GetItemKey();
		}
		else
		{
			topicalBodyPart = -1;
			num = character.SelectMedicineIndexForInjury(list, b, b2);
			if (num >= 0)
			{
				itemUsed = list[num].Item1.GetItemKey();
			}
		}
		context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		if (!itemUsed.IsValid())
		{
			AdaptableLog.TagError("RequestHealInjuryItemAction", $"Fail to find valid medicine for {(flag ? "inner" : "outer")} injury in {targetChar}'s inventory to cure {character}.");
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		ItemUsed = itemUsed;
		IsInnerInjury = flag;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		TopicalBodyPart = topicalBodyPart;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (!character.GetInjuries().HasAnyInjury(IsInnerInjury))
		{
			return false;
		}
		if (!actionData.TargetChar.GetInventory().Items.ContainsKey(ItemUsed))
		{
			return false;
		}
		if (TopicalBodyPart == -1)
		{
			return character.GetEatingItems().GetAvailableEatingSlotsCount(character.GetCurrMaxEatingSlotsCount()) > 0;
		}
		MedicineItem medicineItem = Config.Medicine.Instance[ItemUsed.TemplateId];
		if (medicineItem.RequiredMainAttributeType >= 0)
		{
			return character.GetCurrMainAttribute(medicineItem.RequiredMainAttributeType) >= medicineItem.RequiredMainAttributeValue;
		}
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		if (Config.Medicine.Instance[ItemUsed.TemplateId].Duration == 0)
		{
			monthlyEventCollection.AddRequestHealInnerInjuryByItem(id, location, id2, (ulong)ItemUsed, TopicalBodyPart);
		}
		else
		{
			monthlyEventCollection.AddRequestHealOuterInjuryByItem(id, location, id2, (ulong)ItemUsed, TopicalBodyPart);
		}
		CharacterDomain.AddLockMovementCharSet(character.GetId());
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			if (ItemUsed.ItemType != 8)
			{
				throw new Exception($"Invalid item type {ItemUsed} to heal injury for {character.GetId()}");
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(ItemUsed);
			targetChar.RemoveInventoryItem(context, ItemUsed, 1, deleteItem: false);
			if (Config.Medicine.Instance[ItemUsed.TemplateId].Duration == 0)
			{
				character.ApplyTopicalMedicine(context, ItemUsed);
				DomainManager.Item.RemoveItem(context, ItemUsed);
			}
			else
			{
				character.AddEatingItem(context, ItemUsed);
			}
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, baseItem.GetFavorabilityChange() * 5);
			if (IsInnerInjury)
			{
				lifeRecordCollection.AddRequestHealInnerInjurySucceed(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			}
			else
			{
				lifeRecordCollection.AddRequestHealOuterInjurySucceed(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			}
			int dataOffset = secretInformationCollection.AddAcceptRequestHealInjury(id2, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -6000);
			if (IsInnerInjury)
			{
				lifeRecordCollection.AddRequestHealInnerInjuryFail(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			}
			else
			{
				lifeRecordCollection.AddRequestHealOuterInjuryFail(id, currDate, id2, location, ItemUsed.ItemType, ItemUsed.TemplateId);
			}
			int dataOffset2 = secretInformationCollection.AddRefuseRequestHealInjury(id2, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 5;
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
		*(short*)ptr = 4;
		ptr += 2;
		int num = ItemUsed.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (IsInnerInjury ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (byte)TopicalBodyPart;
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
			IsInnerInjury = *ptr != 0;
			ptr++;
		}
		if (num > 2)
		{
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		if (num > 3)
		{
			TopicalBodyPart = (sbyte)(*ptr);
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
