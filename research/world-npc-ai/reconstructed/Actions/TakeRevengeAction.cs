using GameData.ActionPlanning.MonthlyAI;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.LifeRecord;
using GameData.Serializer;
using SerializableGameDataSourceGenerator;

namespace GameData.ActionPlanning.ActionImpl;

[AutoGenerateSerializableGameData(IsExtensible = true, NotForDisplayModule = true, NoCopyConstructors = true)]
public class TakeRevengeAction : ICharacterActionImpl, ISerializableGameData
{
	public static class FieldIds
	{
		public const ushort Count = 0;
	}

	public bool CheckValid(Character selfChar, CharacterActionData actionData)
	{
		return DomainManager.Character.IsCharacterAlive(actionData.TargetCharId);
	}

	public void OnStart(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		int id = selfChar.GetId();
		DomainManager.LifeRecord.GetLifeRecordCollection().AddDecideToRevenge(date: DomainManager.World.GetCurrDate(), location: selfChar.GetLocation(), selfCharId: id, charId: actionData.TargetCharId);
		if (DomainManager.Character.IsTaiwuPeople(id) || DomainManager.Character.IsTaiwuPeople(actionData.TargetCharId))
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddGoToRevenge(id, actionData.TargetCharId);
		}
		DomainManager.Character.AddOngoingVengeance(context, id, actionData.TargetCharId);
	}

	public void OnInterrupt(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar.GetId();
		lifeRecordCollection.AddFinishTakingRevenge(location: selfChar.GetLocation(), selfCharId: id, date: currDate, charId: actionData.TargetCharId);
		DomainManager.Character.FinishOngoingVengeance(context, id, actionData.TargetCharId);
	}

	public void OnCharacterDead(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		DomainManager.Character.FinishOngoingVengeance(context, selfChar.GetId(), actionData.TargetCharId);
	}

	public bool OnExecutePhase(DataContext context, Character selfChar, CharacterActionData actionData)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(actionData.TargetCharId);
		if (element_Objects.GetKidnapperId() >= 0)
		{
			return false;
		}
		switch (DomainManager.Character.SelectHarmfulActionType(context, selfChar, element_Objects))
		{
		case 0:
			DomainManager.Character.HandleAttackAction(context, selfChar, element_Objects);
			break;
		case 1:
			DomainManager.Character.HandlePoisonAction(context, selfChar, element_Objects, ItemKey.Invalid, -1);
			break;
		case 2:
			DomainManager.Character.HandlePlotHarmAction(context, selfChar, element_Objects, ItemKey.Invalid, -1);
			break;
		default:
			return false;
		}
		if (DomainManager.Character.IsCharacterAlive(actionData.TargetCharId))
		{
			return element_Objects.GetKidnapperId() == selfChar.GetId();
		}
		return true;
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
