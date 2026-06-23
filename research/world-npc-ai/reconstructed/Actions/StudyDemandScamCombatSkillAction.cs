using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Combat;
using GameData.Domains.CombatSkill;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class StudyDemandScamCombatSkillAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort BookTemplateId = 0;

		public const ushort InternalIndex = 1;

		public const ushort GeneratedPageTypes = 2;

		public const ushort Phase = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "BookTemplateId", "InternalIndex", "GeneratedPageTypes", "Phase" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public short BookTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public byte InternalIndex;

	[SerializableGameDataField(FieldIndex = 2)]
	public byte GeneratedPageTypes;

	[SerializableGameDataField(FieldIndex = 3)]
	public sbyte Phase;

	public static bool MatchTargetCharacter(DataContext context, GameData.Domains.Character.Character character, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args)
	{
		return character.CanLearnCombatSkillFrom(targetChar, args.CombatSkillType);
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		sbyte b = AiHelper.DemandActionType.ToMainAttributeType(2, isSkill: true);
		if (b >= 0 && character.GetCurrMainAttribute(b) < GlobalConfig.Instance.HarmfulActionCost)
		{
			return false;
		}
		(short skillId, byte internalIndex, byte pageTypes) tuple = character.CalcCombatSkillToLearnFromCharacter(context, targetChar, argGroup.CombatSkillType);
		short item = tuple.skillId;
		byte item2 = tuple.internalIndex;
		byte item3 = tuple.pageTypes;
		short bookId = Config.CombatSkill.Instance[item].BookId;
		int baseValue = ItemTemplateHelper.GetBaseValue(10, bookId);
		int valueAlertFactor = targetChar.GetValueAlertFactor(baseValue, 1);
		BookTemplateId = bookId;
		InternalIndex = item2;
		GeneratedPageTypes = item3;
		Phase = character.GetScamActionPhase(context.Random, targetChar, valueAlertFactor);
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return !character.GetLearnedCombatSkills().Contains(Config.SkillBook.Instance[BookTemplateId].CombatSkillTemplateId);
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		GameData.Domains.Character.Character targetChar = actionData.TargetChar;
		int id = character.GetId();
		int id2 = targetChar.GetId();
		Location location = targetChar.GetLocation();
		short combatSkillTemplateId = Config.SkillBook.Instance[BookTemplateId].CombatSkillTemplateId;
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (Phase <= 2)
		{
			monthlyNotificationCollection.AddCheatCombatSkillFailure(id, location, id2, combatSkillTemplateId);
			ApplyChanges(context, character, targetChar);
		}
		else
		{
			monthlyEventCollection.AddScamCombatSkill(id, location, id2, 10, BookTemplateId, CombatSkillStateHelper.GetPageId(InternalIndex) + 1, InternalIndex, GeneratedPageTypes);
			CharacterDomain.AddLockMovementCharSet(id);
		}
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData.TargetChar);
	}

	private void ApplyChanges(DataContext context, GameData.Domains.Character.Character selfChar, GameData.Domains.Character.Character targetChar)
	{
		short combatSkillTemplateId = Config.SkillBook.Instance[BookTemplateId].CombatSkillTemplateId;
		byte pageId = CombatSkillStateHelper.GetPageId(InternalIndex);
		int id = selfChar.GetId();
		int id2 = targetChar.GetId();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id != taiwuCharId)
		{
			selfChar.ChangeCurrMainAttribute(context, 2, -GlobalConfig.Instance.HarmfulActionCost);
		}
		if (Phase >= 4)
		{
			int dataOffset = DomainManager.Information.GetSecretInformationCollection().AddScamCombatSkill(id, id2, combatSkillTemplateId);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		switch (Phase)
		{
		case 0:
			lifeRecordCollection.AddStealCombatSkillFail1(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			break;
		case 1:
			lifeRecordCollection.AddStealCombatSkillFail2(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			break;
		case 2:
			lifeRecordCollection.AddStealCombatSkillFail3(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			break;
		case 3:
			lifeRecordCollection.AddStealCombatSkillFail4(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			break;
		case 4:
			if (id == taiwuCharId)
			{
				ItemKey itemKey2 = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, InternalIndex, GeneratedPageTypes);
				selfChar.AddInventoryItem(context, itemKey2, 1);
			}
			selfChar.LearnNewCombatSkill(context, combatSkillTemplateId, (ushort)(1 << (int)InternalIndex));
			lifeRecordCollection.AddScamCombatSkillSucceed(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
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
				ItemKey itemKey = DomainManager.Item.CreateDemandedSkillBook(context, BookTemplateId, InternalIndex, GeneratedPageTypes);
				selfChar.AddInventoryItem(context, itemKey, 1);
			}
			selfChar.LearnNewCombatSkill(context, combatSkillTemplateId, (ushort)(1 << (int)InternalIndex));
			lifeRecordCollection.AddScamCombatSkillSucceedAndEscaped(id, currDate, id2, location, 10, BookTemplateId, pageId + 1);
			break;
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
		*num2 = InternalIndex;
		byte* num3 = num2 + 1;
		*num3 = GeneratedPageTypes;
		byte* num4 = num3 + 1;
		*num4 = (byte)Phase;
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
