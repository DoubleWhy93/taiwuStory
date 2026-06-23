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
public class IdentityActionSelfSectSkillsImprove : ICharacterActionImpl, ISerializableGameData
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
		character.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int id = character.GetId();
		DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		var (skillBook, skillBook2) = Equipping.SelectSectSkillBookToRead(character);
		if (skillBook != null)
		{
			character.ReadBookPage(context, skillBook, character.GetCombatSkillBookCurrReadingInfo(skillBook).readingPage);
			lifeRecordCollection.AddIdentityActionLearnSkill(id, location, 1, 10, skillBook.GetTemplateId(), actionData.Template);
		}
		if (skillBook2 != null)
		{
			character.ReadBookPage(context, skillBook2, character.GetLifeSkillBookCurrReadingInfo(skillBook2).readingPage);
			lifeRecordCollection.AddIdentityActionLearnSkill(id, location, 1, 10, skillBook2.GetTemplateId(), actionData.Template);
		}
	}

	private static bool CheckLifeRecords(PlanningActionItem config)
	{
		if (config.ExecuteSelfLifeRecord < 0)
		{
			return false;
		}
		LifeRecordItem lifeRecordItem = LifeRecord.Instance[config.ExecuteSelfLifeRecord];
		if (lifeRecordItem.CheckParameterCount(3) && lifeRecordItem.Parameters[0] == "Location" && lifeRecordItem.Parameters[1] == "Integer")
		{
			return lifeRecordItem.Parameters[2] == "Item";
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
