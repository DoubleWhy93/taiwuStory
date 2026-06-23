using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.CombatSkill;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class TeachCombatSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SkillTemplateId = 0;

		public const ushort InternalIndex = 1;

		public const ushort GeneratedPageTypes = 2;

		public const ushort Succeed = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "SkillTemplateId", "InternalIndex", "GeneratedPageTypes", "Succeed" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short SkillTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte InternalIndex;

	[SerializableGameDataField(FieldIndex = 2)]
	public byte GeneratedPageTypes;

	[SerializableGameDataField(FieldIndex = 3)]
	public bool Succeed;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanTeachCombatSkill(targetChar);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		int id = character.GetId();
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		List<(short, short)> obj = context.AdvanceMonthRelatedData.WeightTable.Occupy();
		character.GetTeachableCombatSkillBookIds(targetChar, obj);
		if (obj.Count <= 0)
		{
			return false;
		}
		short randomResult = RandomUtils.GetRandomResult(obj, context.Random);
		context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
		SkillBookItem skillBookItem = Config.SkillBook.Instance[randomResult];
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), id));
		int askToTeachSkillRespondChance = AiHelper.GeneralActionConstants.GetAskToTeachSkillRespondChance(targetChar, character, favorabilityType, skillBookItem.Grade);
		if (!context.Random.CheckPercentProb(askToTeachSkillRespondChance))
		{
			return false;
		}
		ushort readingState = DomainManager.CombatSkill.GetCharCombatSkills(id)[skillBookItem.CombatSkillTemplateId].GetReadingState();
		byte b = 0;
		while (b < 15 && !CombatSkillStateHelper.IsPageRead(readingState, b))
		{
			b++;
		}
		CombatSkillShorts combatSkillAttainments = targetChar.GetCombatSkillAttainments();
		CombatSkillShorts combatSkillQualifications = targetChar.GetCombatSkillQualifications();
		Personalities personalities = targetChar.GetPersonalities();
		int taughtNewSkillSuccessRate = GameData.Domains.Character.Character.GetTaughtNewSkillSuccessRate(skillBookItem.Grade, combatSkillQualifications[skillBookItem.CombatSkillType], combatSkillAttainments[skillBookItem.CombatSkillType], personalities[1]);
		SkillTemplateId = skillBookItem.CombatSkillTemplateId;
		InternalIndex = b;
		GeneratedPageTypes = CombatSkillStateHelper.GeneratePageTypesFromReadingState(context.Random, readingState);
		Succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return !actionData.TargetChar.GetLearnedCombatSkills().Contains(SkillTemplateId);
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		if (DomainManager.Taiwu.IsTaiwuAbleToGetTaught(character))
		{
			DomainManager.World.GetMonthlyEventCollection().AddTeachCombatSkill(character.GetId(), character.GetLocation(), actionData.TargetCharId, SkillTemplateId);
		}
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		int targetCharId = actionData.TargetCharId;
		int id = character.GetId();
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		short bookId = Config.CombatSkill.Instance[SkillTemplateId].BookId;
		SkillBookItem skillBookItem = Config.SkillBook.Instance[bookId];
		byte pageId = CombatSkillStateHelper.GetPageId(InternalIndex);
		if (Succeed)
		{
			lifeRecordCollection.AddLearnCombatSkillWithInstructionSucceed(targetCharId, currDate, id, location, 10, bookId, pageId + 1);
			if (targetCharId == DomainManager.Taiwu.GetTaiwuCharId())
			{
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, bookId, InternalIndex, GeneratedPageTypes);
				targetChar.AddInventoryItem(context, itemKey, 1);
			}
			targetChar.LearnNewCombatSkill(context, SkillTemplateId, (ushort)(1 << (int)InternalIndex));
			targetChar.ChangeHappiness(context, skillBookItem.BaseHappinessChange);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, skillBookItem.BaseFavorabilityChange);
		}
		else
		{
			lifeRecordCollection.AddLearnCombatSkillWithInstructionFail(targetCharId, currDate, id, location, 10, bookId, pageId + 1);
		}
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddInstructOnCombatSkill(id, targetCharId, SkillTemplateId);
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
		*(short*)pData = 4;
		byte* num = pData + 2;
		*(short*)num = SkillTemplateId;
		byte* num2 = num + 2;
		*num2 = InternalIndex;
		byte* num3 = num2 + 1;
		*num3 = GeneratedPageTypes;
		byte* num4 = num3 + 1;
		*num4 = (Succeed ? ((byte)1) : ((byte)0));
		int num5 = (int)(num4 + 1 - pData);
		if (num5 > 4)
		{
			return (num5 + 3) / 4 * 4;
		}
		return num5;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			SkillTemplateId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 1)
		{
			InternalIndex = *ptr;
			ptr++;
		}
		if (num > 2)
		{
			GeneratedPageTypes = *ptr;
			ptr++;
		}
		if (num > 3)
		{
			Succeed = *ptr != 0;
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
