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
public class IdentityActionHeal : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	private const int HerbCost = 960;

	public bool CheckValid(GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		return character.GetResource(5) >= 960;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, GameData.Domains.Character.Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		Location location = character.GetLocation();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		PlanningActionItem template = actionData.Template;
		lifeRecordCollection.AddIdentityActionHealDoctor(id, location, 960, 5, template);
		character.ChangeResource(context, 5, -960);
		SpanList<EHealActionType> spanList = stackalloc EHealActionType[GameData.Domains.Character.Character.AllHealActions.Count];
		foreach (GameData.Domains.Character.Character targetCharacter in actionData.GetTargetCharacters())
		{
			spanList.Clear();
			foreach (EHealActionType allHealAction in GameData.Domains.Character.Character.AllHealActions)
			{
				if (targetCharacter.NeedHealAction(allHealAction))
				{
					spanList.Add(allHealAction);
				}
			}
			if (spanList.Count > 0)
			{
				EHealActionType random = spanList.GetRandom(context.Random);
				character.DoHealAction(context, random, targetCharacter);
				int id2 = targetCharacter.GetId();
				lifeRecordCollection.AddIdentityActionHealPatient(id2, location, id, template);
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
		if (lifeRecordItem.CheckParameterCount(3) && lifeRecordItem.Parameters[0] == "Location" && lifeRecordItem.Parameters[1] == "Integer" && lifeRecordItem.Parameters[2] == "Resource" && lifeRecordItem2.CheckParameterCount(2) && lifeRecordItem2.Parameters[0] == "Character")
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
