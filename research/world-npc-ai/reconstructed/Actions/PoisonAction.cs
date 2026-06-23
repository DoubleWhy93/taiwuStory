using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class PoisonAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort PoisonItem = 0;

		public const ushort ActionPhase = 1;

		public const ushort Count = 2;

		public static readonly string[] FieldId2FieldName = new string[2] { "PoisonItem", "ActionPhase" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	private ItemKey _poisonItem = ItemKey.Invalid;

	[SerializableGameDataField(FieldIndex = 1)]
	private sbyte _actionPhase = -1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (_poisonItem.IsValid())
		{
			if (selfChar.GetInventory().Items.TryGetValue(_poisonItem, out var value))
			{
				return value > 0;
			}
			return false;
		}
		return true;
	}

	public void PostExecuteForTaiwuTarget(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		PostExecute(context, selfChar, actionData);
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		Character targetChar = actionData.TargetChar;
		DomainManager.Character.HandlePoisonAction(context, character, targetChar, _poisonItem, _actionPhase);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 3;
		num += _poisonItem.GetSerializedSize();
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 2;
		ptr += 2;
		int num = _poisonItem.Serialize(ptr);
		ptr += num;
		Tester.Assert(num <= 65535);
		*ptr = (byte)_actionPhase;
		ptr++;
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ptr += _poisonItem.Deserialize(ptr);
		}
		if (num > 1)
		{
			_actionPhase = (sbyte)(*ptr);
			ptr++;
		}
		int num2 = (int)(ptr - pData);
		if (num2 > 4)
		{
			return (num2 + 3) / 4 * 4;
		}
		return num2;
	}
}
