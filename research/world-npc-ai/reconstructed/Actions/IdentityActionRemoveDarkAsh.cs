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
public class IdentityActionRemoveDarkAsh : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar?.HasDarkAsh ?? false;
	}

	public void PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		actionData.TargetChar.RemoveDarkAsh(context);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		Location location = character.GetLocation();
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		PlanningActionItem template = actionData.Template;
		lifeRecordCollection.AddIdentityActionCommonSelf(id, targetCharId, location, template);
		lifeRecordCollection.AddIdentityActionCommonTarget(targetCharId, id, location, template);
	}

	private static bool CheckLifeRecords(PlanningActionItem config)
	{
		if (config.ExecuteSelfLifeRecord < 0 || config.ExecuteTargetLifeRecord < 0)
		{
			return false;
		}
		LifeRecordItem lifeRecordItem = LifeRecord.Instance[config.ExecuteSelfLifeRecord];
		LifeRecordItem lifeRecordItem2 = LifeRecord.Instance[config.ExecuteTargetLifeRecord];
		if (lifeRecordItem.CheckParameterCount(2) && lifeRecordItem.Parameters[0] == "Character" && lifeRecordItem.Parameters[1] == "Location" && lifeRecordItem2.CheckParameterCount(2) && lifeRecordItem2.Parameters[0] == "Character")
		{
			return lifeRecordItem2.Parameters[1] == "Location";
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
