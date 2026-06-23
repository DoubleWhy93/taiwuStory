using System;
using System.Collections.Generic;
using GameData.Common;
using GameData.Common.WorkerThread;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.GameDataBridge;
using GameData.Utilities;

namespace GameData.Domains.Character.Ai.ParallelAdvanceMonth;

public class ParallelActionManager
{
	private const int MonitorIntervalOfAdvancingMonth = 100;

	private static ICharacterParallelAction _currAction;

	private static ICharacterParallelActionWithTarget _currActionWithTarget;

	public static void Execute(DataMonitorManager monitor, ICharacterParallelAction action)
	{
		if (action.IsEnabled)
		{
			_currAction = action;
			WorkerThreadManager.Run(OfflineExecuteCurrentAction, action.BeginAreaId, action.EndAreaId, monitor, 100);
			_currAction = null;
		}
	}

	public static void Execute(DataMonitorManager monitor, ICharacterParallelActionWithTarget action)
	{
		if (action.IsEnabled)
		{
			_currActionWithTarget = action;
			WorkerThreadManager.Run(OfflineExecuteCurrentActionWithTarget, action.BeginAreaId, action.EndAreaId, monitor, 100);
			_currActionWithTarget = null;
		}
	}

	private static void OfflineExecuteCurrentAction(DataContext context, int areaId)
	{
		OfflineExecuteCharacterActionsInArea(context, areaId, _currAction);
	}

	private static void OfflineExecuteCurrentActionWithTarget(DataContext context, int areaId)
	{
		OfflineExecuteCharacterActionsInArea(context, areaId, _currActionWithTarget);
	}

	private static void OfflineExecuteCharacterActionsInArea(DataContext context, int areaId, ICharacterParallelActionWithTarget action)
	{
		if (areaId < 0 || areaId >= 141)
		{
			throw new Exception($"Invalid area id for character parallel action with target: {areaId}");
		}
		Location location = (DomainManager.Adventure.GetAdventureTaiwu().InAdventure ? Location.Invalid : DomainManager.Taiwu.GetTaiwu().GetLocation());
		HashSet<int> obj = context.AdvanceMonthRelatedData.BlockCharSet.Occupy();
		Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks((short)areaId);
		int i = 0;
		for (int length = areaBlocks.Length; i < length; i++)
		{
			MapBlockData mapBlockData = areaBlocks[i];
			HashSet<int> characterSet = mapBlockData.CharacterSet;
			obj.Clear();
			if (characterSet != null)
			{
				CharacterDomain.UnionWithInteractableCharacters(obj, characterSet);
			}
			if (location.AreaId == mapBlockData.AreaId && location.BlockId == mapBlockData.BlockId)
			{
				HashSet<int> collection = DomainManager.Taiwu.GetGroupCharIds().GetCollection();
				CharacterDomain.UnionWithInteractableCharacters(obj, collection);
				foreach (int item in collection)
				{
					Character element_Objects = DomainManager.Character.GetElement_Objects(item);
					if (!element_Objects.IsTaiwu())
					{
						action.Execute(context, element_Objects, obj);
					}
				}
			}
			if (characterSet == null)
			{
				continue;
			}
			foreach (int item2 in characterSet)
			{
				Character element_Objects2 = DomainManager.Character.GetElement_Objects(item2);
				action.Execute(context, element_Objects2, obj);
			}
		}
		context.AdvanceMonthRelatedData.BlockCharSet.Release(ref obj);
	}

	private static void OfflineExecuteCharacterActionsInArea(DataContext context, int areaId, ICharacterParallelAction action)
	{
		if (areaId < 0)
		{
			switch (areaId)
			{
			case -1:
				OfflineExecuteCharacterActionsInArea_TaiwuGroup(context, action);
				break;
			case -2:
				OfflineExecuteCharacterActionsInArea_HiddenCharacters(context, action);
				break;
			default:
				throw new Exception($"Invalid area id for character parallel action: {areaId}");
			}
			return;
		}
		Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks((short)areaId);
		int i = 0;
		for (int length = areaBlocks.Length; i < length; i++)
		{
			HashSet<int> characterSet = areaBlocks[i].CharacterSet;
			if (characterSet == null)
			{
				continue;
			}
			foreach (int item in characterSet)
			{
				Character element_Objects = DomainManager.Character.GetElement_Objects(item);
				action.Execute(context, element_Objects);
			}
		}
	}

	private static void OfflineExecuteCharacterActionsInArea_TaiwuGroup(DataContext context, ICharacterParallelAction action)
	{
		HashSet<int> collection = DomainManager.Taiwu.GetGroupCharIds().GetCollection();
		foreach (int item in collection)
		{
			Character element_Objects = DomainManager.Character.GetElement_Objects(item);
			if (item != DomainManager.Taiwu.GetTaiwuCharId())
			{
				action.TaiwuGroupExecute(context, element_Objects);
			}
			else
			{
				action.TaiwuExecute(context, element_Objects);
			}
		}
		Dictionary<int, GearMate>.KeyCollection allGearMateId = DomainManager.Extra.GetAllGearMateId();
		foreach (int item2 in allGearMateId)
		{
			Character element_Objects2 = DomainManager.Character.GetElement_Objects(item2);
			action.GearMateExecute(context, element_Objects2);
		}
	}

	private static void OfflineExecuteCharacterActionsInArea_HiddenCharacters(DataContext context, ICharacterParallelAction action)
	{
		List<int> list = new List<int>();
		DomainManager.Character.GetCrossAreaTravelingCharacterIds(list);
		foreach (int item in list)
		{
			if (!DomainManager.Character.TryGetElement_Objects(item, out var element))
			{
				continue;
			}
			if (element.GetLeaderId() == item)
			{
				OfflineExecuteCharacterActionsInArea_HiddenGroupChars(context, item, action);
			}
			if (!element.IsActiveExternalRelationState(188uL))
			{
				action.HiddenExecute(context, element);
				if (element.IsActiveExternalRelationState(2uL))
				{
					OfflineExecuteCharacterActionsInArea_KidnappedChars(context, item, action);
				}
			}
		}
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		HashSet<int> hashSet = new HashSet<int>();
		DomainManager.Adventure.CollectAllCharactersInAdventure(hashSet);
		foreach (int item2 in hashSet)
		{
			if (!DomainManager.Character.TryGetElement_Objects(item2, out var element2) || !element2.IsActiveExternalRelationState(188uL) || element2.GetKidnapperId() >= 0 || element2.GetLeaderId() == taiwuCharId)
			{
				continue;
			}
			Location location = element2.GetLocation();
			if (location.IsValid())
			{
				MapBlockData block = DomainManager.Map.GetBlock(location);
				if ((block.CharacterSet != null && block.CharacterSet.Contains(item2)) || (block.InfectedCharacterSet != null && block.InfectedCharacterSet.Contains(item2)))
				{
					continue;
				}
			}
			action.HiddenExecute(context, element2);
			if (element2.IsActiveExternalRelationState(2uL))
			{
				OfflineExecuteCharacterActionsInArea_KidnappedChars(context, item2, action);
			}
		}
		for (sbyte b = 0; b < 15; b++)
		{
			sbyte largeSectTemplateId = OrganizationDomain.GetLargeSectTemplateId(b);
			Sect sect = (Sect)DomainManager.Organization.GetSettlementByOrgTemplateId(largeSectTemplateId);
			for (int num = sect.Prison.Prisoners.Count - 1; num >= 0; num--)
			{
				SettlementPrisoner settlementPrisoner = sect.Prison.Prisoners[num];
				if (DomainManager.Character.TryGetElement_Objects(settlementPrisoner.CharId, out var element3))
				{
					action.PrisonerExecute(context, element3);
				}
			}
		}
	}

	private static void OfflineExecuteCharacterActionsInArea_HiddenGroupChars(DataContext context, int charId, ICharacterParallelAction action)
	{
		Tester.Assert(!DomainManager.Character.GetElement_Objects(charId).GetLocation().IsValid());
		HashSet<int> collection = DomainManager.Character.GetGroup(charId).GetCollection();
		foreach (int item in collection)
		{
			if (item == charId)
			{
				continue;
			}
			Character element_Objects = DomainManager.Character.GetElement_Objects(item);
			if (!element_Objects.IsActiveExternalRelationState(188uL))
			{
				action.HiddenExecute(context, element_Objects);
				if (element_Objects.IsActiveExternalRelationState(2uL))
				{
					OfflineExecuteCharacterActionsInArea_KidnappedChars(context, item, action);
				}
			}
		}
	}

	private static void OfflineExecuteCharacterActionsInArea_KidnappedChars(DataContext context, int kidnapperCharId, ICharacterParallelAction action)
	{
		List<KidnappedCharacter> collection = DomainManager.Character.GetKidnappedCharacters(kidnapperCharId).GetCollection();
		int i = 0;
		for (int count = collection.Count; i < count; i++)
		{
			int charId = collection[i].CharId;
			Character element_Objects = DomainManager.Character.GetElement_Objects(charId);
			action.KidnappedExecute(context, element_Objects);
		}
	}
}
