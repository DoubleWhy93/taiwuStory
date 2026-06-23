using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionKidnap : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		return actionData.TargetChar.GetKidnapperId() < 0;
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		ItemKey inventoryRope = character.GetInventoryRope(context, character.GetInteractionGrade());
		Character targetChar = actionData.TargetChar;
		DomainManager.Character.AddKidnappedCharacter(context, character, targetChar, inventoryRope);
		DomainManager.LifeRecord.GetLifeRecordCollection().AddIdentityActionXveHou6(date: DomainManager.World.GetCurrDate(), location: character.GetLocation(), selfCharId: character.GetId(), charId: targetChar.GetId());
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
