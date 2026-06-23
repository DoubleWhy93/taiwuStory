using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class FindTreasureAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character character, CharacterActionData actionData)
	{
		return true;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		Location actualTargetLocation = actionData.GetActualTargetLocation();
		lifeRecordCollection.AddDecideToFindLostItem(id, currDate, location, actualTargetLocation);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		lifeRecordCollection.AddFinishFIndingLostItem(id, currDate, location);
	}

	public unsafe bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		sbyte grade = selfChar.GetOrganizationInfo().Grade;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		if (!location.IsValid())
		{
			return false;
		}
		MapBlockData block = DomainManager.Map.GetBlock(location);
		Personalities personalities = selfChar.GetPersonalities();
		sbyte luck = personalities.Items[5];
		int percentProb = block.CalcFindTreasureChance(luck);
		if (context.Random.CheckPercentProb(percentProb))
		{
			ItemKeyAndDate random = block.Items.Keys.GetRandom(context.Random);
			ItemKey itemKey = random.ItemKey;
			int amount = block.Items[random];
			DomainManager.Map.RemoveBlockItem(context, block, random);
			selfChar.AddInventoryItem(context, itemKey, amount);
			lifeRecordCollection.AddFindLostItemSucceed(id, currDate, location, itemKey.ItemType, itemKey.TemplateId);
			return ItemTemplateHelper.GetGrade(itemKey.ItemType, itemKey.TemplateId) >= grade;
		}
		lifeRecordCollection.AddFindLostItemFail(id, currDate, location);
		return false;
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
