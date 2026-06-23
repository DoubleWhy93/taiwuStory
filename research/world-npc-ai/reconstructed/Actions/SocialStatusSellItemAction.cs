using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SocialStatusSellItemAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Succeed = 0;

		public const ushort ItemKey = 1;

		public const ushort Amount = 2;

		public const ushort Price = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "Succeed", "ItemKey", "Amount", "Price" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 1)]
	public ItemKey ItemKey;

	[SerializableGameDataField(FieldIndex = 2)]
	public int Amount;

	[SerializableGameDataField(FieldIndex = 3)]
	public int Price;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		if (!DomainManager.Merchant.TryGetMerchantData(character.GetId(), out var value))
		{
			return false;
		}
		List<ItemKey> obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		if (value.GoodsList0 != null)
		{
			obj.AddRange(value.GoodsList0.Items.Keys);
		}
		if (value.GoodsList1 != null)
		{
			obj.AddRange(value.GoodsList1.Items.Keys);
		}
		if (value.GoodsList2 != null)
		{
			obj.AddRange(value.GoodsList2.Items.Keys);
		}
		if (value.GoodsList3 != null)
		{
			obj.AddRange(value.GoodsList3.Items.Keys);
		}
		if (value.GoodsList4 != null)
		{
			obj.AddRange(value.GoodsList4.Items.Keys);
		}
		if (value.GoodsList5 != null)
		{
			obj.AddRange(value.GoodsList5.Items.Keys);
		}
		if (value.GoodsList6 != null)
		{
			obj.AddRange(value.GoodsList6.Items.Keys);
		}
		ItemKey randomOrDefault = obj.GetRandomOrDefault(context.Random, ItemKey.Invalid);
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		if (!randomOrDefault.IsValid())
		{
			return false;
		}
		int num = ItemTemplateHelper.GetBaseValue(randomOrDefault.ItemType, randomOrDefault.TemplateId) * 150 / 100;
		Character targetChar = actionData.TargetChar;
		if (targetChar.GetResource(6) < num)
		{
			return false;
		}
		int percentProb = 40 + targetChar.GetLifeSkillAttainment(5) / 10;
		ItemKey = randomOrDefault;
		Amount = 1;
		Price = num;
		Succeed = context.Random.CheckPercentProb(percentProb);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (DomainManager.Merchant.MerchantHasTargetItem(character.GetId(), ItemKey, Amount))
		{
			return actionData.TargetChar.GetResource(6) >= Price;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddAdviseSales(id, location, id2, (ulong)ItemKey, Price, Amount);
		CharacterDomain.AddLockMovementCharSet(character.GetId());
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
		if (Succeed)
		{
			character.ChangeResource(context, 6, Price);
			targetChar.ChangeResource(context, 6, -Price);
			DomainManager.Merchant.RemoveExistingMerchantItem(context, id, ItemKey, Amount);
			targetChar.AddInventoryItem(context, ItemKey, Amount);
			short begSucceedFavorabilityChange = AiHelper.GeneralActionConstants.GetBegSucceedFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begSucceedFavorabilityChange);
			lifeRecordCollection.AddSellSucceed(id, currDate, id2, location, ItemKey.ItemType, ItemKey.TemplateId);
		}
		else
		{
			short begFailFavorabilityChange = AiHelper.GeneralActionConstants.GetBegFailFavorabilityChange(context.Random, behaviorType);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, begFailFavorabilityChange);
			lifeRecordCollection.AddSellFail(id, currDate, id2, location, ItemKey.ItemType, ItemKey.TemplateId);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 11;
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
		*(short*)ptr = 4;
		ptr += 2;
		*ptr = (Succeed ? ((byte)1) : ((byte)0));
		ptr++;
		int num = ItemKey.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
		ptr += 4;
		*(int*)ptr = Price;
		ptr += 4;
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
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 1)
		{
			ptr += ItemKey.Deserialize(ptr);
		}
		if (num > 2)
		{
			Amount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 3)
		{
			Price = *(int*)ptr;
			ptr += 4;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
