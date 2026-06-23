using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Config;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.MonthlyAI.Node;
using GameData.ActionPlanning.State;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Item;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(IsExtensible = true, NoCopyConstructors = true, NotForDisplayModule = true)]
public class CharacterGoalData : ISerializableGameData, IContextArgGroup, IGoal<GameData.Domains.Character.Character, StateKey>, INode<GameData.Domains.Character.Character, StateKey>, IEquatable<INode<GameData.Domains.Character.Character, StateKey>>
{
	public enum EGoalState : sbyte
	{
		Queued,
		Primary,
		Secondary,
		Replaced,
		Achieved
	}

	private static class FieldIds
	{
		public const ushort GoalTemplateId = 0;

		public const ushort CreateDate = 1;

		public const ushort NextUpdateDate = 2;

		public const ushort PriorityDelta = 3;

		public const ushort State = 4;

		public const ushort Plan = 5;

		public const ushort TriggeredBoolStates = 6;

		public const ushort ContextArgs = 7;

		public const ushort CurrentAction = 8;

		public const ushort TriggeredIntStates = 9;

		public const ushort Count = 10;

		public static readonly string[] FieldId2FieldName = new string[10] { "GoalTemplateId", "CreateDate", "NextUpdateDate", "PriorityDelta", "State", "Plan", "TriggeredBoolStates", "ContextArgs", "CurrentAction", "TriggeredIntStates" };
	}

	[SerializableGameDataField(FieldIndex = 0)]
	public int GoalTemplateId;

	[SerializableGameDataField(FieldIndex = 1)]
	public int CreateDate;

	[SerializableGameDataField(FieldIndex = 2)]
	public int NextUpdateDate;

	[SerializableGameDataField(FieldIndex = 3)]
	public int PriorityDelta;

	[SerializableGameDataField(FieldIndex = 4)]
	private sbyte _state;

	[SerializableGameDataField(FieldIndex = 5)]
	public List<int> Plan;

	[SerializableGameDataField(FieldIndex = 6)]
	private List<int> _triggeredBoolStates;

	[SerializableGameDataField(FieldIndex = 7)]
	public PlanningContextArg[] ContextArgs;

	[SerializableGameDataField(FieldIndex = 8)]
	public CharacterActionData CurrentAction;

	[SerializableGameDataField(FieldIndex = 9)]
	private Dictionary<int, int> _triggeredIntStates;

	public bool Unreachable;

	public readonly ContextArgGroupHandle Args;

	public PlanningGoalNode TemplateNode => CharacterActionPlanner.Instance.GetGoalNode(GoalTemplateId);

	public PlanningGoalItem Template => PlanningGoal.Instance[GoalTemplateId];

	public int RemainingMonths => (Template.Duration > 0) ? Math.Max(NextUpdateDate - DomainManager.World.GetCurrDate(), 0) : (-1);

	public bool IsTimeout => Template.Duration > 0 && RemainingMonths <= 0;

	public EGoalState State
	{
		get
		{
			return (EGoalState)_state;
		}
		set
		{
			_state = (sbyte)value;
		}
	}

	public bool IsCurrent => State == EGoalState.Primary || State == EGoalState.Secondary;

	public int GetPriority(GameData.Domains.Character.Character character)
	{
		PlanningGoalItem template = Template;
		return template.BasePriority + PriorityDelta + template.MoralityPriority[character.GetBehaviorType()];
	}

	public bool Match(int templateId)
	{
		return templateId == GoalTemplateId;
	}

	public bool Match(int templateId, PlanningContextArg arg0)
	{
		int result;
		if (templateId == GoalTemplateId)
		{
			PlanningContextArg[] contextArgs = ContextArgs;
			if (contextArgs != null && contextArgs.Length >= 1)
			{
				result = (ContextArgs[0].Equals(arg0) ? 1 : 0);
				goto IL_002e;
			}
		}
		result = 0;
		goto IL_002e;
		IL_002e:
		return (byte)result != 0;
	}

	public bool Match(int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		int result;
		if (templateId == GoalTemplateId)
		{
			PlanningContextArg[] contextArgs = ContextArgs;
			if (contextArgs != null && contextArgs.Length >= 2 && ContextArgs[0].Equals(arg0))
			{
				result = (ContextArgs[1].Equals(arg1) ? 1 : 0);
				goto IL_0042;
			}
		}
		result = 0;
		goto IL_0042;
		IL_0042:
		return (byte)result != 0;
	}

	public bool Match(int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		int result;
		if (templateId == GoalTemplateId)
		{
			PlanningContextArg[] contextArgs = ContextArgs;
			if (contextArgs != null && contextArgs.Length >= 3 && ContextArgs[0].Equals(arg0) && ContextArgs[1].Equals(arg1))
			{
				result = (ContextArgs[2].Equals(arg2) ? 1 : 0);
				goto IL_0057;
			}
		}
		result = 0;
		goto IL_0057;
		IL_0057:
		return (byte)result != 0;
	}

	public void TryApplyEffect(StateEffect<StateKey> effect)
	{
		PlanningStateItem template = effect.Key.Template;
		if (effect.Key.Template.SensorType != 0)
		{
			return;
		}
		switch (template.ValueType)
		{
		case EPlanningStateValueType.Int:
			if (_triggeredIntStates == null)
			{
				_triggeredIntStates = new Dictionary<int, int>();
			}
			if (!_triggeredIntStates.TryAdd(template.TemplateId, 1))
			{
				_triggeredIntStates[template.TemplateId]++;
			}
			break;
		case EPlanningStateValueType.Bool:
			if (_triggeredBoolStates == null)
			{
				_triggeredBoolStates = new List<int>();
			}
			if (!_triggeredBoolStates.Contains(template.TemplateId))
			{
				_triggeredBoolStates.Add(template.TemplateId);
			}
			break;
		}
	}

	public void FillStateMemory(IStateMemory<GameData.Domains.Character.Character, StateKey> stateMemory)
	{
		if (_triggeredBoolStates != null)
		{
			foreach (int triggeredBoolState in _triggeredBoolStates)
			{
				stateMemory.SetState(triggeredBoolState, 1);
			}
		}
		if (_triggeredIntStates == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> triggeredIntState in _triggeredIntStates)
		{
			stateMemory.SetState(triggeredIntState.Key, triggeredIntState.Value);
		}
	}

	public CharacterGoalData(int templateId, int createDate, params PlanningContextArg[] args)
	{
		GoalTemplateId = templateId;
		CreateDate = createDate;
		ContextArgs = args;
		NextUpdateDate = CreateDate + Template.Duration;
		Args = new ContextArgGroupHandle(this);
	}

	public CharacterGoalData()
	{
		Args = new ContextArgGroupHandle(this);
	}

	public bool CheckParameters()
	{
		PlanningGoalItem template = Template;
		sbyte[] parameters = template.Parameters;
		int num = ((parameters != null) ? parameters.Length : 0);
		PlanningContextArg[] contextArgs = ContextArgs;
		int num2 = ((contextArgs != null) ? contextArgs.Length : 0);
		if (num != num2)
		{
			AdaptableLog.TagWarning("CharacterGoalData", $"{template.Name}: Incorrect arg count.\n{num} expected, {num2} given.\n{new StackTrace()}", appendWarningMessage: true);
			return false;
		}
		if (template.Parameters == null || ContextArgs == null)
		{
			return true;
		}
		for (int i = 0; i < template.Parameters.Length; i++)
		{
			sbyte index = template.Parameters[i];
			EPlanningParameterValueType valueType = PlanningParameter.Instance[index].ValueType;
			PlanningContextArg planningContextArg = ContextArgs[i];
			if (valueType != planningContextArg.ValueType)
			{
				AdaptableLog.TagWarning("CharacterGoalData", $"{Template.Name}: Incorrect arg type at index {i}.\n{valueType} expected, {planningContextArg.ValueType} given.\n{new StackTrace()}");
				return false;
			}
		}
		return true;
	}

	PlanningContextArg? IContextArgGroup.GetArgOfType(EPlanningParameterType type)
	{
		PlanningGoalItem template = Template;
		for (int i = 0; i < ContextArgs.Length; i++)
		{
			sbyte index = template.Parameters[i];
			if (PlanningParameter.Instance[index].Type == type)
			{
				return ContextArgs[i];
			}
		}
		throw new Exception($"Accessing invalid argument of type {type}.");
	}

	void IContextArgGroup.SetArgOfType(EPlanningParameterType type, PlanningContextArg arg)
	{
		PlanningGoalItem template = Template;
		for (int i = 0; i < ContextArgs.Length; i++)
		{
			sbyte index = template.Parameters[i];
			if (PlanningParameter.Instance[index].Type == type)
			{
				ContextArgs[i] = arg;
				return;
			}
		}
		throw new Exception($"Accessing invalid argument of type {type}.");
	}

	void IContextArgGroup.RemoveArgOfType(EPlanningParameterType type)
	{
		throw new NotSupportedException();
	}

	public void ResetPlan()
	{
		Plan?.Clear();
		_triggeredBoolStates?.Clear();
	}

	public void SetReplaced(int currDate)
	{
		State = EGoalState.Replaced;
		ResetPlan();
	}

	public void SetCurrent(bool isPrimary, int currDate)
	{
		State = (isPrimary ? EGoalState.Primary : EGoalState.Secondary);
	}

	public void SetAchieved(int currDate)
	{
		State = EGoalState.Achieved;
		ResetPlan();
	}

	public override string ToString()
	{
		PlanningGoalItem template = Template;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(template.Name);
		sbyte[] parameters = template.Parameters;
		if (parameters != null && parameters.Length > 0)
		{
			stringBuilder.Append('(');
			for (int i = 0; i < template.Parameters.Length; i++)
			{
				sbyte index = template.Parameters[i];
				EPlanningParameterType type = PlanningParameter.Instance[index].Type;
				if (i > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(Args.ArgToString(type, ContextArgs[i]));
			}
			stringBuilder.Append(')');
		}
		return stringBuilder.ToString();
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 19;
		num = ((Plan == null) ? (num + 2) : (num + (2 + 4 * Plan.Count)));
		num = ((_triggeredBoolStates == null) ? (num + 2) : (num + (2 + 4 * _triggeredBoolStates.Count)));
		num = ((ContextArgs == null) ? (num + 2) : (num + (2 + 8 * ContextArgs.Length)));
		num = ((CurrentAction == null) ? (num + 2) : (num + (2 + CurrentAction.GetSerializedSize())));
		num += SerializationHelper.DictionaryOfBasicTypePair.GetSerializedSize(_triggeredIntStates);
		return (num <= 4) ? num : ((num + 3) / 4 * 4);
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 10;
		ptr += 2;
		*(int*)ptr = GoalTemplateId;
		ptr += 4;
		*(int*)ptr = CreateDate;
		ptr += 4;
		*(int*)ptr = NextUpdateDate;
		ptr += 4;
		*(int*)ptr = PriorityDelta;
		ptr += 4;
		*ptr = (byte)_state;
		ptr++;
		if (Plan != null)
		{
			int count = Plan.Count;
			Tester.Assert(count <= 65535);
			*(ushort*)ptr = (ushort)count;
			ptr += 2;
			for (int i = 0; i < count; i++)
			{
				*(int*)(ptr + (nint)i * (nint)4) = Plan[i];
			}
			ptr += 4 * count;
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (_triggeredBoolStates != null)
		{
			int count2 = _triggeredBoolStates.Count;
			Tester.Assert(count2 <= 65535);
			*(ushort*)ptr = (ushort)count2;
			ptr += 2;
			for (int j = 0; j < count2; j++)
			{
				*(int*)(ptr + (nint)j * (nint)4) = _triggeredBoolStates[j];
			}
			ptr += 4 * count2;
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (ContextArgs != null)
		{
			int num = ContextArgs.Length;
			Tester.Assert(num <= 65535);
			*(ushort*)ptr = (ushort)num;
			ptr += 2;
			for (int k = 0; k < num; k++)
			{
				ptr += ContextArgs[k].Serialize(ptr);
			}
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		if (CurrentAction != null)
		{
			byte* ptr2 = ptr;
			ptr += 2;
			int num2 = CurrentAction.Serialize(ptr);
			ptr += num2;
			Tester.Assert(num2 <= 65535);
			*(ushort*)ptr2 = (ushort)num2;
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		ptr += SerializationHelper.DictionaryOfBasicTypePair.Serialize(ptr, ref _triggeredIntStates);
		int num3 = (int)(ptr - pData);
		return (num3 <= 4) ? num3 : ((num3 + 3) / 4 * 4);
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			GoalTemplateId = *(int*)ptr;
			ptr += 4;
		}
		if (num > 1)
		{
			CreateDate = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			NextUpdateDate = *(int*)ptr;
			ptr += 4;
		}
		if (num > 3)
		{
			PriorityDelta = *(int*)ptr;
			ptr += 4;
		}
		if (num > 4)
		{
			_state = (sbyte)(*ptr);
			ptr++;
		}
		if (num > 5)
		{
			ushort num2 = *(ushort*)ptr;
			ptr += 2;
			if (num2 > 0)
			{
				if (Plan == null)
				{
					Plan = new List<int>(num2);
				}
				else
				{
					Plan.Clear();
				}
				for (int i = 0; i < num2; i++)
				{
					Plan.Add(*(int*)(ptr + (nint)i * (nint)4));
				}
				ptr += 4 * num2;
			}
			else
			{
				Plan?.Clear();
			}
		}
		if (num > 6)
		{
			ushort num3 = *(ushort*)ptr;
			ptr += 2;
			if (num3 > 0)
			{
				if (_triggeredBoolStates == null)
				{
					_triggeredBoolStates = new List<int>(num3);
				}
				else
				{
					_triggeredBoolStates.Clear();
				}
				for (int j = 0; j < num3; j++)
				{
					_triggeredBoolStates.Add(*(int*)(ptr + (nint)j * (nint)4));
				}
				ptr += 4 * num3;
			}
			else
			{
				_triggeredBoolStates?.Clear();
			}
		}
		if (num > 7)
		{
			ushort num4 = *(ushort*)ptr;
			ptr += 2;
			if (num4 > 0)
			{
				if (ContextArgs == null || ContextArgs.Length != num4)
				{
					ContextArgs = new PlanningContextArg[num4];
				}
				for (int k = 0; k < num4; k++)
				{
					PlanningContextArg planningContextArg = default(PlanningContextArg);
					ptr += planningContextArg.Deserialize(ptr);
					ContextArgs[k] = planningContextArg;
				}
			}
			else
			{
				ContextArgs = null;
			}
		}
		if (num > 8)
		{
			ushort num5 = *(ushort*)ptr;
			ptr += 2;
			if (num5 > 0)
			{
				if (CurrentAction == null)
				{
					CurrentAction = new CharacterActionData();
				}
				ptr += CurrentAction.Deserialize(ptr);
			}
			else
			{
				CurrentAction = null;
			}
		}
		if (num > 9)
		{
			ptr += SerializationHelper.DictionaryOfBasicTypePair.Deserialize(ptr, ref _triggeredIntStates);
		}
		int num6 = (int)(ptr - pData);
		return (num6 <= 4) ? num6 : ((num6 + 3) / 4 * 4);
	}

	public int GetMaxDepth()
	{
		return TemplateNode.GetMaxDepth();
	}

	public bool AllowNodeInPath(INode<GameData.Domains.Character.Character, StateKey> node)
	{
		return TemplateNode.AllowNodeInPath(node);
	}

	public bool IsValid(GameData.Domains.Character.Character character)
	{
		if (!TemplateNode.IsValid(character))
		{
			return false;
		}
		EPlanningGoalValidator[] validators = Template.Validators;
		if (validators == null || validators.Length <= 0)
		{
			return true;
		}
		EPlanningGoalValidator[] validators2 = Template.Validators;
		for (int i = 0; i < validators2.Length; i++)
		{
			switch (validators2[i])
			{
			case EPlanningGoalValidator.CharacterOwnItem:
			{
				ItemBase itemBase = DomainManager.Item.TryGetBaseItem(Args.ItemType, Args.ItemId);
				if (itemBase == null)
				{
					return false;
				}
				ItemKey itemKey = itemBase.GetItemKey();
				if (!character.GetInventory().Items.ContainsKey(itemKey) && !character.GetEquipment().Exist(itemKey))
				{
					return false;
				}
				break;
			}
			case EPlanningGoalValidator.TargetCharIsNotNearbyFree:
			{
				int targetCharId = Args.TargetCharId;
				if (!DomainManager.Character.TryGetElement_Objects(targetCharId, out var element))
				{
					return true;
				}
				Location location = element.GetLocation();
				if (!location.IsValid())
				{
					return true;
				}
				Location location2 = character.GetLocation();
				if (location2.AreaId != location.AreaId)
				{
					return true;
				}
				byte areaSize = DomainManager.Map.GetAreaSize(location2.AreaId);
				ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(location2.BlockId, areaSize);
				ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(location.BlockId, areaSize);
				return byteCoordinate.GetManhattanDistance(byteCoordinate2) > 3;
			}
			}
		}
		return true;
	}

	public bool Equals(INode<GameData.Domains.Character.Character, StateKey> other)
	{
		return this == other;
	}

	public IEnumerable<StateEffect<StateKey>> GetEffects()
	{
		return TemplateNode.GetEffects();
	}

	public IEnumerable<StateConditionAndValue<StateKey>> GetPreconditions()
	{
		return TemplateNode.GetPreconditions();
	}

	public IEnumerable<INode<GameData.Domains.Character.Character, StateKey>> GetDirectConnections()
	{
		return TemplateNode.GetDirectConnections();
	}

	public bool HasDirectConnections()
	{
		return TemplateNode.HasDirectConnections();
	}

	public bool HasDirectConnection(INode<GameData.Domains.Character.Character, StateKey> other)
	{
		return TemplateNode.HasDirectConnection(other);
	}

	public int GetWeight(IAgent<GameData.Domains.Character.Character, StateKey> agent)
	{
		return TemplateNode.GetWeight(agent);
	}
}
