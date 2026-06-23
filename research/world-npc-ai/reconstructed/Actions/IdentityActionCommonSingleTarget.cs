using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionCommonSingleTarget : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, GameData.Domains.Character.Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		return true;
	}

	bool ICharacterActionImpl.CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return true;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		Location location = character.GetLocation();
		PlanningActionItem template = actionData.Template;
		lifeRecordCollection.AddIdentityActionCommonSelf(id, actionData.TargetCharId, location, template);
		lifeRecordCollection.AddIdentityActionCommonTarget(actionData.TargetCharId, id, location, template);
		if (character.IsInTaiwuGroup() || actionData.TargetIsTaiwuGroupMember)
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddIdentityActionCommonSingleTarget(id, actionData.TargetCharId, location, template);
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
		if (lifeRecordItem.CheckParameterCount(2) && lifeRecordItem.Parameters[0] == "Character" && lifeRecordItem.Parameters[1] == "Location")
		{
			if (!lifeRecordItem2.IsSourceRecord)
			{
				List<short> relatedIds = lifeRecordItem2.RelatedIds;
				if (relatedIds != null && relatedIds.Count == 1 && lifeRecordItem2.RelatedIds[0] == lifeRecordItem.TemplateId)
				{
					return true;
				}
			}
			if (lifeRecordItem2.CheckParameterCount(2) && lifeRecordItem2.Parameters[0] == "Character")
			{
				return lifeRecordItem2.Parameters[1] == "Location";
			}
			return false;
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
