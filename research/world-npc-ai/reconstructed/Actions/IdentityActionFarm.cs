using System;
using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionFarm : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		Location location = character.GetLocation();
		MapBlockData block = DomainManager.Map.GetBlock(location);
		RecoverBlock(context, block);
		List<MapBlockData> obj = context.AdvanceMonthRelatedData.Blocks.Occupy();
		DomainManager.Map.GetRealNeighborBlocks(location.AreaId, location.BlockId, obj);
		foreach (MapBlockData item in obj)
		{
			RecoverBlock(context, item);
		}
		context.AdvanceMonthRelatedData.Blocks.Release(ref obj);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		lifeRecordCollection.AddIdentityActionChengZhen22(id, currDate, location);
	}

	private void RecoverBlock(DataContext context, MapBlockData blockData)
	{
		if (blockData.GetConfig().ResourceCollectionType < 0)
		{
			return;
		}
		for (sbyte b = 0; b < 6; b++)
		{
			short num = blockData.MaxResources[b];
			short num2 = blockData.CurrResources[b];
			if (num > 0)
			{
				blockData.CurrResources[b] = (short)Math.Clamp(num * 20 / 100 + num2, 0, num);
			}
		}
		DomainManager.Map.SetBlockData(context, blockData);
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
