using System;
using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class SpendResourceByExchangeResourceAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort SpentResourceType = 0;

		public const ushort SpentResourceAmount = 1;

		public const ushort GainResourceType = 2;

		public const ushort GainResourceAmount = 3;

		public const ushort Count = 4;

		public static readonly string[] FieldId2FieldName = new string[4] { "SpentResourceType", "SpentResourceAmount", "GainResourceType", "GainResourceAmount" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public sbyte SpentResourceType;

	[SerializableGameDataField(FieldIndex = 1)]
	public int SpentResourceAmount;

	[SerializableGameDataField(FieldIndex = 2)]
	public sbyte GainResourceType;

	[SerializableGameDataField(FieldIndex = 3)]
	public int GainResourceAmount;

	bool ICharacterActionImpl.OfflineInitActionData(DataContext context, Character character, ContextArgGroupHandle argGroup, CharacterActionData actionData)
	{
		sbyte resourceType = argGroup.ResourceType;
		int num = character.GetResource(resourceType) - argGroup.Amount;
		if (num <= 0)
		{
			return false;
		}
		Span<int> weights = stackalloc int[8];
		weights.Fill(0);
		bool flag = false;
		IReadOnlyList<CharacterGoalData> goals = character.GetGoals();
		for (int num2 = goals.Count - 1; num2 >= 0; num2--)
		{
			CharacterGoalData characterGoalData = goals[num2];
			if (characterGoalData.Match(236))
			{
				sbyte resourceType2 = characterGoalData.Args.ResourceType;
				int amount = characterGoalData.Args.Amount;
				if (resourceType2 != resourceType)
				{
					weights[resourceType2] = Math.Max(0, amount - character.GetResource(resourceType2));
					if (weights[resourceType2] > 0)
					{
						flag = true;
					}
				}
			}
		}
		sbyte b = (sbyte)(flag ? ((sbyte)RandomUtils.GetRandomIndex(weights, context.Random)) : 6);
		if (resourceType == b)
		{
			return false;
		}
		int num3 = weights[b];
		int num4 = num3 * GlobalConfig.ResourcesWorth[b] * 2 / GlobalConfig.ResourcesWorth[resourceType];
		if (num4 > num || !flag)
		{
			num4 = num;
			num3 = num4 * GlobalConfig.ResourcesWorth[resourceType] / (2 * GlobalConfig.ResourcesWorth[b]);
		}
		SpentResourceType = resourceType;
		SpentResourceAmount = num4;
		GainResourceType = b;
		GainResourceAmount = num3;
		return true;
	}

	bool ICharacterActionImpl.CheckValid(Character character, CharacterActionData actionData)
	{
		if (character.IsInRegularSettlementRange())
		{
			return character.GetResource(SpentResourceType) >= SpentResourceAmount;
		}
		return false;
	}

	void ICharacterActionImpl.PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		character.ChangeResource(context, SpentResourceType, -SpentResourceAmount);
		character.ChangeResource(context, GainResourceType, GainResourceAmount);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location validLocation = character.GetValidLocation();
		lifeRecordCollection.AddExchangeResource(location: DomainManager.Map.GetBelongSettlementBlock(validLocation).GetLocation(), selfCharId: character.GetId(), date: currDate, charId: -1, resourceType: SpentResourceType, value: SpentResourceAmount, resourceType1: GainResourceType, value1: GainResourceAmount);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 12;
		if (num > 4)
		{
			return (num + 3) / 4 * 4;
		}
		return num;
	}

	public unsafe int Serialize(byte* pData)
	{
		*(short*)pData = 4;
		byte* num = pData + 2;
		*num = (byte)SpentResourceType;
		byte* num2 = num + 1;
		*(int*)num2 = SpentResourceAmount;
		byte* num3 = num2 + 4;
		*num3 = (byte)GainResourceType;
		byte* num4 = num3 + 1;
		*(int*)num4 = GainResourceAmount;
		int num5 = (int)(num4 + 4 - pData);
		if (num5 > 4)
		{
			return (num5 + 3) / 4 * 4;
		}
		return num5;
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			SpentResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 1)
		{
			SpentResourceAmount = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			GainResourceType = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 3)
		{
			GainResourceAmount = *(int*)ptr;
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
