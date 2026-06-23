using System;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class LifeSkillAwakeningAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort AwakeningLifeSkillType = 0;

		public const ushort IncreasedLifeSkillType = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "AwakeningLifeSkillType", "IncreasedLifeSkillType" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte AwakeningLifeSkillType;

	[SerializableGameDataField(FieldIndex = 1)]
	public sbyte IncreasedLifeSkillType;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		bool flag = false;
		for (sbyte b = 0; b < 16; b++)
		{
			if (targetChar.GetLifeSkillQualification(b) < 90)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (character.GetLifeSkillQualification(13) > targetChar.GetLifeSkillQualification(13) && character.GetLifeSkillAttainment(13) >= 200)
		{
			return true;
		}
		if (character.GetLifeSkillQualification(12) > targetChar.GetLifeSkillQualification(12) && character.GetLifeSkillAttainment(12) >= 200)
		{
			return true;
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		short lifeSkillAttainment = character.GetLifeSkillAttainment(13);
		short lifeSkillAttainment2 = character.GetLifeSkillAttainment(12);
		if (lifeSkillAttainment < 200 && lifeSkillAttainment2 < 200)
		{
			return false;
		}
		Character targetChar = actionData.TargetChar;
		SpanList<sbyte> canImproveLifeSkillTypes = stackalloc sbyte[16];
		targetChar.GetCanImproveLifeSkillTypes(ref canImproveLifeSkillTypes);
		if (canImproveLifeSkillTypes.Count == 0)
		{
			throw new Exception($"Selected character {targetChar} does not have a life skill type that can be awakened by {this}.");
		}
		sbyte random = canImproveLifeSkillTypes.GetRandom(context.Random);
		Span<sbyte> span = stackalloc sbyte[LifeSkillType.ReligiousTypes.Length];
		int num = 0;
		sbyte[] religiousTypes = LifeSkillType.ReligiousTypes;
		foreach (sbyte b in religiousTypes)
		{
			if (character.GetLifeSkillQualification(b) > targetChar.GetLifeSkillQualification(b) && character.GetLifeSkillAttainment(b) >= 200)
			{
				span[num] = b;
				num++;
			}
		}
		if (num == 0)
		{
			throw new Exception($"{this} cannot perform awakening action to {targetChar} due to insufficient buddhism or taoism attainment.");
		}
		sbyte awakeningLifeSkillType = span[context.Random.Next(num)];
		AwakeningLifeSkillType = awakeningLifeSkillType;
		IncreasedLifeSkillType = random;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar.GetLifeSkillQualification(IncreasedLifeSkillType) < 90;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		if (IncreasedLifeSkillType >= 0)
		{
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			switch (AwakeningLifeSkillType)
			{
			case 13:
				monthlyNotificationCollection.AddEnlightenedByBuddhism(character.GetId(), character.GetLocation(), targetChar.GetId(), IncreasedLifeSkillType);
				break;
			case 12:
				monthlyNotificationCollection.AddEnlightenedByDaoism(character.GetId(), character.GetLocation(), targetChar.GetId(), IncreasedLifeSkillType);
				break;
			default:
				throw new Exception($"{character.GetId()} is trying to awake {targetChar.GetId()}'s {AwakeningLifeSkillType}, which is neither Buddhism nor Taoism");
			}
		}
		ApplyChanges(context, character, targetChar);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData.TargetChar);
	}

	private unsafe void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		if (IncreasedLifeSkillType >= 0)
		{
			switch (AwakeningLifeSkillType)
			{
			case 13:
				lifeRecordCollection.AddBuddismAwakeningSucceed(id, currDate, id2, location);
				break;
			case 12:
				lifeRecordCollection.AddTaoismAwakeningSucceed(id, currDate, id2, location);
				break;
			default:
				throw new Exception($"{selfChar.GetId()} is trying to awake {targetChar.GetId()}'s {AwakeningLifeSkillType}, which is neither Buddhism nor Taoism");
			}
			LifeSkillShorts baseLifeSkillQualifications = targetChar.GetBaseLifeSkillQualifications();
			ref short reference = ref baseLifeSkillQualifications.Items[IncreasedLifeSkillType];
			reference++;
			targetChar.SetBaseLifeSkillQualifications(ref baseLifeSkillQualifications, context);
		}
		else
		{
			switch (AwakeningLifeSkillType)
			{
			case 13:
				lifeRecordCollection.AddBuddismAwakeningFail(id, currDate, id2, location);
				return;
			case 12:
				lifeRecordCollection.AddTaoismAwakeningFail(id, currDate, id2, location);
				return;
			}
			throw new Exception($"{selfChar.GetId()} is trying to awake {targetChar.GetId()}'s {AwakeningLifeSkillType}, which is neither Buddhism nor Taoism");
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 2;
		byte* num = pData + 2;
		*num = (byte)AwakeningLifeSkillType;
		byte* num2 = num + 1;
		*num2 = (byte)IncreasedLifeSkillType;
		int num3 = (int)(num2 + 1 - pData);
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
			AwakeningLifeSkillType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			IncreasedLifeSkillType = (sbyte)(*ptr);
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
