using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.State;

namespace GameData.ActionPlanning;

public class ActionPlanner<TContext, TMemory, TObject, TStateKey> : IActionPlanner<TContext, TObject, TStateKey>, IGraph<IAgent<TObject, TStateKey>, INode<TObject, TStateKey>> where TMemory : StateMemory<TObject, TStateKey>, new() where TStateKey : IStateKey<TStateKey>
{
	[CompilerGenerated]
	private sealed class <GetConditionConnectedActions>d__11 : IEnumerable<INode<TObject, TStateKey>>, IEnumerable, IEnumerator<INode<TObject, TStateKey>>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private INode<TObject, TStateKey> <>2__current;

		private int <>l__initialThreadId;

		public ActionPlanner<TContext, TMemory, TObject, TStateKey> <>4__this;

		private StateCondition<TStateKey> condition;

		public StateCondition<TStateKey> <>3__condition;

		private Dictionary<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>>.Enumerator <>7__wrap1;

		private List<IAction<TObject, TStateKey>>.Enumerator <>7__wrap2;

		INode<TObject, TStateKey> IEnumerator<INode<TObject, TStateKey>>.Current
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
		public <GetConditionConnectedActions>d__11(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = <>1__state;
			if ((uint)(num - -4) <= 1u || num == 1)
			{
				try
				{
					if (num == -4 || num == 1)
					{
						try
						{
						}
						finally
						{
							<>m__Finally2();
						}
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}
			<>7__wrap1 = default(Dictionary<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>>.Enumerator);
			<>7__wrap2 = default(List<IAction<TObject, TStateKey>>.Enumerator);
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = <>1__state;
				ActionPlanner<TContext, TMemory, TObject, TStateKey> actionPlanner = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -4;
					goto IL_00b1;
				}
				<>1__state = -1;
				<>7__wrap1 = actionPlanner._effectToActionMap.GetEnumerator();
				<>1__state = -3;
				goto IL_00d0;
				IL_00b1:
				if (<>7__wrap2.MoveNext())
				{
					IAction<TObject, TStateKey> current = <>7__wrap2.Current;
					<>2__current = current;
					<>1__state = 1;
					return true;
				}
				<>m__Finally2();
				<>7__wrap2 = default(List<IAction<TObject, TStateKey>>.Enumerator);
				goto IL_00d0;
				IL_00d0:
				StateEffect<TStateKey> stateEffect2;
				List<IAction<TObject, TStateKey>> list2;
				do
				{
					if (!<>7__wrap1.MoveNext())
					{
						<>m__Finally1();
						<>7__wrap1 = default(Dictionary<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>>.Enumerator);
						return false;
					}
					(stateEffect2, list2) = (KeyValuePair<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>>)(ref <>7__wrap1.Current);
				}
				while (!stateEffect2.CanSatisfy(condition));
				<>7__wrap2 = list2.GetEnumerator();
				<>1__state = -4;
				goto IL_00b1;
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
			((IDisposable)<>7__wrap1).Dispose();
		}

		private void <>m__Finally2()
		{
			<>1__state = -3;
			((IDisposable)<>7__wrap2).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<INode<TObject, TStateKey>> IEnumerable<INode<TObject, TStateKey>>.GetEnumerator()
		{
			<GetConditionConnectedActions>d__11 <GetConditionConnectedActions>d__;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				<GetConditionConnectedActions>d__ = this;
			}
			else
			{
				<GetConditionConnectedActions>d__ = new <GetConditionConnectedActions>d__11(0)
				{
					<>4__this = <>4__this
				};
			}
			<GetConditionConnectedActions>d__.condition = <>3__condition;
			return <GetConditionConnectedActions>d__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<INode<TObject, TStateKey>>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <GetEffectConnectedActions>d__12 : IEnumerable<INode<TObject, TStateKey>>, IEnumerable, IEnumerator<INode<TObject, TStateKey>>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private INode<TObject, TStateKey> <>2__current;

		private int <>l__initialThreadId;

		public ActionPlanner<TContext, TMemory, TObject, TStateKey> <>4__this;

		private StateEffect<TStateKey> effect;

		public StateEffect<TStateKey> <>3__effect;

		private Dictionary<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>>.Enumerator <>7__wrap1;

		private List<INode<TObject, TStateKey>>.Enumerator <>7__wrap2;

		INode<TObject, TStateKey> IEnumerator<INode<TObject, TStateKey>>.Current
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
		public <GetEffectConnectedActions>d__12(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = <>1__state;
			if ((uint)(num - -4) <= 1u || num == 1)
			{
				try
				{
					if (num == -4 || num == 1)
					{
						try
						{
						}
						finally
						{
							<>m__Finally2();
						}
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}
			<>7__wrap1 = default(Dictionary<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>>.Enumerator);
			<>7__wrap2 = default(List<INode<TObject, TStateKey>>.Enumerator);
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = <>1__state;
				ActionPlanner<TContext, TMemory, TObject, TStateKey> actionPlanner = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -4;
					goto IL_00b0;
				}
				<>1__state = -1;
				<>7__wrap1 = actionPlanner._conditionToNodeMap.GetEnumerator();
				<>1__state = -3;
				goto IL_00cf;
				IL_00b0:
				if (<>7__wrap2.MoveNext())
				{
					INode<TObject, TStateKey> current = <>7__wrap2.Current;
					<>2__current = current;
					<>1__state = 1;
					return true;
				}
				<>m__Finally2();
				<>7__wrap2 = default(List<INode<TObject, TStateKey>>.Enumerator);
				goto IL_00cf;
				IL_00cf:
				StateCondition<TStateKey> condition;
				List<INode<TObject, TStateKey>> list2;
				do
				{
					if (!<>7__wrap1.MoveNext())
					{
						<>m__Finally1();
						<>7__wrap1 = default(Dictionary<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>>.Enumerator);
						return false;
					}
					(condition, list2) = (KeyValuePair<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>>)(ref <>7__wrap1.Current);
				}
				while (!effect.CanSatisfy(condition));
				<>7__wrap2 = list2.GetEnumerator();
				<>1__state = -4;
				goto IL_00b0;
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
			((IDisposable)<>7__wrap1).Dispose();
		}

		private void <>m__Finally2()
		{
			<>1__state = -3;
			((IDisposable)<>7__wrap2).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<INode<TObject, TStateKey>> IEnumerable<INode<TObject, TStateKey>>.GetEnumerator()
		{
			<GetEffectConnectedActions>d__12 <GetEffectConnectedActions>d__;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				<GetEffectConnectedActions>d__ = this;
			}
			else
			{
				<GetEffectConnectedActions>d__ = new <GetEffectConnectedActions>d__12(0)
				{
					<>4__this = <>4__this
				};
			}
			<GetEffectConnectedActions>d__.effect = <>3__effect;
			return <GetEffectConnectedActions>d__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<INode<TObject, TStateKey>>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <GetNeighborNodes>d__7 : IEnumerable<INode<TObject, TStateKey>>, IEnumerable, IEnumerator<INode<TObject, TStateKey>>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private INode<TObject, TStateKey> <>2__current;

		private int <>l__initialThreadId;

		private INode<TObject, TStateKey> from;

		public INode<TObject, TStateKey> <>3__from;

		public ActionPlanner<TContext, TMemory, TObject, TStateKey> <>4__this;

		private IEnumerator<StateConditionAndValue<TStateKey>> <>7__wrap1;

		private IEnumerator<INode<TObject, TStateKey>> <>7__wrap2;

		INode<TObject, TStateKey> IEnumerator<INode<TObject, TStateKey>>.Current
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
		public <GetNeighborNodes>d__7(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = <>1__state;
			if ((uint)(num - -4) <= 1u || num == 1)
			{
				try
				{
					if (num == -4 || num == 1)
					{
						try
						{
						}
						finally
						{
							<>m__Finally2();
						}
					}
				}
				finally
				{
					<>m__Finally1();
				}
			}
			<>7__wrap1 = null;
			<>7__wrap2 = null;
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = <>1__state;
				ActionPlanner<TContext, TMemory, TObject, TStateKey> actionPlanner = <>4__this;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					<>1__state = -4;
					goto IL_009c;
				}
				<>1__state = -1;
				IEnumerable<StateConditionAndValue<TStateKey>> preconditions = from.GetPreconditions();
				<>7__wrap1 = preconditions.GetEnumerator();
				<>1__state = -3;
				goto IL_00b6;
				IL_009c:
				if (<>7__wrap2.MoveNext())
				{
					INode<TObject, TStateKey> current = <>7__wrap2.Current;
					<>2__current = current;
					<>1__state = 1;
					return true;
				}
				<>m__Finally2();
				<>7__wrap2 = null;
				goto IL_00b6;
				IL_00b6:
				if (<>7__wrap1.MoveNext())
				{
					StateConditionAndValue<TStateKey> current2 = <>7__wrap1.Current;
					<>7__wrap2 = actionPlanner.GetConditionConnectedActions(current2.Condition).GetEnumerator();
					<>1__state = -4;
					goto IL_009c;
				}
				<>m__Finally1();
				<>7__wrap1 = null;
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
			if (<>7__wrap1 != null)
			{
				<>7__wrap1.Dispose();
			}
		}

		private void <>m__Finally2()
		{
			<>1__state = -3;
			if (<>7__wrap2 != null)
			{
				<>7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<INode<TObject, TStateKey>> IEnumerable<INode<TObject, TStateKey>>.GetEnumerator()
		{
			<GetNeighborNodes>d__7 <GetNeighborNodes>d__;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				<GetNeighborNodes>d__ = this;
			}
			else
			{
				<GetNeighborNodes>d__ = new <GetNeighborNodes>d__7(0)
				{
					<>4__this = <>4__this
				};
			}
			<GetNeighborNodes>d__.from = <>3__from;
			return <GetNeighborNodes>d__;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<INode<TObject, TStateKey>>)this).GetEnumerator();
		}
	}

	private Dictionary<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>> _effectToActionMap;

	private Dictionary<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>> _conditionToNodeMap;

	public void Build(IEnumerable<IGoal<TObject, TStateKey>> goals, IEnumerable<IAction<TObject, TStateKey>> actions)
	{
		_effectToActionMap = new Dictionary<StateEffect<TStateKey>, List<IAction<TObject, TStateKey>>>();
		_conditionToNodeMap = new Dictionary<StateCondition<TStateKey>, List<INode<TObject, TStateKey>>>();
		foreach (IGoal<TObject, TStateKey> goal in goals)
		{
			IEnumerable<StateConditionAndValue<TStateKey>> preconditions = goal.GetPreconditions();
			if (preconditions == null)
			{
				continue;
			}
			foreach (StateConditionAndValue<TStateKey> item in preconditions)
			{
				RegisterNodeCondition(item.Condition, goal);
			}
		}
		foreach (IAction<TObject, TStateKey> action in actions)
		{
			IEnumerable<StateConditionAndValue<TStateKey>> preconditions2 = action.GetPreconditions();
			if (preconditions2 != null)
			{
				foreach (StateConditionAndValue<TStateKey> item2 in preconditions2)
				{
					RegisterNodeCondition(item2.Condition, action);
				}
			}
			IEnumerable<StateEffect<TStateKey>> effects = action.GetEffects();
			if (effects == null)
			{
				continue;
			}
			foreach (StateEffect<TStateKey> item3 in effects)
			{
				RegisterActionEffect(item3, action);
			}
		}
	}

	public virtual void Plan(TContext context, IAgent<TObject, TStateKey> agent, int maxDepth = -1)
	{
		IGoal<TObject, TStateKey> goal = agent.Goal;
		IList<INode<TObject, TStateKey>> plan = agent.Plan;
		agent.Pathfinder.FindPath(agent, goal, plan, (maxDepth < 0) ? goal.GetMaxDepth() : maxDepth);
	}

	public virtual bool ReassessPlan(TContext context, IAgent<TObject, TStateKey> agent, out bool modified)
	{
		IGoal<TObject, TStateKey> goal = agent.Goal;
		IList<INode<TObject, TStateKey>> plan = agent.Plan;
		modified = agent.Pathfinder.ReassessPath(agent, goal, plan);
		return plan.Count > 0;
	}

	private void RegisterActionEffect(StateEffect<TStateKey> effect, IAction<TObject, TStateKey> action)
	{
		if (!_effectToActionMap.TryGetValue(effect, out var value))
		{
			value = new List<IAction<TObject, TStateKey>>();
			_effectToActionMap.Add(effect, value);
		}
		value.Add(action);
	}

	private void RegisterNodeCondition(StateCondition<TStateKey> condition, INode<TObject, TStateKey> action)
	{
		if (!_conditionToNodeMap.TryGetValue(condition, out var value))
		{
			value = new List<INode<TObject, TStateKey>>();
			_conditionToNodeMap.Add(condition, value);
		}
		value.Add(action);
	}

	[IteratorStateMachine(typeof(ActionPlanner<, , , >.<GetNeighborNodes>d__7))]
	public IEnumerable<INode<TObject, TStateKey>> GetNeighborNodes(INode<TObject, TStateKey> from)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetNeighborNodes>d__7(-2)
		{
			<>4__this = this,
			<>3__from = from
		};
	}

	public int GetWeight(IAgent<TObject, TStateKey> agent, INode<TObject, TStateKey> from, INode<TObject, TStateKey> to)
	{
		return to.GetWeight(agent);
	}

	public bool HasPath(INode<TObject, TStateKey> src, INode<TObject, TStateKey> dst)
	{
		if (src == dst)
		{
			return true;
		}
		foreach (INode<TObject, TStateKey> neighborNode in GetNeighborNodes(src))
		{
			if (HasPath(neighborNode, dst))
			{
				return true;
			}
		}
		return false;
	}

	public void ToDotFileString(StringBuilder stringBuilder)
	{
		stringBuilder.AppendLine("digraph {");
		foreach (var (condition, list2) in _conditionToNodeMap)
		{
			foreach (INode<TObject, TStateKey> item in list2)
			{
				if (item is IGoal<TObject, TStateKey>)
				{
					stringBuilder.AppendFormat("\t{0} {1}\n", item, "[shape=box, style=\"rounded,filled\", fillcolor=yellow]");
				}
			}
			foreach (var (stateEffect2, list4) in _effectToActionMap)
			{
				if (!stateEffect2.CanSatisfy(condition))
				{
					continue;
				}
				foreach (INode<TObject, TStateKey> item2 in list2)
				{
					foreach (IAction<TObject, TStateKey> item3 in list4)
					{
						stringBuilder.AppendFormat("\t{0} -> {1}\n", item3, item2);
					}
				}
			}
		}
		stringBuilder.AppendLine("}");
	}

	[IteratorStateMachine(typeof(ActionPlanner<, , , >.<GetConditionConnectedActions>d__11))]
	public IEnumerable<INode<TObject, TStateKey>> GetConditionConnectedActions(StateCondition<TStateKey> condition)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetConditionConnectedActions>d__11(-2)
		{
			<>4__this = this,
			<>3__condition = condition
		};
	}

	[IteratorStateMachine(typeof(ActionPlanner<, , , >.<GetEffectConnectedActions>d__12))]
	public IEnumerable<INode<TObject, TStateKey>> GetEffectConnectedActions(StateEffect<TStateKey> effect)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetEffectConnectedActions>d__12(-2)
		{
			<>4__this = this,
			<>3__effect = effect
		};
	}

	public virtual bool CheckNodeReachable(INode<TObject, TStateKey> node)
	{
		foreach (StateConditionAndValue<TStateKey> precondition in node.GetPreconditions())
		{
			if (!GetConditionConnectedActions(precondition.Condition).Any())
			{
				return false;
			}
		}
		return true;
	}
}
