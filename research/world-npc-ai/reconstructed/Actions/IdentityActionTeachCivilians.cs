using Config;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionTeachCivilians : ICharacterActionImpl, ISerializableGameData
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
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		PlanningActionItem template = actionData.Template;
		lifeRecordCollection.AddIdentityActionCommonSelf(id, location, template);
		int[] targetCharIds = actionData.TargetCharIds;
		foreach (int num in targetCharIds)
		{
			if (DomainManager.Character.TryGetElement_Objects(num, out var element))
			{
				var (skillBook, skillBook2) = Equipping.SelectSectSkillBookToRead(character);
				if (skillBook != null)
				{
					character.ReadBookPage(context, skillBook, element.GetCombatSkillBookCurrReadingInfo(skillBook).readingPage);
					lifeRecordCollection.AddIdentityActionShaolin5Target(num, currDate, id, location, 1, 10, skillBook.GetTemplateId());
				}
				if (skillBook2 != null)
				{
					character.ReadBookPage(context, skillBook2, element.GetLifeSkillBookCurrReadingInfo(skillBook2).readingPage);
					lifeRecordCollection.AddIdentityActionHelpLearnSkillTarget(num, id, location, 1, 10, skillBook2.GetTemplateId(), template);
				}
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
		if (lifeRecordItem.CheckParameterCount(1) && lifeRecordItem.Parameters[0] == "Location" && lifeRecordItem2.CheckParameterCount(4) && lifeRecordItem2.Parameters[0] == "Character" && lifeRecordItem2.Parameters[1] == "Location" && lifeRecordItem2.Parameters[2] == "Integer")
		{
			return lifeRecordItem2.Parameters[3] == "Item";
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
