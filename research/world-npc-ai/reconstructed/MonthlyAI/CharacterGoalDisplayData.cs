using System.Text;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(NotForArchive = true)]
public class CharacterGoalDisplayData : ISerializableGameData
{
	[SerializableGameDataField]
	public int GoalTemplateId;

	[SerializableGameDataField]
	public int CreateDate;

	[SerializableGameDataField]
	public int Priority;

	[SerializableGameDataField]
	public bool Finished;

	[SerializableGameDataField]
	public int RemainMonth = int.MinValue;

	[SerializableGameDataField]
	public string ParameterContent;

	public CharacterGoalDisplayData()
	{
	}

	public CharacterGoalDisplayData(CharacterGoalDisplayData other)
	{
		GoalTemplateId = other.GoalTemplateId;
		CreateDate = other.CreateDate;
		Priority = other.Priority;
		Finished = other.Finished;
		RemainMonth = other.RemainMonth;
		ParameterContent = other.ParameterContent;
	}

	public void Assign(CharacterGoalDisplayData other)
	{
		GoalTemplateId = other.GoalTemplateId;
		CreateDate = other.CreateDate;
		Priority = other.Priority;
		Finished = other.Finished;
		RemainMonth = other.RemainMonth;
		ParameterContent = other.ParameterContent;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 17;
		num = ((ParameterContent == null) ? (num + 2) : (num + (2 + 2 * ParameterContent.Length)));
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(int*)ptr = GoalTemplateId;
		ptr += 4;
		*(int*)ptr = CreateDate;
		ptr += 4;
		*(int*)ptr = Priority;
		ptr += 4;
		*ptr = (Finished ? ((byte)1) : ((byte)0));
		ptr++;
		*(int*)ptr = RemainMonth;
		ptr += 4;
		if (ParameterContent != null)
		{
			int length = ParameterContent.Length;
			Tester.Assert(length <= 65535);
			*(ushort*)ptr = (ushort)length;
			ptr += 2;
			fixed (char* ptr2 = ParameterContent)
			{
				for (int i = 0; i < length; i++)
				{
					*(char*)(ptr + (nint)i * (nint)2) = ptr2[i];
				}
			}
			ptr += 2 * length;
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		int num = (int)(ptr - pData);
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		GoalTemplateId = *(int*)ptr;
		ptr += 4;
		CreateDate = *(int*)ptr;
		ptr += 4;
		Priority = *(int*)ptr;
		ptr += 4;
		Finished = *ptr != 0;
		ptr++;
		RemainMonth = *(int*)ptr;
		ptr += 4;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			int num2 = 2 * num;
			ParameterContent = Encoding.Unicode.GetString(ptr, num2);
			ptr += num2;
		}
		else
		{
			ParameterContent = null;
		}
		int num3 = (int)(ptr - pData);
		if (num3 > 4)
		{
			return (num3 + 3) / 4 * 4;
		}
		return num3;
	}
}
