using System.Collections.Generic;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(NotForArchive = true)]
public class ActionPlanningDisplayData : ISerializableGameData
{
	[SerializableGameDataField]
	public List<CharacterGoalDisplayData> Goals;

	[SerializableGameDataField]
	public CharacterMissionDisplayData[] Missions = new CharacterMissionDisplayData[4];

	[SerializableGameDataField]
	public sbyte BehaviorType;

	public ActionPlanningDisplayData()
	{
	}

	public ActionPlanningDisplayData(ActionPlanningDisplayData other)
	{
		if (other.Goals != null)
		{
			List<CharacterGoalDisplayData> goals = other.Goals;
			int count = goals.Count;
			Goals = new List<CharacterGoalDisplayData>(count);
			for (int i = 0; i < count; i++)
			{
				Goals.Add(new CharacterGoalDisplayData(goals[i]));
			}
		}
		else
		{
			Goals = null;
		}
		CharacterMissionDisplayData[] missions = other.Missions;
		int num = missions.Length;
		Missions = new CharacterMissionDisplayData[num];
		for (int j = 0; j < num; j++)
		{
			Missions[j] = new CharacterMissionDisplayData(missions[j]);
		}
		BehaviorType = other.BehaviorType;
	}

	public void Assign(ActionPlanningDisplayData other)
	{
		if (other.Goals != null)
		{
			List<CharacterGoalDisplayData> goals = other.Goals;
			int count = goals.Count;
			Goals = new List<CharacterGoalDisplayData>(count);
			for (int i = 0; i < count; i++)
			{
				Goals.Add(new CharacterGoalDisplayData(goals[i]));
			}
		}
		else
		{
			Goals = null;
		}
		CharacterMissionDisplayData[] missions = other.Missions;
		int num = missions.Length;
		Missions = new CharacterMissionDisplayData[num];
		for (int j = 0; j < num; j++)
		{
			Missions[j] = new CharacterMissionDisplayData(missions[j]);
		}
		BehaviorType = other.BehaviorType;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 1;
		if (Goals != null)
		{
			num += 2;
			int count = Goals.Count;
			for (int i = 0; i < count; i++)
			{
				CharacterGoalDisplayData characterGoalDisplayData = Goals[i];
				num = ((characterGoalDisplayData == null) ? (num + 2) : (num + (2 + characterGoalDisplayData.GetSerializedSize())));
			}
		}
		else
		{
			num += 2;
		}
		if (Missions != null)
		{
			num += 2;
			int num2 = Missions.Length;
			for (int j = 0; j < num2; j++)
			{
				CharacterMissionDisplayData characterMissionDisplayData = Missions[j];
				num = ((characterMissionDisplayData == null) ? (num + 2) : (num + (2 + characterMissionDisplayData.GetSerializedSize())));
			}
		}
		else
		{
			num += 2;
		}
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		if (Goals != null)
		{
			int count = Goals.Count;
			Tester.Assert(count <= 65535);
			*(ushort*)ptr = (ushort)count;
			ptr += 2;
			for (int i = 0; i < count; i++)
			{
				CharacterGoalDisplayData characterGoalDisplayData = Goals[i];
				if (characterGoalDisplayData != null)
				{
					byte* intPtr = ptr;
					ptr += 2;
					int num = characterGoalDisplayData.Serialize(ptr);
					ptr += num;
					Tester.Assert(num <= 65535);
					*(ushort*)intPtr = (ushort)num;
				}
				else
				{
					*(short*)ptr = 0;
					ptr += 2;
				}
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (Missions != null)
		{
			int num2 = Missions.Length;
			Tester.Assert(num2 <= 65535);
			*(ushort*)ptr = (ushort)num2;
			ptr += 2;
			for (int j = 0; j < num2; j++)
			{
				CharacterMissionDisplayData characterMissionDisplayData = Missions[j];
				if (characterMissionDisplayData != null)
				{
					byte* intPtr2 = ptr;
					ptr += 2;
					int num3 = characterMissionDisplayData.Serialize(ptr);
					ptr += num3;
					Tester.Assert(num3 <= 65535);
					*(ushort*)intPtr2 = (ushort)num3;
				}
				else
				{
					*(short*)ptr = 0;
					ptr += 2;
				}
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		*ptr = (byte)BehaviorType;
		ptr++;
		int num4 = (int)(ptr - pData);
		if (num4 > 4)
		{
			return (num4 + 3) / 4 * 4;
		}
		return num4;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			if (Goals == null)
			{
				Goals = new List<CharacterGoalDisplayData>(num);
			}
			else
			{
				Goals.Clear();
			}
			for (int i = 0; i < num; i++)
			{
				ushort num2 = *(ushort*)ptr;
				ptr += 2;
				if (num2 > 0)
				{
					CharacterGoalDisplayData characterGoalDisplayData = new CharacterGoalDisplayData();
					ptr += characterGoalDisplayData.Deserialize(ptr);
					Goals.Add(characterGoalDisplayData);
				}
				else
				{
					Goals.Add(null);
				}
			}
		}
		else
		{
			Goals?.Clear();
		}
		ushort num3 = *(ushort*)ptr;
		ptr += 2;
		if (num3 > 0)
		{
			if (Missions == null || Missions.Length != num3)
			{
				Missions = new CharacterMissionDisplayData[num3];
			}
			for (int j = 0; j < num3; j++)
			{
				ushort num4 = *(ushort*)ptr;
				ptr += 2;
				if (num4 > 0)
				{
					CharacterMissionDisplayData characterMissionDisplayData = Missions[j] ?? new CharacterMissionDisplayData();
					ptr += characterMissionDisplayData.Deserialize(ptr);
					Missions[j] = characterMissionDisplayData;
				}
				else
				{
					Missions[j] = null;
				}
			}
		}
		else
		{
			Missions = null;
		}
		BehaviorType = (sbyte)(*ptr);
		ptr++;
		int num5 = (int)(ptr - pData);
		if (num5 > 4)
		{
			return (num5 + 3) / 4 * 4;
		}
		return num5;
	}
}
