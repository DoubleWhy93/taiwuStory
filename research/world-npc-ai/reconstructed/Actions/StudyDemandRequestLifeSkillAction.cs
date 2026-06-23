using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Taiwu.Profession;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandRequestLifeSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookTemplateId = 0;

		public const ushort PageId = 1;

		public const ushort AgreeToRequest = 2;

		public const ushort Succeed = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "BookTemplateId", "PageId", "AgreeToRequest", "Succeed" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short BookTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte PageId;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool AgreeToRequest;

	[SerializableGameDataField(FieldIndex = 3)]
	public bool Succeed;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanLearnLifeSkillFrom(targetChar, args.LifeSkillType);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte lifeSkillType = argGroup.LifeSkillType;
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(0, isSkill: true);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(actionData.TargetCharId, character.GetId()));
		(short skillId, byte pageId) tuple = character.CalcLifeSkillToLearnFromCharacter(context, targetChar, lifeSkillType);
		short item = tuple.skillId;
		byte item2 = tuple.pageId;
		short skillBookId = LifeSkill.Instance[item].SkillBookId;
		sbyte grade = LifeSkill.Instance[item].Grade;
		int askToTeachSkillRespondChance = AiHelper.GeneralActionConstants.GetAskToTeachSkillRespondChance(character, targetChar, favorabilityType, grade);
		bool flag = context.Random.CheckPercentProb(askToTeachSkillRespondChance);
		bool succeed = false;
		if (flag)
		{
			short lifeSkillAttainment = character.GetLifeSkillAttainment(lifeSkillType);
			short lifeSkillQualification = character.GetLifeSkillQualification(lifeSkillType);
			sbyte personality = character.GetPersonality(1);
			int taughtNewSkillSuccessRate = GameData.Domains.Character.Character.GetTaughtNewSkillSuccessRate(grade, lifeSkillQualification, lifeSkillAttainment, personality);
			succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate);
		}
		BookTemplateId = skillBookId;
		PageId = item2;
		AgreeToRequest = flag;
		Succeed = succeed;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return character.FindLearnedLifeSkillIndex(Config.SkillBook.Instance[BookTemplateId].LifeSkillTemplateId) < 0;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyEventCollection().AddRequestInstructionOnLifeSkill(id, location, id2, 10, BookTemplateId, PageId + 1);
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		SkillBookItem skillBookItem = Config.SkillBook.Instance[BookTemplateId];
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
					ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, PageId, 0);
					character.AddInventoryItem(context, itemKey, 1);
					int baseDelta = ProfessionFormula.Instance[102].Calculate(LifeSkill.Instance[skillBookItem.LifeSkillTemplateId].Grade);
					DomainManager.Extra.ChangeProfessionSeniority(context, 16, baseDelta);
				}
				else if (id2 == taiwuCharId)
				{
					int baseDelta2 = ProfessionFormula.Instance[105].Calculate(LifeSkill.Instance[skillBookItem.LifeSkillTemplateId].Grade);
					DomainManager.Extra.ChangeProfessionSeniority(context, 16, baseDelta2);
				}
				character.LearnNewLifeSkill(context, skillBookItem.LifeSkillTemplateId, (byte)(1 << (int)PageId));
				character.ChangeHappiness(context, ItemTemplateHelper.GetBaseHappinessChange(10, BookTemplateId) / 2);
				DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, ItemTemplateHelper.GetBaseFavorabilityChange(10, BookTemplateId));
				lifeRecordCollection.AddRequestInstructionOnLifeSkillSucceed(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			}
			else
			{
				lifeRecordCollection.AddRequestInstructionOnLifeSkillFailToLearn(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			}
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddInstructOnLifeSkill(id2, id, skillBookItem.LifeSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
			dataOffset = secretInformationCollection.AddAcceptRequestInstructionOnLifeSkill(id2, id, skillBookItem.LifeSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			character.ChangeHappiness(context, -3);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character, targetChar, -3000);
			lifeRecordCollection.AddRequestInstructionOnLifeSkillFail(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			int dataOffset2 = DomainManager.Information.GetSecretInformationCollection().AddRefuseRequestInstructionOnLifeSkill(id2, id, skillBookItem.LifeSkillTemplateId);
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
		*(short*)num = BookTemplateId;
		byte* num2 = num + 2;
		*num2 = PageId;
		byte* num3 = num2 + 1;
		*num3 = (AgreeToRequest ? ((byte)1) : ((byte)0));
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
			BookTemplateId = *(short*)ptr;
			ptr += 2;
		}
		if (num > 1)
		{
			PageId = *ptr;
			ptr++;
		}
		if (num > 2)
		{
			AgreeToRequest = *ptr != 0;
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
