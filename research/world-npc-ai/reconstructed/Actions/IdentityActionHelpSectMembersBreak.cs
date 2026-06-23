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
public class IdentityActionHelpSectMembersBreak : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		return true;
	}

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return true;
	}

	public void PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		Location location = character.GetLocation();
		PlanningActionItem template = actionData.Template;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		lifeRecordCollection.AddIdentityActionCommonSelf(character.GetId(), location, template);
		int[] targetCharIds = actionData.TargetCharIds;
		foreach (int objectId in targetCharIds)
		{
			if (DomainManager.Character.TryGetElement_Objects(objectId, out var element))
			{
				short num = Equipping.SelectSectCombatSkillToBreakOut(character);
				CombatSkillKey objectId2 = new CombatSkillKey(element.GetId(), num);
				GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(objectId2);
				ushort readingState = element_CombatSkills.GetReadingState();
				ushort activationState2 = CombatSkillStateHelper.GenerateRandomActivatedOutlinePage(activationState: CombatSkillStateHelper.GenerateRandomActivatedNormalPages(context.Random, readingState, 0), random: context.Random, readingState: readingState, behaviorType: element.GetBehaviorType());
				sbyte skillBreakoutAvailableStepsCount = element.GetSkillBreakoutAvailableStepsCount(num);
				element_CombatSkills.SetActivationState(activationState2, context);
				element_CombatSkills.SetBreakoutStepsCount(skillBreakoutAvailableStepsCount, context);
				lifeRecordCollection.AddIdentityActionHelpSectMembersBreakSkillsTarget(element.GetId(), character.GetId(), location, num, template);
			}
		}
	}

	private static bool CheckLifeRecords(PlanningActionItem config)
	{
		if (config.ExecuteSelfLifeRecord < 0 || config.ExecuteTargetLifeRecord < 0)
		{
			return false;
		}
		LifeRecordItem lifeRecordItem = LifeRecord.Instance[config.ExecuteSelfLifeRecord];
		LifeRecordItem lifeRecordItem2 = LifeRecord.Instance[config.ExecuteTargetLifeRecord];
		if (lifeRecordItem.CheckParameterCount(1) && lifeRecordItem.Parameters[0] == "Location" && lifeRecordItem2.CheckParameterCount(3) && lifeRecordItem2.Parameters[0] == "Character" && lifeRecordItem2.Parameters[1] == "Location")
		{
			return lifeRecordItem2.Parameters[2] == "CombatSkill";
		}
		return false;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 2;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 0;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Deserialize(byte* pData)
	{
		_ = *(ushort*)pData;
		int num = (int)(pData + 2 - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}
}
