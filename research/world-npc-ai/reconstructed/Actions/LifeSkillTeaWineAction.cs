using System;
using System.Runtime.CompilerServices;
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
public class LifeSkillTeaWineAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ItemTemplateKey = 0;

		public const ushort Amount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "ItemTemplateKey", "Amount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public TemplateKey ItemTemplateKey;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	unsafe bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte b = (sbyte)Math.Min(character.GetLifeSkillAttainment(5) / 75 - context.Random.Next(4), 8);
		if (b < 0)
		{
			actionData.Succeed = false;
			return false;
		}
		sbyte behaviorType = character.GetBehaviorType();
		sbyte percentProb = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
		bool flag = !character.IsForbiddenToDrinkingWines() || context.Random.CheckPercentProb(percentProb);
		byte* intPtr = stackalloc byte[8];
		// IL cpblk instruction
		Unsafe.CopyBlockUnaligned(intPtr, ref RuntimeHelpers.CreateSpan<short>((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)[0], 8);
		Span<short> span = new Span<short>(intPtr, 4);
		int maxValue = (flag ? 4 : 2);
		sbyte itemType = 9;
		short groupBeginId = span[context.Random.Next(maxValue)];
		short templateIdInGroup = ItemTemplateHelper.GetTemplateIdInGroup(itemType, groupBeginId, b);
		actionData.Succeed = true;
		ItemTemplateKey = new TemplateKey(itemType, templateIdInGroup);
		Amount = 1;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (actionData.Succeed)
		{
			TemplateKey itemTemplateKey = ItemTemplateKey;
			character.CreateInventoryItem(context, itemTemplateKey.ItemType, itemTemplateKey.TemplateId, Amount);
			lifeRecordCollection.AddCollectTeaWineSucceed(id, currDate, location, itemTemplateKey.ItemType, itemTemplateKey.TemplateId);
		}
		else
		{
			lifeRecordCollection.AddCollectTeaWineFail(id, currDate, location);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 6;
		num += ItemTemplateKey.GetSerializedSize();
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
		int num = ItemTemplateKey.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*(int*)ptr = Amount;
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
			ptr += ItemTemplateKey.Deserialize(ptr);
		}
		if (num > 1)
		{
			Amount = *(int*)ptr;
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
