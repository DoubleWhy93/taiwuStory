using System;
using System.Runtime.InteropServices;
using GameData.Domains.Character;
using GameData.Domains.Map;
using GameData.Serializer;

namespace GameData.ActionPlanning.MonthlyAI;

[StructLayout(LayoutKind.Explicit)]
[SerializableGameData(NoCopyConstructors = true, NotForDisplayModule = true)]
public struct PlanningContextArg : ISerializableGameData, IEquatable<PlanningContextArg>
{
	[FieldOffset(0)]
	[SerializableGameDataField]
	private ulong _value;

	[FieldOffset(0)]
	private EPlanningParameterValueType _valueType;

	[FieldOffset(4)]
	private sbyte _sbyteValue;

	[FieldOffset(4)]
	private ushort _ushortValue;

	[FieldOffset(4)]
	private short _shortValue;

	[FieldOffset(4)]
	private uint _uintValue;

	[FieldOffset(4)]
	private int _intValue;

	[FieldOffset(4)]
	private Location _locationValue;

	public EPlanningParameterValueType ValueType => _valueType;

	public static implicit operator PlanningContextArg(Character character)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Int;
		result._intValue = character.GetId();
		return result;
	}

	public static implicit operator PlanningContextArg(Location location)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Location;
		result._locationValue = location;
		return result;
	}

	public static implicit operator PlanningContextArg(MapBlockData mapBlockData)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Location;
		result._locationValue = mapBlockData.GetLocation();
		return result;
	}

	public static implicit operator PlanningContextArg(int value)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Int;
		result._intValue = value;
		return result;
	}

	public static implicit operator PlanningContextArg(short value)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Short;
		result._shortValue = value;
		return result;
	}

	public static implicit operator PlanningContextArg(uint value)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Uint;
		result._uintValue = value;
		return result;
	}

	public static implicit operator PlanningContextArg(ushort value)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Ushort;
		result._ushortValue = value;
		return result;
	}

	public static implicit operator PlanningContextArg(sbyte value)
	{
		PlanningContextArg result = default(PlanningContextArg);
		result._valueType = EPlanningParameterValueType.Sbyte;
		result._sbyteValue = value;
		return result;
	}

	public static implicit operator Location(PlanningContextArg arg)
	{
		return arg._locationValue;
	}

	public static implicit operator ushort(PlanningContextArg arg)
	{
		return arg._ushortValue;
	}

	public static implicit operator int(PlanningContextArg arg)
	{
		return arg._intValue;
	}

	public static implicit operator short(PlanningContextArg arg)
	{
		return arg._shortValue;
	}

	public static implicit operator sbyte(PlanningContextArg arg)
	{
		return arg._sbyteValue;
	}

	public bool Equals(PlanningContextArg other)
	{
		return _value == other._value;
	}

	public override bool Equals(object obj)
	{
		return obj is PlanningContextArg other && Equals(other);
	}

	public override int GetHashCode()
	{
		return _value.GetHashCode();
	}

	public bool IsSerializedSizeFixed()
	{
		return true;
	}

	public int GetSerializedSize()
	{
		return 8;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(ulong*)pData = _value;
		return 8;
	}

	public unsafe int Deserialize(byte* pData)
	{
		_value = *(ulong*)pData;
		return 8;
	}
}
