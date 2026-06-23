using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Config;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.MonthlyAI.Node;
using GameData.ActionPlanning.MonthlyAI.Sensor;
using GameData.ActionPlanning.State;
using GameData.Common;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai;
using GameData.Domains.Map;
using GameData.Domains.Taiwu.Profession;
using GameData.Utilities;
using Redzen.Random;

namespace GameData.ActionPlanning.MonthlyAI;

public class CharacterPlanningAgent : IAgent<GameData.Domains.Character.Character, StateKey>
{
	[CompilerGenerated]
	private sealed class <SelectActionTargetGroup>d__29 : IEnumerable<GameData.Domains.Character.Character>, IEnumerable, IEnumerator<GameData.Domains.Character.Character>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private GameData.Domains.Character.Character <>2__current;

		private int <>l__initialThreadId;

		private DataContext context;

		public DataContext <>3__context;

		private PlanningGoalNode goal;

		public PlanningGoalNode <>3__goal;

		private PlanningActionNode action;

		public PlanningActionNode <>3__action;

		private ContextArgGroupHandle args;

		public ContextArgGroupHandle <>3__args;

		public CharacterPlanningAgent <>4__this;

		private PlanningActionItem <actionItem>5__1;

		private int <selectCount>5__2;

		private IEnumerator<GameData.Domains.Character.Character> <>s__3;

		private GameData.Domains.Character.Character <character>5__4;

		GameData.Domains.Character.Character IEnumerator<GameData.Domains.Character.Character>.Current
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
		public <SelectActionTargetGroup>d__29(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = <>1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					<>m__Finally1();
				}
			}
			<actionItem>5__1 = null;
			<>s__3 = null;
			<character>5__4 = null;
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
					<>1__state = -1;
					<actionItem>5__1 = action.Template;
					<>4__this._taiwuPrioritizedChance = <actionItem>5__1.SelectTaiwuChance;
					<>4__this._currPlanningAction = action;
					<>4__this._currPlanningGoal = goal;
					<>4__this._actionContextArgs = args;
					<selectCount>5__2 = context.Random.Next(<actionItem>5__1.CharacterSelectCountRange[0], <actionItem>5__1.CharacterSelectCountRange[1] + 1);
					<>s__3 = <>4__this.SelectActionTargetGroup(context, <>4__this._actionTargetCharMatcher, <actionItem>5__1.CharacterSelector, <selectCount>5__2, <actionItem>5__1.CharacterSelectRange, <actionItem>5__1.SelectRangeValue).GetEnumerator();
					<>1__state = -3;
					break;
				case 1:
					<>1__state = -3;
					<character>5__4 = null;
					break;
				}
				if (<>s__3.MoveNext())
				{
					<character>5__4 = <>s__3.Current;
					<>2__current = <character>5__4;
					<>1__state = 1;
					return true;
				}
				<>m__Finally1();
				<>s__3 = null;
				<>4__this._currPlanningGoal = null;
				<>4__this._currPlanningAction = null;
				<>4__this._actionContextArgs = default(ContextArgGroupHandle);
				<>4__this._taiwuPrioritizedChance = 0;
				return false;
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
			if (<>s__3 != null)
			{
				<>s__3.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GameData.Domains.Character.Character> IEnumerable<GameData.Domains.Character.Character>.GetEnumerator()
		{
			<SelectActionTargetGroup>d__29 <SelectActionTargetGroup>d__;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				<SelectActionTargetGroup>d__ = this;
			}
			else
			{
				<SelectActionTargetGroup>d__ = new <SelectActionTargetGroup>d__29(0)
				{
					<>4__this = <>4__this
				};
			}
			<SelectActionTargetGroup>d__.context = <>3__context;
			<SelectActionTargetGroup>d__.goal = <>3__goal;
			<SelectActionTargetGroup>d__.action = <>3__action;
			<SelectActionTargetGroup>d__.args = <>3__args;
			return <SelectActionTargetGroup>d__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GameData.Domains.Character.Character>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <SelectActionTargetGroup>d__32 : IEnumerable<GameData.Domains.Character.Character>, IEnumerable, IEnumerator<GameData.Domains.Character.Character>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private GameData.Domains.Character.Character <>2__current;

		private int <>l__initialThreadId;

		private DataContext context;

		public DataContext <>3__context;

		private Predicate<GameData.Domains.Character.Character> predicate;

		public Predicate<GameData.Domains.Character.Character> <>3__predicate;

		private EPlanningActionCharacterSelector selector;

		public EPlanningActionCharacterSelector <>3__selector;

		private int selectCount;

		public int <>3__selectCount;

		private EPlanningActionCharacterSelectRange range;

		public EPlanningActionCharacterSelectRange <>3__range;

		private int rangeValue;

		public int <>3__rangeValue;

		public CharacterPlanningAgent <>4__this;

		private IReadOnlyList<GameData.Domains.Character.Character> <selectableCharacters>5__1;

		private List<int> <targets>5__2;

		private int <i>5__3;

		private int <index>5__4;

		private int <charId>5__5;

		GameData.Domains.Character.Character IEnumerator<GameData.Domains.Character.Character>.Current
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
		public <SelectActionTargetGroup>d__32(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			<selectableCharacters>5__1 = null;
			<targets>5__2 = null;
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			switch (<>1__state)
			{
			default:
				return false;
			case 0:
				<>1__state = -1;
				<selectableCharacters>5__1 = <>4__this.GetCharactersInSelectRange(range, rangeValue);
				if (<selectableCharacters>5__1 == null)
				{
					return false;
				}
				<targets>5__2 = <>4__this._targetCharIds.Occupy();
				<targets>5__2.Clear();
				<>4__this.FilterActionTargets(context.Random, <selectableCharacters>5__1, <targets>5__2, predicate, selector);
				<i>5__3 = 0;
				break;
			case 1:
				<>1__state = -1;
				CollectionUtils.SwapAndRemove(<targets>5__2, <index>5__4);
				<i>5__3++;
				break;
			}
			if (<i>5__3 < selectCount)
			{
				if (<targets>5__2.Count == 0)
				{
					<>4__this._targetCharIds.Release(ref <targets>5__2);
					return false;
				}
				<index>5__4 = context.Random.Next(<targets>5__2.Count);
				<charId>5__5 = <targets>5__2[<index>5__4];
				<>2__current = DomainManager.Character.GetElement_Objects(<charId>5__5);
				<>1__state = 1;
				return true;
			}
			<>4__this._targetCharIds.Release(ref <targets>5__2);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GameData.Domains.Character.Character> IEnumerable<GameData.Domains.Character.Character>.GetEnumerator()
		{
			<SelectActionTargetGroup>d__32 <SelectActionTargetGroup>d__;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				<SelectActionTargetGroup>d__ = this;
			}
			else
			{
				<SelectActionTargetGroup>d__ = new <SelectActionTargetGroup>d__32(0)
				{
					<>4__this = <>4__this
				};
			}
			<SelectActionTargetGroup>d__.context = <>3__context;
			<SelectActionTargetGroup>d__.predicate = <>3__predicate;
			<SelectActionTargetGroup>d__.selector = <>3__selector;
			<SelectActionTargetGroup>d__.selectCount = <>3__selectCount;
			<SelectActionTargetGroup>d__.range = <>3__range;
			<SelectActionTargetGroup>d__.rangeValue = <>3__rangeValue;
			return <SelectActionTargetGroup>d__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GameData.Domains.Character.Character>)this).GetEnumerator();
		}
	}

	public DataContext Context;

	private ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey>[] _sensors;

	private readonly List<GameData.Domains.Character.Character> _selectableCharacters = new List<GameData.Domains.Character.Character>();

	private readonly TempListContainer<int> _targetCharIds = new TempListContainer<int>();

	private PlanningActionNode _currPlanningAction;

	private PlanningGoalNode _currPlanningGoal;

	private ContextArgGroupHandle _actionContextArgs;

	private readonly Predicate<GameData.Domains.Character.Character> _actionTargetCharMatcher;

	private int _taiwuPrioritizedChance;

	public GameData.Domains.Character.Character Object { get; private set; } = null;


	public IGoal<GameData.Domains.Character.Character, StateKey> Goal { get; private set; } = null;


	public IList<INode<GameData.Domains.Character.Character, StateKey>> Plan { get; } = new List<INode<GameData.Domains.Character.Character, StateKey>>();


	public IPathfinder<GameData.Domains.Character.Character, StateKey> Pathfinder { get; }

	public IStateMemory<GameData.Domains.Character.Character, StateKey> Memory { get; } = new CharacterStateMemory();


	public CharacterPlanningAgent(CharacterActionPlanner planner)
	{
		Pathfinder = new WeightBasedPathfinder<CharacterStateMemory, GameData.Domains.Character.Character, StateKey>(planner);
		_actionTargetCharMatcher = MatchTargetCharacter;
		_sensors = new ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey>[12];
		RegisterSensor(EPlanningStateSensorType.TriggerStateSensor, new TriggerStateSensor());
		RegisterSensor(EPlanningStateSensorType.CharacterStateSensor, new CharacterStateSensor());
		RegisterSensor(EPlanningStateSensorType.CombatSkillStateSensor, new CombatSkillStateSensor());
		RegisterSensor(EPlanningStateSensorType.LifeSkillStateSensor, new LifeSkillStateSensor());
		RegisterSensor(EPlanningStateSensorType.MainAttributeStateSensor, new MainAttributeStateSensor());
		RegisterSensor(EPlanningStateSensorType.ProfessionStateSensor, new ProfessionStateSensor());
		RegisterSensor(EPlanningStateSensorType.ResourceStateSensor, new ResourceStateSensor());
		RegisterSensor(EPlanningStateSensorType.InventoryStateSensor, new InventoryStateSensor());
		RegisterSensor(EPlanningStateSensorType.TargetStateSensor, new TargetStateSensor());
		RegisterSensor(EPlanningStateSensorType.OrganizationStateSensor, new OrganizationStateSensor());
		RegisterSensor(EPlanningStateSensorType.GoalArgumentStateSensor, new GoalArgumentStateSensor());
		RegisterSensor(EPlanningStateSensorType.RelationStateSensor, new RelationStateSensor());
	}

	public void Initialize(DataContext context, GameData.Domains.Character.Character character, IGoal<GameData.Domains.Character.Character, StateKey> goal)
	{
		Context = context;
		Object = character;
		Goal = goal;
		Memory.Clear();
		Plan.Clear();
	}

	public GameData.Domains.Character.Character SelectActionTarget(DataContext context, PlanningGoalNode goal, PlanningActionNode action, ContextArgGroupHandle args)
	{
		PlanningActionItem template = action.Template;
		_taiwuPrioritizedChance = template.SelectTaiwuChance;
		_currPlanningAction = action;
		_currPlanningGoal = goal;
		_actionContextArgs = args;
		GameData.Domains.Character.Character result = SelectActionTarget(context, _actionTargetCharMatcher, template.CharacterSelector, template.CharacterSelectRange, template.SelectRangeValue);
		_currPlanningGoal = null;
		_currPlanningAction = null;
		_actionContextArgs = default(ContextArgGroupHandle);
		_taiwuPrioritizedChance = 0;
		return result;
	}

	[IteratorStateMachine(typeof(<SelectActionTargetGroup>d__29))]
	public IEnumerable<GameData.Domains.Character.Character> SelectActionTargetGroup(DataContext context, PlanningGoalNode goal, PlanningActionNode action, ContextArgGroupHandle args)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <SelectActionTargetGroup>d__29(-2)
		{
			<>4__this = this,
			<>3__context = context,
			<>3__goal = goal,
			<>3__action = action,
			<>3__args = args
		};
	}

	private bool MatchTargetCharacter(GameData.Domains.Character.Character character)
	{
		if (_currPlanningGoal != null && !_currPlanningGoal.MatchTargetCharacter(Context, Object, character, _actionContextArgs))
		{
			return false;
		}
		return _currPlanningAction.MatchTargetCharacter(Context, Object, character, _actionContextArgs);
	}

	public bool MatchTargetCharacterByConditions(GameData.Domains.Character.Character selfChar, GameData.Domains.Character.Character targetChar, ContextArgGroupHandle args, StateConditionAndValue<StateKey>[] conditions)
	{
		foreach (StateConditionAndValue<StateKey> stateConditionAndValue in conditions)
		{
			ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> sensor2 = GetSensor(stateConditionAndValue.Key.Template.SensorType);
			int num = GetStateValue(sensor2, stateConditionAndValue.Key);
			if (num == int.MinValue)
			{
				return false;
			}
			if (stateConditionAndValue.IsConstValue)
			{
				if (!StateConditionHelper.Check(stateConditionAndValue.ConditionType, num, stateConditionAndValue.Value))
				{
					return false;
				}
				continue;
			}
			ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> sensor3 = GetSensor(stateConditionAndValue.ReferenceKey.Template.SensorType);
			int num2 = GetStateValue(sensor3, stateConditionAndValue.ReferenceKey);
			if (num2 == int.MinValue)
			{
				return false;
			}
			num2 += stateConditionAndValue.Value;
			if (StateConditionHelper.Check(stateConditionAndValue.ConditionType, num, num2))
			{
				return false;
			}
		}
		return true;
		int GetStateValue(ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> sensor, StateKey key)
		{
			if (1 == 0)
			{
			}
			int result = ((sensor is CharacterStateSensorBase characterStateSensorBase) ? characterStateSensorBase.Sense(args, targetChar, key) : ((!(sensor is TargetStateSensor targetStateSensor)) ? int.MinValue : targetStateSensor.Sense(args, targetChar, selfChar, key)));
			if (1 == 0)
			{
			}
			return result;
		}
	}

	[IteratorStateMachine(typeof(<SelectActionTargetGroup>d__32))]
	public IEnumerable<GameData.Domains.Character.Character> SelectActionTargetGroup(DataContext context, Predicate<GameData.Domains.Character.Character> predicate, EPlanningActionCharacterSelector selector, int selectCount, EPlanningActionCharacterSelectRange range, int rangeValue)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <SelectActionTargetGroup>d__32(-2)
		{
			<>4__this = this,
			<>3__context = context,
			<>3__predicate = predicate,
			<>3__selector = selector,
			<>3__selectCount = selectCount,
			<>3__range = range,
			<>3__rangeValue = rangeValue
		};
	}

	public GameData.Domains.Character.Character SelectActionTarget(DataContext context, Predicate<GameData.Domains.Character.Character> predicate, EPlanningActionCharacterSelector selector, EPlanningActionCharacterSelectRange range, int rangeValue)
	{
		IReadOnlyList<GameData.Domains.Character.Character> charactersInSelectRange = GetCharactersInSelectRange(range, rangeValue);
		if (charactersInSelectRange == null)
		{
			return null;
		}
		List<int> obj = _targetCharIds.Occupy();
		obj.Clear();
		FilterActionTargets(context.Random, charactersInSelectRange, obj, predicate, selector);
		ModifyTaiwuInteractChance(obj);
		int randomOrDefault = obj.GetRandomOrDefault(context.Random, -1);
		_targetCharIds.Release(ref obj);
		return (randomOrDefault < 0) ? null : DomainManager.Character.GetElement_Objects(randomOrDefault);
	}

	public void GetAllActionTargets(IRandomSource random, ICollection<int> result, Predicate<GameData.Domains.Character.Character> predicate, EPlanningActionCharacterSelector selector, EPlanningActionCharacterSelectRange range, int rangeValue)
	{
		result.Clear();
		IReadOnlyList<GameData.Domains.Character.Character> charactersInSelectRange = GetCharactersInSelectRange(range, rangeValue);
		if (charactersInSelectRange != null)
		{
			FilterActionTargets(random, charactersInSelectRange, result, predicate, selector);
		}
	}

	private void FilterActionTargets(IRandomSource random, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, ICollection<int> result, Predicate<GameData.Domains.Character.Character> predicate, EPlanningActionCharacterSelector selector)
	{
		switch (selector)
		{
		case EPlanningActionCharacterSelector.RandomTarget:
			FilterRandomTarget(random, selectableCharacters, result, predicate);
			break;
		case EPlanningActionCharacterSelector.MaxPriorityTarget:
			FilterMaxPriorityTarget(random, selectableCharacters, result, predicate);
			break;
		case EPlanningActionCharacterSelector.RequestTarget:
			FilterDemandTarget(random, selectableCharacters, result, 0, predicate);
			break;
		case EPlanningActionCharacterSelector.StealTarget:
			FilterDemandTarget(random, selectableCharacters, result, 1, predicate);
			break;
		case EPlanningActionCharacterSelector.ScamTarget:
			FilterDemandTarget(random, selectableCharacters, result, 2, predicate);
			break;
		case EPlanningActionCharacterSelector.RobTarget:
			FilterDemandTarget(random, selectableCharacters, result, 3, predicate);
			break;
		case EPlanningActionCharacterSelector.CloseTarget:
			FilterMaxPriorityTarget(random, selectableCharacters, result, predicate);
			if (result.Count == 0)
			{
				FilterRandomTarget(random, selectableCharacters, result, predicate);
			}
			break;
		default:
		{
			int templateId = _currPlanningAction?.Template.TemplateId ?? (-1);
			string refName = PlanningAction.Instance.GetRefName(templateId);
			AdaptableLog.TagWarning("FilterActionTargets", $"Unrecognized selector {selector} for action {refName}");
			break;
		}
		}
	}

	private GameData.Domains.Character.Character SelectRandomTarget(DataContext context, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, Predicate<GameData.Domains.Character.Character> condition)
	{
		if (selectableCharacters == null)
		{
			return null;
		}
		List<int> obj = _targetCharIds.Occupy();
		FilterRandomTarget(context.Random, selectableCharacters, obj, condition);
		ModifyTaiwuInteractChance(obj);
		int randomOrDefault = obj.GetRandomOrDefault(context.Random, -1);
		_targetCharIds.Release(ref obj);
		if (randomOrDefault < 0)
		{
			return null;
		}
		return DomainManager.Character.GetElement_Objects(randomOrDefault);
	}

	private void FilterRandomTarget(IRandomSource random, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, ICollection<int> targets, Predicate<GameData.Domains.Character.Character> condition)
	{
		int id = Object.GetId();
		foreach (GameData.Domains.Character.Character selectableCharacter in selectableCharacters)
		{
			int id2 = selectableCharacter.GetId();
			if (selectableCharacter.GetAgeGroup() != 0 && DomainManager.Character.TryGetRelation(id, id2, out var _) && (condition == null || condition(selectableCharacter)))
			{
				if (selectableCharacter.IsTaiwu() && CheckPrioritizeTaiwuAsTarget(random))
				{
					targets.Clear();
					targets.Add(id2);
					break;
				}
				targets.Add(id2);
			}
		}
	}

	private GameData.Domains.Character.Character SelectMaxPriorityTarget(DataContext context, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, Predicate<GameData.Domains.Character.Character> condition)
	{
		if (selectableCharacters == null)
		{
			return null;
		}
		List<int> obj = _targetCharIds.Occupy();
		FilterMaxPriorityTarget(context.Random, selectableCharacters, obj, condition);
		ModifyTaiwuInteractChance(obj);
		int randomOrDefault = obj.GetRandomOrDefault(context.Random, -1);
		_targetCharIds.Release(ref obj);
		if (randomOrDefault < 0)
		{
			return null;
		}
		return DomainManager.Character.GetElement_Objects(randomOrDefault);
	}

	private void FilterMaxPriorityTarget(IRandomSource random, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, ICollection<int> targets, Predicate<GameData.Domains.Character.Character> condition)
	{
		sbyte b = -1;
		int num = 0;
		int id = Object.GetId();
		sbyte behaviorType = Object.GetBehaviorType();
		foreach (GameData.Domains.Character.Character selectableCharacter in selectableCharacters)
		{
			int id2 = selectableCharacter.GetId();
			if (selectableCharacter.GetAgeGroup() == 0 || !DomainManager.Character.TryGetRelation(id, id2, out var relation) || (condition != null && !condition(selectableCharacter)))
			{
				continue;
			}
			if (selectableCharacter.IsTaiwu() && CheckPrioritizeTaiwuAsTarget(random))
			{
				targets.Clear();
				targets.Add(id2);
				break;
			}
			sbyte actionTargetType = AiHelper.ActionTargetType.GetActionTargetType(relation.RelationType);
			if (actionTargetType != -1)
			{
				sbyte b2 = AiHelper.ActionTargetType.PriorityScores[behaviorType][actionTargetType];
				if (actionTargetType == b)
				{
					targets.Add(id2);
				}
				else if (num < b2)
				{
					b = actionTargetType;
					num = b2;
					targets.Clear();
					targets.Add(id2);
				}
			}
		}
	}

	private void FilterDemandTarget(IRandomSource random, IReadOnlyList<GameData.Domains.Character.Character> selectableCharacters, ICollection<int> targets, sbyte actionType, Predicate<GameData.Domains.Character.Character> condition)
	{
		GameData.Domains.Character.Character @object = Object;
		int id = @object.GetId();
		sbyte behaviorType = @object.GetBehaviorType();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		bool flag = DomainManager.Taiwu.CanTaiwuBeSneakyHarmfulActionTarget() || actionType == 0;
		if (actionType == 0)
		{
			sbyte b = -1;
			int num = 0;
			{
				foreach (GameData.Domains.Character.Character selectableCharacter in selectableCharacters)
				{
					int id2 = selectableCharacter.GetId();
					if (selectableCharacter.GetAgeGroup() == 0 || !DomainManager.Character.TryGetRelation(id, id2, out var relation) || (condition != null && !condition(selectableCharacter)))
					{
						continue;
					}
					if (selectableCharacter.IsTaiwu() && CheckPrioritizeTaiwuAsTarget(random))
					{
						targets.Clear();
						targets.Add(id2);
						break;
					}
					sbyte actionTargetType = AiHelper.ActionTargetType.GetActionTargetType(relation.RelationType);
					if (actionTargetType != -1)
					{
						sbyte b2 = AiHelper.ActionTargetType.PriorityScores[behaviorType][actionTargetType];
						if (actionTargetType == b)
						{
							targets.Add(id2);
						}
						else if (num < b2)
						{
							b = actionTargetType;
							num = b2;
							targets.Clear();
							targets.Add(id2);
						}
					}
				}
				return;
			}
		}
		if (1 == 0)
		{
		}
		sbyte[] array = actionType switch
		{
			1 => AiHelper.GeneralActionConstants.StartStealingChance[behaviorType], 
			2 => AiHelper.GeneralActionConstants.StartScammingChance[behaviorType], 
			3 => AiHelper.GeneralActionConstants.StartRobbingChance[behaviorType], 
			_ => throw new ArgumentOutOfRangeException("actionType", actionType, $"value not in valid range [0,{5})."), 
		};
		if (1 == 0)
		{
		}
		sbyte[] array2 = array;
		foreach (GameData.Domains.Character.Character selectableCharacter2 in selectableCharacters)
		{
			int id3 = selectableCharacter2.GetId();
			if (!DomainManager.Character.TryGetRelation(id, id3, out var relation2) || (condition != null && !condition(selectableCharacter2)))
			{
				continue;
			}
			sbyte targetRelationCategory = AiHelper.ActionTargetRelationCategory.GetTargetRelationCategory(relation2.RelationType);
			if (!random.CheckPercentProb(array2[targetRelationCategory]))
			{
				continue;
			}
			if (id3 == taiwuCharId)
			{
				if (!flag)
				{
					continue;
				}
				if (CheckPrioritizeTaiwuAsTarget(random))
				{
					targets.Clear();
					targets.Add(id3);
					break;
				}
			}
			targets.Add(id3);
		}
	}

	public bool CheckInTargetSelectRange(GameData.Domains.Character.Character targetChar, EPlanningActionCharacterSelectRange range, int rangeValue)
	{
		Location location = Object.GetLocation();
		Location location2 = targetChar.GetLocation();
		if (!location.IsValid() || !location2.IsValid())
		{
			return false;
		}
		switch (range)
		{
		case EPlanningActionCharacterSelectRange.SameBlock:
			return location2 == location;
		case EPlanningActionCharacterSelectRange.SameArea:
			return location2.AreaId == location.AreaId;
		case EPlanningActionCharacterSelectRange.SameState:
		{
			sbyte stateIdByAreaId = DomainManager.Map.GetStateIdByAreaId(location.AreaId);
			sbyte stateIdByAreaId2 = DomainManager.Map.GetStateIdByAreaId(location2.AreaId);
			return stateIdByAreaId == stateIdByAreaId2;
		}
		case EPlanningActionCharacterSelectRange.BlockRange:
			return location.IsNearbyLocation(location2, rangeValue);
		case EPlanningActionCharacterSelectRange.SettlementRange:
		{
			MapBlockData belongSettlementBlock = DomainManager.Map.GetBelongSettlementBlock(location);
			MapBlockData belongSettlementBlock2 = DomainManager.Map.GetBelongSettlementBlock(location2);
			return belongSettlementBlock != null && belongSettlementBlock2 != null;
		}
		default:
			return false;
		}
	}

	private void ModifyTaiwuInteractChance(List<int> targets)
	{
		if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(34) && targets.Contains(DomainManager.Taiwu.GetTaiwuCharId()))
		{
			ProfessionSkillHandle.AristocratSkill_BoostTaiwuAsTargetInCollection(targets);
		}
	}

	private bool CheckPrioritizeTaiwuAsTarget(IRandomSource random)
	{
		return _taiwuPrioritizedChance > 0 && random.CheckPercentProb(_taiwuPrioritizedChance);
	}

	private IReadOnlyList<GameData.Domains.Character.Character> GetCharactersInSelectRange(EPlanningActionCharacterSelectRange range, int rangeValue)
	{
		_selectableCharacters.Clear();
		Location location = Object.GetLocation();
		if (!location.IsValid())
		{
			return _selectableCharacters;
		}
		switch (range)
		{
		case EPlanningActionCharacterSelectRange.SameBlock:
		{
			MapBlockData block = DomainManager.Map.GetBlock(location);
			AddCharactersInBlock(_selectableCharacters, block);
			break;
		}
		case EPlanningActionCharacterSelectRange.SameArea:
			AddCharactersInArea(_selectableCharacters, location.AreaId);
			break;
		case EPlanningActionCharacterSelectRange.SameState:
		{
			sbyte stateIdByAreaId = DomainManager.Map.GetStateIdByAreaId(location.AreaId);
			AddCharactersInState(_selectableCharacters, stateIdByAreaId);
			break;
		}
		case EPlanningActionCharacterSelectRange.BlockRange:
			AddCharactersInBlockRange(_selectableCharacters, location, rangeValue);
			break;
		case EPlanningActionCharacterSelectRange.SettlementRange:
		{
			MapBlockData belongSettlementBlock = DomainManager.Map.GetBelongSettlementBlock(location);
			if (belongSettlementBlock != null)
			{
				AddCharactersInSettlementRange(_selectableCharacters, belongSettlementBlock.GetLocation());
			}
			break;
		}
		}
		return _selectableCharacters;
	}

	private void AddCharactersInBlockRange(List<GameData.Domains.Character.Character> characters, Location location, int steps)
	{
		List<MapBlockData> list = ObjectPool<List<MapBlockData>>.Instance.Get();
		DomainManager.Map.GetRealNeighborBlocks(location.AreaId, location.BlockId, list, steps, includeCenter: true);
		foreach (MapBlockData item in list)
		{
			AddCharactersInBlock(characters, item);
		}
		ObjectPool<List<MapBlockData>>.Instance.Return(list);
	}

	private void AddCharactersInSettlementRange(List<GameData.Domains.Character.Character> characters, Location settlementLocation)
	{
		List<short> list = ObjectPool<List<short>>.Instance.Get();
		DomainManager.Map.GetSettlementBlocks(settlementLocation.AreaId, settlementLocation.BlockId, list);
		foreach (short item in list)
		{
			MapBlockData block = DomainManager.Map.GetBlock(settlementLocation.AreaId, item);
			AddCharactersInBlock(characters, block);
		}
		ObjectPool<List<short>>.Instance.Return(list);
	}

	private void AddCharactersInState(List<GameData.Domains.Character.Character> characters, sbyte stateId)
	{
		List<short> list = ObjectPool<List<short>>.Instance.Get();
		DomainManager.Map.GetAllAreaInState(stateId, list);
		foreach (short item in list)
		{
			AddCharactersInArea(characters, item);
		}
		ObjectPool<List<short>>.Instance.Return(list);
	}

	private void AddCharactersInArea(List<GameData.Domains.Character.Character> characters, short areaId)
	{
		Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(areaId);
		Span<MapBlockData> span = areaBlocks;
		for (int i = 0; i < span.Length; i++)
		{
			MapBlockData mapBlockData = span[i];
			AddCharactersInBlock(characters, mapBlockData);
		}
	}

	private void AddCharactersInBlock(List<GameData.Domains.Character.Character> characters, MapBlockData mapBlockData)
	{
		int id = Object.GetId();
		if (DomainManager.Taiwu.GetTaiwu().GetLocation() == mapBlockData.GetLocation())
		{
			foreach (int item in DomainManager.Taiwu.GetGroupCharIds().GetCollection())
			{
				if (item != id)
				{
					characters.Add(DomainManager.Character.GetElement_Objects(item));
				}
			}
		}
		if (mapBlockData.CharacterSet == null)
		{
			return;
		}
		foreach (int item2 in mapBlockData.CharacterSet)
		{
			if (item2 != id)
			{
				characters.Add(DomainManager.Character.GetElement_Objects(item2));
			}
		}
	}

	public void PrepareContext(IStateMemory<GameData.Domains.Character.Character, StateKey> stateMemory, INode<GameData.Domains.Character.Character, StateKey> currNode, INode<GameData.Domains.Character.Character, StateKey> nextNode, INode<GameData.Domains.Character.Character, StateKey> destNode)
	{
		if (nextNode is PlanningActionNode planningActionNode && planningActionNode.Template.CharacterSelector != EPlanningActionCharacterSelector.None)
		{
			PlanningGoalNode goal = ((destNode is CharacterGoalData characterGoalData) ? characterGoalData.TemplateNode : (destNode as PlanningGoalNode));
			CharacterStateMemory characterStateMemory = (CharacterStateMemory)stateMemory;
			characterStateMemory.TargetChar = SelectActionTarget(Context, goal, planningActionNode, characterStateMemory.Args);
		}
	}

	public bool CheckPrerequisites(IStateMemory<GameData.Domains.Character.Character, StateKey> stateMemory, INode<GameData.Domains.Character.Character, StateKey> node)
	{
		if (!(node is PlanningActionNode planningActionNode))
		{
			return false;
		}
		if (!(stateMemory is IContextArgGroup contextArgGroup))
		{
			return false;
		}
		sbyte[] parameters = planningActionNode.Template.Parameters;
		if (parameters != null && parameters.Length > 0)
		{
			sbyte[] parameters2 = planningActionNode.Template.Parameters;
			foreach (sbyte index in parameters2)
			{
				if (!contextArgGroup.GetArgOfType(PlanningParameter.Instance[index].Type).HasValue)
				{
					return false;
				}
			}
		}
		GameData.Domains.Character.Character @object = Object;
		if (@object.ActionPlanningData.IsActionInCooldown(planningActionNode.Template.TemplateId))
		{
			return false;
		}
		int[] professionRequirement = planningActionNode.Template.ProfessionRequirement;
		if (professionRequirement != null && professionRequirement.Length == 2)
		{
			ProfessionData currentProfession = Object.GetCurrentProfession();
			if (currentProfession.TemplateId != planningActionNode.Template.ProfessionRequirement[0])
			{
				return false;
			}
			int skillIndex = planningActionNode.Template.ProfessionRequirement[1];
			if (!currentProfession.IsSkillUnlocked(skillIndex))
			{
				return false;
			}
			if (currentProfession.IsSkillCooldown(DomainManager.World.GetCurrDate(), skillIndex))
			{
				return false;
			}
		}
		if (planningActionNode.Template.SelfMatcher >= 0 && !CharacterMatcher.Instance[planningActionNode.Template.SelfMatcher].Match(@object))
		{
			return false;
		}
		StateConditionAndValue<StateKey>[] selfRestrictions = planningActionNode.Template.SelfRestrictions;
		if (selfRestrictions != null && selfRestrictions.Length > 0)
		{
			StateConditionAndValue<StateKey>[] selfRestrictions2 = planningActionNode.Template.SelfRestrictions;
			foreach (StateConditionAndValue<StateKey> condition in selfRestrictions2)
			{
				if (!stateMemory.CheckCondition(this, condition))
				{
					return false;
				}
			}
		}
		if (planningActionNode.Template.IsAdultOnly && @object.GetAgeGroup() != 2)
		{
			return false;
		}
		if (planningActionNode.Template.IsNonMonk && @object.GetMonkType() != 0)
		{
			return false;
		}
		if (planningActionNode.Template.IsNonTaiwuTeammate && @object.IsInTaiwuGroup())
		{
			return false;
		}
		OrganizationMemberItem orgMemberConfig = @object.GetOrganizationInfo().GetOrgMemberConfig();
		short[] requiredOrgMembers = planningActionNode.Template.RequiredOrgMembers;
		if (requiredOrgMembers != null && requiredOrgMembers.Length > 0 && !planningActionNode.Template.RequiredOrgMembers.Exist(orgMemberConfig.TemplateId))
		{
			return false;
		}
		if (planningActionNode.Template.LoafChance >= 0 && !orgMemberConfig.CanStroll)
		{
			return Context.Random.CheckPercentProb(planningActionNode.Template.LoafChance);
		}
		return true;
	}

	public int CalcCurrentState(IStateMemory<GameData.Domains.Character.Character, StateKey> currMemory, StateKey key)
	{
		PlanningStateItem template = key.Template;
		if (currMemory is CharacterStateMemory characterStateMemory)
		{
			sbyte inputParamType = template.InputParamType;
			if (inputParamType >= 0 && !characterStateMemory.Args.HasArgOfType(PlanningParameter.Instance[inputParamType].Type))
			{
				return int.MinValue;
			}
		}
		return GetSensor(template.SensorType)?.Sense(currMemory, Object, key) ?? int.MinValue;
	}

	public ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> GetSensor(EPlanningStateSensorType sensorType)
	{
		return (sensorType == EPlanningStateSensorType.None) ? null : _sensors[(int)sensorType];
	}

	private void RegisterSensor(EPlanningStateSensorType sensorType, ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> sensor)
	{
		_sensors[(int)sensorType] = sensor;
	}
}
