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
using GameData.Domains.World.MonthlyEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandBreakingAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort CombatSkillTemplateId = 0;

		public const ushort AgreeToRequest = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "CombatSkillTemplateId", "AgreeToRequest" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short CombatSkillTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public bool AgreeToRequest;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		if (DomainManager.CombatSkill.TryGetElement_CombatSkills(new CombatSkillKey(targetChar.GetId(), args.CombatSkillTemplateId), out var element))
		{
			return CombatSkillStateHelper.IsBrokenOut(element.GetActivationState());
		}
		return false;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(targetChar.GetId(), character.GetId()));
		sbyte askForHelpRespondChance = AiHelper.GeneralActionConstants.GetAskForHelpRespondChance(targetChar.GetBehaviorType(), favorabilityType);
		CombatSkillTemplateId = argGroup.CombatSkillTemplateId;
		AgreeToRequest = context.Random.CheckPercentProb(askForHelpRespondChance);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(character.GetId(), CombatSkillTemplateId));
		if (!CombatSkillStateHelper.IsBrokenOut(element_CombatSkills.GetActivationState()))
		{
			return element_CombatSkills.CanBreakout();
		}
		return false;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = character.GetId();
		Location location = targetChar.GetLocation();
		monthlyEventCollection.AddRequestInstructionOnBreakout(id, location, targetChar.GetId(), CombatSkillTemplateId);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[CombatSkillTemplateId];
		_ = Config.SkillBook.Instance[combatSkillItem.BookId];
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (AgreeToRequest)
		{
			GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(id, CombatSkillTemplateId));
			ushort readingState = element_CombatSkills.GetReadingState();
			ushort activationState2 = CombatSkillStateHelper.GenerateRandomActivatedOutlinePage(activationState: CombatSkillStateHelper.GenerateRandomActivatedNormalPages(context.Random, readingState, 0), random: context.Random, readingState: readingState, behaviorType: character.GetBehaviorType());
			sbyte skillBreakoutAvailableStepsCount = character.GetSkillBreakoutAvailableStepsCount(CombatSkillTemplateId);
			element_CombatSkills.SetActivationState(activationState2, context);
			element_CombatSkills.SetBreakoutStepsCount(skillBreakoutAvailableStepsCount, context);
			character.ChangeHappiness(context, ItemTemplateHelper.GetBaseHappinessChange(10, combatSkillItem.BookId) / 2);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, ItemTemplateHelper.GetBaseFavorabilityChange(10, combatSkillItem.BookId));
			lifeRecordCollection.AddRequestInstructionOnBreakoutSucceed(id, currDate, id2, location, CombatSkillTemplateId);
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddAcceptRequestInstructionOnBreakout(id2, id, CombatSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestInstructionOnBreakoutFail(id, currDate, id2, location, CombatSkillTemplateId);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestInstructionOnBreakout(id2, id, CombatSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset2);
		}
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 5;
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
		*(short*)num = CombatSkillTemplateId;
		byte* num2 = num + 2;
		*num2 = (AgreeToRequest ? ((byte)1) : ((byte)0));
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
			CombatSkillTemplateId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 1)
		{
			AgreeToRequest = *ptr != 0;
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
