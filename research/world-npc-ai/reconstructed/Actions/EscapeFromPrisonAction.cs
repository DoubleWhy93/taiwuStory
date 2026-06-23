using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Serializer;
using GameData.Utilities;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class EscapeFromPrisonAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		if (selfChar.GetOrganizationInfo().OrgTemplateId != 0)
		{
			return false;
		}
		if (DomainManager.Organization.GetFugitiveBountySect(selfChar.GetId()) < 0)
		{
			return false;
		}
		return true;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		short areaId = actionData.GetActualTargetLocation().AreaId;
		string name = DomainManager.Map.GetElement_Areas(selfChar.GetLocation().AreaId).GetConfig().Name;
		string name2 = DomainManager.Map.GetElement_Areas(areaId).GetConfig().Name;
		AdaptableLog.Info($"{selfChar} 开始畏罪潜逃: {name} => {name2}.");
		if (selfChar.GetLeaderId() >= 0)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		int id = selfChar.GetId();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = selfChar.GetLocation();
		sbyte fugitiveBountySect = DomainManager.Organization.GetFugitiveBountySect(selfChar.GetId());
		Sect obj = (Sect)DomainManager.Organization.GetSettlementByOrgTemplateId(fugitiveBountySect);
		short id2 = obj.GetId();
		SettlementBounty bounty = obj.Prison.GetBounty(id);
		Location location2 = new Location(areaId, -1);
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToEscapePunishment(id, currDate, location, bounty.PunishmentType, id2, location2);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		AdaptableLog.Info($"{selfChar} 结束了畏罪潜逃.");
		int id = selfChar.GetId();
		Location location = selfChar.GetLocation();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddFinishEscapePunishment(id, currDate, location);
		sbyte idealSect = selfChar.GetIdealSect();
		if (idealSect >= 0 && idealSect != DomainManager.Organization.GetFugitiveBountySect(id))
		{
			selfChar.AddGoal(context, 261, idealSect);
		}
	}

	public void PreExecute(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		AdaptableLog.Info($"{selfChar} 到达目的地: {DomainManager.Map.GetElement_Areas(selfChar.GetValidLocation().AreaId).GetConfig().Name}");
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
