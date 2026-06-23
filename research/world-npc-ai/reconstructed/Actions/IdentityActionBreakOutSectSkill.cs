using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.CombatSkill;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionBreakOutSectSkill : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort CombatSkillTemplateId = 0;

		public const ushort Count = 1;

		public static readonly string[] FieldId2FieldName = new string[1] { "CombatSkillTemplateId" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	private short _combatSkillTemplateId;

	public bool OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		_combatSkillTemplateId = Equipping.SelectSectCombatSkillToBreakOut(character);
		return _combatSkillTemplateId >= 0;
	}

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		CombatSkillKey objectId = new CombatSkillKey(character.GetId(), _combatSkillTemplateId);
		if (DomainManager.CombatSkill.TryGetElement_CombatSkills(objectId, out var element) && !CombatSkillStateHelper.IsBrokenOut(element.GetActivationState()))
		{
			return element.CanBreakout();
		}
		return false;
	}

	public void PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		CombatSkillKey objectId = new CombatSkillKey(character.GetId(), _combatSkillTemplateId);
		GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(objectId);
		ushort readingState = element_CombatSkills.GetReadingState();
		ushort activationState2 = CombatSkillStateHelper.GenerateRandomActivatedOutlinePage(activationState: CombatSkillStateHelper.GenerateRandomActivatedNormalPages(context.Random, readingState, 0), random: context.Random, readingState: readingState, behaviorType: character.GetBehaviorType());
		sbyte skillBreakoutAvailableStepsCount = character.GetSkillBreakoutAvailableStepsCount(_combatSkillTemplateId);
		element_CombatSkills.SetActivationState(activationState2, context);
		element_CombatSkills.SetBreakoutStepsCount(skillBreakoutAvailableStepsCount, context);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		Location location = character.GetLocation();
		lifeRecordCollection.AddIdentityActionBreakOutSectSkill(id, location, _combatSkillTemplateId, actionData.Template);
	}

	private static bool CheckLifeRecords(PlanningActionItem config)
	{
		if (config.ExecuteSelfLifeRecord < 0)
		{
			return false;
		}
		LifeRecordItem lifeRecordItem = LifeRecord.Instance[config.ExecuteSelfLifeRecord];
		if (lifeRecordItem.CheckParameterCount(2) && lifeRecordItem.Parameters[0] == "Location")
		{
			return lifeRecordItem.Parameters[1] == "CombatSkill";
		}
		return false;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 4;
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
		*(short*)num = _combatSkillTemplateId;
		int num2 = (int)(num + 2 - pData);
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
			_combatSkillTemplateId = *(short*)ptr;
			ptr += 2;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
