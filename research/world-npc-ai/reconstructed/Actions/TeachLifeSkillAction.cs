using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Relation;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class TeachLifeSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SkillTemplateId = 0;

		public const ushort PageId = 1;

		public const ushort Succeed = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "SkillTemplateId", "PageId", "Succeed" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short SkillTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte PageId;

	[SerializableGameDataField(FieldIndex = 2)]
	public bool Succeed;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanTeachLifeSkill(targetChar);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		int id = character.GetId();
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		List<(short, short)> obj = context.AdvanceMonthRelatedData.WeightTable.Occupy();
		character.GetTeachableLifeSkillBookIds(targetChar, obj);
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
		int index = character.FindLearnedLifeSkillIndex(skillBookItem.LifeSkillTemplateId);
		GameData.Domains.Character.LifeSkillItem lifeSkillItem = character.GetLearnedLifeSkills()[index];
		byte b = 0;
		while (b < 5 && !lifeSkillItem.IsPageRead(b))
		{
			b++;
		}
		LifeSkillShorts lifeSkillAttainments = targetChar.GetLifeSkillAttainments();
		LifeSkillShorts lifeSkillQualifications = targetChar.GetLifeSkillQualifications();
		Personalities personalities = targetChar.GetPersonalities();
		int taughtNewSkillSuccessRate = GameData.Domains.Character.Character.GetTaughtNewSkillSuccessRate(skillBookItem.Grade, lifeSkillQualifications[skillBookItem.LifeSkillType], lifeSkillAttainments[skillBookItem.LifeSkillType], personalities[1]);
		SkillTemplateId = skillBookItem.LifeSkillTemplateId;
		PageId = b;
		Succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar.FindLearnedLifeSkillIndex(SkillTemplateId) < 0;
	}

	public void PreExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int targetCharId = actionData.TargetCharId;
		Location location = selfChar.GetLocation();
		if (Succeed)
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddTeachLifeSkillSuccess(id, location, targetCharId, SkillTemplateId);
		}
		else
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddTeachLifeSkillFailure(id, location, targetCharId, SkillTemplateId);
		}
		PostExecute(context, selfChar, actionData);
	}

	public void PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = targetChar.GetId();
		int id2 = character.GetId();
		short skillBookId = LifeSkill.Instance[SkillTemplateId].SkillBookId;
		_ = Config.SkillBook.Instance[skillBookId];
		if (Succeed)
		{
			lifeRecordCollection.AddLearnLifeSkillWithInstructionSucceed(id, currDate, id2, location, 10, skillBookId, PageId + 1);
			if (id == DomainManager.Taiwu.GetTaiwuCharId())
			{
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, skillBookId, PageId, 0);
				targetChar.AddInventoryItem(context, itemKey, 1);
			}
			targetChar.LearnNewLifeSkill(context, SkillTemplateId, (byte)(1 << (int)PageId));
			targetChar.ChangeHappiness(context, ItemTemplateHelper.GetBaseHappinessChange(10, SkillTemplateId));
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, targetChar, character, ItemTemplateHelper.GetBaseFavorabilityChange(10, SkillTemplateId));
		}
		else
		{
			lifeRecordCollection.AddLearnLifeSkillWithInstructionFail(id, currDate, id2, location, 10, skillBookId, PageId + 1);
		}
		int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddInstructOnLifeSkill(id2, id, SkillTemplateId);
		DomainManager.Information.AddSecretInformation(context, dataOffset);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 6;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 3;
		byte* num = pData + 2;
		*(short*)num = SkillTemplateId;
		byte* num2 = num + 2;
		*num2 = PageId;
		byte* num3 = num2 + 1;
		*num3 = (Succeed ? ((byte)1) : ((byte)0));
		int num4 = (int)(num3 + 1 - pData);
		if (num4 > 4)
		{
			return (num4 + 3) / 4 * 4;
		}
		return num4;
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
			PageId = *ptr;
			ptr++;
		}
		if (num > 2)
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
