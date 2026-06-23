using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GameData.Common;
using GameData.Domains.Character;
using GameData.Domains.Character.Mission;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(IsExtensible = true, NoCopyConstructors = true, NotForDisplayModule = true)]
public class ActionPlanningData : ISerializableGameData
{
	public enum ECurrentGoalType
	{
		Primary,
		Secondary
	}

	private static class FieldIds
	{
		public const ushort Goals = 0;

		public const ushort Missions = 1;

		public const ushort InterruptedActions = 2;

		public const ushort PrimaryGoalActionPoint = 3;

		public const ushort SecondaryGoalActionPoint = 4;

		public const ushort ActionOffCooldownDates = 5;

		public const ushort Count = 6;

		public static readonly string[] FieldId2FieldName = new string[6] { "Goals", "Missions", "InterruptedActions", "PrimaryGoalActionPoint", "SecondaryGoalActionPoint", "ActionOffCooldownDates" };
	}

	[CompilerGenerated]
	private sealed class <GetAllGoals>d__18 : IEnumerable<CharacterGoalData>, IEnumerable, IEnumerator<CharacterGoalData>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private CharacterGoalData <>2__current;

		private int <>l__initialThreadId;

		public ActionPlanningData <>4__this;

		private List<CharacterGoalData>.Enumerator <>s__1;

		private CharacterGoalData <goal>5__2;

		private CharacterMissionData[] <>s__3;

		private int <>s__4;

		private CharacterMissionData <mission>5__5;

		private List<CharacterGoalData>.Enumerator <>s__6;

		private CharacterGoalData <goal>5__7;

		CharacterGoalData IEnumerator<CharacterGoalData>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <GetAllGoals>d__18(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (<>1__state)
			{
			case -3:
			case 1:
				try
				{
				}
				finally
				{
					<>m__Finally1();
				}
				break;
			case -4:
			case 2:
				try
				{
				}
				finally
				{
					<>m__Finally2();
				}
				break;
			}
			<>s__1 = default(List<CharacterGoalData>.Enumerator);
			<goal>5__2 = null;
			<>s__3 = null;
			<mission>5__5 = null;
			<>s__6 = default(List<CharacterGoalData>.Enumerator);
			<goal>5__7 = null;
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
				{
					<>1__state = -1;
					List<CharacterGoalData> goals = <>4__this.Goals;
					if (goals != null && goals.Count > 0)
					{
						<>s__1 = <>4__this.Goals.GetEnumerator();
						<>1__state = -3;
						goto IL_00ad;
					}
					goto IL_00cd;
				}
				case 1:
					<>1__state = -3;
					<goal>5__2 = null;
					goto IL_00ad;
				case 2:
					{
						<>1__state = -4;
						<goal>5__7 = null;
						goto IL_016b;
					}
					IL_01a1:
					if (<>s__4 < <>s__3.Length)
					{
						<mission>5__5 = <>s__3[<>s__4];
						if (<mission>5__5 == null)
						{
							goto IL_0193;
						}
						<>s__6 = <mission>5__5.Goals.GetEnumerator();
						<>1__state = -4;
						goto IL_016b;
					}
					<>s__3 = null;
					return false;
					IL_016b:
					if (<>s__6.MoveNext())
					{
						<goal>5__7 = <>s__6.Current;
						<>2__current = <goal>5__7;
						<>1__state = 2;
						return true;
					}
					<>m__Finally2();
					<>s__6 = default(List<CharacterGoalData>.Enumerator);
					<mission>5__5 = null;
					goto IL_0193;
					IL_00ad:
					if (<>s__1.MoveNext())
					{
						<goal>5__2 = <>s__1.Current;
						<>2__current = <goal>5__2;
						<>1__state = 1;
						return true;
					}
					<>m__Finally1();
					<>s__1 = default(List<CharacterGoalData>.Enumerator);
					goto IL_00cd;
					IL_0193:
					<>s__4++;
					goto IL_01a1;
					IL_00cd:
					<>s__3 = <>4__this.Missions;
					<>s__4 = 0;
					goto IL_01a1;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void <>m__Finally1()
		{
			<>1__state = -1;
			((IDisposable)<>s__1).Dispose();
		}

		private void <>m__Finally2()
		{
			<>1__state = -1;
			((IDisposable)<>s__6).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<CharacterGoalData> IEnumerable<CharacterGoalData>.GetEnumerator()
		{
			<GetAllGoals>d__18 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetAllGoals>d__18(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<CharacterGoalData>)this).GetEnumerator();
		}
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public List<CharacterGoalData> Goals;

	[SerializableGameDataField(FieldIndex = 1, SubDataMaxCount = int.MaxValue)]
	public CharacterMissionData[] Missions = new CharacterMissionData[4];

	[SerializableGameDataField(FieldIndex = 2)]
	public List<CharacterActionData> InterruptedActions;

	[SerializableGameDataField(FieldIndex = 3)]
	public int PrimaryGoalActionPoint;

	[SerializableGameDataField(FieldIndex = 4)]
	public int SecondaryGoalActionPoint;

	[SerializableGameDataField(FieldIndex = 5)]
	private Dictionary<int, int> _actionOffCooldownDates;

	private const int PrimaryGoalActionPointPerMonth = 60;

	private const int SecondaryGoalActionPointPerMonth = 60;

	private CharacterGoalData _primaryGoal;

	private CharacterGoalData _secondaryGoal;

	public CharacterGoalData PrimaryGoal => GetCurrentGoal(ECurrentGoalType.Primary);

	public CharacterActionData PrimaryGoalAction => GetCurrentAction(ECurrentGoalType.Primary);

	public CharacterGoalData GetCurrentGoal(ECurrentGoalType goalType)
	{
		switch (goalType)
		{
		case ECurrentGoalType.Primary:
		{
			CharacterGoalData secondaryGoal = _primaryGoal;
			if (secondaryGoal != null && secondaryGoal.State == CharacterGoalData.EGoalState.Primary)
			{
				return _primaryGoal;
			}
			_primaryGoal = null;
			foreach (CharacterGoalData allGoal in GetAllGoals())
			{
				if (allGoal.State != CharacterGoalData.EGoalState.Primary)
				{
					continue;
				}
				_primaryGoal = allGoal;
				break;
			}
			return _primaryGoal;
		}
		case ECurrentGoalType.Secondary:
		{
			CharacterGoalData secondaryGoal = _secondaryGoal;
			if (secondaryGoal != null && secondaryGoal.State == CharacterGoalData.EGoalState.Secondary)
			{
				return _secondaryGoal;
			}
			_secondaryGoal = null;
			foreach (CharacterGoalData allGoal2 in GetAllGoals())
			{
				if (allGoal2.State != CharacterGoalData.EGoalState.Secondary)
				{
					continue;
				}
				_secondaryGoal = allGoal2;
				break;
			}
			return _secondaryGoal;
		}
		default:
			throw new ArgumentOutOfRangeException("goalType", goalType, null);
		}
	}

	public CharacterActionData GetCurrentAction(ECurrentGoalType goalType)
	{
		return GetCurrentGoal(goalType)?.CurrentAction;
	}

	public void SetCurrentAction(ECurrentGoalType goalType, CharacterActionData action)
	{
		CharacterGoalData currentGoal = GetCurrentGoal(goalType);
		if (currentGoal.CurrentAction != action)
		{
			SetGoalActionInterrupted(currentGoal);
		}
		currentGoal.CurrentAction = action;
	}

	[IteratorStateMachine(typeof(<GetAllGoals>d__18))]
	public IEnumerable<CharacterGoalData> GetAllGoals()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetAllGoals>d__18(-2)
		{
			<>4__this = this
		};
	}

	public void InitCharacter(Character character)
	{
		List<CharacterActionData> interruptedActions = InterruptedActions;
		if (interruptedActions != null && interruptedActions.Count > 0)
		{
			foreach (CharacterActionData interruptedAction in InterruptedActions)
			{
				interruptedAction.Character = character;
			}
		}
		foreach (CharacterGoalData allGoal in GetAllGoals())
		{
			if (allGoal.CurrentAction != null)
			{
				allGoal.CurrentAction.Character = character;
			}
		}
	}

	public void UpdateActionPoints(ECurrentGoalType goalType)
	{
		switch (goalType)
		{
		case ECurrentGoalType.Primary:
			PrimaryGoalActionPoint = Math.Min(PrimaryGoalActionPoint + 60, 60);
			break;
		case ECurrentGoalType.Secondary:
			SecondaryGoalActionPoint = Math.Min(SecondaryGoalActionPoint + 60, 60);
			break;
		}
	}

	public bool TryStartAction(ECurrentGoalType goalType, CharacterActionData action)
	{
		if (action.HasStarted)
		{
			return false;
		}
		int actionPointCost = action.Template.ActionPointCost;
		switch (goalType)
		{
		case ECurrentGoalType.Primary:
			if (actionPointCost > PrimaryGoalActionPoint)
			{
				return false;
			}
			PrimaryGoalActionPoint -= actionPointCost;
			break;
		case ECurrentGoalType.Secondary:
			if (actionPointCost > SecondaryGoalActionPoint)
			{
				return false;
			}
			SecondaryGoalActionPoint -= actionPointCost;
			break;
		}
		action.State = CharacterActionData.EActionState.Started;
		return true;
	}

	public bool UpdateActionCooldowns(int currDate)
	{
		if (_actionOffCooldownDates == null)
		{
			return false;
		}
		List<int> list = null;
		foreach (KeyValuePair<int, int> actionOffCooldownDate in _actionOffCooldownDates)
		{
			if (actionOffCooldownDate.Value < currDate)
			{
				if (list == null)
				{
					list = ObjectPool<List<int>>.Instance.Get();
					list.Clear();
				}
				list.Add(actionOffCooldownDate.Key);
			}
		}
		if (list == null)
		{
			return false;
		}
		foreach (int item in list)
		{
			_actionOffCooldownDates.Remove(item);
		}
		ObjectPool<List<int>>.Instance.Return(list);
		return true;
	}

	public void SetActionCooldown(CharacterActionData action, int currDate)
	{
		int cooldown = action.Template.Cooldown;
		if (cooldown > 0)
		{
			if (_actionOffCooldownDates == null)
			{
				_actionOffCooldownDates = new Dictionary<int, int>();
			}
			_actionOffCooldownDates[action.ActionTemplateId] = currDate + cooldown;
		}
	}

	public bool IsActionInCooldown(int actionTemplateId)
	{
		return _actionOffCooldownDates?.ContainsKey(actionTemplateId) ?? false;
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 10;
		if (Goals != null)
		{
			num += 2;
			int count = Goals.Count;
			for (int i = 0; i < count; i++)
			{
				CharacterGoalData characterGoalData = Goals[i];
				num = ((characterGoalData == null) ? (num + 2) : (num + (2 + characterGoalData.GetSerializedSize())));
			}
		}
		else
		{
			num += 2;
		}
		if (Missions != null)
		{
			num += 2;
			int num2 = Missions.Length;
			for (int j = 0; j < num2; j++)
			{
				CharacterMissionData characterMissionData = Missions[j];
				num = ((characterMissionData == null) ? (num + 4) : (num + (4 + characterMissionData.GetSerializedSize())));
			}
		}
		else
		{
			num += 2;
		}
		if (InterruptedActions != null)
		{
			num += 2;
			int count2 = InterruptedActions.Count;
			for (int k = 0; k < count2; k++)
			{
				CharacterActionData characterActionData = InterruptedActions[k];
				num = ((characterActionData == null) ? (num + 2) : (num + (2 + characterActionData.GetSerializedSize())));
			}
		}
		else
		{
			num += 2;
		}
		num += SerializationHelper.DictionaryOfBasicTypePair.GetSerializedSize(_actionOffCooldownDates);
		return (num <= 4) ? num : ((num + 3) / 4 * 4);
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 6;
		ptr += 2;
		if (Goals != null)
		{
			int count = Goals.Count;
			Tester.Assert(count <= 65535);
			*(ushort*)ptr = (ushort)count;
			ptr += 2;
			for (int i = 0; i < count; i++)
			{
				CharacterGoalData characterGoalData = Goals[i];
				if (characterGoalData != null)
				{
					byte* ptr2 = ptr;
					ptr += 2;
					int num = characterGoalData.Serialize(ptr);
					ptr += num;
					Tester.Assert(num <= 65535);
					*(ushort*)ptr2 = (ushort)num;
				}
				else
				{
					*(short*)ptr = 0;
					ptr += 2;
				}
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (Missions != null)
		{
			int num2 = Missions.Length;
			Tester.Assert(num2 <= 65535);
			*(ushort*)ptr = (ushort)num2;
			ptr += 2;
			for (int j = 0; j < num2; j++)
			{
				CharacterMissionData characterMissionData = Missions[j];
				if (characterMissionData != null)
				{
					byte* ptr3 = ptr;
					ptr += 4;
					int num3 = characterMissionData.Serialize(ptr);
					ptr += num3;
					Tester.Assert(num3 <= int.MaxValue);
					*(int*)ptr3 = num3;
				}
				else
				{
					*(int*)ptr = 0;
					ptr += 4;
				}
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (InterruptedActions != null)
		{
			int count2 = InterruptedActions.Count;
			Tester.Assert(count2 <= 65535);
			*(ushort*)ptr = (ushort)count2;
			ptr += 2;
			for (int k = 0; k < count2; k++)
			{
				CharacterActionData characterActionData = InterruptedActions[k];
				if (characterActionData != null)
				{
					byte* ptr4 = ptr;
					ptr += 2;
					int num4 = characterActionData.Serialize(ptr);
					ptr += num4;
					Tester.Assert(num4 <= 65535);
					*(ushort*)ptr4 = (ushort)num4;
				}
				else
				{
					*(short*)ptr = 0;
					ptr += 2;
				}
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		*(int*)ptr = PrimaryGoalActionPoint;
		ptr += 4;
		*(int*)ptr = SecondaryGoalActionPoint;
		ptr += 4;
		ptr += SerializationHelper.DictionaryOfBasicTypePair.Serialize(ptr, ref _actionOffCooldownDates);
		int num5 = (int)(ptr - pData);
		return (num5 <= 4) ? num5 : ((num5 + 3) / 4 * 4);
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ushort num2 = *(ushort*)ptr;
			ptr += 2;
			if (num2 > 0)
			{
				if (Goals == null)
				{
					Goals = new List<CharacterGoalData>(num2);
				}
				else
				{
					Goals.Clear();
				}
				for (int i = 0; i < num2; i++)
				{
					ushort num3 = *(ushort*)ptr;
					ptr += 2;
					if (num3 > 0)
					{
						CharacterGoalData characterGoalData = new CharacterGoalData();
						ptr += characterGoalData.Deserialize(ptr);
						Goals.Add(characterGoalData);
					}
					else
					{
						Goals.Add(null);
					}
				}
			}
			else
			{
				Goals?.Clear();
			}
		}
		if (num > 1)
		{
			ushort num4 = *(ushort*)ptr;
			ptr += 2;
			if (num4 > 0)
			{
				if (Missions == null || Missions.Length != num4)
				{
					Missions = new CharacterMissionData[num4];
				}
				for (int j = 0; j < num4; j++)
				{
					int num5 = *(int*)ptr;
					ptr += 4;
					if (num5 > 0)
					{
						CharacterMissionData characterMissionData = Missions[j] ?? new CharacterMissionData();
						ptr += characterMissionData.Deserialize(ptr);
						Missions[j] = characterMissionData;
					}
					else
					{
						Missions[j] = null;
					}
				}
			}
			else
			{
				Missions = null;
			}
		}
		if (num > 2)
		{
			ushort num6 = *(ushort*)ptr;
			ptr += 2;
			if (num6 > 0)
			{
				if (InterruptedActions == null)
				{
					InterruptedActions = new List<CharacterActionData>(num6);
				}
				else
				{
					InterruptedActions.Clear();
				}
				for (int k = 0; k < num6; k++)
				{
					ushort num7 = *(ushort*)ptr;
					ptr += 2;
					if (num7 > 0)
					{
						CharacterActionData characterActionData = new CharacterActionData();
						ptr += characterActionData.Deserialize(ptr);
						InterruptedActions.Add(characterActionData);
					}
					else
					{
						InterruptedActions.Add(null);
					}
				}
			}
			else
			{
				InterruptedActions?.Clear();
			}
		}
		if (num > 3)
		{
			PrimaryGoalActionPoint = *(int*)ptr;
			ptr += 4;
		}
		if (num > 4)
		{
			SecondaryGoalActionPoint = *(int*)ptr;
			ptr += 4;
		}
		if (num > 5)
		{
			ptr += SerializationHelper.DictionaryOfBasicTypePair.Deserialize(ptr, ref _actionOffCooldownDates);
		}
		int num8 = (int)(ptr - pData);
		return (num8 <= 4) ? num8 : ((num8 + 3) / 4 * 4);
	}

	public CharacterGoalData RemoveGoal(int templateId)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		for (int num = Goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = Goals[num];
			if (characterGoalData.GoalTemplateId == templateId)
			{
				SetGoalActionInterrupted(characterGoalData);
				Goals.RemoveAt(num);
				return characterGoalData;
			}
		}
		return null;
	}

	public CharacterGoalData RemoveGoal(int templateId, PlanningContextArg arg0)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		for (int num = Goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = Goals[num];
			if (characterGoalData.Match(templateId, arg0))
			{
				SetGoalActionInterrupted(characterGoalData);
				Goals.RemoveAt(num);
				return characterGoalData;
			}
		}
		return null;
	}

	public CharacterGoalData RemoveGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		for (int num = Goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = Goals[num];
			if (characterGoalData.Match(templateId, arg0, arg1))
			{
				SetGoalActionInterrupted(characterGoalData);
				Goals.RemoveAt(num);
				return characterGoalData;
			}
		}
		return null;
	}

	public CharacterGoalData RemoveGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		for (int num = Goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = Goals[num];
			if (characterGoalData.Match(templateId, arg0, arg1, arg2))
			{
				SetGoalActionInterrupted(characterGoalData);
				Goals.RemoveAt(num);
				return characterGoalData;
			}
		}
		return null;
	}

	public CharacterGoalData GetGoal(int templateId)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		foreach (CharacterGoalData goal in Goals)
		{
			if (goal.GoalTemplateId == templateId)
			{
				return goal;
			}
		}
		return null;
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		foreach (CharacterGoalData goal in Goals)
		{
			if (goal.Match(templateId, arg0))
			{
				return goal;
			}
		}
		return null;
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		foreach (CharacterGoalData goal in Goals)
		{
			if (goal.Match(templateId, arg0, arg1))
			{
				return goal;
			}
		}
		return null;
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		List<CharacterGoalData> goals = Goals;
		if (goals == null || goals.Count <= 0)
		{
			return null;
		}
		foreach (CharacterGoalData goal in Goals)
		{
			if (goal.Match(templateId, arg0, arg1, arg2))
			{
				return goal;
			}
		}
		return null;
	}

	public CharacterGoalData AddGoal(int templateId, int currDate)
	{
		if (!CharacterActionPlanner.Instance.GetGoalNode(templateId).Reachable)
		{
			return null;
		}
		if (Goals == null)
		{
			Goals = new List<CharacterGoalData>();
		}
		else
		{
			for (int num = Goals.Count - 1; num >= 0; num--)
			{
				CharacterGoalData characterGoalData = Goals[num];
				if (characterGoalData.GoalTemplateId == templateId)
				{
					return null;
				}
			}
		}
		CharacterGoalData characterGoalData2 = new CharacterGoalData(templateId, currDate);
		if (!characterGoalData2.CheckParameters())
		{
			return null;
		}
		Goals.Add(characterGoalData2);
		return characterGoalData2;
	}

	public CharacterGoalData AddGoal(int templateId, int currDate, PlanningContextArg arg0)
	{
		if (!CharacterActionPlanner.Instance.GetGoalNode(templateId).Reachable)
		{
			return null;
		}
		if (Goals == null)
		{
			Goals = new List<CharacterGoalData>();
		}
		else
		{
			for (int num = Goals.Count - 1; num >= 0; num--)
			{
				CharacterGoalData characterGoalData = Goals[num];
				if (characterGoalData.GoalTemplateId == templateId && (characterGoalData.Template.Overwrite || characterGoalData.Match(templateId, arg0)))
				{
					return null;
				}
			}
		}
		CharacterGoalData characterGoalData2 = new CharacterGoalData(templateId, currDate, arg0);
		if (!characterGoalData2.CheckParameters())
		{
			return null;
		}
		Goals.Add(characterGoalData2);
		return characterGoalData2;
	}

	public CharacterGoalData AddGoal(int templateId, int currDate, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		if (!CharacterActionPlanner.Instance.GetGoalNode(templateId).Reachable)
		{
			return null;
		}
		if (Goals == null)
		{
			Goals = new List<CharacterGoalData>();
		}
		else
		{
			for (int num = Goals.Count - 1; num >= 0; num--)
			{
				CharacterGoalData characterGoalData = Goals[num];
				if (characterGoalData.GoalTemplateId == templateId && (characterGoalData.Template.Overwrite || characterGoalData.Match(templateId, arg0, arg1)))
				{
					return null;
				}
			}
		}
		CharacterGoalData characterGoalData2 = new CharacterGoalData(templateId, currDate, arg0, arg1);
		if (!characterGoalData2.CheckParameters())
		{
			return null;
		}
		Goals.Add(characterGoalData2);
		return characterGoalData2;
	}

	public CharacterGoalData AddGoal(int templateId, int currDate, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		if (!CharacterActionPlanner.Instance.GetGoalNode(templateId).Reachable)
		{
			return null;
		}
		if (Goals == null)
		{
			Goals = new List<CharacterGoalData>();
		}
		else
		{
			for (int num = Goals.Count - 1; num >= 0; num--)
			{
				CharacterGoalData characterGoalData = Goals[num];
				if (characterGoalData.GoalTemplateId == templateId && (characterGoalData.Template.Overwrite || characterGoalData.Match(templateId, arg0, arg1, arg2)))
				{
					return null;
				}
			}
		}
		CharacterGoalData characterGoalData2 = new CharacterGoalData(templateId, currDate, arg0, arg1, arg2);
		if (!characterGoalData2.CheckParameters())
		{
			return null;
		}
		Goals.Add(characterGoalData2);
		return characterGoalData2;
	}

	public void SetGoalAchieved(CharacterGoalData goalData, int date)
	{
		SetGoalActionInterrupted(goalData);
		goalData.SetAchieved(date);
		Goals?.Remove(goalData);
	}

	public void SetGoalReplaced(CharacterGoalData goalData, int date)
	{
		SetGoalActionInterrupted(goalData);
		goalData.SetReplaced(date);
	}

	private void SetGoalActionInterrupted(CharacterGoalData goalData)
	{
		if (goalData.CurrentAction == null)
		{
			return;
		}
		CharacterActionData currentAction = goalData.CurrentAction;
		goalData.CurrentAction = null;
		if (currentAction.InProgress)
		{
			if (InterruptedActions == null)
			{
				InterruptedActions = new List<CharacterActionData>();
			}
			InterruptedActions.Add(currentAction);
		}
	}

	public bool ResetUnreachableGoals()
	{
		bool result = false;
		foreach (CharacterGoalData allGoal in GetAllGoals())
		{
			if (allGoal.Unreachable)
			{
				allGoal.Unreachable = false;
				result = true;
			}
		}
		return result;
	}

	public bool UpdateCurrentGoalsByPriority(Character character, int currDate)
	{
		CharacterGoalData characterGoalData = null;
		CharacterGoalData characterGoalData2 = null;
		int num = int.MinValue;
		int num2 = int.MinValue;
		foreach (CharacterGoalData allGoal in GetAllGoals())
		{
			if (!allGoal.Unreachable && allGoal.State != CharacterGoalData.EGoalState.Achieved)
			{
				int priority = allGoal.GetPriority(character);
				if (priority > num)
				{
					num = priority;
					characterGoalData = allGoal;
				}
				else if (priority > num2 && !allGoal.Template.IsPrioritizedGoal)
				{
					num2 = priority;
					characterGoalData2 = allGoal;
				}
			}
		}
		CharacterGoalData currentGoal = GetCurrentGoal(ECurrentGoalType.Primary);
		CharacterGoalData currentGoal2 = GetCurrentGoal(ECurrentGoalType.Secondary);
		bool flag = currentGoal != characterGoalData;
		bool flag2 = currentGoal2 != characterGoalData2;
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag && currentGoal != characterGoalData2 && currentGoal != null)
		{
			SetGoalReplaced(currentGoal, currDate);
		}
		if (flag2 && currentGoal2 != characterGoalData && currentGoal2 != null)
		{
			SetGoalReplaced(currentGoal2, currDate);
		}
		characterGoalData?.SetCurrent(isPrimary: true, currDate);
		characterGoalData2?.SetCurrent(isPrimary: false, currDate);
		_primaryGoal = characterGoalData;
		_secondaryGoal = characterGoalData2;
		return true;
	}

	public void OnCharacterDead(DataContext context, Character character)
	{
		CharacterActionData primaryGoalAction = PrimaryGoalAction;
		if (primaryGoalAction != null && primaryGoalAction.Implementation != null)
		{
			primaryGoalAction.Implementation.OnCharacterDead(context, character, primaryGoalAction);
		}
		CharacterActionData currentAction = GetCurrentAction(ECurrentGoalType.Secondary);
		if (currentAction != null && currentAction.Implementation != null)
		{
			currentAction.Implementation.OnCharacterDead(context, character, currentAction);
		}
	}

	public void OnTraveling(DataContext context, Character character)
	{
		CharacterActionData primaryGoalAction = PrimaryGoalAction;
		if (primaryGoalAction != null && primaryGoalAction.Implementation != null)
		{
			PrimaryGoalAction.Implementation.OnTraveling(context, character, primaryGoalAction);
		}
	}
}
