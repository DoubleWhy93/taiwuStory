using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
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
public class SocialStatusTeaWineAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Succeed = 0;

		public const ushort SelfTeaWineItem = 1;

		public const ushort TargetTeaWineItem = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "Succeed", "SelfTeaWineItem", "TargetTeaWineItem" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 1)]
	public ItemKey SelfTeaWineItem;

	[SerializableGameDataField(FieldIndex = 2)]
	public ItemKey TargetTeaWineItem;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		return targetChar.GetEatingItems().GetAvailableEatingSlotsCount(targetChar.GetCurrMaxEatingSlotsCount()) > 0;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte currMaxEatingSlotsCount = character.GetCurrMaxEatingSlotsCount();
		if (character.GetEatingItems().GetAvailableEatingSlot(currMaxEatingSlotsCount) <= 0)
		{
			return false;
		}
		if (character.GetAgeGroup() != 2)
		{
			return false;
		}
		sbyte behaviorType = character.GetBehaviorType();
		short aiActionRateAdjust = DomainManager.Character.GetAiActionRateAdjust(character.GetId(), 6, -1);
		sbyte b = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
		bool flag = !character.IsForbiddenToDrinkingWines() || context.Random.CheckPercentProb(b + aiActionRateAdjust);
		List<ItemKey> obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		foreach (var (itemKey2, num2) in character.GetInventory().Items)
		{
			if (itemKey2.ItemType == 9 && num2 >= 2 && (ItemTemplateHelper.GetItemSubType(itemKey2.ItemType, itemKey2.TemplateId) != 901 || flag) && !character.TryDetectAttachedPoisons(itemKey2))
			{
				obj.Add(itemKey2);
			}
		}
		ItemKey randomOrDefault = obj.GetRandomOrDefault(context.Random, ItemKey.Invalid);
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		if (!randomOrDefault.IsValid())
		{
			return false;
		}
		bool num3 = ItemTemplateHelper.GetItemSubType(randomOrDefault.ItemType, randomOrDefault.TemplateId) == 901;
		Character targetChar = actionData.TargetChar;
		bool succeed = true;
		if (num3 && targetChar.IsForbiddenToDrinkingWines())
		{
			sbyte behaviorType2 = targetChar.GetBehaviorType();
			short aiActionRateAdjust2 = DomainManager.Character.GetAiActionRateAdjust(targetChar.GetId(), 6, -1);
			sbyte b2 = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType2];
			succeed = context.Random.CheckPercentProb(b2 + aiActionRateAdjust2);
		}
		SelfTeaWineItem = randomOrDefault;
		TargetTeaWineItem = randomOrDefault;
		Succeed = succeed;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		Inventory inventory = character.GetInventory();
		if (inventory.Items.ContainsKey(SelfTeaWineItem))
		{
			return inventory.Items.ContainsKey(TargetTeaWineItem);
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = targetChar.GetLocation();
		monthlyEventCollection.AddAdviseTeaWine(id, location, targetChar.GetId(), (ulong)SelfTeaWineItem, (ulong)TargetTeaWineItem);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		sbyte behaviorType = character.GetBehaviorType();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		if (Succeed)
		{
			character.RemoveInventoryItem(context, SelfTeaWineItem, 1, deleteItem: false);
			if (SelfTeaWineItem.Id != TargetTeaWineItem.Id)
			{
				character.RemoveInventoryItem(context, TargetTeaWineItem, 1, deleteItem: false);
			}
			character.AddEatingItem(context, SelfTeaWineItem);
			targetChar.AddEatingItem(context, TargetTeaWineItem);
			short begSucceedFavorabilityChange = AiHelper.GeneralActionConstants.GetBegSucceedFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begSucceedFavorabilityChange);
			lifeRecordCollection.AddInviteToDrinkSucceed(id, currDate, id2, location, SelfTeaWineItem.ItemType, SelfTeaWineItem.TemplateId);
			int dataOffset = secretInformationCollection.AddAcceptRequestDrinking(id2, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			short begFailFavorabilityChange = AiHelper.GeneralActionConstants.GetBegFailFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begFailFavorabilityChange);
			lifeRecordCollection.AddInviteToDrinkFail(id, currDate, id2, location, SelfTeaWineItem.ItemType, SelfTeaWineItem.TemplateId);
			int dataOffset2 = secretInformationCollection.AddRefuseRequestDrinking(id2, id);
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
		num += SelfTeaWineItem.GetSerializedSize();
		num += TargetTeaWineItem.GetSerializedSize();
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
		*ptr = (Succeed ? ((byte)1) : ((byte)0));
		ptr++;
		int num = SelfTeaWineItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		int num2 = TargetTeaWineItem.Serialize(ptr);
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
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 1)
		{
			ptr += SelfTeaWineItem.Deserialize(ptr);
		}
		if (num > 2)
		{
			ptr += TargetTeaWineItem.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
