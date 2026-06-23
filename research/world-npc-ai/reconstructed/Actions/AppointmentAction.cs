using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Relation;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class AppointmentAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public int PhaseCount => 1;

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int targetCharId = actionData.TargetCharId;
		if (!DomainManager.Character.IsCharacterAlive(targetCharId))
		{
			return false;
		}
		if (DomainManager.Taiwu.TryGetElement_Appointments(id, out var value) && !value.Equals(actionData.GetActualTargetLocation()))
		{
			return false;
		}
		return FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(selfChar.GetId(), targetCharId)) >= 2;
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		int leaderId = selfChar.GetLeaderId();
		if (leaderId >= 0 && leaderId != id)
		{
			DomainManager.Character.LeaveGroup(context, selfChar);
		}
		DomainManager.Taiwu.RemoveAppointment(context, id);
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location actualTargetLocation = actionData.GetActualTargetLocation();
		lifeRecordCollection.AddDecideToFullfillAppointment(id, currDate, actualTargetLocation);
		DomainManager.World.GetMonthlyNotificationCollection().AddGoToAppointment(id, actualTargetLocation);
	}

	public void OnTraveling(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		if (!DomainManager.Character.TryGetElement_CrossAreaMoveInfos(selfChar.GetId(), out var value))
		{
			return;
		}
		int num = 0;
		foreach (short cost in value.Route.CostList)
		{
			num += cost;
		}
		int num2 = num - value.CostedDays;
		DomainManager.World.GetMonthlyNotificationCollection().AddGoingToAppointment(selfChar.GetId(), (num2 + 29) / 30, actionData.GetActualTargetLocation());
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar.GetId();
		int targetCharId = actionData.TargetCharId;
		Location actualTargetLocation = actionData.GetActualTargetLocation();
		lifeRecordCollection.AddCanNoLongerFullFillAppointment(id, currDate, actualTargetLocation);
		if (DomainManager.Character.IsCharacterAlive(targetCharId))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddAppointmentCancelled(id, actualTargetLocation, targetCharId);
			DomainManager.World.GetMonthlyEventCollection().AddAppointmentCancelled(id, actualTargetLocation);
		}
	}

	public void PreExecute(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		DomainManager.LifeRecord.GetLifeRecordCollection().AddWaitForAppointment(date: DomainManager.World.GetCurrDate(), selfCharId: selfChar.GetId(), location: actionData.GetActualTargetLocation(), charId: actionData.TargetCharId);
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		int id = selfChar.GetId();
		Location actualTargetLocation = actionData.GetActualTargetLocation();
		monthlyNotificationCollection.AddWaitingForAppointment(id, actualTargetLocation, actionData.TargetCharId);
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
