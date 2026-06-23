using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Map;
using GameData.Domains.Taiwu.VillagerRole;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class VillagerRoleArrangementAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		VillagerRoleBase villagerRole = DomainManager.Extra.GetVillagerRole(selfChar.GetId());
		if (villagerRole == null || villagerRole.ArrangementTemplateId < 0)
		{
			return false;
		}
		if (villagerRole.WorkData == null)
		{
			return false;
		}
		Location location = villagerRole.WorkData.Location;
		Location actualTargetLocation = actionData.GetActualTargetLocation();
		if (location.BlockId >= 0 && !DomainManager.Map.CheckLocationsHasSameRoot(location, actualTargetLocation))
		{
			return false;
		}
		if (location.BlockId < 0 && location.AreaId != actualTargetLocation.AreaId)
		{
			return false;
		}
		return true;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		Location location = DomainManager.Extra.GetVillagerRole(selfChar.GetId()).WorkData.Location;
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddVillagerPrioritizedActions(id, currDate, location);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddVillagerPrioritizedActionsStop(id, currDate, location);
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		VillagerRoleBase villagerRole = DomainManager.Extra.GetVillagerRole(id);
		IVillagerRoleArrangementExecutor obj = (IVillagerRoleArrangementExecutor)villagerRole;
		obj.ExecuteArrangementAction(context);
		Location targetLocation = obj.SelectNextWorkLocation(context.Random, villagerRole.WorkData.Location);
		actionData.TargetLocation = targetLocation;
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
