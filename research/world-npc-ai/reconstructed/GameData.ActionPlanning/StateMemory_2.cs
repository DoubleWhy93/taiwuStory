using System;
using System.Collections.Generic;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.State;

namespace GameData.ActionPlanning;

public class StateMemory<TObject, TStateKey> : IStateMemory<TObject, TStateKey>, INode<TObject, TStateKey>, IEquatable<INode<TObject, TStateKey>> where TStateKey : IStateKey<TStateKey>
{
	private readonly Dictionary<TStateKey, int> _currStates = new Dictionary<TStateKey, int>();

	private readonly List<StateConditionAndValue<TStateKey>> _stateConditions = new List<StateConditionAndValue<TStateKey>>();

	public int GetState(IAgent<TObject, TStateKey> agent, TStateKey key)
	{
		if (_currStates.TryGetValue(key, out var value))
		{
			return value;
		}
		value = agent.CalcCurrentState(this, key);
		if (value != int.MinValue)
		{
			SetState(key, value);
		}
		return value;
	}

	public void SetState(TStateKey key, int value)
	{
		_currStates[key] = value;
	}

	public IEnumerable<KeyValuePair<TStateKey, int>> GetStates()
	{
		return _currStates;
	}

	public IEnumerable<StateConditionAndValue<TStateKey>> GetPreconditions()
	{
		return _stateConditions;
	}

	public virtual void InitContext(IAgent<TObject, TStateKey> agent)
	{
		Inherit(agent.Memory);
		foreach (StateConditionAndValue<TStateKey> precondition in agent.Goal.GetPreconditions())
		{
			AddCondition(agent, precondition);
		}
	}

	public virtual void Inherit(IStateMemory<TObject, TStateKey> other)
	{
		_currStates.Clear();
		_stateConditions.Clear();
		foreach (KeyValuePair<TStateKey, int> state in other.GetStates())
		{
			_currStates.Add(state.Key, state.Value);
		}
		foreach (StateConditionAndValue<TStateKey> precondition in other.GetPreconditions())
		{
			_stateConditions.Add(precondition);
		}
	}

	public virtual void Clear()
	{
		_currStates.Clear();
		_stateConditions.Clear();
	}

	public bool ApplyEffect(StateEffect<TStateKey> stateEffect)
	{
		for (int num = _stateConditions.Count - 1; num >= 0; num--)
		{
			StateConditionAndValue<TStateKey> stateConditionAndValue = _stateConditions[num];
			if (stateEffect.CanSatisfy(stateConditionAndValue.Condition) && TryMatchAndInheritStateParameter(stateEffect.Key, stateConditionAndValue.Key))
			{
				_stateConditions.RemoveAt(num);
				return true;
			}
		}
		return false;
	}

	protected virtual bool TryMatchAndInheritStateParameter(TStateKey effectState, TStateKey conditionState)
	{
		return true;
	}

	public bool AddCondition(IAgent<TObject, TStateKey> agent, StateConditionAndValue<TStateKey> newCondition)
	{
		if (CheckCondition(agent, newCondition))
		{
			return true;
		}
		for (int num = _stateConditions.Count - 1; num >= 0; num--)
		{
			StateConditionAndValue<TStateKey> stateConditionAndValue = _stateConditions[num];
			if (newCondition.CheckConflict(stateConditionAndValue))
			{
				return false;
			}
			if (StateConditionAndValue<TStateKey>.TryMerge(newCondition, stateConditionAndValue, out var result))
			{
				_stateConditions[num] = result;
				return true;
			}
		}
		_stateConditions.Add(newCondition);
		return true;
	}

	public bool Equals(INode<TObject, TStateKey> other)
	{
		return this == other;
	}

	public IEnumerable<StateEffect<TStateKey>> GetEffects()
	{
		throw new NotImplementedException();
	}

	public bool HasDirectConnections()
	{
		throw new NotImplementedException();
	}

	public bool HasDirectConnection(INode<TObject, TStateKey> other)
	{
		throw new NotImplementedException();
	}

	public int GetWeight(IAgent<TObject, TStateKey> agent)
	{
		throw new NotImplementedException();
	}

	public IEnumerable<INode<TObject, TStateKey>> GetDirectConnections()
	{
		throw new NotImplementedException();
	}

	public bool CheckCondition(IAgent<TObject, TStateKey> agent, StateConditionAndValue<TStateKey> condition)
	{
		int state = GetState(agent, condition.Key);
		if (state == int.MinValue)
		{
			return false;
		}
		int num = condition.Value;
		if (!condition.IsConstValue)
		{
			int state2 = GetState(agent, condition.ReferenceKey);
			if (state2 == int.MinValue)
			{
				return false;
			}
			num += state2;
		}
		return StateConditionHelper.Check(condition.ConditionType, state, num);
	}
}
