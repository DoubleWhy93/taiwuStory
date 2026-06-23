using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SpendResourceByGiveResourceAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort ResourceType = 0;

		public const ushort Amount = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "ResourceType", "Amount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte ResourceType;

	[SerializableGameDataField(FieldIndex = 1)]
	public int Amount;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte resourceType = argGroup.ResourceType;
		int num = character.GetResource(resourceType) - argGroup.Amount;
		if (num <= 0)
		{
			return false;
		}
		ResourceType = resourceType;
		Amount = num;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		return character.GetResource(ResourceType) >= Amount;
	}

	void ICharacterActionImpl.PostExecuteForTaiwuTarget(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int id2 = actionData.TargetChar.GetId();
		Location location = character.GetLocation();
		DomainManager.World.GetMonthlyNotificationCollection().AddGivePresentResource(id, location, ResourceType, id2);
		ApplyChanges(context, character, actionData);
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ApplyChanges(context, character, actionData);
	}

	private void ApplyChanges(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int id2 = actionData.TargetChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		character.ChangeResource(context, ResourceType, -Amount);
		actionData.TargetChar.ChangeResource(context, ResourceType, Amount);
		short resourceFavorabilityChange = AiHelper.GeneralActionConstants.GetResourceFavorabilityChange(ResourceType, Amount);
		sbyte resourceHappinessChange = AiHelper.GeneralActionConstants.GetResourceHappinessChange(ResourceType, Amount);
		DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, actionData.TargetChar, character, resourceFavorabilityChange);
		actionData.TargetChar.ChangeHappiness(context, resourceHappinessChange);
		DomainManager.LifeRecord.GetLifeRecordCollection().AddGiveResource(id, currDate, id2, location, ResourceType, Amount);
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
		*(short*)pData = 2;
		byte* num = pData + 2;
		*num = (byte)ResourceType;
		byte* num2 = num + 1;
		*(int*)num2 = Amount;
		int num3 = (int)(num2 + 4 - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			Amount = *(int*)ptr;
			ptr += 4;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
