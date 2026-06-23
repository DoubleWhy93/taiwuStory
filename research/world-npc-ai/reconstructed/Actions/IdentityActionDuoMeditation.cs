using System.Collections.Generic;
using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Relation;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class IdentityActionDuoMeditation : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	private const int FavorabilityChange = 3000;

	public void PostExecute(DataContext context, Character character, CharacterActionData actionData)
	{
		int id = character.GetId();
		int targetCharId = actionData.TargetCharId;
		Location location = character.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		lifeRecordCollection.AddIdentityActionXuanNv3(id, currDate, targetCharId, location);
		MapBlockData block = DomainManager.Map.GetBlock(location);
		List<int> obj = context.AdvanceMonthRelatedData.CharIdList.Occupy();
		HashSet<int> characterSet = block.CharacterSet;
		if (characterSet != null && characterSet.Count > 0)
		{
			foreach (int item in block.CharacterSet)
			{
				Character element_Objects = DomainManager.Character.GetElement_Objects(item);
				if (element_Objects.GetOrganizationInfo().SettlementId == character.GetOrganizationInfo().SettlementId && item != targetCharId && element_Objects.IsInteractableAsIntelligentCharacter() && DomainManager.Character.TryGetRelation(item, id, out var relation) && FavorabilityType.GetFavorabilityType(relation.Favorability) != 1)
				{
					obj.Add(item);
				}
			}
		}
		int randomOrDefault = obj.GetRandomOrDefault(context.Random, -1);
		context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
		if (randomOrDefault >= 0)
		{
			Character element_Objects2 = DomainManager.Character.GetElement_Objects(randomOrDefault);
			sbyte favorabilityType = DomainManager.Character.GetFavorabilityType(randomOrDefault, id);
			DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, element_Objects2, character, (favorabilityType > 1) ? (-3000) : 3000);
			lifeRecordCollection.AddIdentityActionXuanNv3Audience(randomOrDefault, currDate, id, location, targetCharId);
		}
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
