using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Combat;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandStealLifeSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookTemplateId = 0;

		public const ushort PageId = 1;

		public const ushort Phase = 2;

		public const ushort Count = 3;

		public static readonly string[] FieldId2FieldName = new string[3] { "BookTemplateId", "PageId", "Phase" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short BookTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte PageId;

	[SerializableGameDataField(FieldIndex = 2)]
	public sbyte Phase;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanLearnLifeSkillFrom(targetChar, args.LifeSkillType);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte lifeSkillType = argGroup.LifeSkillType;
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(1, isSkill: true);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		(short skillId, byte pageId) tuple = character.CalcLifeSkillToLearnFromCharacter(context, targetChar, lifeSkillType);
		short item = tuple.skillId;
		byte item2 = tuple.pageId;
		short skillBookId = LifeSkill.Instance[item].SkillBookId;
		sbyte grade = LifeSkill.Instance[item].Grade;
		BookTemplateId = skillBookId;
		PageId = item2;
		Phase = character.GetStealLifeSkillActionPhase(context.Random, targetChar, lifeSkillType, grade);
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
		SkillBookItem skillBookItem = Config.SkillBook.Instance[BookTemplateId];
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (Phase <= 3)
		{
			monthlyNotificationCollection.AddStealLifeSkillFailure(id, location, id2, skillBookItem.LifeSkillTemplateId);
			ApplyChanges(context, character, targetChar);
			return;
		}
		monthlyNotificationCollection.AddStealLifeSkillSuccess(id, location, id2, skillBookItem.LifeSkillTemplateId);
		if (Phase == 4)
		{
			monthlyEventCollection.AddStealLifeSkillButBeCaught(id, location, id2, 10, BookTemplateId, PageId + 1);
		}
		else
		{
			monthlyEventCollection.AddStealLifeSkillAndEscape(id, location, id2, 10, BookTemplateId, PageId + 1);
		}
		CharacterDomain.AddLockMovementCharSet(id);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData.TargetChar);
	}

	private void ApplyChanges(DataContext context, GameData.Domains.Character.Character selfChar, GameData.Domains.Character.Character targetChar)
	{
		short lifeSkillTemplateId = Config.SkillBook.Instance[BookTemplateId].LifeSkillTemplateId;
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		if (id != taiwuCharId)
		{
			selfChar.ChangeCurrMainAttribute(context, 5, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (Phase >= 4)
		{
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddStealLifeSkill(id, id2, lifeSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		switch (Phase)
		{
		case 0:
			lifeRecordCollection.AddStealLifeSkillFail1(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 1:
			lifeRecordCollection.AddStealLifeSkillFail2(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 2:
			lifeRecordCollection.AddStealLifeSkillFail3(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 3:
			lifeRecordCollection.AddStealLifeSkillFail4(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		case 4:
			if (id == taiwuCharId)
			{
				ItemKey itemKey2 = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, PageId, 0);
				selfChar.AddInventoryItem(context, itemKey2, 1);
			}
			selfChar.LearnNewLifeSkill(context, lifeSkillTemplateId, (byte)(1 << (int)PageId));
			lifeRecordCollection.AddStealLifeSkillSucceed(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			if (id2 != taiwuCharId)
			{
				AiHelper.NpcCombatResultType npcCombatResultType = DomainManager.Character.SimulateCharacterCombat(context, targetChar, selfChar, CombatType.Beat);
				if ((uint)(npcCombatResultType - 2) <= 1u)
				{
					DomainManager.Character.SimulateCharacterCombatResult(context, selfChar, targetChar, -40, -20, 0);
				}
				else
				{
					DomainManager.Character.SimulateCharacterCombatResult(context, targetChar, selfChar, -40, -20, 0);
				}
			}
			break;
		default:
			if (id == taiwuCharId)
			{
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, PageId, 0);
				selfChar.AddInventoryItem(context, itemKey, 1);
			}
			selfChar.LearnNewLifeSkill(context, lifeSkillTemplateId, (byte)(1 << (int)PageId));
			lifeRecordCollection.AddStealLifeSkillSucceedAndEscaped(id, currDate, id2, location, 10, BookTemplateId, PageId + 1);
			break;
		}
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
		*(short*)num = BookTemplateId;
		byte* num2 = num + 2;
		*num2 = PageId;
		byte* num3 = num2 + 1;
		*num3 = (byte)Phase;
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
			Phase = (sbyte)(*ptr);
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
