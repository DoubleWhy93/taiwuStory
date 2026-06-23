using System;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class LifeSkillEntertainmentAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ActionLifeSkillType = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "ActionLifeSkillType" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte ActionLifeSkillType;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		ActionLifeSkillType = argGroup.LifeSkillType;
		if (ActionLifeSkillType >= 0)
		{
			return true;
		}
		Span<sbyte> span = stackalloc sbyte[LifeSkillType.EntertainingTypes.Length];
		int num = 0;
		sbyte[] entertainingTypes = LifeSkillType.EntertainingTypes;
		foreach (sbyte b in entertainingTypes)
		{
			if (character.GetLifeSkillAttainment(b) >= 200)
			{
				span[num] = b;
				num++;
			}
		}
		if (num == 0)
		{
			return false;
		}
		ActionLifeSkillType = span[context.Random.Next(num)];
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = targetChar.GetId();
		int id2 = character.GetId();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		Location location = character.GetLocation();
		switch (ActionLifeSkillType)
		{
		case 0:
			monthlyNotificationCollection.AddAmuseOthersByMusic(id, location, id2);
			break;
		case 1:
			monthlyNotificationCollection.AddAmuseOthersByChess(id, location, id2);
			break;
		case 2:
			monthlyNotificationCollection.AddAmuseOthersByPoem(id, location, id2);
			break;
		case 3:
			monthlyNotificationCollection.AddAmuseOthersByPainting(id, location, id2);
			break;
		default:
			throw new Exception($"Invalid life skill type for entertainment {ActionLifeSkillType}");
		}
		ApplyChanges(context, character, targetChar);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData.TargetChar);
	}

	private void ApplyChanges(DataContext context, Character selfChar, Character targetChar)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		int id = targetChar.GetId();
		int id2 = selfChar.GetId();
		short num = Math.Max((short)1, selfChar.GetLifeSkillAttainment(ActionLifeSkillType));
		short num2 = Math.Max((short)1, targetChar.GetLifeSkillAttainment(ActionLifeSkillType));
		int delta = Math.Clamp(num2 * 5 / num - 5, -5, 10);
		int delta2 = Math.Clamp(num * 5 / num2 - 5, -5, 10);
		selfChar.ChangeHappiness(context, delta);
		targetChar.ChangeHappiness(context, delta2);
		int baseDelta = Math.Clamp(num2 * 1500 / num - 1500, -1500, 3000);
		int baseDelta2 = Math.Clamp(num * 1500 / num2 - 1500, -1500, 3000);
		DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, selfChar, targetChar, baseDelta);
		DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, selfChar, baseDelta2);
		switch (ActionLifeSkillType)
		{
		case 0:
			lifeRecordCollection.AddEntertainWithMusic(id2, currDate, id, location);
			break;
		case 1:
			lifeRecordCollection.AddEntertainWithChess(id2, currDate, id, location);
			break;
		case 2:
			lifeRecordCollection.AddEntertainWithPoem(id2, currDate, id, location);
			break;
		case 3:
			lifeRecordCollection.AddEntertainWithPainting(id2, currDate, id, location);
			break;
		default:
			throw new Exception($"Invalid life skill type for entertainment {ActionLifeSkillType}");
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 3;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 1;
		byte* num = pData + 2;
		*num = (byte)ActionLifeSkillType;
		int num2 = (int)(num + 1 - pData);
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
			ActionLifeSkillType = (sbyte)(*ptr);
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
