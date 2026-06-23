using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionFavorBetweenSectMembers : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool IgnoreConfigChanges => true;

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return true;
	}

	public void PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		Location location = character.GetLocation();
		PlanningActionItem template = actionData.Template;
		lifeRecordCollection.AddIdentityActionCommonSelf(id, location, template);
		List<GameData.Domains.Character.Character> list = ObjectPool<List<GameData.Domains.Character.Character>>.Instance.Get();
		list.Clear();
		int[] targetCharIds = actionData.TargetCharIds;
		foreach (int objectId in targetCharIds)
		{
			if (DomainManager.Character.TryGetElement_Objects(objectId, out var element))
			{
				list.Add(element);
			}
		}
		foreach (GameData.Domains.Character.Character item in list)
		{
			foreach (GameData.Domains.Character.Character item2 in list)
			{
				if (item != item2)
				{
					DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, item, item2, template.FavorabilityChange);
				}
			}
			lifeRecordCollection.AddIdentityActionCommonTarget(item.GetId(), id, location, template);
		}
		ObjectPool<List<GameData.Domains.Character.Character>>.Instance.Return(list);
	}

	private static bool CheckLifeRecords(PlanningActionItem config)
	{
		if (config.ExecuteSelfLifeRecord < 0 || config.ExecuteTargetLifeRecord < 0)
		{
			return false;
		}
		LifeRecordItem lifeRecordItem = LifeRecord.Instance[config.ExecuteSelfLifeRecord];
		LifeRecordItem lifeRecordItem2 = LifeRecord.Instance[config.ExecuteTargetLifeRecord];
		if (lifeRecordItem.CheckParameterCount(1) && lifeRecordItem.Parameters[0] == "Location" && lifeRecordItem2.CheckParameterCount(2) && lifeRecordItem2.Parameters[0] == "Character")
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
