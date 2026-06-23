using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Combat;
using GameData.Domains.Map;
using GameData.Domains.TaiwuEvent;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SectStoryShixiangToFightEnemyAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public void OnStart(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int leaderId = selfChar.GetLeaderId();
		if (leaderId >= 0 && leaderId != id)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
	}

	public bool OnExecutePhase(DataContext context, GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		int shixiangKilledLimit = DomainManager.Story.GetShixiangKilledLimit();
		if (shixiangKilledLimit <= 0)
		{
			return false;
		}
		MapBlockData block = DomainManager.Map.GetBlock(actionData.GetActualTargetLocation());
		HashSet<int> enemyCharacterSet = block.EnemyCharacterSet;
		if (enemyCharacterSet != null && enemyCharacterSet.Count > 0)
		{
			GameData.Domains.Character.Character character = null;
			foreach (int item in block.EnemyCharacterSet)
			{
				if (DomainManager.Character.TryGetElement_Objects(item, out var element))
				{
					short templateId = element.GetTemplateId();
					if ((templateId >= 681 && templateId <= 690) || 1 == 0)
					{
						character = element;
						break;
					}
				}
			}
			if (character == null)
			{
				return false;
			}
			int simulateCharacterCombatWinRate = DomainManager.Character.GetSimulateCharacterCombatWinRate(context, selfChar, character);
			bool num = context.Random.CheckPercentProb(simulateCharacterCombatWinRate);
			DomainManager.Character.SimulateRandomEnemyAttackNpc(context, character, selfChar, 2, 2, CombatType.Die);
			if (num)
			{
				DomainManager.Character.RemoveNonIntelligentCharacter(context, character);
				shixiangKilledLimit--;
				DomainManager.Story.SetShixiangKilledLimit(shixiangKilledLimit, context);
				short templateId = character.GetTemplateId();
				if (templateId >= 686 && templateId <= 690)
				{
					EventArgBox sectMainStoryEventArgBox = DomainManager.Extra.GetSectMainStoryEventArgBox(6);
					sectMainStoryEventArgBox.Set(SectMainStoryEventArgKey.DefValue.ShixiangKillBarbarianMasterCount, sectMainStoryEventArgBox.GetInt(SectMainStoryEventArgKey.DefValue.ShixiangKillBarbarianMasterCount) + 1);
					sectMainStoryEventArgBox.Set(SectMainStoryEventArgKey.DefValue.ShixiangKillBarbarianMasterCount2, sectMainStoryEventArgBox.GetInt(SectMainStoryEventArgKey.DefValue.ShixiangKillBarbarianMasterCount2) + 1);
					DomainManager.Extra.SaveSectMainStoryEventArgumentBox(context, 6);
				}
			}
		}
		else
		{
			DomainManager.Story.ShixiangQueryEnemyLocations(context, out var areaId, out var blockIds);
			if (blockIds.Count == 0)
			{
				return false;
			}
			actionData.TargetLocation = new Location(areaId, blockIds.GetRandom(context.Random));
		}
		return false;
	}

	public bool CheckValid(GameData.Domains.Character.Character selfChar, CharacterActionData actionData)
	{
		if (selfChar.GetOrganizationInfo().OrgTemplateId != 6)
		{
			return false;
		}
		return DomainManager.Extra.GetSectMainStoryEventArgBox(6).GetBool(SectMainStoryEventArgKey.DefValue.ShixiangToFightEnemy);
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
