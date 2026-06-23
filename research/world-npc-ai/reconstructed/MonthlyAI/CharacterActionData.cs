using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Config;
using GameData.ActionPlanning.MonthlyAI.Node;
using GameData.Domains;
using GameData.Domains.Character;
using GameData.Domains.Map;
using GameData.Serializer;
using GameData.Utilities;

namespace GameData.ActionPlanning.MonthlyAI;

[SerializableGameData(IsExtensible = true, NoCopyConstructors = true, NotForDisplayModule = true)]
public class CharacterActionData : ISerializableGameData
{
	public enum EActionState : sbyte
	{
		Created,
		Started,
		Arrived,
		Finished
	}

	private static class FieldIds
	{
		public const ushort ActionTemplateId = 0;

		public const ushort CurrPhase = 1;

		public const ushort Succeed = 2;

		public const ushort TargetCharIds = 3;

		public const ushort TargetLocation = 4;

		public const ushort Implementation = 5;

		public const ushort State = 6;

		public const ushort Count = 7;

		public static readonly string[] FieldId2FieldName = new string[7] { "ActionTemplateId", "CurrPhase", "Succeed", "TargetCharIds", "TargetLocation", "Implementation", "State" };
	}

	[CompilerGenerated]
	private sealed class <GetTargetCharacters>d__34 : IEnumerable<GameData.Domains.Character.Character>, IEnumerable, IEnumerator<GameData.Domains.Character.Character>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private GameData.Domains.Character.Character <>2__current;

		private int <>l__initialThreadId;

		public CharacterActionData <>4__this;

		private int[] <>s__1;

		private int <>s__2;

		private int <targetCharId>5__3;

		private GameData.Domains.Character.Character <targetChar>5__4;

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
		public <GetTargetCharacters>d__34(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			<>s__1 = null;
			<targetChar>5__4 = null;
			<>1__state = -2;
		}

		private bool MoveNext()
		{
			int num = <>1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				<>1__state = -1;
				goto IL_0085;
			}
			<>1__state = -1;
			<>s__1 = <>4__this.TargetCharIds;
			<>s__2 = 0;
			goto IL_009b;
			IL_0085:
			<targetChar>5__4 = null;
			<>s__2++;
			goto IL_009b;
			IL_009b:
			if (<>s__2 < <>s__1.Length)
			{
				<targetCharId>5__3 = <>s__1[<>s__2];
				if (DomainManager.Character.TryGetElement_Objects(<targetCharId>5__3, out <targetChar>5__4))
				{
					<>2__current = <targetChar>5__4;
					<>1__state = 1;
					return true;
				}
				goto IL_0085;
			}
			<>s__1 = null;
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
			<GetTargetCharacters>d__34 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetTargetCharacters>d__34(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GameData.Domains.Character.Character>)this).GetEnumerator();
		}
	}

	[SerializableGameDataField]
	public int ActionTemplateId;

	[SerializableGameDataField]
	public int CurrPhase;

	[SerializableGameDataField]
	public bool Succeed;

	[SerializableGameDataField]
	public int[] TargetCharIds;

	[SerializableGameDataField]
	public Location TargetLocation = Location.Invalid;

	[SerializableGameDataField(SerializationHandler = "this")]
	public ICharacterActionImpl Implementation;

	[SerializableGameDataField]
	private sbyte _state;

	public GameData.Domains.Character.Character Character;

	public int TargetCharId
	{
		get
		{
			int[] targetCharIds = TargetCharIds;
			return (targetCharIds != null && targetCharIds.Length == 1) ? TargetCharIds[0] : (-1);
		}
		set
		{
			int[] targetCharIds = TargetCharIds;
			if (targetCharIds != null && targetCharIds.Length == 1)
			{
				TargetCharIds[0] = value;
				return;
			}
			TargetCharIds = new int[1] { value };
		}
	}

	public bool TargetIsTaiwu
	{
		get
		{
			int[] targetCharIds = TargetCharIds;
			return targetCharIds != null && targetCharIds.Length == 1 && TargetCharIds[0] == DomainManager.Taiwu.GetTaiwuCharId();
		}
	}

	public bool TargetIsTaiwuGroupMember
	{
		get
		{
			int[] targetCharIds = TargetCharIds;
			return targetCharIds != null && targetCharIds.Length == 1 && DomainManager.Taiwu.IsInGroup(TargetCharIds[0]);
		}
	}

	public GameData.Domains.Character.Character TargetChar
	{
		get
		{
			int[] targetCharIds = TargetCharIds;
			GameData.Domains.Character.Character element;
			return (targetCharIds != null && targetCharIds.Length == 1 && DomainManager.Character.TryGetElement_Objects(TargetCharIds[0], out element)) ? element : null;
		}
	}

	public PlanningActionItem Template => PlanningAction.Instance[ActionTemplateId];

	public PlanningActionNode ActionNode => CharacterActionPlanner.Instance.GetActionNode(ActionTemplateId);

	public bool IsValid => CheckTargetsValid() && Implementation != null && Implementation.CheckValid(Character, this);

	public EActionState State
	{
		get
		{
			return (EActionState)_state;
		}
		set
		{
			_state = (sbyte)value;
		}
	}

	public bool HasStarted => State >= EActionState.Started;

	public bool HasArrived => State >= EActionState.Arrived;

	public bool InProgress
	{
		get
		{
			EActionState state = State;
			return state > EActionState.Created && state < EActionState.Finished;
		}
	}

	public CharacterActionData(GameData.Domains.Character.Character character, int actionTemplateId, ICharacterActionImpl implementation)
	{
		Character = character;
		ActionTemplateId = actionTemplateId;
		Implementation = implementation;
	}

	[IteratorStateMachine(typeof(<GetTargetCharacters>d__34))]
	public IEnumerable<GameData.Domains.Character.Character> GetTargetCharacters()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetTargetCharacters>d__34(-2)
		{
			<>4__this = this
		};
	}

	public Location GetActualTargetLocation()
	{
		if (TargetLocation.IsValid())
		{
			return TargetLocation;
		}
		int[] targetCharIds = TargetCharIds;
		if (targetCharIds == null || targetCharIds.Length != 1)
		{
			return Character.GetValidLocation();
		}
		int objectId = TargetCharIds[0];
		if (DomainManager.Character.TryGetElement_Objects(objectId, out var element))
		{
			return element.GetValidLocation();
		}
		if (DomainManager.Character.TryGetElement_Graves(objectId, out var element2))
		{
			return element2.GetLocation();
		}
		return Location.Invalid;
	}

	public bool CheckTargetsValid()
	{
		PlanningActionItem template = Template;
		EPlanningActionCharacterSelectCountType characterSelectCountType = template.CharacterSelectCountType;
		if ((uint)characterSelectCountType <= 1u)
		{
			int[] targetCharIds = TargetCharIds;
			if (targetCharIds == null || targetCharIds.Length <= 0)
			{
				return false;
			}
			int[] targetCharIds2 = TargetCharIds;
			foreach (int objectId in targetCharIds2)
			{
				if (!DomainManager.Character.TryGetElement_Objects(objectId, out var element))
				{
					return false;
				}
				if (template.TargetMatcher >= 0 && !CharacterMatcher.Instance[template.TargetMatcher].Match(element))
				{
					return false;
				}
			}
		}
		return true;
	}

	public override string ToString()
	{
		return $"{PlanningAction.Instance.GetRefName(ActionTemplateId)}({ActionTemplateId})";
	}

	public CharacterActionData()
	{
	}

	private int GetSerializedSize(ICharacterActionImpl target)
	{
		return (4 + target?.GetSerializedSize()).GetValueOrDefault();
	}

	private unsafe int Serialize(byte* pData, ICharacterActionImpl target)
	{
		byte* ptr = pData;
		if (target != null)
		{
			byte* ptr2 = ptr;
			ptr += 4;
			int num = target.Serialize(ptr);
			ptr += num;
			*(int*)ptr2 = num;
		}
		else
		{
			*(int*)ptr = 0;
			ptr += 4;
		}
		return (int)(ptr - pData);
	}

	private unsafe int Deserialize(byte* pData, ref ICharacterActionImpl target)
	{
		byte* ptr = pData;
		uint num = *(uint*)ptr;
		ptr += 4;
		if (num != 0)
		{
			Tester.Assert(target == null);
			target = ActionNode.CreateImplementation();
			ptr += target.Deserialize(ptr);
		}
		else
		{
			target = null;
		}
		return (int)(ptr - pData);
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		int num = 16;
		num = ((TargetCharIds == null) ? (num + 2) : (num + (2 + 4 * TargetCharIds.Length)));
		num += GetSerializedSize(Implementation);
		return (num <= 4) ? num : ((num + 3) / 4 * 4);
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		*(short*)ptr = 7;
		ptr += 2;
		*(int*)ptr = ActionTemplateId;
		ptr += 4;
		*(int*)ptr = CurrPhase;
		ptr += 4;
		*ptr = (Succeed ? ((byte)1) : ((byte)0));
		ptr++;
		if (TargetCharIds != null)
		{
			int num = TargetCharIds.Length;
			Tester.Assert(num <= 65535);
			*(ushort*)ptr = (ushort)num;
			ptr += 2;
			for (int i = 0; i < num; i++)
			{
				*(int*)(ptr + (nint)i * (nint)4) = TargetCharIds[i];
			}
			ptr += 4 * num;
		}
		else
		{
			*(short*)ptr = 0;
			ptr += 2;
		}
		ptr += TargetLocation.Serialize(ptr);
		ptr += Serialize(ptr, Implementation);
		*ptr = (byte)_state;
		ptr++;
		int num2 = (int)(ptr - pData);
		return (num2 <= 4) ? num2 : ((num2 + 3) / 4 * 4);
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		ushort num = *(ushort*)ptr;
		ptr += 2;
		if (num > 0)
		{
			ActionTemplateId = *(int*)ptr;
			ptr += 4;
		}
		if (num > 1)
		{
			CurrPhase = *(int*)ptr;
			ptr += 4;
		}
		if (num > 2)
		{
			Succeed = *ptr != 0;
			ptr++;
		}
		if (num > 3)
		{
			ushort num2 = *(ushort*)ptr;
			ptr += 2;
			if (num2 > 0)
			{
				if (TargetCharIds == null || TargetCharIds.Length != num2)
				{
					TargetCharIds = new int[num2];
				}
				for (int i = 0; i < num2; i++)
				{
					TargetCharIds[i] = *(int*)(ptr + (nint)i * (nint)4);
				}
				ptr += 4 * num2;
			}
			else
			{
				TargetCharIds = null;
			}
		}
		if (num > 4)
		{
			ptr += TargetLocation.Deserialize(ptr);
		}
		if (num > 5)
		{
			ptr += Deserialize(ptr, ref Implementation);
		}
		if (num > 6)
		{
			_state = (sbyte)(*ptr);
			ptr++;
		}
		int num3 = (int)(ptr - pData);
		return (num3 <= 4) ? num3 : ((num3 + 3) / 4 * 4);
	}
}
