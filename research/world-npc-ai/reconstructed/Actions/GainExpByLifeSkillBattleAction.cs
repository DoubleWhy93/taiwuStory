using System;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Relation;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class GainExpByLifeSkillBattleAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Succeed = 0;

		public const ushort ExpGain = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "Succeed", "ExpGain" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 1)]
	public int ExpGain;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		int id = character.GetId();
		int id2 = targetChar.GetId();
		if (DomainManager.Character.TryGetRelation(id, id2, out var relation))
		{
			return FavorabilityType.GetFavorabilityType(relation.Favorability) >= 2;
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		short num = Math.Max((short)1, character.GetLifeSkillAttainments().GetMaxLifeSkillValue());
		short num2 = Math.Max((short)1, targetChar.GetLifeSkillAttainments().GetMaxLifeSkillValue());
		bool flag = context.Random.CheckPercentProb(num * 50 / num2);
		int expGain = (flag ? DomainManager.Character.CalcExpGain(targetChar.GetOrganizationInfo().Grade, num2 * 50 / num) : DomainManager.Character.CalcExpGain(character.GetOrganizationInfo().Grade, num * 50 / num2));
		Succeed = flag;
		ExpGain = expGain;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		Location location = targetChar.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestLifeSkillBattle(id, location, targetChar.GetId());
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		Character targetChar = actionData.TargetChar;
		int id2 = targetChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Character character2;
		if (Succeed)
		{
			lifeRecordCollection.AddLifeSkillBattleWin(id, currDate, id2, location);
			character2 = character;
		}
		else
		{
			lifeRecordCollection.AddLifeSkillBattleLose(id, currDate, id2, location);
			character2 = targetChar;
		}
		character2.ChangeExp(context, ExpGain);
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddLifeSkillBattleWin(id, id2);
		DomainManager.Information.AddSecretInformation(context, dataOffset);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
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
		*num = (Succeed ? ((byte)1) : ((byte)0));
		byte* num2 = num + 1;
		*(int*)num2 = ExpGain;
		int num3 = (int)(num2 + 4 - pData);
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
			ExpGain = *(int*)ptr;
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
