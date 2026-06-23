using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Config;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.MonthlyAI.Node;
using GameData.ActionPlanning.MonthlyAI.Sensor;
using GameData.ActionPlanning.State;
using GameData.Common;
using GameData.Domains.Character;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

public class CharacterActionPlanner : ActionPlanner<DataContext, CharacterStateMemory, GameData.Domains.Character.Character, StateKey>
{
	[CompilerGenerated]
	private sealed class <GetImplementedActions>d__9 : IEnumerable<PlanningActionNode>, IEnumerable, IEnumerator<PlanningActionNode>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private PlanningActionNode <>2__current;

		private int <>l__initialThreadId;

		public CharacterActionPlanner <>4__this;

		private List<PlanningActionNode>.Enumerator <>s__1;

		private PlanningActionNode <action>5__2;

		PlanningActionNode IEnumerator<PlanningActionNode>.Current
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
		public <GetImplementedActions>d__9(int <>1__state)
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
			<>s__1 = default(List<PlanningActionNode>.Enumerator);
			<action>5__2 = null;
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = <>1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -3;
					goto IL_0085;
				}
				<>1__state = -1;
				<>s__1 = <>4__this._actionNodes.GetEnumerator();
				<>1__state = -3;
				goto IL_008c;
				IL_0085:
				<action>5__2 = null;
				goto IL_008c;
				IL_008c:
				if (<>s__1.MoveNext())
				{
					<action>5__2 = <>s__1.Current;
					if (<action>5__2.IsImplemented)
					{
						<>2__current = <action>5__2;
						<>1__state = 1;
						return true;
					}
					goto IL_0085;
				}
				<>m__Finally1();
				<>s__1 = default(List<PlanningActionNode>.Enumerator);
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
			((IDisposable)<>s__1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<PlanningActionNode> IEnumerable<PlanningActionNode>.GetEnumerator()
		{
			<GetImplementedActions>d__9 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetImplementedActions>d__9(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<PlanningActionNode>)this).GetEnumerator();
		}
	}

	public static readonly CharacterActionPlanner Instance = new CharacterActionPlanner();

	private readonly ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey>[] _sensors;

	private readonly List<PlanningActionNode> _actionNodes;

	private readonly List<PlanningGoalNode> _goalNodes;

	private readonly List<PlanningGoalNode> _prioritizedGoals;

	private readonly object[] _checkLifeRecordArgs = new object[1];

	private CharacterActionPlanner()
	{
		_actionNodes = new List<PlanningActionNode>();
		_goalNodes = new List<PlanningGoalNode>();
		_prioritizedGoals = new List<PlanningGoalNode>();
		_sensors = new ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey>[12];
		RegisterSensor(EPlanningStateSensorType.TriggerStateSensor, new TriggerStateSensor());
		RegisterSensor(EPlanningStateSensorType.CharacterStateSensor, new CharacterStateSensor());
		RegisterSensor(EPlanningStateSensorType.CombatSkillStateSensor, new CombatSkillStateSensor());
		RegisterSensor(EPlanningStateSensorType.LifeSkillStateSensor, new LifeSkillStateSensor());
		RegisterSensor(EPlanningStateSensorType.MainAttributeStateSensor, new MainAttributeStateSensor());
		RegisterSensor(EPlanningStateSensorType.ProfessionStateSensor, new ProfessionStateSensor());
		RegisterSensor(EPlanningStateSensorType.ResourceStateSensor, new ResourceStateSensor());
		RegisterSensor(EPlanningStateSensorType.OrganizationStateSensor, new OrganizationStateSensor());
		RegisterSensor(EPlanningStateSensorType.TargetStateSensor, new TargetStateSensor());
		RegisterSensor(EPlanningStateSensorType.GoalArgumentStateSensor, new GoalArgumentStateSensor());
		AdaptableLog.Info("CharacterActionPlanner created.");
	}

	public void Initialize()
	{
		_goalNodes.Clear();
		foreach (PlanningGoalItem item in (IEnumerable<PlanningGoalItem>)PlanningGoal.Instance)
		{
			_goalNodes.Add(new PlanningGoalNode(item));
		}
		_actionNodes.Clear();
		foreach (PlanningActionItem item2 in (IEnumerable<PlanningActionItem>)PlanningAction.Instance)
		{
			_actionNodes.Add(new PlanningActionNode(item2));
		}
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GameData.ActionPlanning.ActionImpl.dll");
		if (File.Exists(path))
		{
			Assembly assembly = Assembly.LoadFile(path);
			LoadActionImplementations(assembly, "GameData.ActionPlanning.ActionImpl");
		}
		Build(_goalNodes, GetImplementedActions());
		foreach (PlanningGoalNode goalNode in _goalNodes)
		{
			goalNode.Reachable = CheckNodeReachable(goalNode);
			if (goalNode.Template.IsPrioritizedGoal)
			{
				_prioritizedGoals.Add(goalNode);
			}
		}
		foreach (PlanningActionNode actionNode in _actionNodes)
		{
			actionNode.Reachable = CheckNodeReachable(actionNode);
		}
		AdaptableLog.Info("CharacterActionPlanner initialized.");
	}

	public IEnumerable<PlanningGoalNode> GetPrioritizedGoals()
	{
		return _prioritizedGoals;
	}

	[IteratorStateMachine(typeof(<GetImplementedActions>d__9))]
	private IEnumerable<PlanningActionNode> GetImplementedActions()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetImplementedActions>d__9(-2)
		{
			<>4__this = this
		};
	}

	public override bool CheckNodeReachable(INode<GameData.Domains.Character.Character, StateKey> node)
	{
		if (!base.CheckNodeReachable(node))
		{
			return false;
		}
		foreach (StateConditionAndValue<StateKey> precondition in node.GetPreconditions())
		{
			if (precondition.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
			{
				return false;
			}
		}
		if (node is PlanningGoalNode planningGoalNode)
		{
			StateConditionAndValue<StateKey>[] targetCharacterConditionsA = planningGoalNode.Template.TargetCharacterConditionsA;
			foreach (StateConditionAndValue<StateKey> stateConditionAndValue in targetCharacterConditionsA)
			{
				if (stateConditionAndValue.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
				{
					return false;
				}
			}
			StateConditionAndValue<StateKey>[] targetCharacterConditionsB = planningGoalNode.Template.TargetCharacterConditionsB;
			foreach (StateConditionAndValue<StateKey> stateConditionAndValue2 in targetCharacterConditionsB)
			{
				if (stateConditionAndValue2.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
				{
					return false;
				}
			}
			StateConditionAndValue<StateKey>[] targetCharacterConditionsC = planningGoalNode.Template.TargetCharacterConditionsC;
			foreach (StateConditionAndValue<StateKey> stateConditionAndValue3 in targetCharacterConditionsC)
			{
				if (stateConditionAndValue3.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
				{
					return false;
				}
			}
		}
		else if (node is PlanningActionNode planningActionNode)
		{
			StateConditionAndValue<StateKey>[] selfRestrictions = planningActionNode.Template.SelfRestrictions;
			foreach (StateConditionAndValue<StateKey> stateConditionAndValue4 in selfRestrictions)
			{
				if (stateConditionAndValue4.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
				{
					return false;
				}
			}
			StateConditionAndValue<StateKey>[] targetCharacterConditions = planningActionNode.Template.TargetCharacterConditions;
			foreach (StateConditionAndValue<StateKey> stateConditionAndValue5 in targetCharacterConditions)
			{
				if (stateConditionAndValue5.Condition.Key.Template.SensorType == EPlanningStateSensorType.None)
				{
					return false;
				}
			}
		}
		if (node.HasDirectConnections() && !node.GetDirectConnections().Any((INode<GameData.Domains.Character.Character, StateKey> connection) => connection is PlanningActionNode planningActionNode2 && planningActionNode2.IsImplemented))
		{
			return false;
		}
		return true;
	}

	public override void Plan(DataContext context, IAgent<GameData.Domains.Character.Character, StateKey> agent, int maxDepth = -1)
	{
		try
		{
			base.Plan(context, agent, maxDepth);
		}
		catch (Exception arg)
		{
			agent.Plan.Clear();
			PredefinedLog.DefValue.CharacterActionPlanningFailed.Log(agent.Object, agent.Goal, arg);
		}
	}

	public override bool ReassessPlan(DataContext context, IAgent<GameData.Domains.Character.Character, StateKey> agent, out bool modified)
	{
		try
		{
			return base.ReassessPlan(context, agent, out modified);
		}
		catch (Exception arg)
		{
			agent.Plan.Clear();
			modified = true;
			PredefinedLog.DefValue.CharacterActionPlanningFailed.Log(agent.Object, agent.Goal, arg);
			return false;
		}
	}

	public PlanningActionNode GetActionNode(int templateId)
	{
		return _actionNodes[templateId];
	}

	public PlanningGoalNode GetGoalNode(int templateId)
	{
		return _goalNodes[templateId];
	}

	public void LoadActionImplementations(Assembly assembly, string implNamespace)
	{
		foreach (PlanningActionNode actionNode in _actionNodes)
		{
			LoadActionImplementation(assembly, actionNode, implNamespace);
		}
	}

	public void LoadActionImplementation(Assembly assembly, PlanningActionNode action, string implNamespace)
	{
		if (string.IsNullOrEmpty(action.Template.ImplementationPath))
		{
			return;
		}
		Type type = (string.IsNullOrEmpty(implNamespace) ? assembly.GetType(action.Template.ImplementationPath) : assembly.GetType(implNamespace + "." + action.Template.ImplementationPath));
		if (type == null || !type.IsAssignableTo(typeof(ICharacterActionImpl)))
		{
			return;
		}
		MethodInfo method = type.GetMethod("CheckLifeRecords", (BindingFlags)(-1));
		_checkLifeRecordArgs[0] = action.Template;
		if (method != null)
		{
			object obj = method.Invoke(null, _checkLifeRecordArgs);
			if (!(obj is bool) || !(bool)obj)
			{
				string refName = PlanningAction.Instance.GetRefName(action.Template.TemplateId);
				AdaptableLog.Warning("Invalid life record args configured for action " + refName);
				return;
			}
		}
		action.SetImplementation(type);
	}

	public ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> GetSensor(EPlanningStateSensorType sensorType)
	{
		return _sensors[(int)sensorType];
	}

	private void RegisterSensor(EPlanningStateSensorType sensorType, ISensor<IStateMemory<GameData.Domains.Character.Character, StateKey>, GameData.Domains.Character.Character, StateKey> sensor)
	{
		_sensors[(int)sensorType] = sensor;
	}
}
