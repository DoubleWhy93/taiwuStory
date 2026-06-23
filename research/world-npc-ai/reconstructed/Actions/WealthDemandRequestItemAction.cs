using System;
using System.Collections.Generic;
using System.Linq;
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
public class WealthDemandRequestItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort Amount = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort PoisonsToAdd = 3;

		public const ushort HavePoisonsToAdd = 4;

		public const ushort Count = 5;

		public static readonly string[] FieldId2FieldName = new string[5] { "TargetItem", "Amount", "AgreeToRequest", "PoisonsToAdd", "HavePoisonsToAdd" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 3)]
	public ItemKey[] PoisonsToAdd = Array.Empty<ItemKey>();

	[Obsolete]
	[SerializableGameDataField(FieldIndex = 4)]
	public bool HavePoisonsToAdd;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		return targetChar.GetInventory().Items.Any((KeyValuePair<ItemKey, int> pair) => pair.Key.ItemType == args.ItemType && pair.Key.TemplateId == args.ItemTemplateId);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte itemType = argGroup.ItemType;
		short itemTemplateId = argGroup.ItemTemplateId;
		if (itemType == 3)
		{
			return false;
		}
		Character targetChar = actionData.TargetChar;
		sbyte actionType = 0;
		ItemKey itemKey = ItemKey.Invalid;
		int amount = 1;
		foreach (var (itemKey3, _) in targetChar.GetInventory().Items)
		{
			if (itemKey3.ItemType == itemType && itemKey3.TemplateId == itemTemplateId)
			{
				itemKey = itemKey3;
				amount = 1;
				break;
			}
		}
		if (!itemKey.IsValid())
		{
			throw new Exception($"Failed to find target item {itemType}, {itemTemplateId} in selected character {targetChar}'s inventory for {character} to request.");
		}
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(actionType, isSkill: false);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(actionData.TargetCharId, character.GetId()));
		sbyte behaviorType = targetChar.GetBehaviorType();
		sbyte percentProb = AiHelper.GeneralActionConstants.AddPoisonOnTransferItemChance[behaviorType];
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(behaviorType, favorabilityType);
		bool flag = context.Random.CheckPercentProb(askForHelpRespondChance);
		ItemKey[] array = ((flag && context.Random.CheckPercentProb(percentProb)) ? targetChar.SelectInventoryPoisonsToAdd(context.Random, itemKey) : null);
		TargetItem = itemKey;
		Amount = amount;
		AgreeToRequest = flag;
		if (array != null && array.Length > 0)
		{
			PoisonsToAdd = array;
		}
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar.GetInventory().Items.ContainsKey(TargetItem);
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestItem(id, location, id2, (ulong)TargetItem, Amount);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		if (AgreeToRequest)
		{
			ItemKey[] poisonsToAdd = PoisonsToAdd;
			if (poisonsToAdd != null && poisonsToAdd.Length > 0)
			{
				(TargetItem, _) = targetChar.AttachPoisonsToInventoryItem(context, TargetItem, PoisonsToAdd);
			}
			DomainManager.Character.TransferInventoryItem(context, targetChar, character, TargetItem, Amount);
			ItemBase baseItem = DomainManager.Item.GetBaseItem(TargetItem);
			int baseDelta = baseItem.GetFavorabilityChange() * 2;
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, baseDelta);
			character.ChangeHappiness(context, baseItem.GetHappinessChange());
			lifeRecordCollection.AddRequestItemSucceed(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestItem(id, id2, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			character.ChangeHappiness(context, -3);
			lifeRecordCollection.AddRequestItemFail(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestItem(id, id2, (ulong)TargetItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 8;
		num += TargetItem.GetSerializedSize();
		if (PoisonsToAdd != null)
		{
			num += 2;
			for (int i = 0; i < PoisonsToAdd.Length; i++)
			{
				num += PoisonsToAdd[i].GetSerializedSize();
			}
		}
		else
		{
			num += 2;
		}
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 5;
		ptr += 2;
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
		ptr += 4;
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
		if (PoisonsToAdd != null)
		{
			int num2 = PoisonsToAdd.Length;
			Tester.Assert(num2 <= 65535);
			*(ushort*)ptr = (ushort)num2;
			ptr += 2;
			for (int i = 0; i < num2; i++)
			{
				int num3 = PoisonsToAdd[i].Serialize(ptr);
				ptr += num3;
				Tester.Assert(num3 <= 65535);
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		*ptr = (HavePoisonsToAdd ? ((byte)1) : ((byte)0));
		ptr++;
		int num4 = (int)(ptr - pData);
		if (num4 > 4)
		{
			return (num4 + 3) / 4 * 4;
		}
		return num4;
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
			Amount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		if (num > 3)
		{
			ushort num2 = *(ushort*)ptr;
			ptr += 2;
			if (num2 > 0)
			{
				if (PoisonsToAdd == null || PoisonsToAdd.Length != num2)
				{
					PoisonsToAdd = new ItemKey[num2];
				}
				for (int i = 0; i < num2; i++)
				{
					PoisonsToAdd[i] = default(ItemKey);
					ptr += PoisonsToAdd[i].Deserialize(ptr);
				}
			}
			else
			{
				PoisonsToAdd = null;
			}
		}
		if (num > 4)
		{
			HavePoisonsToAdd = *ptr != 0;
			ptr++;
		}
		int num3 = (int)(ptr - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}
}
