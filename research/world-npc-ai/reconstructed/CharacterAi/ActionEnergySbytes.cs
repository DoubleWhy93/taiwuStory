using GameData.Serializer;
using GameData.Utilities;

namespace GameData.Domains.Character.Ai;

public struct ActionEnergySbytes : ISerializableGameData
{
	public unsafe fixed byte Items[5];

	public const byte MaxValue = 200;

	public const byte MinValue = 0;

	public const byte EnergyCostPerAction = 100;

	public unsafe void Initialize()
	{
		fixed (byte* ptr = Items)
		{
			*(int*)ptr = 0;
			ptr[4] = 0;
		}
	}

	public unsafe void Change(sbyte energyType, byte delta)
	{
		Items[energyType] = (byte)MathUtils.Clamp(Items[energyType] + delta, 0, 200);
	}

	public unsafe void SpendEnergyOnAction(sbyte actionEnergyType)
	{
		Tester.Assert(Items[actionEnergyType] >= 100);
		ref byte reference = ref Items[actionEnergyType];
		reference -= 100;
	}

	public unsafe bool HasEnoughForAction(sbyte actionEnergyType)
	{
		return Items[actionEnergyType] >= 100;
	}

	public bool IsSerializedSizeFixed()
	{
		return true;
	}

	public int GetSerializedSize()
	{
		return 5;
	}

	public unsafe int Serialize(byte* pData)
	{
		fixed (byte* ptr = Items)
		{
			*(int*)pData = *(int*)ptr;
			pData[4] = ptr[4];
		}
		return 5;
	}

	public unsafe int Deserialize(byte* pData)
	{
		fixed (byte* ptr = Items)
		{
			*(int*)ptr = *(int*)pData;
			ptr[4] = pData[4];
		}
		return 5;
	}
}
