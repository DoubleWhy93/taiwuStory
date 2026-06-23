using System;
using System.Collections.Generic;
using Config;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.State;
using GameData.Domains.Character;
using GameData.Domains.Item;

namespace GameData.ActionPlanning.MonthlyAI;

public class CharacterStateMemory : StateMemory<GameData.Domains.Character.Character, StateKey>, IContextArgGroup
{
	public GameData.Domains.Character.Character TargetChar = null;

	private readonly List<(EPlanningParameterType type, PlanningContextArg value)> _contextArgs = new List<(EPlanningParameterType, PlanningContextArg)>();

	public readonly ContextArgGroupHandle Args;

	public CharacterStateMemory()
	{
		Args = new ContextArgGroupHandle(this);
	}

	public override void InitContext(IAgent<GameData.Domains.Character.Character, StateKey> agent)
	{
		Inherit(agent.Memory);
		if (agent.Goal is CharacterGoalData characterGoalData)
		{
			PlanningGoalItem template = characterGoalData.Template;
			sbyte[] parameters = template.Parameters;
			if (parameters != null && parameters.Length > 0)
			{
				for (int i = 0; i < template.Parameters.Length; i++)
				{
					sbyte index = template.Parameters[i];
					PlanningParameterItem planningParameterItem = PlanningParameter.Instance[index];
					_contextArgs.Add((planningParameterItem.Type, characterGoalData.ContextArgs[i]));
				}
			}
		}
		foreach (StateConditionAndValue<StateKey> precondition in agent.Goal.GetPreconditions())
		{
			AddCondition(agent, precondition);
		}
	}

	public override void Inherit(IStateMemory<GameData.Domains.Character.Character, StateKey> other)
	{
		_contextArgs.Clear();
		if (other is CharacterStateMemory characterStateMemory)
		{
			TargetChar = characterStateMemory.TargetChar;
			_contextArgs.AddRange(characterStateMemory._contextArgs);
		}
		base.Inherit(other);
	}

	protected override bool TryMatchAndInheritStateParameter(StateKey effectState, StateKey conditionState)
	{
		if (effectState.StateTemplateId == conditionState.StateTemplateId)
		{
			return true;
		}
		PlanningStateItem template = conditionState.Template;
		PlanningStateItem template2 = effectState.Template;
		if (effectState.IsSubStateOf(conditionState))
		{
			if (template.InputParamType >= 0)
			{
				if (template.InputParamType == template2.InputParamType)
				{
					return true;
				}
				if (template2.OutputParamType < 0)
				{
					return false;
				}
				if (MatchParameterValue(template.InputParamType, template2.OutputParamType, template2.OutputParamValue))
				{
					return true;
				}
			}
			else if (template.OutputParamType >= 0 && template.OutputParamType == template2.OutputParamType)
			{
				return true;
			}
		}
		else if (conditionState.IsSubStateOf(effectState))
		{
			if (template2.InputParamType >= 0)
			{
				if (template.InputParamType >= 0)
				{
					return template2.InputParamType == template.InputParamType;
				}
				if (template.OutputParamType >= 0)
				{
					ContextArgGroupHandle args = Args;
					PlanningParameterItem planningParameterItem = PlanningParameter.Instance[template.OutputParamType];
					args[planningParameterItem.Type] = CreateArg(planningParameterItem, template.OutputParamValue);
					return true;
				}
			}
			else if (template2.OutputParamType >= 0)
			{
				return template.OutputParamType == template2.OutputParamType;
			}
		}
		return false;
	}

	private PlanningContextArg CreateArg(PlanningParameterItem parameterCfg, int outputValue)
	{
		EPlanningParameterValueType valueType = parameterCfg.ValueType;
		if (1 == 0)
		{
		}
		PlanningContextArg result = valueType switch
		{
			EPlanningParameterValueType.Int => outputValue, 
			EPlanningParameterValueType.Sbyte => (sbyte)outputValue, 
			EPlanningParameterValueType.Short => (short)outputValue, 
			EPlanningParameterValueType.Ushort => (ushort)outputValue, 
			EPlanningParameterValueType.Uint => (uint)outputValue, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	private bool MatchParameterValue(sbyte inputParameterType, sbyte outputParameterType, int outputValue)
	{
		PlanningParameterItem planningParameterItem = PlanningParameter.Instance[inputParameterType];
		PlanningParameterItem planningParameterItem2 = PlanningParameter.Instance[outputParameterType];
		if (inputParameterType == outputParameterType)
		{
			PlanningContextArg? planningContextArg = Args[planningParameterItem2.Type];
			bool hasValue = planningContextArg.HasValue;
			bool flag = hasValue;
			if (flag)
			{
				EPlanningParameterValueType valueType = planningParameterItem2.ValueType;
				if (1 == 0)
				{
				}
				bool flag2 = valueType switch
				{
					EPlanningParameterValueType.Int => (int)planningContextArg.Value == outputValue, 
					EPlanningParameterValueType.Sbyte => (sbyte)planningContextArg.Value == outputValue, 
					EPlanningParameterValueType.Short => (short)planningContextArg.Value == outputValue, 
					EPlanningParameterValueType.Ushort => (ushort)planningContextArg.Value == outputValue, 
					EPlanningParameterValueType.Uint => (ulong)(ushort)planningContextArg.Value == (ulong)outputValue, 
					_ => false, 
				};
				if (1 == 0)
				{
				}
				flag = flag2;
			}
			return flag;
		}
		if (planningParameterItem2.Type == EPlanningParameterType.ItemSubType && planningParameterItem.Type == EPlanningParameterType.ItemTemplate)
		{
			if (!Args[planningParameterItem2.Type].HasValue)
			{
				return false;
			}
			short num = (short)outputValue;
			return ItemTemplateHelper.GetItemSubType(Args.ItemType, Args.ItemTemplateId) == num;
		}
		return false;
	}

	public override void Clear()
	{
		ClearLocalValues();
		base.Clear();
	}

	private void ClearLocalValues()
	{
		TargetChar = null;
		_contextArgs.Clear();
	}

	PlanningContextArg? IContextArgGroup.GetArgOfType(EPlanningParameterType type)
	{
		foreach (var contextArg in _contextArgs)
		{
			if (contextArg.type == type)
			{
				return contextArg.value;
			}
		}
		return null;
	}

	void IContextArgGroup.SetArgOfType(EPlanningParameterType type, PlanningContextArg arg)
	{
		for (int i = 0; i < _contextArgs.Count; i++)
		{
			if (_contextArgs[i].type == type)
			{
				_contextArgs[i] = (type, arg);
				return;
			}
		}
		_contextArgs.Add((type, arg));
	}

	void IContextArgGroup.RemoveArgOfType(EPlanningParameterType type)
	{
		for (int i = 0; i < _contextArgs.Count; i++)
		{
			if (_contextArgs[i].type == type)
			{
				_contextArgs.RemoveAt(i);
				break;
			}
		}
	}
}
