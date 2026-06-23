using System.Collections.Generic;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(NotForArchive = true)]
public class CharacterMissionDisplayData : ISerializableGameData
{
	[SerializableGameDataField]
	public int MissionTemplateId = -1;

	[SerializableGameDataField]
	public int EndDate = int.MinValue;

	[SerializableGameDataField]
	public int RemainMonth = int.MinValue;

	[SerializableGameDataField]
	public int RemainLingeringMonth = int.MinValue;

	[SerializableGameDataField]
	public List<CharacterGoalDisplayData> Goals = new List<CharacterGoalDisplayData>();

	[SerializableGameDataField]
	public bool IsComplete;

	[SerializableGameDataField]
	public bool IsTimeout;

	public CharacterMissionDisplayData()
	{
	}

	public CharacterMissionDisplayData(CharacterMissionDisplayData other)
	{
		MissionTemplateId = other.MissionTemplateId;
		EndDate = other.EndDate;
		RemainMonth = other.RemainMonth;
		RemainLingeringMonth = other.RemainLingeringMonth;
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
		IsComplete = other.IsComplete;
		IsTimeout = other.IsTimeout;
	}

	public void Assign(CharacterMissionDisplayData other)
	{
		MissionTemplateId = other.MissionTemplateId;
		EndDate = other.EndDate;
		RemainMonth = other.RemainMonth;
		RemainLingeringMonth = other.RemainLingeringMonth;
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
		IsComplete = other.IsComplete;
		IsTimeout = other.IsTimeout;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 18;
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
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(int*)ptr = MissionTemplateId;
		ptr += 4;
		*(int*)ptr = EndDate;
		ptr += 4;
		*(int*)ptr = RemainMonth;
		ptr += 4;
		*(int*)ptr = RemainLingeringMonth;
		ptr += 4;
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
		*ptr = (IsComplete ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (IsTimeout ? ((byte)1) : ((byte)0));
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
		MissionTemplateId = *(int*)ptr;
		ptr += 4;
		EndDate = *(int*)ptr;
		ptr += 4;
		RemainMonth = *(int*)ptr;
		ptr += 4;
		RemainLingeringMonth = *(int*)ptr;
		ptr += 4;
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
		IsComplete = *ptr != 0;
		ptr++;
		IsTimeout = *ptr != 0;
		ptr++;
		int num3 = (int)(ptr - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}
}
