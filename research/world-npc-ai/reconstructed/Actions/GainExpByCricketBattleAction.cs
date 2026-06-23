using System;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class GainExpByCricketBattleAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Wager = 0;

		public const ushort Succeed = 1;

		public const ushort ExpGain = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "Wager", "Succeed", "ExpGain" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public Wager Wager;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool Succeed;

	[SerializableGameDataField(FieldIndex = 2)]
	public int ExpGain;

	public static bool MatchTargetCharacter(DataContext context, Character character, Character targetChar, ContextArgGroupHandle args)
	{
		if (targetChar.IsTaiwu())
		{
			return true;
		}
		sbyte behaviorType = character.GetBehaviorType();
		sbyte grade = character.GetOrganizationInfo().Grade;
		sbyte[] array = AiHelper.GeneralActionConstants.CricketBattleGradeOffsets[behaviorType];
		foreach (sbyte b in array)
		{
			if (grade + b == targetChar.GetInteractionGrade())
			{
				return true;
			}
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		short num = Math.Max((short)1, targetChar.GetLifeSkillAttainment(15));
		sbyte grade = character.GetOrganizationInfo().Grade;
		sbyte interactionGrade = targetChar.GetInteractionGrade();
		short lifeSkillAttainment = character.GetLifeSkillAttainment(15);
		int percentProb = lifeSkillAttainment * 50 / num + (grade - interactionGrade) * 20;
		bool flag = context.Random.CheckPercentProb(percentProb);
		Wager wager = (flag ? DomainManager.Item.SelectCharacterValidWager(context, targetChar) : DomainManager.Item.SelectCharacterValidWager(context, character));
		int expGain = (flag ? DomainManager.Character.CalcExpGain(interactionGrade, num * 50 / lifeSkillAttainment) : DomainManager.Character.CalcExpGain(grade, lifeSkillAttainment * 50 / num));
		Wager = wager;
		Succeed = flag;
		ExpGain = expGain;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return DomainManager.Item.CheckCharacterHasWager(Succeed ? actionData.TargetChar : character, Wager);
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = actionData.TargetChar.GetLocation();
		monthlyEventCollection.AddRequestCricketBattle(id, location, actionData.TargetCharId);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (Succeed)
		{
			character.ChangeExp(context, ExpGain);
			lifeRecordCollection.AddCricketBattleWin(id, currDate, id2, location);
			DomainManager.Item.TransferWager(context, targetChar, character, Wager);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddCricketBattleWin(id, id2);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			targetChar.ChangeExp(context, ExpGain);
			lifeRecordCollection.AddCricketBattleLose(id, currDate, id2, location);
			DomainManager.Item.TransferWager(context, character, targetChar, Wager);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddCricketBattleWin(id2, id);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 7;
		num += Wager.GetSerializedSize();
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
		int num = Wager.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (Succeed ? ((byte)1) : ((byte)0));
		ptr++;
		*(int*)ptr = ExpGain;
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
			ptr += Wager.Deserialize(ptr);
		}
		if (num > 1)
		{
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 2)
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
