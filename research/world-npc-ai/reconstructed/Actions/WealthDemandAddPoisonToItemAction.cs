using System;
using System.Linq;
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
public class WealthDemandAddPoisonToItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort TargetItem = 0;

		public const ushort AgreeToRequest = 1;

		public const ushort PoisonUsed = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "TargetItem", "AgreeToRequest", "PoisonUsed" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public ItemKey TargetItem;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 2)]
	public ItemKey PoisonUsed;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		short lifeSkillAttainment = targetChar.GetLifeSkillAttainment(9);
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType != 8)
			{
				continue;
			}
			MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
			if (medicineItem.EffectType == EMedicineEffectType.ApplyPoison)
			{
				sbyte num = medicineItem.EffectSubType.PoisonType();
				short num2 = GlobalConfig.Instance.PoisonAttainments[medicineItem.Grade];
				if (num == args.PoisonType && lifeSkillAttainment >= num2)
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
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(targetChar.GetBehaviorType(), favorabilityType);
		short lifeSkillAttainment = targetChar.GetLifeSkillAttainment(9);
		int num = 16129;
		ItemKey poisonUsed = ItemKey.Invalid;
		foreach (ItemKey key in targetChar.GetInventory().Items.Keys)
		{
			if (key.ItemType != 8)
			{
				continue;
			}
			MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
			if (medicineItem.EffectType != EMedicineEffectType.ApplyPoison)
			{
				continue;
			}
			sbyte num2 = medicineItem.EffectSubType.PoisonType();
			short num3 = GlobalConfig.Instance.PoisonAttainments[medicineItem.Grade];
			if (num2 == argGroup.PoisonType && lifeSkillAttainment >= num3)
			{
				int num4 = medicineItem.Grade - character.GetOrganizationInfo().Grade;
				int num5 = num4 * num4;
				if (num5 <= num)
				{
					num = num5;
					poisonUsed = key;
				}
			}
		}
		if (!poisonUsed.IsValid())
		{
			throw new Exception($"Failed to find target poison {argGroup.PoisonType} in selected character {targetChar}'s inventory for {character}.");
		}
		sbyte b = SelectEquipmentInArrayToAddPoisonOn(context, character, poisonUsed.TemplateId);
		if (b >= 0)
		{
			TargetItem = character.GetEquipment()[b];
			PoisonUsed = poisonUsed;
			AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
			return true;
		}
		return false;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (character.GetEquipment().Contains(TargetItem))
		{
			return actionData.TargetChar.GetInventory().Items.ContainsKey(PoisonUsed);
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestAddPoisonToItem(id, location, id2, (ulong)TargetItem, (ulong)PoisonUsed);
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
			ItemBase baseItem = DomainManager.Item.GetBaseItem(TargetItem);
			Tester.Assert(Config.Medicine.Instance[PoisonUsed.TemplateId].EffectType == EMedicineEffectType.ApplyPoison);
			var (itemBase, flag) = DomainManager.Item.SetAttachedPoisons(context, baseItem, PoisonUsed.TemplateId, add: true);
			targetChar.RemoveInventoryItem(context, PoisonUsed, 1, deleteItem: true);
			if (flag)
			{
				ItemKey[] equipment = character.GetEquipment();
				for (int i = 0; i < equipment.Length; i++)
				{
					if (equipment[i].Equals(TargetItem))
					{
						equipment[i] = itemBase.GetItemKey();
						character.SetEquipment(equipment, context);
						break;
					}
				}
			}
			int baseDelta = baseItem.GetFavorabilityChange() * 5;
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, baseDelta);
			character.ChangeHappiness(context, DomainManager.Item.GetBaseItem(TargetItem).GetHappinessChange());
			lifeRecordCollection.AddRequestAddPoisonToItemSucceed(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestAddPoisonToItem(id2, id, (ulong)TargetItem, (ulong)PoisonUsed);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			character.ChangeHappiness(context, -3);
			lifeRecordCollection.AddRequestAddPoisonToItemFail(id, currDate, id2, location, TargetItem.ItemType, TargetItem.TemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestAddPoisonToItem(id2, id, (ulong)TargetItem, (ulong)PoisonUsed);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	private unsafe sbyte SelectEquipmentInArrayToAddPoisonOn(DataContext context, GameData.Domains.Character.Character character, short templateId)
	{
		MedicineItem poisonConfig = Config.Medicine.Instance[templateId];
		sbyte* equipmentArr = stackalloc sbyte[3] { 0, 1, 2 };
		sbyte b = character.SelectEquipmentInArrayToAddPoisonOn(context.Random, poisonConfig, equipmentArr, 3);
		if (b >= 0)
		{
			return b;
		}
		sbyte* equipmentArr2 = stackalloc sbyte[4] { 3, 5, 6, 7 };
		sbyte b2 = character.SelectEquipmentInArrayToAddPoisonOn(context.Random, poisonConfig, equipmentArr2, 4);
		if (b2 >= 0)
		{
			return b2;
		}
		sbyte* equipmentArr3 = stackalloc sbyte[3] { 8, 9, 10 };
		sbyte b3 = character.SelectEquipmentInArrayToAddPoisonOn(context.Random, poisonConfig, equipmentArr3, 3);
		if (b3 >= 0)
		{
			return b3;
		}
		return -1;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 3;
		num += TargetItem.GetSerializedSize();
		num += PoisonUsed.GetSerializedSize();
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
		int num = TargetItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (AgreeToRequest ? ((byte)1) : ((byte)0));
		ptr++;
		int num2 = PoisonUsed.Serialize(ptr);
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
			ptr += TargetItem.Deserialize(ptr);
		}
		if (num > 1)
		{
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		if (num > 2)
		{
			ptr += PoisonUsed.Deserialize(ptr);
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
