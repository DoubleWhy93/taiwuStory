using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.CombatSkill;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Taiwu.Profession;
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandRequestCombatSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookTemplateId = 0;

		public const ushort InternalIndex = 1;

		public const ushort GeneratedPageTypes = 2;

		public const ushort AgreeToRequest = 3;

		public const ushort Succeed = 4;

		public const ushort Count = 5;

		public static readonly string[] FieldId2FieldName = new string[5] { "BookTemplateId", "InternalIndex", "GeneratedPageTypes", "AgreeToRequest", "Succeed" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short BookTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte InternalIndex;

	[SerializableGameDataField(FieldIndex = 2)]
	public byte GeneratedPageTypes;

	[SerializableGameDataField(FieldIndex = 3)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 4)]
	public bool Succeed;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanLearnCombatSkillFrom(targetChar, args.CombatSkillType);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(0, isSkill: true);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(actionData.TargetCharId, character.GetId()));
		(short skillId, byte internalIndex, byte pageTypes) tuple = character.CalcCombatSkillToLearnFromCharacter(context, actionData.TargetChar, argGroup.CombatSkillType);
		short item = tuple.skillId;
		byte item2 = tuple.internalIndex;
		byte item3 = tuple.pageTypes;
		CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[item];
		short bookId = combatSkillItem.BookId;
		int askToTeachSkillRespondChance = AiHelper.GeneralActionConstants.GetAskToTeachSkillRespondChance(character, targetChar, favorabilityType, combatSkillItem.Grade);
		bool flag = context.Random.CheckPercentProb(askToTeachSkillRespondChance);
		bool succeed = false;
		if (flag)
		{
			short combatSkillQualification = character.GetCombatSkillQualification(combatSkillItem.Type);
			short combatSkillAttainment = character.GetCombatSkillAttainment(combatSkillItem.Type);
			sbyte personality = character.GetPersonality(1);
			int taughtNewSkillSuccessRate = GameData.Domains.Character.Character.GetTaughtNewSkillSuccessRate(combatSkillItem.Grade, combatSkillQualification, combatSkillAttainment, personality);
			succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate);
		}
		BookTemplateId = bookId;
		InternalIndex = item2;
		GeneratedPageTypes = item3;
		AgreeToRequest = flag;
		Succeed = succeed;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return !character.GetLearnedCombatSkills().Contains(Config.SkillBook.Instance[BookTemplateId].CombatSkillTemplateId);
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = targetChar.GetLocation();
		monthlyEventCollection.AddRequestInstructionOnCombatSkill(id, location, targetChar.GetId(), 10, BookTemplateId, CombatSkillStateHelper.GetPageId(InternalIndex) + 1, InternalIndex, GeneratedPageTypes);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		SkillBookItem skillBookItem = Config.SkillBook.Instance[BookTemplateId];
		short combatSkillTemplateId = skillBookItem.CombatSkillTemplateId;
		byte pageId = CombatSkillStateHelper.GetPageId(InternalIndex);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			if (Succeed)
			{
				int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
				if (id == taiwuCharId)
				{
					ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, InternalIndex, GeneratedPageTypes);
					character.AddInventoryItem(context, itemKey, 1);
					int baseDelta = ProfessionFormula.Instance[51].Calculate(Config.CombatSkill.Instance[combatSkillTemplateId].Grade);
					DomainManager.Extra.ChangeProfessionSeniority(context, 7, baseDelta);
				}
				else if (id2 == taiwuCharId)
				{
					int baseDelta2 = ProfessionFormula.Instance[54].Calculate(Config.CombatSkill.Instance[combatSkillTemplateId].Grade);
					DomainManager.Extra.ChangeProfessionSeniority(context, 7, baseDelta2);
				}
				character.LearnNewCombatSkill(context, combatSkillTemplateId, (ushort)(1 << (int)InternalIndex));
				character.ChangeHappiness(context, ItemTemplateHelper.GetBaseHappinessChange(10, BookTemplateId) / 2);
				DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, ItemTemplateHelper.GetBaseFavorabilityChange(10, BookTemplateId));
				lifeRecordCollection.AddRequestInstructionOnCombatSkillSucceed(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			}
			else
			{
				lifeRecordCollection.AddRequestInstructionOnCombatSkillFailToLearn(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			}
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddInstructOnCombatSkill(id2, id, skillBookItem.CombatSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
			dataOffset = secretInformationCollection.AddAcceptRequestInstructionOnCombatSkill(id2, id, skillBookItem.CombatSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestInstructionOnCombatSkillFail(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestInstructionOnCombatSkill(id2, id, skillBookItem.CombatSkillTemplateId);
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
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 5;
		byte* num = pData + 2;
		*(short*)num = BookTemplateId;
		byte* num2 = num + 2;
		*num2 = InternalIndex;
		byte* num3 = num2 + 1;
		*num3 = GeneratedPageTypes;
		byte* num4 = num3 + 1;
		*num4 = (AgreeToRequest ? ((byte)1) : ((byte)0));
		byte* num5 = num4 + 1;
		*num5 = (Succeed ? ((byte)1) : ((byte)0));
		int num6 = (int)(num5 + 1 - pData);
		if (num6 > 4)
		{
			return (num6 + 3) / 4 * 4;
		}
		return num6;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			BookTemplateId = *(short*)ptr;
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
			AgreeToRequest = *ptr != 0;
			ptr++;
		}
		if (num > 4)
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
