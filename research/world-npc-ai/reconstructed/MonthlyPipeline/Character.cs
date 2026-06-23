using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CompDevLib.Interpreter;
using Config;
using Config.Common;
using Config.ConfigCells;
using Config.ConfigCells.Character;
using GameData.Achievement;
using GameData.ActionPlanning.Interface;
using GameData.ActionPlanning.MonthlyAI;
using GameData.ActionPlanning.MonthlyAI.Node;
using GameData.ActionPlanning.State;
using GameData.Combat.Math;
using GameData.Common;
using GameData.Dependencies;
using GameData.DomainEvents;
using GameData.Domains.Adventure;
using GameData.Domains.Building;
using GameData.Domains.Character.Ai;
using GameData.Domains.Character.Ai.GeneralAction.BehaviorAction;
using GameData.Domains.Character.Ai.GeneralAction.LifeSkillRandom;
using GameData.Domains.Character.Ai.GeneralAction.SocialStatusRandom;
using GameData.Domains.Character.Ai.GeneralAction.TeachRandom;
using GameData.Domains.Character.Ai.GeneralAction.WealthDemand;
using GameData.Domains.Character.Alertness;
using GameData.Domains.Character.AvatarSystem;
using GameData.Domains.Character.AvatarSystem.AvatarRes;
using GameData.Domains.Character.Creation;
using GameData.Domains.Character.Display;
using GameData.Domains.Character.Mission;
using GameData.Domains.Character.ParallelModifications;
using GameData.Domains.Character.Relation;
using GameData.Domains.Character.TemporaryModification;
using GameData.Domains.Combat;
using GameData.Domains.CombatSkill;
using GameData.Domains.Extra;
using GameData.Domains.Global;
using GameData.Domains.Global.Inscription;
using GameData.Domains.Information;
using GameData.Domains.Information.Collection;
using GameData.Domains.Item;
using GameData.Domains.Item.Filters;
using GameData.Domains.LifeRecord;
using GameData.Domains.Map;
using GameData.Domains.Organization;
using GameData.Domains.SpecialEffect;
using GameData.Domains.Taiwu;
using GameData.Domains.Taiwu.Profession;
using GameData.Domains.Taiwu.Profession.SkillsData;
using GameData.Domains.Taiwu.VillagerRole;
using GameData.Domains.TaiwuEvent;
using GameData.Domains.TaiwuEvent.DisplayEvent;
using GameData.Domains.TaiwuEvent.EventHelper;
using GameData.Domains.World;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Serializer;
using GameData.Utilities;
using Redzen.Random;

namespace GameData.Domains.Character;

[SerializableGameData(NotForDisplayModule = true)]
public class Character : BaseGameDataObject, ISerializableGameData, IValueSelector
{
	internal class FixedFieldInfos
	{
		public const uint Id_Offset = 0u;

		public const int Id_Size = 4;

		public const uint TemplateId_Offset = 4u;

		public const int TemplateId_Size = 2;

		public const uint CreatingType_Offset = 6u;

		public const int CreatingType_Size = 1;

		public const uint Gender_Offset = 7u;

		public const int Gender_Size = 1;

		public const uint ActualAge_Offset = 8u;

		public const int ActualAge_Size = 2;

		public const uint BirthMonth_Offset = 10u;

		public const int BirthMonth_Size = 1;

		public const uint Happiness_Offset = 11u;

		public const int Happiness_Size = 1;

		public const uint BaseMorality_Offset = 12u;

		public const int BaseMorality_Size = 2;

		public const uint OrganizationInfo_Offset = 14u;

		public const int OrganizationInfo_Size = 8;

		public const uint IdealSect_Offset = 22u;

		public const int IdealSect_Size = 1;

		public const uint LifeSkillTypeInterest_Offset = 23u;

		public const int LifeSkillTypeInterest_Size = 1;

		public const uint CombatSkillTypeInterest_Offset = 24u;

		public const int CombatSkillTypeInterest_Size = 1;

		public const uint MainAttributeInterest_Offset = 25u;

		public const int MainAttributeInterest_Size = 1;

		public const uint Transgender_Offset = 26u;

		public const int Transgender_Size = 1;

		public const uint Bisexual_Offset = 27u;

		public const int Bisexual_Size = 1;

		public const uint XiangshuType_Offset = 28u;

		public const int XiangshuType_Size = 1;

		public const uint MonkType_Offset = 29u;

		public const int MonkType_Size = 1;

		public const uint BaseMainAttributes_Offset = 30u;

		public const int BaseMainAttributes_Size = 12;

		public const uint Health_Offset = 42u;

		public const int Health_Size = 2;

		public const uint BaseMaxHealth_Offset = 44u;

		public const int BaseMaxHealth_Size = 2;

		public const uint DisorderOfQi_Offset = 46u;

		public const int DisorderOfQi_Size = 2;

		public const uint HaveLeftArm_Offset = 48u;

		public const int HaveLeftArm_Size = 1;

		public const uint HaveRightArm_Offset = 49u;

		public const int HaveRightArm_Size = 1;

		public const uint HaveLeftLeg_Offset = 50u;

		public const int HaveLeftLeg_Size = 1;

		public const uint HaveRightLeg_Offset = 51u;

		public const int HaveRightLeg_Size = 1;

		public const uint Injuries_Offset = 52u;

		public const int Injuries_Size = 16;

		public const uint ExtraNeili_Offset = 68u;

		public const int ExtraNeili_Size = 4;

		public const uint ConsummateLevel_Offset = 72u;

		public const int ConsummateLevel_Size = 1;

		public const uint BaseLifeSkillQualifications_Offset = 73u;

		public const int BaseLifeSkillQualifications_Size = 32;

		public const uint LifeSkillQualificationGrowthType_Offset = 105u;

		public const int LifeSkillQualificationGrowthType_Size = 1;

		public const uint BaseCombatSkillQualifications_Offset = 106u;

		public const int BaseCombatSkillQualifications_Size = 28;

		public const uint CombatSkillQualificationGrowthType_Offset = 134u;

		public const int CombatSkillQualificationGrowthType_Size = 1;

		public const uint Resources_Offset = 135u;

		public const int Resources_Size = 32;

		public const uint LovingItemSubType_Offset = 167u;

		public const int LovingItemSubType_Size = 2;

		public const uint HatingItemSubType_Offset = 169u;

		public const int HatingItemSubType_Size = 2;

		public const uint FullName_Offset = 171u;

		public const int FullName_Size = 10;

		public const uint MonasticTitle_Offset = 181u;

		public const int MonasticTitle_Size = 4;

		public const uint Genome_Offset = 185u;

		public const int Genome_Size = 64;

		public const uint CurrMainAttributes_Offset = 249u;

		public const int CurrMainAttributes_Size = 12;

		public const uint Poisoned_Offset = 261u;

		public const int Poisoned_Size = 24;

		public const uint CurrNeili_Offset = 285u;

		public const int CurrNeili_Size = 4;

		public const uint LoopingNeigong_Offset = 289u;

		public const int LoopingNeigong_Size = 2;

		public const uint BaseNeiliAllocation_Offset = 291u;

		public const int BaseNeiliAllocation_Size = 8;

		public const uint ExtraNeiliAllocation_Offset = 299u;

		public const int ExtraNeiliAllocation_Size = 8;

		public const uint BaseNeiliProportionOfFiveElements_Offset = 307u;

		public const int BaseNeiliProportionOfFiveElements_Size = 8;

		public const uint HobbyExpirationDate_Offset = 315u;

		public const int HobbyExpirationDate_Size = 4;

		public const uint LovingItemRevealed_Offset = 319u;

		public const int LovingItemRevealed_Size = 1;

		public const uint HatingItemRevealed_Offset = 320u;

		public const int HatingItemRevealed_Size = 1;

		public const uint LegitimateBoysCount_Offset = 321u;

		public const int LegitimateBoysCount_Size = 1;

		public const uint BirthLocation_Offset = 322u;

		public const int BirthLocation_Size = 4;

		public const uint Location_Offset = 326u;

		public const int Location_Size = 4;

		public const uint Equipment_Offset = 330u;

		public const int Equipment_Size = 136;

		public const uint EatingItems_Offset = 466u;

		public const int EatingItems_Size = 90;

		public const uint EquippedCombatSkills_Offset = 556u;

		public const int EquippedCombatSkills_Size = 96;

		public const uint CombatSkillAttainmentPanels_Offset = 652u;

		public const int CombatSkillAttainmentPanels_Size = 252;

		public const uint PreexistenceCharIds_Offset = 904u;

		public const int PreexistenceCharIds_Size = 40;

		public const uint XiangshuInfection_Offset = 944u;

		public const int XiangshuInfection_Size = 1;

		public const uint CurrAge_Offset = 945u;

		public const int CurrAge_Size = 2;

		public const uint Exp_Offset = 947u;

		public const int Exp_Size = 4;

		public const uint ExternalRelationState_Offset = 951u;

		public const int ExternalRelationState_Size = 8;

		public const uint KidnapperId_Offset = 959u;

		public const int KidnapperId_Size = 4;

		public const uint LeaderId_Offset = 963u;

		public const int LeaderId_Size = 4;

		public const uint FactionId_Offset = 967u;

		public const int FactionId_Size = 4;

		public const uint ExtraNeiliAllocationProgress_Offset = 971u;

		public const int ExtraNeiliAllocationProgress_Size = 16;

		public const uint UsedQualificationPotential_Offset = 987u;

		public const int UsedQualificationPotential_Size = 2;
	}

	public class ProtagonistFeatureRelatedStatus
	{
		public List<GameData.Domains.CombatSkill.CombatSkill> CombatSkills;

		public List<GameData.Domains.Item.SkillBook> LifeSkillBooks;

		public bool AddFeatureLongevity;

		public bool CreateCloseFriend;

		public Dictionary<short, List<ItemKey>> CustomItems;

		public ProtagonistFeatureRelatedStatus(List<GameData.Domains.CombatSkill.CombatSkill> combatSkills)
		{
			CombatSkills = combatSkills;
			CreateCloseFriend = false;
		}
	}

	[CompilerGenerated]
	private sealed class <GetAnimalEquipmentIndexes>d__591 : IEnumerable<sbyte>, IEnumerable, IEnumerator<sbyte>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private sbyte <>2__current;

		private int <>l__initialThreadId;

		public Character <>4__this;

		sbyte IEnumerator<sbyte>.Current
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
		public <GetAnimalEquipmentIndexes>d__591(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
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
				<>2__current = 12;
				<>1__state = 1;
				return true;
			case 1:
				<>1__state = -1;
				<>2__current = 13;
				<>1__state = 2;
				return true;
			case 2:
				<>1__state = -1;
				return false;
			}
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
		IEnumerator<sbyte> IEnumerable<sbyte>.GetEnumerator()
		{
			<GetAnimalEquipmentIndexes>d__591 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetAnimalEquipmentIndexes>d__591(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<sbyte>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <GetInvokedSolarTerm>d__679 : IEnumerable<SolarTermItem>, IEnumerable, IEnumerator<SolarTermItem>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private SolarTermItem <>2__current;

		private int <>l__initialThreadId;

		public Character <>4__this;

		private List<sbyte> <validSolarTypes>5__1;

		private sbyte <month>5__2;

		private int <i>5__3;

		private ItemKey <itemKey>5__4;

		private TeaWineItem <config>5__5;

		private IEnumerator<SolarTermItem> <>s__6;

		private SolarTermItem <solar>5__7;

		SolarTermItem IEnumerator<SolarTermItem>.Current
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
		public <GetInvokedSolarTerm>d__679(int <>1__state)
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
			<validSolarTypes>5__1 = null;
			<config>5__5 = null;
			<>s__6 = null;
			<solar>5__7 = null;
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
					goto IL_01bc;
				}
				<>1__state = -1;
				<validSolarTypes>5__1 = ObjectPool<List<sbyte>>.Instance.Get();
				<validSolarTypes>5__1.Clear();
				<i>5__3 = 0;
				while (<i>5__3 < 9)
				{
					<itemKey>5__4 = <>4__this._eatingItems.Get(<i>5__3);
					if (<itemKey>5__4.ItemType == 9)
					{
						<config>5__5 = Config.TeaWine.Instance[<itemKey>5__4.TemplateId];
						if (<config>5__5.ItemSubType == 901 && <config>5__5.SolarTermType >= 0)
						{
							if (!<validSolarTypes>5__1.Contains(<config>5__5.SolarTermType))
							{
								<validSolarTypes>5__1.Add(<config>5__5.SolarTermType);
							}
							<config>5__5 = null;
						}
					}
					<i>5__3++;
				}
				<month>5__2 = DomainManager.World.GetCurrMonthInYear();
				<>s__6 = ((IEnumerable<SolarTermItem>)SolarTerm.Instance).GetEnumerator();
				<>1__state = -3;
				goto IL_01c3;
				IL_01bc:
				<solar>5__7 = null;
				goto IL_01c3;
				IL_01c3:
				if (<>s__6.MoveNext())
				{
					<solar>5__7 = <>s__6.Current;
					if (<solar>5__7.Month == <month>5__2 && <validSolarTypes>5__1.Contains(<solar>5__7.Type))
					{
						<>2__current = <solar>5__7;
						<>1__state = 1;
						return true;
					}
					goto IL_01bc;
				}
				<>m__Finally1();
				<>s__6 = null;
				ObjectPool<List<sbyte>>.Instance.Return(<validSolarTypes>5__1);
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
			if (<>s__6 != null)
			{
				<>s__6.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<SolarTermItem> IEnumerable<SolarTermItem>.GetEnumerator()
		{
			<GetInvokedSolarTerm>d__679 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetInvokedSolarTerm>d__679(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<SolarTermItem>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <GetValidAnimalEquipment>d__590 : IEnumerable<ItemKey>, IEnumerable, IEnumerator<ItemKey>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private ItemKey <>2__current;

		private int <>l__initialThreadId;

		public Character <>4__this;

		private IEnumerator<sbyte> <>s__1;

		private sbyte <index>5__2;

		private ItemKey <carrier>5__3;

		ItemKey IEnumerator<ItemKey>.Current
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
		public <GetValidAnimalEquipment>d__590(int <>1__state)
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
			<>s__1 = null;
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
					<>s__1 = <>4__this.GetAnimalEquipmentIndexes().GetEnumerator();
					<>1__state = -3;
					break;
				case 1:
					<>1__state = -3;
					break;
				}
				while (<>s__1.MoveNext())
				{
					<index>5__2 = <>s__1.Current;
					<carrier>5__3 = <>4__this._equipment[<index>5__2];
					if (<carrier>5__3.ItemType == 4)
					{
						<>2__current = <carrier>5__3;
						<>1__state = 1;
						return true;
					}
				}
				<>m__Finally1();
				<>s__1 = null;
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
			if (<>s__1 != null)
			{
				<>s__1.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<ItemKey> IEnumerable<ItemKey>.GetEnumerator()
		{
			<GetValidAnimalEquipment>d__590 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetValidAnimalEquipment>d__590(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ItemKey>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class <GetValidCarrierEquipment>d__575 : IEnumerable<ItemKey>, IEnumerable, IEnumerator<ItemKey>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private ItemKey <>2__current;

		private int <>l__initialThreadId;

		public Character <>4__this;

		private ItemKey <carrier>5__1;

		private ItemKey <livestockCarrier>5__2;

		ItemKey IEnumerator<ItemKey>.Current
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
		public <GetValidCarrierEquipment>d__575(int <>1__state)
		{
			this.<>1__state = <>1__state;
			<>l__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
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
				<carrier>5__1 = <>4__this._equipment[11];
				if (<carrier>5__1.ItemType == 4)
				{
					<>2__current = <carrier>5__1;
					<>1__state = 1;
					return true;
				}
				goto IL_0074;
			case 1:
				<>1__state = -1;
				goto IL_0074;
			case 2:
				{
					<>1__state = -1;
					break;
				}
				IL_0074:
				<livestockCarrier>5__2 = <>4__this._equipment[12];
				if (<livestockCarrier>5__2.ItemType == 4)
				{
					<>2__current = <livestockCarrier>5__2;
					<>1__state = 2;
					return true;
				}
				break;
			}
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
		IEnumerator<ItemKey> IEnumerable<ItemKey>.GetEnumerator()
		{
			<GetValidCarrierEquipment>d__575 result;
			if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
			{
				<>1__state = 0;
				result = this;
			}
			else
			{
				result = new <GetValidCarrierEquipment>d__575(0)
				{
					<>4__this = <>4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<ItemKey>)this).GetEnumerator();
		}
	}

	[CollectionObjectField(false, true, false, true, false)]
	private int _id;

	[CollectionObjectField(true, true, false, true, false)]
	private short _templateId;

	[CollectionObjectField(true, true, false, true, false)]
	private byte _creatingType;

	[CollectionObjectField(true, true, false, true, false)]
	private sbyte _gender;

	[CollectionObjectField(true, true, false, false, false)]
	private short _actualAge;

	[CollectionObjectField(true, true, false, true, false)]
	private sbyte _birthMonth;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _happiness;

	[CollectionObjectField(true, true, false, false, false)]
	private short _baseMorality;

	[CollectionObjectField(true, true, false, false, false)]
	private OrganizationInfo _organizationInfo;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _idealSect;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _lifeSkillTypeInterest;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _combatSkillTypeInterest;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _mainAttributeInterest;

	[CollectionObjectField(true, true, false, true, false)]
	private bool _transgender;

	[CollectionObjectField(true, true, false, true, false)]
	private bool _bisexual;

	[CollectionObjectField(true, true, false, true, false)]
	private sbyte _xiangshuType;

	[CollectionObjectField(true, true, false, false, false)]
	private byte _monkType;

	[CollectionObjectField(true, true, false, false, false)]
	private List<short> _featureIds;

	[CollectionObjectField(true, true, false, false, false)]
	private MainAttributes _baseMainAttributes;

	[CollectionObjectField(true, true, false, false, false)]
	private short _health;

	[CollectionObjectField(true, true, false, false, false)]
	private short _baseMaxHealth;

	[CollectionObjectField(true, true, false, false, false)]
	private short _disorderOfQi;

	[CollectionObjectField(true, true, false, false, false)]
	private bool _haveLeftArm;

	[CollectionObjectField(true, true, false, false, false)]
	private bool _haveRightArm;

	[CollectionObjectField(true, true, false, false, false)]
	private bool _haveLeftLeg;

	[CollectionObjectField(true, true, false, false, false)]
	private bool _haveRightLeg;

	[CollectionObjectField(true, true, false, false, false)]
	private Injuries _injuries;

	[CollectionObjectField(true, true, false, false, false)]
	private int _extraNeili;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _consummateLevel;

	[CollectionObjectField(true, true, false, false, false)]
	private List<LifeSkillItem> _learnedLifeSkills;

	[CollectionObjectField(true, true, false, false, false)]
	private LifeSkillShorts _baseLifeSkillQualifications;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _lifeSkillQualificationGrowthType;

	[CollectionObjectField(true, true, false, false, false)]
	private CombatSkillShorts _baseCombatSkillQualifications;

	[CollectionObjectField(true, true, false, false, false)]
	private sbyte _combatSkillQualificationGrowthType;

	[CollectionObjectField(true, true, false, false, false)]
	private ResourceInts _resources;

	[CollectionObjectField(true, true, false, false, false)]
	private short _lovingItemSubType;

	[CollectionObjectField(true, true, false, false, false)]
	private short _hatingItemSubType;

	[CollectionObjectField(false, true, false, false, false)]
	private FullName _fullName;

	[CollectionObjectField(false, true, false, false, false)]
	private MonasticTitle _monasticTitle;

	[CollectionObjectField(false, true, false, false, false)]
	private AvatarData _avatar;

	[CollectionObjectField(false, true, false, false, false)]
	private List<short> _potentialFeatureIds;

	[CollectionObjectField(false, true, false, false, false)]
	private List<FameActionRecord> _fameActionRecords;

	[CollectionObjectField(false, true, false, true, false)]
	private Genome _genome;

	[CollectionObjectField(false, true, false, false, false)]
	private MainAttributes _currMainAttributes;

	[CollectionObjectField(false, true, false, false, false)]
	private PoisonInts _poisoned;

	[CollectionObjectField(false, true, false, false, false)]
	private int _currNeili;

	[CollectionObjectField(false, true, false, false, false)]
	private short _loopingNeigong;

	[CollectionObjectField(false, true, false, false, false)]
	private NeiliAllocation _baseNeiliAllocation;

	[CollectionObjectField(true, true, false, false, false)]
	private NeiliAllocation _extraNeiliAllocation;

	[CollectionObjectField(false, true, false, false, false)]
	private NeiliProportionOfFiveElements _baseNeiliProportionOfFiveElements;

	[CollectionObjectField(false, true, false, false, false)]
	private int _hobbyExpirationDate;

	[CollectionObjectField(false, true, false, false, false)]
	private bool _lovingItemRevealed;

	[CollectionObjectField(false, true, false, false, false)]
	private bool _hatingItemRevealed;

	[CollectionObjectField(false, true, false, false, false)]
	private sbyte _legitimateBoysCount;

	[CollectionObjectField(false, true, false, true, false)]
	private Location _birthLocation;

	[CollectionObjectField(false, true, false, false, false)]
	private Location _location;

	[CollectionObjectField(false, true, false, false, false, ArrayElementsCount = 17)]
	private ItemKey[] _equipment;

	[CollectionObjectField(false, true, false, false, false)]
	private Inventory _inventory;

	[CollectionObjectField(false, true, false, false, false)]
	private EatingItems _eatingItems;

	[CollectionObjectField(false, true, false, false, false)]
	private List<short> _learnedCombatSkills;

	[CollectionObjectField(false, true, false, false, false, ArrayElementsCount = 48)]
	private short[] _equippedCombatSkills;

	[CollectionObjectField(false, true, false, false, false, ArrayElementsCount = 126)]
	private short[] _combatSkillAttainmentPanels;

	[CollectionObjectField(false, true, false, false, false)]
	private List<SkillQualificationBonus> _skillQualificationBonuses;

	[CollectionObjectField(false, true, false, true, false)]
	private PreexistenceCharIds _preexistenceCharIds;

	[CollectionObjectField(false, true, false, false, false)]
	private byte _xiangshuInfection;

	[CollectionObjectField(false, true, false, false, false)]
	private short _currAge;

	[CollectionObjectField(false, true, false, false, false)]
	private int _exp;

	[CollectionObjectField(false, true, false, false, false)]
	private ulong _externalRelationState;

	[CollectionObjectField(false, true, false, false, false)]
	private int _kidnapperId;

	[CollectionObjectField(false, true, false, false, false)]
	private int _leaderId;

	[CollectionObjectField(false, true, false, false, false)]
	private int _factionId;

	[CollectionObjectField(false, true, false, false, false)]
	private List<NpcTravelTarget> _npcTravelTargets;

	[CollectionObjectField(false, true, false, false, false, ArrayElementsCount = 4)]
	private int[] _extraNeiliAllocationProgress;

	[CollectionObjectField(false, true, false, false, false)]
	private short _usedQualificationPotential;

	[CollectionObjectField(false, true, false, false, false, ArrayElementsCount = 8)]
	private WugKingDriveDataEx[] _wugKingDriveDataEx;

	[CollectionObjectField(false, false, true, false, false)]
	private short _physiologicalAge;

	[CollectionObjectField(false, false, true, false, false)]
	private sbyte _fame;

	[CollectionObjectField(false, false, true, false, false)]
	private short _morality;

	[CollectionObjectField(false, false, true, false, false)]
	private short _attraction;

	[CollectionObjectField(false, false, true, false, false)]
	private MainAttributes _maxMainAttributes;

	[CollectionObjectField(false, false, true, false, false)]
	private HitOrAvoidInts _hitValues;

	[CollectionObjectField(false, false, true, false, false)]
	private OuterAndInnerInts _penetrations;

	[CollectionObjectField(false, false, true, false, false)]
	private HitOrAvoidInts _avoidValues;

	[CollectionObjectField(false, false, true, false, false)]
	private OuterAndInnerInts _penetrationResists;

	[CollectionObjectField(false, false, true, false, false)]
	private OuterAndInnerShorts _recoveryOfStanceAndBreath;

	[CollectionObjectField(false, false, true, false, false)]
	private short _moveSpeed;

	[CollectionObjectField(false, false, true, false, false)]
	private short _recoveryOfFlaw;

	[CollectionObjectField(false, false, true, false, false)]
	private short _castSpeed;

	[CollectionObjectField(false, false, true, false, false)]
	private short _recoveryOfBlockedAcupoint;

	[CollectionObjectField(false, false, true, false, false)]
	private short _weaponSwitchSpeed;

	[CollectionObjectField(false, false, true, false, false)]
	private short _attackSpeed;

	[CollectionObjectField(false, false, true, false, false)]
	private short _innerRatio;

	[CollectionObjectField(false, false, true, false, false)]
	private short _recoveryOfQiDisorder;

	[CollectionObjectField(false, false, true, false, false)]
	private PoisonInts _poisonResists;

	[CollectionObjectField(false, false, true, false, false)]
	private short _maxHealth;

	[CollectionObjectField(false, false, true, false, false)]
	private short _fertility;

	[CollectionObjectField(false, false, true, false, false)]
	private LifeSkillShorts _lifeSkillQualifications;

	[CollectionObjectField(false, false, true, false, false)]
	private LifeSkillShorts _lifeSkillAttainments;

	[CollectionObjectField(false, false, true, false, false)]
	private CombatSkillShorts _combatSkillQualifications;

	[CollectionObjectField(false, false, true, false, false)]
	private CombatSkillShorts _combatSkillAttainments;

	[CollectionObjectField(false, false, true, false, false)]
	private Personalities _personalities;

	[CollectionObjectField(false, false, true, false, false)]
	private sbyte _hobbyChangingPeriod;

	[CollectionObjectField(false, false, true, false, false)]
	private OuterAndInnerShorts _favorabilityChangingFactor;

	[CollectionObjectField(false, false, true, false, false)]
	private int _maxInventoryLoad;

	[CollectionObjectField(false, false, true, false, false)]
	private int _currInventoryLoad;

	[CollectionObjectField(false, false, true, false, false)]
	private int _maxEquipmentLoad;

	[CollectionObjectField(false, false, true, false, false)]
	private int _currEquipmentLoad;

	[CollectionObjectField(false, false, true, false, false)]
	private int _inventoryTotalValue;

	[CollectionObjectField(false, false, true, false, false)]
	private int _maxNeili;

	[CollectionObjectField(false, false, true, false, false)]
	private NeiliAllocation _neiliAllocation;

	[CollectionObjectField(false, false, true, false, false)]
	private NeiliProportionOfFiveElements _neiliProportionOfFiveElements;

	[CollectionObjectField(false, false, true, false, false)]
	private sbyte _neiliType;

	[CollectionObjectField(false, false, true, false, false)]
	private int _combatPower;

	[CollectionObjectField(false, false, true, false, false)]
	private sbyte _attackTendencyOfInnerAndOuter;

	[CollectionObjectField(false, false, true, false, false)]
	private NeiliAllocation _allocatedNeiliEffects;

	[CollectionObjectField(false, false, true, false, false)]
	private sbyte _maxConsummateLevel;

	[CollectionObjectField(false, false, true, false, false)]
	private CombatSkillEquipment _combatSkillEquipment;

	[CollectionObjectField(false, false, true, false, false)]
	private uint _darkAshProtector;

	private const int BasePersonality = 10;

	private const int PreexistenceAttributeBonusDivisor = 10;

	private const int BaseFertility = 100;

	private ActionPlanningData _actionPlanningData;

	private const int UnreachableGoalPriorityChange = -200;

	private static readonly List<(short min, short max)> RandomFavorabilityRanges = new List<(short, short)>
	{
		(-30000, -18000),
		(-17999, 0),
		(1, 17999),
		(18000, 30000)
	};

	public const int InnateSkillQualificationBonusesCount = 2;

	public const int AcquiredSkillQualificationBonusesMaxCount = 9;

	public static readonly List<ECharacterPropertyReferencedType> HitAvoidAttackDefendPropertyTypes = new List<ECharacterPropertyReferencedType>
	{
		ECharacterPropertyReferencedType.HitRateStrength,
		ECharacterPropertyReferencedType.HitRateTechnique,
		ECharacterPropertyReferencedType.HitRateSpeed,
		ECharacterPropertyReferencedType.HitRateMind,
		ECharacterPropertyReferencedType.AvoidRateStrength,
		ECharacterPropertyReferencedType.AvoidRateTechnique,
		ECharacterPropertyReferencedType.AvoidRateSpeed,
		ECharacterPropertyReferencedType.AvoidRateMind,
		ECharacterPropertyReferencedType.PenetrateOfOuter,
		ECharacterPropertyReferencedType.PenetrateOfInner,
		ECharacterPropertyReferencedType.PenetrateResistOfOuter,
		ECharacterPropertyReferencedType.PenetrateResistOfInner
	};

	public static readonly List<ECharacterPropertyReferencedType> CombatPropertyTypes = new List<ECharacterPropertyReferencedType>(HitAvoidAttackDefendPropertyTypes)
	{
		ECharacterPropertyReferencedType.Strength,
		ECharacterPropertyReferencedType.Dexterity,
		ECharacterPropertyReferencedType.Concentration,
		ECharacterPropertyReferencedType.Vitality,
		ECharacterPropertyReferencedType.Energy,
		ECharacterPropertyReferencedType.Intelligence,
		ECharacterPropertyReferencedType.RecoveryOfStance,
		ECharacterPropertyReferencedType.RecoveryOfBreath,
		ECharacterPropertyReferencedType.RecoveryOfFlaw,
		ECharacterPropertyReferencedType.RecoveryOfBlockedAcupoint,
		ECharacterPropertyReferencedType.RecoveryOfQiDisorder,
		ECharacterPropertyReferencedType.MoveSpeed,
		ECharacterPropertyReferencedType.CastSpeed,
		ECharacterPropertyReferencedType.AttackSpeed,
		ECharacterPropertyReferencedType.WeaponSwitchSpeed,
		ECharacterPropertyReferencedType.InnerRatio
	};

	public static readonly List<ECharacterPropertyReferencedType> BonusPropertyTypes = new List<ECharacterPropertyReferencedType>(CombatPropertyTypes)
	{
		ECharacterPropertyReferencedType.QualificationAppraisal,
		ECharacterPropertyReferencedType.QualificationBlade,
		ECharacterPropertyReferencedType.QualificationBuddhism,
		ECharacterPropertyReferencedType.QualificationChess,
		ECharacterPropertyReferencedType.QualificationCooking,
		ECharacterPropertyReferencedType.QualificationEclectic,
		ECharacterPropertyReferencedType.QualificationFinger,
		ECharacterPropertyReferencedType.QualificationForging,
		ECharacterPropertyReferencedType.QualificationJade,
		ECharacterPropertyReferencedType.QualificationLeg,
		ECharacterPropertyReferencedType.QualificationMath,
		ECharacterPropertyReferencedType.QualificationMedicine,
		ECharacterPropertyReferencedType.QualificationMusic,
		ECharacterPropertyReferencedType.QualificationNeigong,
		ECharacterPropertyReferencedType.QualificationPainting,
		ECharacterPropertyReferencedType.QualificationPoem,
		ECharacterPropertyReferencedType.QualificationPolearm,
		ECharacterPropertyReferencedType.QualificationPosing,
		ECharacterPropertyReferencedType.QualificationSpecial,
		ECharacterPropertyReferencedType.QualificationStunt,
		ECharacterPropertyReferencedType.QualificationSword,
		ECharacterPropertyReferencedType.QualificationTaoism,
		ECharacterPropertyReferencedType.QualificationThrow,
		ECharacterPropertyReferencedType.QualificationToxicology,
		ECharacterPropertyReferencedType.QualificationWeaving,
		ECharacterPropertyReferencedType.QualificationWhip,
		ECharacterPropertyReferencedType.QualificationWoodworking,
		ECharacterPropertyReferencedType.QualificationCombatMusic,
		ECharacterPropertyReferencedType.QualificationControllableShot,
		ECharacterPropertyReferencedType.QualificationFistAndPalm
	};

	public static readonly List<ECharacterPropertyReferencedType> BonusAndPoisonResistPropertyTypes = new List<ECharacterPropertyReferencedType>(BonusPropertyTypes)
	{
		ECharacterPropertyReferencedType.ResistOfHotPoison,
		ECharacterPropertyReferencedType.ResistOfGloomyPoison,
		ECharacterPropertyReferencedType.ResistOfColdPoison,
		ECharacterPropertyReferencedType.ResistOfRedPoison,
		ECharacterPropertyReferencedType.ResistOfRottenPoison,
		ECharacterPropertyReferencedType.ResistOfIllusoryPoison
	};

	public static readonly IReadOnlyList<EHealActionType> AllHealActions = new EHealActionType[4]
	{
		EHealActionType.Healing,
		EHealActionType.Detox,
		EHealActionType.Breathing,
		EHealActionType.Recover
	};

	private byte _advanceMonthStatus;

	private const sbyte SearchRandomDestinationMaxCount = 10;

	public const int FixedSize = 989;

	public const int DynamicCount = 10;

	private SpinLock _spinLock = new SpinLock(enableThreadOwnerTracking: false);

	private static readonly ushort[] ArchiveFieldIds = new ushort[75]
	{
		0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
		10, 11, 12, 13, 14, 15, 16, 18, 19, 20,
		21, 22, 23, 24, 25, 26, 27, 28, 30, 31,
		32, 33, 34, 35, 36, 37, 38, 42, 43, 44,
		45, 46, 47, 48, 49, 50, 51, 52, 53, 54,
		55, 56, 58, 60, 61, 63, 64, 65, 66, 67,
		68, 69, 70, 72, 73, 17, 29, 39, 40, 41,
		57, 59, 62, 71, 74
	};

	private static readonly int[] FixedArchiveFieldSizes = new int[65]
	{
		4, 2, 1, 1, 2, 1, 1, 2, 8, 1,
		1, 1, 1, 1, 1, 1, 1, 12, 2, 2,
		2, 1, 1, 1, 1, 16, 4, 1, 32, 1,
		28, 1, 32, 2, 2, 10, 4, 64, 12, 24,
		4, 2, 8, 8, 8, 4, 1, 1, 1, 4,
		4, 136, 90, 96, 252, 40, 1, 2, 4, 8,
		4, 4, 4, 16, 2
	};

	private int _srcCharId = -1;

	private static readonly (TemplateKey templateKey, int amount)[] ProtagonistInitialItems = new(TemplateKey, int)[9]
	{
		(new TemplateKey(8, 54), 3),
		(new TemplateKey(8, 60), 2),
		(new TemplateKey(8, 58), 1),
		(new TemplateKey(8, 66), 3),
		(new TemplateKey(8, 72), 2),
		(new TemplateKey(8, 70), 1),
		(new TemplateKey(8, 88), 3),
		(new TemplateKey(8, 94), 3),
		(new TemplateKey(6, 0), 1)
	};

	private static readonly sbyte[][] LovingAndHatingSectsCandidates = new sbyte[5][]
	{
		new sbyte[3] { 5, 8, 14 },
		new sbyte[5] { 1, 2, 3, 5, 8 },
		new sbyte[9] { 1, 2, 3, 4, 6, 7, 9, 12, 13 },
		new sbyte[6] { 6, 10, 11, 12, 13, 15 },
		new sbyte[3] { 10, 11, 15 }
	};

	private const sbyte AttractionFollowGradeChance = 20;

	private readonly List<ItemKey> _itemsToBeDeleted = new List<ItemKey>();

	public ActionPlanningData ActionPlanningData
	{
		get
		{
			if (_actionPlanningData != null)
			{
				return _actionPlanningData;
			}
			_actionPlanningData = DomainManager.Character.GetActionPlanningData(_id);
			_actionPlanningData.InitCharacter(this);
			return _actionPlanningData;
		}
	}

	public bool CanNotSpeak
	{
		get
		{
			bool flag = DomainManager.Character.GetSkeletonSourceGraveId(_id) >= 0 || !Config.Character.Instance[_templateId].CanSpeak;
			bool flag2 = flag;
			if (!flag2)
			{
				short templateId = _equipment[4].TemplateId;
				bool flag3 = (uint)(templateId - 69) <= 2u;
				flag2 = flag3;
			}
			return flag2;
		}
	}

	public bool CanAffectedByCombatDifficulty => !IsTaiwu() && _leaderId != DomainManager.Taiwu.GetTaiwuCharId() && !DomainManager.Combat.GetTaiwuSpecialGroupCharIds().Contains(_id) && GetOrganizationInfo().OrgTemplateId != 16;

	public bool IsGearMate
	{
		get
		{
			short templateId = GetTemplateId();
			if ((uint)(templateId - 722) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public CharacterItem Template => Config.Character.Instance[_templateId];

	public bool IsFavorabilityGainFixed
	{
		get
		{
			int result;
			if (_creatingType == 1)
			{
				short templateId = _templateId;
				result = ((templateId <= 522 && templateId >= 519) ? 1 : 0);
			}
			else
			{
				result = 1;
			}
			return (byte)result != 0;
		}
	}

	public bool HasDarkAsh => (GetDarkAshProtector() & 0x200) != 0;

	public int DarkAshDuration
	{
		get
		{
			int temporaryFeatureExpireDate = DomainManager.Character.GetTemporaryFeatureExpireDate(_id, 216);
			return (temporaryFeatureExpireDate != -1) ? (temporaryFeatureExpireDate - DomainManager.World.GetCurrDate()) : (-1);
		}
	}

	public int SaveFromInfectedGainFaith => GlobalConfig.FuyuFaithCountBySaveInfected[Math.Clamp(_consummateLevel, 0, GlobalConfig.FuyuFaithCountBySaveInfected.Length - 1)];

	public bool AnyAvailableEatingSlot => _eatingItems.GetAvailableEatingSlot(GetCurrMaxEatingSlotsCount()) >= 0;

	public int WorkingCarrierMaxInventoryLoadBonus => (from itemKey in GetValidCarrierEquipment()
		select DomainManager.Item.GetElement_Carriers(itemKey.Id) into equipment
		where equipment.GetMaxDurability() == 0 || equipment.GetCurrDurability() > 0
		select equipment).Select((Func<GameData.Domains.Item.Carrier, int>)((GameData.Domains.Item.Carrier equipment) => equipment.GetMaxInventoryLoadBonus())).Append(0).Max();

	public int WorkingCarrierKidnapMaxSlotCount => GetValidCarrierEquipment().Select((Func<ItemKey, int>)((ItemKey carrierKey) => DomainManager.Item.GetElement_Carriers(carrierKey.Id).GetMaxKidnapSlotCountBonus())).Append(0).Max();

	public int WorkingCarrierTimeBonus => GetValidCarrierEquipment().Select((Func<ItemKey, int>)((ItemKey itemKey) => DomainManager.Item.GetElement_Carriers(itemKey.Id).GetTravelTimeReduction())).Append(0).Max();

	public int WorkingCarrierDropBonus => GetValidCarrierEquipment().Select((Func<ItemKey, int>)((ItemKey carrierKey) => DomainManager.Item.GetElement_Carriers(carrierKey.Id).GetDropRateBonus())).Append(0).Max();

	public int WorkingCarrierExploreBonusRate => (from carrierKey in GetValidCarrierEquipment()
		select DomainManager.Item.GetElement_Carriers(carrierKey.Id).GetExploreBonusRate()).Append(0).Max();

	public int WorkingCarrierCaptureRateBonus => GetValidCarrierEquipment().Select((Func<ItemKey, int>)((ItemKey carrierKey) => DomainManager.Item.GetElement_Carriers(carrierKey.Id).GetCaptureRateBonus())).Append(0).Max();

	public CarrierMaxProperty GetCarrierMaxProperty => new CarrierMaxProperty
	{
		WorkingCarrierMaxInventoryLoadBonus = WorkingCarrierMaxInventoryLoadBonus,
		WorkingCarrierKidnapMaxSlotCount = WorkingCarrierKidnapMaxSlotCount,
		WorkingCarrierTimeBonus = WorkingCarrierTimeBonus,
		WorkingCarrierDropBonus = WorkingCarrierDropBonus,
		WorkingCarrierExploreBonusRate = WorkingCarrierExploreBonusRate,
		WorkingCarrierCaptureRateBonus = WorkingCarrierCaptureRateBonus
	};

	public bool IsOverweight => GetCurrInventoryLoad() > GetMaxInventoryLoad();

	[ObjectCollectionDependency(4, 0, new ushort[] { 65 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 25 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private short CalcPhysiologicalAge()
	{
		short currAge = _currAge;
		return (short)DomainManager.SpecialEffect.ModifyData(_id, -1, 25, currAge);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 8 }, Scope = InfluenceScope.Self)]
	private uint CalcDarkAshProtector()
	{
		ECharacterFeatureDarkAshProtector eCharacterFeatureDarkAshProtector = ((_organizationInfo.OrgTemplateId == 16) ? ECharacterFeatureDarkAshProtector.IsTaiwu : ECharacterFeatureDarkAshProtector.None);
		if (IsNaturalDeathForbidden())
		{
			eCharacterFeatureDarkAshProtector |= ECharacterFeatureDarkAshProtector.Protected;
		}
		foreach (short featureId in _featureIds)
		{
			eCharacterFeatureDarkAshProtector |= CharacterFeature.Instance[featureId].DarkAshProtector;
		}
		return (uint)eCharacterFeatureDarkAshProtector;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 8, 41, 17 }, Scope = InfluenceScope.Self)]
	[SingleValueDependency(1, new ushort[] { 26 })]
	private sbyte CalcFame()
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		if (_creatingType != 1)
		{
			return characterItem.PresetFame;
		}
		var (num, num2) = SharedMethods.GetFame(_featureIds, _fameActionRecords, _organizationInfo, DomainManager.World.GetCurrDate(), IsTaiwu());
		return (sbyte)Math.Clamp(num - num2, -100, 100);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 7, 55 }, Scope = InfluenceScope.Self)]
	[SingleValueDependency(4, new ushort[] { 24, 23 })]
	private short CalcMorality()
	{
		short fixedMorality = GetFixedMorality();
		return (fixedMorality != short.MaxValue) ? fixedMorality : Math.Clamp(_baseMorality, (short)(-500), (short)500);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 65, 75, 39, 60 }, Scope = InfluenceScope.Self)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[ObjectCollectionDependency(6, 3, new ushort[] { 4 }, Scope = InfluenceScope.CharWhoEquippedTheItem, Condition = InfluenceCondition.ItemIsEquipped)]
	private short CalcAttraction()
	{
		if (GetAgeGroup() != 2)
		{
			return GlobalConfig.Instance.ImmaturityAttraction;
		}
		int num = CalcAvatarAttraction();
		num *= CalcPropertyModify(ECharacterPropertyReferencedType.Attraction);
		if (!IsCreatedWithFixedTemplate())
		{
			ItemKey itemKey = _equipment[4];
			if (!itemKey.IsValid() || DomainManager.Item.GetBaseItem(itemKey).IsDurabilityRunningOut())
			{
				num /= 2;
			}
		}
		return (short)Math.Clamp(num, 0, 900);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 18, 75, 116 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 1, 2, 3, 4, 5, 6, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(9, new ushort[] { 12 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 147 }, Scope = InfluenceScope.TaiwuChar)]
	private unsafe MainAttributes CalcMaxMainAttributes()
	{
		MainAttributes baseMainAttributes = _baseMainAttributes;
		short physiologicalAge = GetPhysiologicalAge();
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(physiologicalAge);
		MainAttributes mainAttributes = AgeEffect.Instance[clampedAgeOfAgeEffect].MainAttributes;
		for (int i = 0; i < 6; i++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(0 + i);
			ushort fieldId = (ushort)(1 + i);
			CValueModify cValueModify = CalcPropertyModify(propertyType);
			cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId);
			baseMainAttributes[i] = (short)Math.Clamp(baseMainAttributes.Items[i] * cValueModify * (CValuePercent)mainAttributes[i], GlobalConfig.Instance.MinValueOfMaxMainAttributes, GlobalConfig.Instance.MaxValueOfMaxMainAttributes);
		}
		return baseMainAttributes;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 79, 111, 114, 28, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 32, 33, 34, 35, 36, 37, 236, 276, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147, 66 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	private unsafe HitOrAvoidInts CalcHitValues()
	{
		HitOrAvoidInts baseHitValues = Template.BaseHitValues;
		BoolArray8 boolArray = default(BoolArray8);
		BoolArray8 boolArray2 = default(BoolArray8);
		Span<int> span = stackalloc int[4];
		Span<int> span2 = stackalloc int[4];
		for (int i = 0; i < 4; i++)
		{
			boolArray[i] = DomainManager.SpecialEffect.ModifyData(_id, -1, 36, dataValue: true, i, 0);
			boolArray2[i] = DomainManager.SpecialEffect.ModifyData(_id, -1, 36, dataValue: true, i, 1);
			span[i] = DomainManager.SpecialEffect.GetModifyValue(_id, 37, EDataModifyType.Add, i, 0);
			span2[i] = DomainManager.SpecialEffect.GetModifyValue(_id, 37, EDataModifyType.Add, i, 1);
		}
		for (int j = 0; j < 4; j++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(6 + j);
			EDataSumType valueSumType = DataSumTypeHelper.CalcSumType(boolArray[j], boolArray2[j]);
			CValueModify cValueModify = CalcPropertyModify(propertyType, valueSumType);
			ushort fieldId = (ushort)(32 + j);
			if (boolArray[j])
			{
				cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId, -1, -1, -1, EDataSumType.OnlyAdd) * (CValuePercentBonus)span[j];
			}
			if (boolArray2[j])
			{
				cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId, -1, -1, -1, EDataSumType.OnlyReduce) * (CValuePercentBonus)span2[j];
			}
			baseHitValues[j] *= cValueModify;
		}
		Span<int> span3 = stackalloc int[4];
		span3.Fill(0);
		for (sbyte b = 0; b < 4; b++)
		{
			int modifyValue = DomainManager.SpecialEffect.GetModifyValue(_id, 276, EDataModifyType.Add, b, baseHitValues.Items[b]);
			for (sbyte b2 = 0; b2 < 4; b2++)
			{
				if (b2 != b)
				{
					span3[b2] += modifyValue;
				}
			}
		}
		for (sbyte b3 = 0; b3 < 4; b3++)
		{
			if (boolArray[b3])
			{
				ref int reference = ref baseHitValues.Items[b3];
				reference += span3[b3];
			}
		}
		for (sbyte b4 = 0; b4 < 4; b4++)
		{
			baseHitValues.Items[b4] = DomainManager.SpecialEffect.ModifyData(_id, -1, (ushort)(32 + b4), baseHitValues.Items[b4]);
		}
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short hitValues = Config.CombatDifficulty.Instance[combatDifficulty].HitValues;
			for (int k = 0; k < 4; k++)
			{
				baseHitValues.Items[k] = baseHitValues.Items[k] * hitValues / 100;
			}
		}
		for (int l = 0; l < 4; l++)
		{
			if (baseHitValues.Items[l] < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
			{
				baseHitValues.Items[l] = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
			}
		}
		return baseHitValues;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 79, 111, 114, 28, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 44, 45, 238, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(4, new ushort[] { 46 }, Scope = InfluenceScope.AllFixedCharsAffectedByXiangshuInfectedDemons)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	private OuterAndInnerInts CalcPenetrations()
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		OuterAndInnerInts basePenetrations = characterItem.BasePenetrations;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.PenetrateOfOuter);
		cValueModify += DomainManager.SpecialEffect.GetModify(_id, 44);
		basePenetrations.Outer *= cValueModify;
		CValueModify cValueModify2 = CalcPropertyModify(ECharacterPropertyReferencedType.PenetrateOfInner);
		cValueModify2 += DomainManager.SpecialEffect.GetModify(_id, 45);
		basePenetrations.Inner *= cValueModify2;
		basePenetrations.Outer = DomainManager.SpecialEffect.ModifyData(_id, -1, 44, basePenetrations.Outer);
		basePenetrations.Inner = DomainManager.SpecialEffect.ModifyData(_id, -1, 45, basePenetrations.Inner);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short penetrations = Config.CombatDifficulty.Instance[combatDifficulty].Penetrations;
			basePenetrations.Outer = basePenetrations.Outer * penetrations / 100;
			basePenetrations.Inner = basePenetrations.Inner * penetrations / 100;
		}
		if (basePenetrations.Outer < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
		{
			basePenetrations.Outer = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
		}
		if (basePenetrations.Inner < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
		{
			basePenetrations.Inner = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
		}
		return basePenetrations;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 79, 111, 114, 28, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 38, 39, 40, 41, 42, 43, 237, 277, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147, 66 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	private unsafe HitOrAvoidInts CalcAvoidValues()
	{
		HitOrAvoidInts baseAvoidValues = Template.BaseAvoidValues;
		BoolArray8 boolArray = default(BoolArray8);
		BoolArray8 boolArray2 = default(BoolArray8);
		Span<int> span = stackalloc int[4];
		Span<int> span2 = stackalloc int[4];
		for (int i = 0; i < 4; i++)
		{
			boolArray[i] = DomainManager.SpecialEffect.ModifyData(_id, -1, 42, dataValue: true, i, 0);
			boolArray2[i] = DomainManager.SpecialEffect.ModifyData(_id, -1, 42, dataValue: true, i, 1);
			span[i] = DomainManager.SpecialEffect.GetModifyValue(_id, 43, EDataModifyType.Add, i, 0);
			span2[i] = DomainManager.SpecialEffect.GetModifyValue(_id, 43, EDataModifyType.Add, i, 1);
		}
		for (int j = 0; j < 4; j++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(12 + j);
			EDataSumType valueSumType = DataSumTypeHelper.CalcSumType(boolArray[j], boolArray2[j]);
			CValueModify cValueModify = CalcPropertyModify(propertyType, valueSumType);
			ushort fieldId = (ushort)(38 + j);
			if (boolArray[j])
			{
				cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId, -1, -1, -1, EDataSumType.OnlyAdd) * (CValuePercentBonus)span[j];
			}
			if (boolArray2[j])
			{
				cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId, -1, -1, -1, EDataSumType.OnlyReduce) * (CValuePercentBonus)span2[j];
			}
			baseAvoidValues[j] *= cValueModify;
		}
		Span<int> span3 = stackalloc int[4];
		span3.Fill(0);
		for (sbyte b = 0; b < 4; b++)
		{
			int modifyValue = DomainManager.SpecialEffect.GetModifyValue(_id, 277, EDataModifyType.Add, b, baseAvoidValues.Items[b]);
			for (sbyte b2 = 0; b2 < 4; b2++)
			{
				if (b2 != b)
				{
					span3[b2] += modifyValue;
				}
			}
		}
		for (sbyte b3 = 0; b3 < 4; b3++)
		{
			if (boolArray[b3])
			{
				ref int reference = ref baseAvoidValues.Items[b3];
				reference += span3[b3];
			}
		}
		for (sbyte b4 = 0; b4 < 4; b4++)
		{
			baseAvoidValues.Items[b4] = DomainManager.SpecialEffect.ModifyData(_id, -1, (ushort)(38 + b4), baseAvoidValues.Items[b4]);
		}
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short avoidValues = Config.CombatDifficulty.Instance[combatDifficulty].AvoidValues;
			for (int k = 0; k < 4; k++)
			{
				baseAvoidValues.Items[k] = baseAvoidValues.Items[k] * avoidValues / 100;
			}
		}
		for (int l = 0; l < 4; l++)
		{
			if (baseAvoidValues.Items[l] < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
			{
				baseAvoidValues.Items[l] = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
			}
		}
		return baseAvoidValues;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 79, 111, 114, 28, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 46, 47, 239, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	[ObjectCollectionDependency(8, 10, new ushort[] { 46 }, Scope = InfluenceScope.CharOfTheCombatChar)]
	private OuterAndInnerInts CalcPenetrationResists()
	{
		OuterAndInnerInts basePenetrationResists = Template.BasePenetrationResists;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.PenetrateResistOfOuter);
		cValueModify += DomainManager.SpecialEffect.GetModify(_id, 46);
		basePenetrationResists.Outer *= cValueModify;
		CValueModify cValueModify2 = CalcPropertyModify(ECharacterPropertyReferencedType.PenetrateResistOfInner);
		cValueModify2 += DomainManager.SpecialEffect.GetModify(_id, 47);
		basePenetrationResists.Inner *= cValueModify2;
		if (DomainManager.Combat.IsCharInCombat(_id))
		{
			CombatCharacter element_CombatCharacterDict = DomainManager.Combat.GetElement_CombatCharacterDict(_id);
			PoisonInts poison = element_CombatCharacterDict.GetPoison();
			CValuePercentBonus cValuePercentBonus = 0;
			CValuePercentBonus cValuePercentBonus2 = 0;
			sbyte b = PoisonsAndLevels.CalcPoisonedLevel(poison[4]);
			if (b > 0)
			{
				cValuePercentBonus = -b * Poison.Instance[(sbyte)4].ReduceOuterResist;
			}
			sbyte b2 = PoisonsAndLevels.CalcPoisonedLevel(poison[5]);
			if (b2 > 0)
			{
				cValuePercentBonus2 = -b2 * Poison.Instance[(sbyte)5].ReduceInnerResist;
			}
			basePenetrationResists.Outer *= cValuePercentBonus;
			basePenetrationResists.Inner *= cValuePercentBonus2;
		}
		basePenetrationResists.Outer = DomainManager.SpecialEffect.ModifyData(_id, -1, 46, basePenetrationResists.Outer);
		basePenetrationResists.Inner = DomainManager.SpecialEffect.ModifyData(_id, -1, 47, basePenetrationResists.Inner);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short penetrationResists = Config.CombatDifficulty.Instance[combatDifficulty].PenetrationResists;
			basePenetrationResists.Outer = basePenetrationResists.Outer * penetrationResists / 100;
			basePenetrationResists.Inner = basePenetrationResists.Inner * penetrationResists / 100;
		}
		if (basePenetrationResists.Outer < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
		{
			basePenetrationResists.Outer = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
		}
		if (basePenetrationResists.Inner < GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes)
		{
			basePenetrationResists.Inner = GlobalConfig.Instance.MinValueOfAttackAndDefenseAttributes;
		}
		return basePenetrationResists;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 7, 8, 17, 18, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private OuterAndInnerShorts CalcRecoveryOfStanceAndBreath()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return new OuterAndInnerShorts(fixedSubAttributeValue, fixedSubAttributeValue);
		}
		OuterAndInnerInts outerAndInnerInts = Template.BaseRecoveryOfStanceAndBreath;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.RecoveryOfStance);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 7)).MaxA(outerAndInnerInts.Outer, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		outerAndInnerInts.Outer *= cValueModify;
		CValueModify cValueModify2 = CalcPropertyModify(ECharacterPropertyReferencedType.RecoveryOfBreath);
		cValueModify2 = (cValueModify2 + DomainManager.SpecialEffect.GetModify(_id, 8)).MaxA(outerAndInnerInts.Inner, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		outerAndInnerInts.Inner *= cValueModify2;
		outerAndInnerInts.Outer = (short)DomainManager.SpecialEffect.ModifyData(_id, -1, 7, outerAndInnerInts.Outer);
		outerAndInnerInts.Inner = (short)DomainManager.SpecialEffect.ModifyData(_id, -1, 8, outerAndInnerInts.Inner);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			OuterAndInnerShorts recoveryOfStanceAndBreath = Config.CombatDifficulty.Instance[combatDifficulty].RecoveryOfStanceAndBreath;
			outerAndInnerInts.Outer = (short)(outerAndInnerInts.Outer * recoveryOfStanceAndBreath.Outer / 100);
			outerAndInnerInts.Inner = (short)(outerAndInnerInts.Inner * recoveryOfStanceAndBreath.Inner / 100);
		}
		outerAndInnerInts.Outer = Math.Clamp(outerAndInnerInts.Outer, 0, 1000);
		outerAndInnerInts.Inner = Math.Clamp(outerAndInnerInts.Inner, 0, 1000);
		return (OuterAndInnerShorts)outerAndInnerInts;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(8, 10, new ushort[] { 62 }, Scope = InfluenceScope.CharOfTheCombatChar)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 9, 55, 17, 18, 278, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcMoveSpeed()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseMoveSpeed = Template.BaseMoveSpeed;
		bool flag = DomainManager.SpecialEffect.ModifyData(_id, -1, 55, dataValue: true, 0);
		bool canReduce = DomainManager.SpecialEffect.ModifyData(_id, -1, 55, dataValue: true, 1);
		EDataSumType valueSumType = DataSumTypeHelper.CalcSumType(flag, canReduce);
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.MoveSpeed, valueSumType);
		cValueModify += DomainManager.SpecialEffect.GetModify(_id, 9, -1, -1, -1, valueSumType);
		if (DomainManager.Combat.IsCharInCombat(_id) && flag)
		{
			CombatCharacter element_CombatCharacterDict = DomainManager.Combat.GetElement_CombatCharacterDict(_id);
			short affectingMoveSkillId = element_CombatCharacterDict.GetAffectingMoveSkillId();
			if (affectingMoveSkillId >= 0)
			{
				GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(_id, affectingMoveSkillId));
				cValueModify = cValueModify.ChangeA(CombatSkillDomain.CalcCastAddMoveSpeed(element_CombatSkills, element_CombatSkills.GetPower())).ChangeB(CombatSkillDomain.CalcCastAddPercentMoveSpeed(element_CombatSkills, element_CombatSkills.GetPower()));
			}
		}
		cValueModify = cValueModify.MaxA(baseMoveSpeed, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseMoveSpeed *= cValueModify;
		baseMoveSpeed = CalcOverloadBonus(baseMoveSpeed, GlobalConfig.Instance.EquipLoadSpeedPercent);
		baseMoveSpeed = DomainManager.SpecialEffect.ModifyData(_id, -1, 9, baseMoveSpeed);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short moveSpeed = Config.CombatDifficulty.Instance[combatDifficulty].MoveSpeed;
			baseMoveSpeed = baseMoveSpeed * moveSpeed / 100;
		}
		return (short)Math.Clamp(baseMoveSpeed, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 10, 17, 18, 292, 278 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcRecoveryOfFlaw()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseRecoveryOfFlaw = Template.BaseRecoveryOfFlaw;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.RecoveryOfFlaw);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 10)).MaxA(baseRecoveryOfFlaw, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseRecoveryOfFlaw *= cValueModify;
		baseRecoveryOfFlaw = CalcOverloadBonus(baseRecoveryOfFlaw, GlobalConfig.Instance.EquipHealSpeedPercent);
		baseRecoveryOfFlaw = DomainManager.SpecialEffect.ModifyData(_id, -1, 10, baseRecoveryOfFlaw);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short recoveryOfFlaw = Config.CombatDifficulty.Instance[combatDifficulty].RecoveryOfFlaw;
			baseRecoveryOfFlaw = baseRecoveryOfFlaw * recoveryOfFlaw / 100;
		}
		return (short)Math.Clamp(baseRecoveryOfFlaw, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 11, 278, 17, 18, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcCastSpeed()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseCastSpeed = Template.BaseCastSpeed;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.CastSpeed);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 11)).MaxA(baseCastSpeed, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseCastSpeed *= cValueModify;
		baseCastSpeed = CalcOverloadBonus(baseCastSpeed, GlobalConfig.Instance.EquipLoadSpeedPercent);
		baseCastSpeed = DomainManager.SpecialEffect.ModifyData(_id, -1, 11, baseCastSpeed);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short castSpeed = Config.CombatDifficulty.Instance[combatDifficulty].CastSpeed;
			baseCastSpeed = baseCastSpeed * castSpeed / 100;
		}
		return (short)Math.Clamp(baseCastSpeed, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 12, 17, 18, 292, 278 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcRecoveryOfBlockedAcupoint()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseRecoveryOfBlockedAcupoint = Template.BaseRecoveryOfBlockedAcupoint;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.RecoveryOfBlockedAcupoint);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 12)).MaxA(baseRecoveryOfBlockedAcupoint, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseRecoveryOfBlockedAcupoint *= cValueModify;
		baseRecoveryOfBlockedAcupoint = CalcOverloadBonus(baseRecoveryOfBlockedAcupoint, GlobalConfig.Instance.EquipHealSpeedPercent);
		baseRecoveryOfBlockedAcupoint = DomainManager.SpecialEffect.ModifyData(_id, -1, 12, baseRecoveryOfBlockedAcupoint);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short recoveryOfBlockedAcupoint = Config.CombatDifficulty.Instance[combatDifficulty].RecoveryOfBlockedAcupoint;
			baseRecoveryOfBlockedAcupoint = baseRecoveryOfBlockedAcupoint * recoveryOfBlockedAcupoint / 100;
		}
		return (short)Math.Clamp(baseRecoveryOfBlockedAcupoint, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 13, 17, 18, 292, 278 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcWeaponSwitchSpeed()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseWeaponSwitchSpeed = Template.BaseWeaponSwitchSpeed;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.WeaponSwitchSpeed);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 13)).MaxA(baseWeaponSwitchSpeed, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseWeaponSwitchSpeed *= cValueModify;
		baseWeaponSwitchSpeed = CalcOverloadBonus(baseWeaponSwitchSpeed, GlobalConfig.Instance.EquipHealSpeedPercent);
		baseWeaponSwitchSpeed = DomainManager.SpecialEffect.ModifyData(_id, -1, 13, baseWeaponSwitchSpeed);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short weaponSwitchSpeed = Config.CombatDifficulty.Instance[combatDifficulty].WeaponSwitchSpeed;
			baseWeaponSwitchSpeed = baseWeaponSwitchSpeed * weaponSwitchSpeed / 100;
		}
		return (short)Math.Clamp(baseWeaponSwitchSpeed, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 106, 105, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 14, 278, 17, 18, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 29 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcAttackSpeed()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseAttackSpeed = Template.BaseAttackSpeed;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.AttackSpeed);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 14)).MaxA(baseAttackSpeed, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseAttackSpeed *= cValueModify;
		baseAttackSpeed = CalcOverloadBonus(baseAttackSpeed, GlobalConfig.Instance.EquipLoadSpeedPercent);
		baseAttackSpeed = DomainManager.SpecialEffect.ModifyData(_id, -1, 14, baseAttackSpeed);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short attackSpeed = Config.CombatDifficulty.Instance[combatDifficulty].AttackSpeed;
			baseAttackSpeed = baseAttackSpeed * attackSpeed / 100;
		}
		return (short)Math.Clamp(baseAttackSpeed, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 15, 17, 18, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcInnerRatio()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int baseInnerRatio = Template.BaseInnerRatio;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.InnerRatio);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 15)).MaxA(baseInnerRatio, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		baseInnerRatio *= cValueModify;
		baseInnerRatio = DomainManager.SpecialEffect.ModifyData(_id, -1, 15, baseInnerRatio);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short innerRatio = Config.CombatDifficulty.Instance[combatDifficulty].InnerRatio;
			baseInnerRatio = baseInnerRatio * innerRatio / 100;
		}
		return (short)Math.Clamp(baseInnerRatio, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 55, 67, 8 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(1, new ushort[] { 14 })]
	[ObjectCollectionDependency(17, 2, new ushort[] { 16, 17, 18, 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(19, new ushort[] { 28, 29, 147 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcRecoveryOfQiDisorder()
	{
		if (TryGetFixedSubAttributeValue(out var fixedSubAttributeValue))
		{
			return fixedSubAttributeValue;
		}
		int num = Template.BaseRecoveryOfQiDisorder;
		CValueModify cValueModify = CalcPropertyModify(ECharacterPropertyReferencedType.RecoveryOfQiDisorder);
		cValueModify = (cValueModify + DomainManager.SpecialEffect.GetModify(_id, 16)).MaxA(num, GlobalConfig.Instance.MinAValueOfMinorAttributes);
		num *= cValueModify;
		if (IsActiveExternalRelationState(32uL) && DomainManager.Organization.GetPrisonerSect(_id) == 4)
		{
			num /= 2;
		}
		num = DomainManager.SpecialEffect.ModifyData(_id, -1, 16, num);
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			short recoveryOfQiDisorder = Config.CombatDifficulty.Instance[combatDifficulty].RecoveryOfQiDisorder;
			num = num * recoveryOfQiDisorder / 100;
		}
		return (short)Math.Clamp(num, 0, 1000);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 60, 111, 114, 21, 74 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ElementListDependency(5, 15, 9, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 19, 20, 21, 22, 23, 24, 245 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private PoisonInts CalcPoisonResists()
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		PoisonInts basePoisonResists = characterItem.BasePoisonResists;
		CValueModify modify = DomainManager.SpecialEffect.GetModify(_id, 245);
		sbyte disorderLevelOfQi = DisorderLevelOfQi.GetDisorderLevelOfQi(_disorderOfQi);
		modify = modify.ChangeC(QiDisorderEffect.Instance[disorderLevelOfQi].PoisonResistChange);
		int blackBloodWugKingPoisonResistModify = GetBlackBloodWugKingPoisonResistModify();
		for (int i = 0; i < 6; i++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(28 + i);
			ushort fieldId = (ushort)(19 + i);
			CValueModify cValueModify = CalcPropertyModify(propertyType);
			cValueModify += DomainManager.SpecialEffect.GetModify(_id, fieldId);
			cValueModify = (cValueModify + modify).ReverseByValue(basePoisonResists[i]);
			basePoisonResists[i] *= cValueModify;
			basePoisonResists[i] += blackBloodWugKingPoisonResistModify;
		}
		return basePoisonResists;
	}

	private int GetBlackBloodWugKingPoisonResistModify()
	{
		if (!IsWugKingDriveActive(2, DomainManager.World.GetCurrDate(), 6))
		{
			return 0;
		}
		if (!TryGetWugKingDriveData(2, out var driveData))
		{
			return 0;
		}
		return (driveData.DriveType == 1) ? 500 : (-500);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 20 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 53 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	[SingleValueCollectionDependency(19, new ushort[] { 146 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcMaxHealth()
	{
		int num = _baseMaxHealth * CalcPropertyModify(ECharacterPropertyReferencedType.MaxHealth);
		num += DomainManager.SpecialEffect.GetModifyValue(_id, 53, EDataModifyType.Add);
		if (IsTaiwu())
		{
			num += ProfessionSkillHandle.TravelingTaoistMonkSkill_GetMaxHealthBonus();
		}
		return (short)Math.Clamp(num, 0, 32767);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 75, 44, 93, 58, 60 }, Scope = InfluenceScope.Self)]
	[SingleValueCollectionDependency(20, new ushort[] { 3 }, Scope = InfluenceScope.TaiwuChar)]
	private short CalcFertility()
	{
		int num = 100;
		num *= CalcPropertyModify(ECharacterPropertyReferencedType.Fertility);
		short physiologicalAge = GetPhysiologicalAge();
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(physiologicalAge);
		AgeEffectItem ageEffectItem = AgeEffect.Instance[clampedAgeOfAgeEffect];
		num += ((_gender == 1) ? ageEffectItem.FertilityMale : ageEffectItem.FertilityFemale);
		num -= GetMixedPoisonTypeRelatedMarkCount(25) * 30;
		return (short)Math.Clamp(num, 0, 32767);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 30, 31, 62, 4 }, Scope = InfluenceScope.Self)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(9, new ushort[] { 14 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private LifeSkillShorts CalcLifeSkillQualifications()
	{
		LifeSkillShorts baseLifeSkillQualifications = _baseLifeSkillQualifications;
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(_actualAge);
		for (int i = 0; i < 16; i++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(34 + i);
			CValueModify cValueModify = CalcPropertyModify(propertyType);
			int num = baseLifeSkillQualifications[i] * cValueModify;
			if (clampedAgeOfAgeEffect < 16)
			{
				num = num * clampedAgeOfAgeEffect / 16;
			}
			baseLifeSkillQualifications[i] = (short)Math.Clamp(num, 0, 32767);
		}
		return baseLifeSkillQualifications;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 29, 96, 55, 8 }, Scope = InfluenceScope.Self)]
	private LifeSkillShorts CalcLifeSkillAttainments()
	{
		LifeSkillShorts value = default(LifeSkillShorts);
		value.Initialize();
		GetLifeSkillBaseAttainment(ref value);
		GetLifeSkillAttainmentAddOns(ref value);
		return value;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 32, 33, 62, 4 }, Scope = InfluenceScope.Self)]
	[SingleValueDependency(5, new ushort[] { 0 })]
	[SingleValueDependency(9, new ushort[] { 13 }, Scope = InfluenceScope.TaiwuChar)]
	[ElementListDependency(11, 0, 14)]
	[SingleValueDependency(19, new ushort[] { 28, 29 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 292 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private CombatSkillShorts CalcCombatSkillQualifications()
	{
		CombatSkillShorts baseCombatSkillQualifications = _baseCombatSkillQualifications;
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(_actualAge);
		for (int i = 0; i < 14; i++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(66 + i);
			CValueModify cValueModify = CalcPropertyModify(propertyType);
			int num = baseCombatSkillQualifications[i] * cValueModify;
			if (clampedAgeOfAgeEffect < 16)
			{
				num = num * clampedAgeOfAgeEffect / 16;
			}
			baseCombatSkillQualifications[i] = (short)Math.Clamp(num, 0, 32767);
		}
		return baseCombatSkillQualifications;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 61, 98, 8 }, Scope = InfluenceScope.Self)]
	private unsafe CombatSkillShorts CalcCombatSkillAttainments()
	{
		CombatSkillShorts result = default(CombatSkillShorts);
		result.Initialize();
		CombatSkillShorts combatSkillShorts = default(CombatSkillShorts);
		combatSkillShorts.Initialize();
		for (int i = 0; i < 14; i++)
		{
			for (int j = 0; j < 9; j++)
			{
				int num = 9 * i + j;
				short num2 = _combatSkillAttainmentPanels[num];
				if (num2 >= 0)
				{
					CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[num2];
					ref short reference = ref result.Items[i];
					reference += GlobalConfig.Instance.AddAttainmentPerGrade[combatSkillItem.Grade];
				}
			}
		}
		ref CombatSkillShorts combatSkillQualifications = ref GetCombatSkillQualifications();
		for (int k = 0; k < 14; k++)
		{
			int num3 = DomainManager.World.ApplyChallengeModeAttainment(combatSkillQualifications.Items[k]);
			result.Items[k] = (short)(num3 * (100 + result.Items[k]) / 100 + result.Items[k]);
		}
		for (int l = 0; l < 14; l++)
		{
			int num4 = result.Items[l] + combatSkillShorts.Items[l];
			result.Items[l] = (short)((num4 >= 0) ? num4 : 0);
		}
		return result;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 56, 58, 55, 8 }, Scope = InfluenceScope.Self)]
	[SingleValueCollectionDependency(19, new ushort[] { 132 }, Scope = InfluenceScope.AllCharsInTaiwuVillage)]
	[SingleValueCollectionDependency(9, new ushort[] { 7 }, Scope = InfluenceScope.AllCharsInTaiwuVillage)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 302 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private Personalities CalcPersonalities()
	{
		Personalities result = default(Personalities);
		CValueModify modify = DomainManager.SpecialEffect.GetModify(_id, 302);
		for (int i = 0; i < 7; i++)
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(94 + i);
			CValueModify cValueModify = CalcPropertyModify(propertyType) + modify;
			int value = 10 * cValueModify;
			result[i] = (sbyte)Math.Clamp(value, 0, 100);
		}
		return result;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17 }, Scope = InfluenceScope.Self)]
	private sbyte CalcHobbyChangingPeriod()
	{
		int baseHobbyChangingPeriod = GlobalConfig.Instance.BaseHobbyChangingPeriod;
		baseHobbyChangingPeriod *= CalcPropertyModify(ECharacterPropertyReferencedType.HobbyChangingPeriod);
		return (sbyte)((baseHobbyChangingPeriod < 1) ? 1 : baseHobbyChangingPeriod);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 17, 55 }, Scope = InfluenceScope.Self)]
	private OuterAndInnerShorts CalcFavorabilityChangingFactor()
	{
		OuterAndInnerShorts result = new OuterAndInnerShorts(100, 100);
		foreach (short featureId in _featureIds)
		{
			if (!HideAndDisableFeature(featureId))
			{
				CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
				result.Outer = (short)(result.Outer * characterFeatureItem.FavorabilityIncrementFactor / 100);
				result.Inner = (short)(result.Inner * characterFeatureItem.FavorabilityDecrementFactor / 100);
			}
		}
		return result;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 56 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(6, 4, new ushort[] { 4 }, Scope = InfluenceScope.CharWhoEquippedTheItem, Condition = InfluenceCondition.ItemIsEquipped)]
	private int CalcMaxInventoryLoad()
	{
		int num = 3000;
		num += WorkingCarrierMaxInventoryLoadBonus;
		for (sbyte b = 14; b <= 16; b++)
		{
			ItemKey itemKey = _equipment[b];
			if (itemKey.IsValid())
			{
				EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(itemKey);
				if (baseEquipment.GetMaxDurability() == 0 || baseEquipment.GetCurrDurability() > 0)
				{
					AccessoryItem accessoryItem = Config.Accessory.Instance[itemKey.TemplateId];
					num += accessoryItem.MaxInventoryLoadBonus;
				}
			}
		}
		return num;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 57, 56 }, Scope = InfluenceScope.Self)]
	private int CalcCurrInventoryLoad()
	{
		int num = 0;
		foreach (KeyValuePair<ItemKey, int> item in _inventory.Items)
		{
			item.Deconstruct(out var key, out var value);
			ItemKey itemKey = key;
			int num2 = value;
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			num += baseItem.GetWeight() * num2;
		}
		for (int i = 0; i < 11; i++)
		{
			ItemKey itemKey2 = _equipment[i];
			if (itemKey2.IsValid())
			{
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(itemKey2);
				num += baseItem2.GetWeight();
			}
		}
		return num;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 79 }, Scope = InfluenceScope.Self)]
	private unsafe int CalcMaxEquipmentLoad()
	{
		short fixedElementField = GetMaxMainAttributes().Items[0];
		int extraEquipmentLoad = Config.Character.Instance[_templateId].ExtraEquipmentLoad;
		return GlobalConfig.Instance.EquipmentLoadBaseValue + fixedElementField * GlobalConfig.Instance.StrengthToEquipmentLoadFactor + extraEquipmentLoad;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 56 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 309 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private int CalcCurrEquipmentLoad()
	{
		return (from i in Enumerable.Range(0, 11).Concat(Enumerable.Range(14, 3))
			select _equipment[i] into itemKey
			where itemKey.IsValid()
			select itemKey).Sum((ItemKey itemKey) => DomainManager.SpecialEffect.ModifyValue(_id, 309, DomainManager.Item.GetBaseItem(itemKey).GetWeight(), itemKey.Id, itemKey.ItemType));
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 57 }, Scope = InfluenceScope.Self)]
	private int CalcInventoryTotalValue()
	{
		int num = 0;
		foreach (var (itemKey2, num3) in _inventory.Items)
		{
			if (itemKey2.ItemType != 10)
			{
				num += DomainManager.Item.GetValue(itemKey2) * num3;
			}
		}
		return num;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 27, 59, 47 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 7, 6 }, Scope = InfluenceScope.CombatSkillOwner)]
	[SingleValueCollectionDependency(5, new ushort[] { 78 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueCollectionDependency(19, new ushort[] { 153 }, Scope = InfluenceScope.TaiwuAndGearMates)]
	private unsafe int CalcMaxNeili()
	{
		int num = GetPureMaxNeili();
		for (int i = 0; i < 4; i++)
		{
			num -= CombatHelper.CalcNeiliCostFromZero(_baseNeiliAllocation.Items[i]);
		}
		return num;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 47, 48, 1 }, Scope = InfluenceScope.Self)]
	private unsafe NeiliAllocation CalcNeiliAllocation()
	{
		NeiliAllocation baseNeiliAllocation = _baseNeiliAllocation;
		for (int i = 0; i < 4; i++)
		{
			int num = baseNeiliAllocation.Items[i] + _extraNeiliAllocation.Items[i];
			baseNeiliAllocation.Items[i] = (short)((num >= 0) ? num : 0);
		}
		return baseNeiliAllocation;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 49 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(8, 10, new ushort[] { 118 }, Scope = InfluenceScope.CharOfTheCombatChar)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 26 }, Scope = InfluenceScope.CharacterAffectedByTheSpecialEffects)]
	private NeiliProportionOfFiveElements CalcNeiliProportionOfFiveElements()
	{
		NeiliProportionOfFiveElements neiliProportionOfFiveElements = _baseNeiliProportionOfFiveElements;
		neiliProportionOfFiveElements = DomainManager.SpecialEffect.ModifyData(_id, -1, 26, neiliProportionOfFiveElements);
		if (DomainManager.Combat.IsCharInCombat(_id))
		{
			CombatCharacter element_CombatCharacterDict = DomainManager.Combat.GetElement_CombatCharacterDict(_id);
			NeiliProportionOfFiveElements proportionDelta = element_CombatCharacterDict.GetProportionDelta();
			Tester.Assert(proportionDelta.Sum() == 0, "delta.Sum() == 0");
			for (int i = 0; i < 5; i++)
			{
				neiliProportionOfFiveElements[i] += proportionDelta[i];
			}
		}
		Tester.Assert(neiliProportionOfFiveElements.SumCheck() == 100);
		return neiliProportionOfFiveElements;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 110 }, Scope = InfluenceScope.Self)]
	private sbyte CalcNeiliType()
	{
		return GetNeiliProportionOfFiveElements().GetNeiliType(_birthMonth);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 109 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(8, 10, new ushort[] { 3 }, Scope = InfluenceScope.CharOfTheCombatChar)]
	[SingleValueDependency(8, new ushort[] { 19 }, Scope = InfluenceScope.AllCharsInCombat)]
	private unsafe NeiliAllocation CalcAllocatedNeiliEffects()
	{
		NeiliAllocation result = default(NeiliAllocation);
		NeiliAllocation neiliAllocation = GetNeiliAllocation();
		NeiliAllocation neiliAllocation2 = (DomainManager.Combat.IsCharInCombat(_id) ? DomainManager.Combat.GetElement_CombatCharacterDict(_id).GetNeiliAllocation() : neiliAllocation);
		for (sbyte b = 0; b < 4; b++)
		{
			result.Items[b] = (short)(neiliAllocation2.Items[b] * GlobalConfig.Instance.AllocatedNeiliEffectPercent / 100);
		}
		return result;
	}

	[SingleValueDependency(11, new ushort[] { 0 })]
	[ObjectCollectionDependency(4, 0, new ushort[]
	{
		60, 109, 28, 79, 80, 81, 82, 83, 84, 85,
		86, 87, 88, 89, 90, 91, 92, 96, 97, 98,
		99, 56, 26, 44, 93
	}, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 13 }, Scope = InfluenceScope.CombatSkillOwner)]
	private unsafe int CalcCombatPower()
	{
		int num = 0;
		num += _consummateLevel * 1000;
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		int num2 = 0;
		for (int i = 0; i < 6; i++)
		{
			num2 += maxMainAttributes.Items[i];
		}
		num += num2 * 3;
		int num3 = 0;
		HitOrAvoidInts hitValues = GetHitValues();
		for (int j = 0; j < 4; j++)
		{
			num3 += hitValues.Items[j];
		}
		OuterAndInnerInts penetrations = GetPenetrations();
		num3 += penetrations.Outer + penetrations.Inner;
		num += num3;
		int num4 = 0;
		HitOrAvoidInts avoidValues = GetAvoidValues();
		for (int k = 0; k < 4; k++)
		{
			num4 += avoidValues.Items[k];
		}
		OuterAndInnerInts penetrationResists = GetPenetrationResists();
		num4 += penetrationResists.Outer + penetrationResists.Inner;
		num += num4;
		OuterAndInnerShorts recoveryOfStanceAndBreath = GetRecoveryOfStanceAndBreath();
		num += (recoveryOfStanceAndBreath.Outer + recoveryOfStanceAndBreath.Inner + GetMoveSpeed() + GetRecoveryOfFlaw() + GetCastSpeed() + GetRecoveryOfBlockedAcupoint() + GetWeaponSwitchSpeed() + GetAttackSpeed() + GetInnerRatio() + GetRecoveryOfQiDisorder() - 1000) * 5;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		for (int l = 0; l < 16; l++)
		{
			short num8 = _lifeSkillAttainments.Items[l];
			if (num8 > num5)
			{
				num7 = num6;
				num6 = num5;
				num5 = num8;
			}
			else if (num8 > num6)
			{
				num7 = num6;
				num6 = num8;
			}
			else if (num8 > num7)
			{
				num7 = num8;
			}
		}
		num += (num5 + num6 + num7) * 20;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		for (int m = 0; m < 14; m++)
		{
			short num12 = _combatSkillAttainments.Items[m];
			if (num12 > num9)
			{
				num11 = num10;
				num10 = num9;
				num9 = num12;
			}
			else if (num12 > num10)
			{
				num11 = num10;
				num10 = num12;
			}
			else if (num12 > num11)
			{
				num11 = num12;
			}
		}
		num += (num9 + num10 + num11) * 40;
		num += GetEquipmentCombatPowerValue();
		int defeatMarksCountOutOfCombat = CombatDomain.GetDefeatMarksCountOutOfCombat(this);
		byte b = GlobalConfig.NeedDefeatMarkCount[2];
		int num13 = defeatMarksCountOutOfCombat * 100 / b;
		if (DomainManager.LegendaryBook.GetCharOwnedBookTypes(_id) != null)
		{
			num13 /= 2;
		}
		num -= num * num13 / 100;
		return (num >= 0) ? num : 0;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 60, 91 }, Scope = InfluenceScope.Self)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 14 }, Scope = InfluenceScope.CombatSkillOwner)]
	private sbyte CalcAttackTendencyOfInnerAndOuter()
	{
		int num = 0;
		int num2 = 0;
		ArraySegmentList<short> attack = GetCombatSkillEquipment().Attack;
		int i = 0;
		for (int count = attack.Count; i < count; i++)
		{
			short num3 = attack[i];
			if (num3 >= 0)
			{
				CombatSkillKey objectId = new CombatSkillKey(_id, num3);
				GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(objectId);
				num += element_CombatSkills.GetCurrInnerRatio();
				num2++;
			}
		}
		if (num2 > 0)
		{
			num /= num2;
		}
		return (sbyte)num;
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 61 }, Scope = InfluenceScope.Self)]
	private sbyte CalcMaxConsummateLevel()
	{
		int num = -1;
		short[] combatSkillAttainmentPanels = GetCombatSkillAttainmentPanels();
		for (sbyte b = 0; b < 14; b++)
		{
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			for (sbyte b2 = 0; b2 <= 8; b2++)
			{
				int num6 = 9 * b + b2;
				short num7 = combatSkillAttainmentPanels[num6];
				if (num7 >= 0)
				{
					if (b2 != 0)
					{
						num2++;
					}
					int val = GlobalConfig.Instance.ConsummateLevelPoints[b2];
					switch (Grade.GetGroup(b2))
					{
					case 0:
						num3 = Math.Max(val, num3);
						break;
					case 1:
						num4 = Math.Max(val, num4);
						break;
					case 2:
						num5 = Math.Max(val, num5);
						break;
					}
				}
			}
			num2 += (num3 + num4 + num5) / 10;
			if (num < num2)
			{
				num = num2;
			}
		}
		return (sbyte)Math.Clamp(num, 0, GlobalConfig.Instance.MaxConsummateLevel);
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 60 }, Scope = InfluenceScope.Self)]
	private void CalcCombatSkillEquipment(CombatSkillEquipment value)
	{
		if (DomainManager.Extra.TryGetCharacterEquippedCombatSkills(_id, out var plan))
		{
			value.Set(plan);
		}
		else
		{
			value.Set(_equippedCombatSkills);
		}
	}

	private static short GetClampedAgeOfAgeEffect(short age)
	{
		if (age < 0)
		{
			return 20;
		}
		if (age > 100)
		{
			return 100;
		}
		return age;
	}

	public bool CheckGoalComplete(DataContext context, CharacterGoalData goal)
	{
		context.PlanningAgent.Initialize(context, this, goal);
		return ((IGoal<Character, StateKey>)goal).IsComplete((IAgent<Character, StateKey>)context.PlanningAgent);
	}

	public IReadOnlyList<CharacterGoalData> GetGoals()
	{
		IReadOnlyList<CharacterGoalData> result;
		if (_actionPlanningData?.Goals != null)
		{
			IReadOnlyList<CharacterGoalData> goals = _actionPlanningData.Goals;
			result = goals;
		}
		else
		{
			IReadOnlyList<CharacterGoalData> goals = Array.Empty<CharacterGoalData>();
			result = goals;
		}
		return result;
	}

	public bool IsCurrentGoal(int templateId)
	{
		return GetGoal(templateId)?.IsCurrent ?? false;
	}

	public bool IsCurrentGoal(int templateId, PlanningContextArg arg0)
	{
		return GetGoal(templateId, arg0)?.IsCurrent ?? false;
	}

	public CharacterGoalData GetGoal(int templateId)
	{
		return ActionPlanningData.GetGoal(templateId);
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0)
	{
		return ActionPlanningData.GetGoal(templateId, arg0);
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		return ActionPlanningData.GetGoal(templateId, arg0, arg1);
	}

	public CharacterGoalData GetGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		return ActionPlanningData.GetGoal(templateId, arg0, arg1, arg2);
	}

	public void AddGoal(DataContext context, int templateId)
	{
		if (OfflineAddGoal(templateId))
		{
			SetActionPlanningModified(context);
		}
	}

	public void AddGoal(DataContext context, int templateId, PlanningContextArg arg0)
	{
		if (OfflineAddGoal(templateId, arg0))
		{
			SetActionPlanningModified(context);
		}
	}

	public void AddGoal(DataContext context, int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		if (OfflineAddGoal(templateId, arg0, arg1))
		{
			SetActionPlanningModified(context);
		}
	}

	public void AddGoal(DataContext context, int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		if (OfflineAddGoal(templateId, arg0, arg1, arg2))
		{
			SetActionPlanningModified(context);
		}
	}

	public bool OfflineAddGoal(int templateId)
	{
		return ActionPlanningData.AddGoal(templateId, DomainManager.World.GetCurrDate()) != null;
	}

	public bool OfflineAddGoal(int templateId, PlanningContextArg arg0)
	{
		return ActionPlanningData.AddGoal(templateId, DomainManager.World.GetCurrDate(), arg0) != null;
	}

	public bool OfflineAddGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		return ActionPlanningData.AddGoal(templateId, DomainManager.World.GetCurrDate(), arg0, arg1) != null;
	}

	public bool OfflineAddGoal(int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		return ActionPlanningData.AddGoal(templateId, DomainManager.World.GetCurrDate(), arg0, arg1, arg2) != null;
	}

	public void ClearGoals(DataContext context)
	{
		_actionPlanningData?.Goals?.Clear();
	}

	public CharacterGoalData RemoveGoal(DataContext context, int templateId)
	{
		CharacterGoalData characterGoalData = _actionPlanningData?.RemoveGoal(templateId);
		if (characterGoalData != null)
		{
			SetActionPlanningModified(context);
		}
		return characterGoalData;
	}

	public CharacterGoalData RemoveGoal(DataContext context, int templateId, PlanningContextArg arg0)
	{
		CharacterGoalData characterGoalData = _actionPlanningData?.RemoveGoal(templateId, arg0);
		if (characterGoalData != null)
		{
			SetActionPlanningModified(context);
		}
		return characterGoalData;
	}

	public CharacterGoalData RemoveGoal(DataContext context, int templateId, PlanningContextArg arg0, PlanningContextArg arg1)
	{
		CharacterGoalData characterGoalData = _actionPlanningData?.RemoveGoal(templateId, arg0, arg1);
		if (characterGoalData != null)
		{
			SetActionPlanningModified(context);
		}
		return characterGoalData;
	}

	public CharacterGoalData RemoveGoal(DataContext context, int templateId, PlanningContextArg arg0, PlanningContextArg arg1, PlanningContextArg arg2)
	{
		CharacterGoalData characterGoalData = _actionPlanningData?.RemoveGoal(templateId, arg0, arg1, arg2);
		if (characterGoalData != null)
		{
			SetActionPlanningModified(context);
		}
		return characterGoalData;
	}

	public void SetActionPlanningModified(DataContext context)
	{
		DomainManager.Character.SetActionPlanningData(context, this);
	}

	public void PeriAdvanceMonth_UpdateGoals(DataContext context)
	{
		ActionPlanningData actionPlanningData = ActionPlanningData;
		bool flag = OfflineUpdatePrioritizedGoals(context, actionPlanningData);
		flag = OfflineUpdateCurrentGoal(actionPlanningData) || flag;
		int currDate = DomainManager.World.GetCurrDate();
		if (actionPlanningData.UpdateActionCooldowns(currDate) || flag)
		{
			context.ParallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdateGoals);
			context.ParallelModificationsRecorder.RecordParameterClass(this);
		}
	}

	public static void ComplementPostAdvanceMonth_UpdateGoals(DataContext context, Character character)
	{
		character.SetActionPlanningModified(context);
	}

	public void PeriAdvanceMonth_UpdatePrimaryGoalAndActions(DataContext context)
	{
		if (!IsActiveAdvanceMonthStatus(7) && !IsActiveExternalRelationState(188uL) && !DomainManager.LegendaryBook.IsCharacterActingCrazy(this) && GetAgeGroup() != 0)
		{
			OfflineUpdateCurrentGoalActions(context, ActionPlanningData.ECurrentGoalType.Primary);
			context.ParallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdatePrimaryGoalAndActions);
			context.ParallelModificationsRecorder.RecordParameterClass(this);
		}
	}

	public void PeriAdvanceMonth_UpdateSecondaryGoalAndActions(DataContext context)
	{
		OfflineUpdateCurrentGoalActions(context, ActionPlanningData.ECurrentGoalType.Secondary);
		context.ParallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdateSecondaryGoalAndActions);
		context.ParallelModificationsRecorder.RecordParameterClass(this);
	}

	private void OfflineUpdateCurrentGoalActions(DataContext context, ActionPlanningData.ECurrentGoalType goalType)
	{
		ActionPlanningData actionPlanningData = ActionPlanningData;
		int currDate = DomainManager.World.GetCurrDate();
		actionPlanningData.UpdateActionPoints(goalType);
		CharacterGoalData currentGoal = actionPlanningData.GetCurrentGoal(goalType);
		while (currentGoal != null)
		{
			CharacterActionData currentAction = actionPlanningData.GetCurrentAction(goalType);
			if (currentAction != null)
			{
				currentAction.Character = this;
				if (currentAction.IsValid)
				{
					break;
				}
				actionPlanningData.SetCurrentAction(goalType, null);
			}
			if (ReassessPlan(context, currentGoal))
			{
				if (currentGoal.Plan.Count <= 0)
				{
					actionPlanningData.SetGoalAchieved(currentGoal, currDate);
					actionPlanningData.UpdateCurrentGoalsByPriority(this, currDate);
					currentGoal = actionPlanningData.GetCurrentGoal(goalType);
					continue;
				}
				CharacterActionData characterActionData = OfflineCreateNextAction(context, currentGoal);
				if (characterActionData != null)
				{
					actionPlanningData.SetCurrentAction(goalType, characterActionData);
					break;
				}
				currentGoal.Unreachable = true;
				actionPlanningData.SetGoalReplaced(currentGoal, currDate);
				actionPlanningData.UpdateCurrentGoalsByPriority(this, currDate);
				currentGoal = actionPlanningData.GetCurrentGoal(goalType);
			}
			else if (!OfflineUpdateGoalPlan(context, currentGoal))
			{
				currentGoal.Unreachable = true;
				actionPlanningData.UpdateCurrentGoalsByPriority(this, currDate);
				currentGoal = actionPlanningData.GetCurrentGoal(goalType);
			}
		}
	}

	private bool OfflineUpdateGoalPlan(DataContext context, CharacterGoalData goalData)
	{
		CharacterPlanningAgent planningAgent = context.PlanningAgent;
		CharacterActionPlanner instance = CharacterActionPlanner.Instance;
		goalData.ResetPlan();
		planningAgent.Initialize(context, this, goalData);
		instance.Plan(context, planningAgent);
		if (planningAgent.Plan.Count <= 0)
		{
			return false;
		}
		if (goalData.Plan == null)
		{
			goalData.Plan = new List<int>();
		}
		for (int num = planningAgent.Plan.Count - 1; num >= 0; num--)
		{
			INode<Character, StateKey> node = planningAgent.Plan[num];
			if (node is PlanningActionNode planningActionNode)
			{
				goalData.Plan.Add(planningActionNode.Template.TemplateId);
			}
		}
		return true;
	}

	public static void ComplementPeriAdvanceMonth_UpdatePrimaryGoalAndActions(DataContext context, Character character)
	{
		if (DomainManager.Character.IsCharacterAlive(character.GetId()))
		{
			character.ComplementUpdateCurrentGoalActions(context, ActionPlanningData.ECurrentGoalType.Primary);
			character.SetActionPlanningModified(context);
		}
	}

	public static void ComplementPeriAdvanceMonth_UpdateSecondaryGoalAndActions(DataContext context, Character character)
	{
		if (DomainManager.Character.IsCharacterAlive(character.GetId()))
		{
			character.ComplementUpdateCurrentGoalActions(context, ActionPlanningData.ECurrentGoalType.Secondary);
			character.SetActionPlanningModified(context);
		}
	}

	private void ComplementUpdateCurrentGoalActions(DataContext context, ActionPlanningData.ECurrentGoalType goalType)
	{
		int currDate = DomainManager.World.GetCurrDate();
		ActionPlanningData actionPlanningData = ActionPlanningData;
		List<CharacterActionData> interruptedActions = actionPlanningData.InterruptedActions;
		if (interruptedActions != null && interruptedActions.Count > 0)
		{
			foreach (CharacterActionData interruptedAction in actionPlanningData.InterruptedActions)
			{
				interruptedAction.Implementation?.OnInterrupt(context, this, interruptedAction);
				ActionPlanningData.SetActionCooldown(interruptedAction, currDate);
			}
			actionPlanningData.InterruptedActions.Clear();
		}
		CharacterGoalData currentGoal = actionPlanningData.GetCurrentGoal(goalType);
		if (currentGoal == null)
		{
			return;
		}
		CharacterActionData characterActionData = actionPlanningData.GetCurrentAction(goalType);
		while (characterActionData != null)
		{
			if (!DomainManager.Character.IsCharacterAlive(_id))
			{
				return;
			}
			if (IsActiveAdvanceMonthStatus(7) || IsActiveExternalRelationState(188uL) || !_location.IsValid())
			{
				if (characterActionData.InProgress)
				{
					characterActionData.Implementation?.OnInterrupt(context, this, characterActionData);
					ActionPlanningData.SetActionCooldown(characterActionData, currDate);
				}
				currentGoal.CurrentAction = null;
				SetActionPlanningModified(context);
				return;
			}
			CharacterActionData characterActionData2;
			try
			{
				characterActionData2 = ExecuteAction(context, goalType, currentGoal, characterActionData);
			}
			catch (Exception ex)
			{
				actionPlanningData.SetCurrentAction(goalType, null);
				PredefinedLog.DefValue.CharacterActionExecutionFailed.Log(this, currentGoal, characterActionData, ex);
				return;
			}
			if (characterActionData2 == characterActionData)
			{
				break;
			}
			characterActionData = characterActionData2;
		}
		actionPlanningData.SetCurrentAction(goalType, characterActionData);
		SetActionPlanningModified(context);
	}

	private CharacterActionData ExecuteAction(DataContext context, ActionPlanningData.ECurrentGoalType goalType, CharacterGoalData currentGoal, CharacterActionData currentAction)
	{
		if (!currentAction.IsValid)
		{
			return null;
		}
		ActionPlanningData actionPlanningData = ActionPlanningData;
		if (actionPlanningData.IsActionInCooldown(currentAction.ActionTemplateId))
		{
			return currentAction;
		}
		if (!currentAction.HasStarted)
		{
			if (!_location.IsValid())
			{
				return null;
			}
			if (!ActionPlanningData.TryStartAction(goalType, currentAction))
			{
				return currentAction;
			}
			currentAction.Implementation.OnStart(context, this, currentAction);
		}
		if (!currentAction.Implementation.CheckAtTargetLocation(this, currentAction) && (currentGoal.State == CharacterGoalData.EGoalState.Secondary || IsInTaiwuGroup() || !currentAction.Implementation.MoveToTargetLocation(context, this, currentAction) || currentAction.TargetIsTaiwuGroupMember))
		{
			Events.RaiseCharacterActionExecuted(context, this, currentGoal, currentAction, complete: false);
			return currentAction;
		}
		bool flag = currentAction.Implementation.Execute(context, this, currentAction);
		Events.RaiseCharacterActionExecuted(context, this, currentGoal, currentAction, flag);
		if (!flag)
		{
			return currentAction;
		}
		int currDate = DomainManager.World.GetCurrDate();
		actionPlanningData.SetActionCooldown(currentAction, currDate);
		StateEffect<StateKey>[] effects = currentAction.Template.Effects;
		foreach (StateEffect<StateKey> effect in effects)
		{
			currentGoal.TryApplyEffect(effect);
		}
		if (!ReassessPlan(context, currentGoal))
		{
			return null;
		}
		return OfflineCreateNextAction(context, currentGoal);
	}

	private CharacterActionData OfflineCreateNextAction(DataContext context, CharacterGoalData currentGoal)
	{
		if (!currentGoal.Plan.TryPop(out var value))
		{
			return null;
		}
		PlanningActionNode actionNode = CharacterActionPlanner.Instance.GetActionNode(value);
		ContextArgGroupHandle args = ((CharacterStateMemory)context.PlanningAgent.Memory).Args;
		ICharacterActionImpl characterActionImpl = actionNode.CreateImplementation(context, this, args);
		if (characterActionImpl == null)
		{
			AdaptableLog.TagWarning("OfflineCreateNextAction", $"Failed to create action implementation {actionNode} for {this}.");
			return null;
		}
		if (ActionPlanningData.IsActionInCooldown(value))
		{
			return null;
		}
		CharacterActionData characterActionData = new CharacterActionData(this, value, characterActionImpl);
		PlanningActionItem template = actionNode.Template;
		if (args.HasArgOfType(EPlanningParameterType.MapBlock))
		{
			characterActionData.TargetLocation = args.Location;
		}
		if (args.HasArgOfType(EPlanningParameterType.Character))
		{
			characterActionData.TargetCharId = args.TargetCharId;
		}
		if (template.CharacterSelectCountType == EPlanningActionCharacterSelectCountType.RequiredSingle)
		{
			if (template.CharacterSelector != EPlanningActionCharacterSelector.None)
			{
				Character character = context.PlanningAgent.SelectActionTarget(context, currentGoal.TemplateNode, characterActionData.ActionNode, args);
				if (character == null)
				{
					return null;
				}
				characterActionData.TargetCharId = character._id;
			}
			else if (characterActionData.TargetCharId < 0)
			{
				return null;
			}
		}
		else if (template.CharacterSelectCountType == EPlanningActionCharacterSelectCountType.RequiredMultiple)
		{
			IEnumerable<Character> enumerable = context.PlanningAgent.SelectActionTargetGroup(context, currentGoal.TemplateNode, characterActionData.ActionNode, args);
			List<int> obj = context.AdvanceMonthRelatedData.TargetCharIdList.Occupy();
			foreach (Character item in enumerable)
			{
				obj.Add(item.GetId());
			}
			characterActionData.TargetCharIds = obj.ToArray();
			context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj);
			if (characterActionData.TargetCharIds.Length < template.CharacterSelectCountRange[0])
			{
				return null;
			}
		}
		else if (template.CharacterSelectCountType == EPlanningActionCharacterSelectCountType.OptionalMultiple)
		{
			IEnumerable<Character> enumerable2 = context.PlanningAgent.SelectActionTargetGroup(context, currentGoal.TemplateNode, characterActionData.ActionNode, args);
			List<int> obj2 = context.AdvanceMonthRelatedData.TargetCharIdList.Occupy();
			foreach (Character item2 in enumerable2)
			{
				obj2.Add(item2.GetId());
			}
			characterActionData.TargetCharIds = obj2.ToArray();
			context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
		}
		if (!characterActionData.Implementation.OfflineInitActionData(context, this, args, characterActionData))
		{
			return null;
		}
		return characterActionData;
	}

	private bool OfflineUpdatePrioritizedGoals(DataContext context, ActionPlanningData planningData)
	{
		bool flag = false;
		List<int>[] obj = context.AdvanceMonthRelatedData.PrioritizedTargets.Occupy();
		HashSet<int> obj2 = context.AdvanceMonthRelatedData.RelatedCharIds.Occupy();
		DomainManager.Character.GetRelatedCharacters(_id)?.GetAllPrioritizedCharIds(obj2);
		ClassifyPrioritizedActionTargets(obj, obj2, context.Random);
		context.AdvanceMonthRelatedData.RelatedCharIds.Release(ref obj2);
		foreach (PlanningGoalNode prioritizedGoal in CharacterActionPlanner.Instance.GetPrioritizedGoals())
		{
			if (planningData.GetGoal(prioritizedGoal.Template.TemplateId) == null)
			{
				flag = prioritizedGoal.TryCreate(context, this) || flag;
			}
		}
		context.AdvanceMonthRelatedData.PrioritizedTargets.Release(ref obj);
		return flag;
	}

	private bool OfflineUpdateCurrentGoal(ActionPlanningData planningData)
	{
		int currDate = DomainManager.World.GetCurrDate();
		bool flag = false;
		List<CharacterGoalData> goals = planningData.Goals;
		if (goals != null && goals.Count > 0)
		{
			for (int num = planningData.Goals.Count - 1; num >= 0; num--)
			{
				CharacterGoalData characterGoalData = planningData.Goals[num];
				if (characterGoalData.IsTimeout || !characterGoalData.IsValid(this))
				{
					flag = true;
					planningData.Goals.RemoveAt(num);
					if (characterGoalData.IsCurrent)
					{
						planningData.SetGoalReplaced(characterGoalData, currDate);
					}
				}
			}
		}
		flag = planningData.ResetUnreachableGoals() || flag;
		return planningData.UpdateCurrentGoalsByPriority(this, currDate) || flag;
	}

	private bool ReassessPlan(DataContext context, CharacterGoalData currentGoal)
	{
		if (currentGoal.Plan == null)
		{
			return false;
		}
		CharacterPlanningAgent planningAgent = context.PlanningAgent;
		planningAgent.Initialize(context, this, currentGoal);
		for (int num = currentGoal.Plan.Count - 1; num >= 0; num--)
		{
			int templateId = currentGoal.Plan[num];
			planningAgent.Plan.Add(CharacterActionPlanner.Instance.GetActionNode(templateId));
		}
		planningAgent.Plan.Add(currentGoal.TemplateNode);
		currentGoal.FillStateMemory(planningAgent.Memory);
		if (!CharacterActionPlanner.Instance.ReassessPlan(context, planningAgent, out var modified))
		{
			return false;
		}
		if (!modified)
		{
			return true;
		}
		if (currentGoal.Plan == null)
		{
			currentGoal.Plan = new List<int>();
		}
		currentGoal.Plan.Clear();
		for (int num2 = planningAgent.Plan.Count - 1; num2 >= 0; num2--)
		{
			INode<Character, StateKey> node = planningAgent.Plan[num2];
			if (node is PlanningActionNode planningActionNode)
			{
				currentGoal.Plan.Add(planningActionNode.Template.TemplateId);
			}
		}
		return true;
	}

	public bool IsProtectingTarget(int targetCharId)
	{
		return IsCurrentGoal(262, targetCharId);
	}

	public bool IsEscapingFromBounty()
	{
		return IsCurrentGoal(257) || IsCurrentGoal(258);
	}

	public bool CurrentActionBlockAppointment()
	{
		if (_actionPlanningData == null)
		{
			return false;
		}
		CharacterActionData primaryGoalAction = _actionPlanningData.PrimaryGoalAction;
		if (primaryGoalAction == null)
		{
			return false;
		}
		return !string.IsNullOrEmpty(primaryGoalAction.Template.RefuseAppointment);
	}

	public AvatarRelatedData GenerateAvatarRelatedData()
	{
		return new AvatarRelatedData
		{
			AvatarData = new AvatarData(GetAvatar()),
			DisplayAge = GetPhysiologicalAge(),
			ClothingDisplayId = GetClothingDisplayId(),
			HasNewGoods = DomainManager.Character.MerchantHasNewGoods(GetId())
		};
	}

	public bool IsAbleToGrowAvatarElement(sbyte growableElementType, short physiologicalAge)
	{
		if (1 == 0)
		{
		}
		bool result = growableElementType switch
		{
			0 => IsAbleToGrowHair(), 
			1 => IsAbleToGrowBeard1(physiologicalAge), 
			2 => IsAbleToGrowBeard2(physiologicalAge), 
			3 => IsAbleToGrowWrinkle1(physiologicalAge), 
			4 => IsAbleToGrowWrinkle2(physiologicalAge), 
			5 => IsAbleToGrowWrinkle3(physiologicalAge), 
			6 => IsAbleToGrowEyebrow(), 
			_ => throw new Exception($"Unsupported AvatarGrowableElementType: {growableElementType}"), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public bool IsAbleToGrowHair()
	{
		return !IsMonkType(2);
	}

	public (bool beard1, bool beard2) IsAbleToGrowBeards(short physiologicalAge)
	{
		if (_gender != 1 || _transgender || _featureIds.Contains(168))
		{
			return (false, false);
		}
		return (physiologicalAge >= GlobalConfig.Instance.AgeShowBeard1, physiologicalAge >= GlobalConfig.Instance.AgeShowBeard2);
	}

	public bool IsAbleToGrowBeard1(short physiologicalAge)
	{
		return _gender == 1 && physiologicalAge >= GlobalConfig.Instance.AgeShowBeard1 && !_transgender && !_featureIds.Contains(168);
	}

	public bool IsAbleToGrowBeard2(short physiologicalAge)
	{
		return _gender == 1 && physiologicalAge >= GlobalConfig.Instance.AgeShowBeard2 && !_transgender && !_featureIds.Contains(168);
	}

	public void SetAvatar(DataContext context, AvatarData customAvatarData)
	{
		for (sbyte b = 0; b < 7; b++)
		{
			customAvatarData.SetGrowableElementShowingAbility(b, IsAbleToGrowAvatarElement(b, GetPhysiologicalAge()));
		}
		for (sbyte b2 = 0; b2 < 7; b2++)
		{
			if (!customAvatarData.GetGrowableElementShowingState(b2) && IsAbleToGrowAvatarElement(b2, GetPhysiologicalAge()))
			{
				DomainManager.Character.InitializeAvatarElementGrowthProgress(context, _id, b2);
			}
		}
		SetAvatar(customAvatarData, context);
	}

	public bool IsAbleToGrowWrinkle1(short physiologicalAge)
	{
		return physiologicalAge >= GlobalConfig.Instance.AgeShowWrinkle1 && physiologicalAge * 12 * 100 >= GetMaxHealth() * GlobalConfig.Instance.AgePercentShowWrinkle1;
	}

	public bool IsAbleToGrowWrinkle2(short physiologicalAge)
	{
		return physiologicalAge >= GlobalConfig.Instance.AgeShowWrinkle2 && physiologicalAge * 12 * 100 >= GetMaxHealth() * GlobalConfig.Instance.AgePercentShowWrinkle2;
	}

	public bool IsAbleToGrowWrinkle3(short physiologicalAge)
	{
		return physiologicalAge >= GlobalConfig.Instance.AgeShowWrinkle3 && physiologicalAge * 12 * 100 >= GetMaxHealth() * GlobalConfig.Instance.AgePercentShowWrinkle3;
	}

	public static bool IsAbleToGrowEyebrow()
	{
		return true;
	}

	public sbyte GetInnateFiveElementsType()
	{
		return SharedMethods.GetInnateFiveElementsType(_birthMonth);
	}

	public void SpecifyCurrNeili(DataContext context, int value)
	{
		if (value < 0)
		{
			throw new Exception($"{this}'s current neili not enough: {value}");
		}
		int maxNeili = GetMaxNeili();
		if (value > maxNeili)
		{
			value = maxNeili;
		}
		SetCurrNeili(value, context);
	}

	public void ChangeCurrNeili(DataContext context, int delta)
	{
		int num = _currNeili + delta;
		if (num < 0)
		{
			throw new Exception($"{this}'s current neili not enough: {_currNeili}, {delta}");
		}
		int maxNeili = GetMaxNeili();
		if (num > maxNeili)
		{
			num = maxNeili;
		}
		SetCurrNeili(num, context);
	}

	public void ChangeCurrNeiliWithoutChecking(DataContext context, int delta)
	{
		int maxNeili = GetMaxNeili();
		int currNeili = Math.Clamp(_currNeili + delta, 0, maxNeili);
		SetCurrNeili(currNeili, context);
	}

	public int GetCurrNeiliRecovery(int maxNeili)
	{
		short combatSkillAttainment = GetCombatSkillAttainment(0);
		if (IsActiveExternalRelationState(32uL) && DomainManager.Organization.GetPrisonerSect(_id) == 3)
		{
			return 0;
		}
		return combatSkillAttainment + _extraNeili / 4;
	}

	public unsafe int GetPureCurrNeili()
	{
		int num = _currNeili;
		for (int i = 0; i < 4; i++)
		{
			num += CombatHelper.CalcNeiliCostFromZero(_baseNeiliAllocation.Items[i]);
		}
		int pureMaxNeili = GetPureMaxNeili();
		if (num > pureMaxNeili)
		{
			return pureMaxNeili;
		}
		return num;
	}

	public void ChangeExtraNeili(DataContext context, int delta)
	{
		_extraNeili += delta;
		if (_extraNeili < 0)
		{
			_extraNeili = 0;
		}
		SetExtraNeili(_extraNeili, context);
	}

	public void TransferNeiliProportionOfFiveElements(DataContext context, sbyte destType, sbyte transferType, int amount)
	{
		_baseNeiliProportionOfFiveElements.Transfer(destType, transferType, amount);
		SetBaseNeiliProportionOfFiveElements(_baseNeiliProportionOfFiveElements, context);
		if (GetId() == DomainManager.Taiwu.GetTaiwuCharId())
		{
			DomainManager.Global.CheckFiveElementConflictGuidingTrigger(context, GetNeiliType());
		}
	}

	public unsafe bool AllocateNeili(DataContext context, byte neiliAllocationType)
	{
		if (!CombatHelper.CanAllocateNeiliConsideringFeature(neiliAllocationType, _baseNeiliAllocation, _currNeili, _consummateLevel, GetFeatureIds(), DomainManager.World.GetChallengeModeData()))
		{
			return false;
		}
		short num = _baseNeiliAllocation.Items[(int)neiliAllocationType];
		_baseNeiliAllocation.Items[(int)neiliAllocationType] = (short)(num + 1);
		SetBaseNeiliAllocation(_baseNeiliAllocation, context);
		int num2 = CombatHelper.CalcNeiliCost(num);
		ChangeCurrNeili(context, -num2);
		Tester.Assert(_currNeili <= GetMaxNeili());
		return true;
	}

	public unsafe bool DeallocateNeili(DataContext context, byte neiliAllocationType)
	{
		short num = _baseNeiliAllocation.Items[(int)neiliAllocationType];
		if (num <= 0)
		{
			return false;
		}
		short num2 = (short)(num - 1);
		_baseNeiliAllocation.Items[(int)neiliAllocationType] = num2;
		SetBaseNeiliAllocation(_baseNeiliAllocation, context);
		int delta = CombatHelper.CalcNeiliCost(num2);
		ChangeCurrNeili(context, delta);
		Tester.Assert(_currNeili <= GetMaxNeili());
		return true;
	}

	public void SpecifyBaseNeiliAllocation(DataContext context, NeiliAllocation allocations)
	{
		int pureCurrNeili = GetPureCurrNeili();
		int num = CombatHelper.CalcRequiredNeili(allocations);
		int value = pureCurrNeili - num;
		SetBaseNeiliAllocation(allocations, context);
		SpecifyCurrNeili(context, value);
	}

	public void ResetBaseNeiliAllocation(DataContext context)
	{
		int pureCurrNeili = GetPureCurrNeili();
		_baseNeiliAllocation.Initialize();
		SetBaseNeiliAllocation(_baseNeiliAllocation, context);
		SpecifyCurrNeili(context, pureCurrNeili);
	}

	public unsafe void ChangeExtraNeiliAllocation(DataContext context, NeiliAllocation delta)
	{
		for (int i = 0; i < 4; i++)
		{
			int val = _extraNeiliAllocation.Items[i] + delta.Items[i];
			_extraNeiliAllocation.Items[i] = (short)Math.Max(0, val);
		}
		SetExtraNeiliAllocation(_extraNeiliAllocation, context);
	}

	public unsafe void ChangeExtraNeiliAllocation(DataContext context, byte neiliAllocationType, short delta)
	{
		int val = _extraNeiliAllocation.Items[(int)neiliAllocationType] + delta;
		_extraNeiliAllocation.Items[(int)neiliAllocationType] = (short)Math.Max(0, val);
		SetExtraNeiliAllocation(_extraNeiliAllocation, context);
	}

	public void ChangePoisoned(DataContext context, sbyte poisonType, sbyte poisonLevel, int delta)
	{
		if (!OfflineChangePoisoned(poisonType, poisonLevel, delta))
		{
			return;
		}
		SetPoisoned(ref _poisoned, context);
		if (_id == DomainManager.Taiwu.GetTaiwuCharId() && delta != 0)
		{
			InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
			if (delta > 0)
			{
				instantNotificationCollection.AddPoisonIncreased(_id, poisonType, delta);
			}
			else
			{
				instantNotificationCollection.AddPoisonDecreased(_id, poisonType, -delta);
			}
		}
	}

	public bool CalcChangedPoisoned(ref PoisonInts targetPoisoned, sbyte poisonType, sbyte poisonLevel, int delta)
	{
		if (HasPoisonImmunity(poisonType))
		{
			return false;
		}
		int poisonResist = GetPoisonResists()[poisonType];
		int num = targetPoisoned[poisonType];
		if (delta > 0)
		{
			if (1 == 0)
			{
			}
			int num2 = poisonType switch
			{
				3 => GetMixedPoisonTypeRelatedMarkCount(18), 
				0 => GetMixedPoisonTypeRelatedMarkCount(20), 
				1 => GetMixedPoisonTypeRelatedMarkCount(30), 
				2 => GetMixedPoisonTypeRelatedMarkCount(34), 
				_ => 0, 
			};
			if (1 == 0)
			{
			}
			int num3 = num2;
			if (num3 > 0)
			{
				delta += num3 * 10 + 10;
			}
			delta = delta * (100 + GetFeatureBonusAttachPoisonValue(poisonType)) / 100;
			delta = PoisonsAndLevels.CalcPoisonDelta(delta, poisonLevel, num, poisonResist);
		}
		else if (poisonLevel < PoisonsAndLevels.CalcPoisonedLevel(num))
		{
			return false;
		}
		targetPoisoned[poisonType] = Math.Clamp(num + delta, 0, 25000);
		return true;
	}

	private bool OfflineChangePoisoned(sbyte poisonType, sbyte poisonLevel, int delta)
	{
		return CalcChangedPoisoned(ref _poisoned, poisonType, poisonLevel, delta);
	}

	public void ChangePoisoned(DataContext context, ref PoisonsAndLevels delta)
	{
		OfflineChangePoisoned(ref delta);
		SetPoisoned(ref _poisoned, context);
	}

	private unsafe void OfflineChangePoisoned(ref PoisonsAndLevels delta)
	{
		CharacterItem characterCfg = Config.Character.Instance[_templateId];
		byte poisonImmunities = DomainManager.Extra.GetPoisonImmunities(_id);
		ref PoisonInts poisonResists = ref GetPoisonResists();
		for (sbyte b = 0; b < 6; b++)
		{
			if (!SharedMethods.HasPoisonImmunity(b, characterCfg, ref poisonResists, poisonImmunities))
			{
				int num = delta.Values[b];
				sbyte level = delta.Levels[b];
				int num2 = _poisoned.Items[b];
				int poisonResist = poisonResists.Items[b];
				if (num >= 0)
				{
					num = num * (100 + GetFeatureBonusAttachPoisonValue(b)) / 100;
					num = PoisonsAndLevels.CalcPoisonDelta(num, level, num2, poisonResist);
					_poisoned.Items[b] = Math.Clamp(num2 + num, 0, 25000);
				}
			}
		}
	}

	public unsafe void DirectlyChangePoisoned(DataContext context, ref PoisonInts delta)
	{
		for (sbyte b = 0; b < 6; b++)
		{
			if (!HasPoisonImmunity(b))
			{
				int max = 25000;
				_poisoned.Items[b] = Math.Clamp(_poisoned.Items[b] + delta.Items[b], 0, max);
			}
		}
		SetPoisoned(ref _poisoned, context);
	}

	public void TransferDisorderOfQi(DataContext context, Character target, int delta)
	{
		DirectlyChangeDisorderOfQi(context, -delta);
		target.DirectlyChangeDisorderOfQi(context, delta);
	}

	public void ChangeDisorderOfQi(DataContext context, int baseDelta)
	{
		int delta = CalcDisorderOfQiDelta(baseDelta);
		DirectlyChangeDisorderOfQi(context, delta);
	}

	public void DirectlyChangeDisorderOfQi(DataContext context, int delta)
	{
		short disorderOfQi = GetDisorderOfQi();
		short num = CalcChangedDisorderOfQiWithoutEffect(_disorderOfQi, delta);
		SetDisorderOfQi(num, context);
		if (_id != DomainManager.Taiwu.GetTaiwuCharId())
		{
			return;
		}
		int num2 = num - disorderOfQi;
		if (num2 != 0)
		{
			InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
			if (num2 > 0)
			{
				instantNotificationCollection.AddDisorderOfQiIncreased(_id, num2 / 10);
			}
			else
			{
				instantNotificationCollection.AddDisorderOfQiDecreased(_id, -num2 / 10);
			}
			if (DisorderLevelOfQi.GetDisorderLevelOfQi(_disorderOfQi) >= 2)
			{
				DomainManager.Global.InvokeGuidingTrigger(context, 272);
			}
		}
	}

	public short CalcChangedDisorderOfQiWithoutEffect(short disorderOfQi, int delta)
	{
		return (short)Math.Clamp(disorderOfQi + delta, DisorderLevelOfQi.MinValue, DisorderLevelOfQi.MaxValue);
	}

	public int CalcDisorderOfQiDelta(int baseDelta)
	{
		int num = baseDelta;
		CValuePercentBonus cValuePercentBonus = 0;
		if (baseDelta < 0)
		{
			foreach (short featureId in _featureIds)
			{
				cValuePercentBonus += (CValuePercentBonus)CharacterFeature.Instance[featureId].QiDisorderBuffPercent;
			}
		}
		else
		{
			foreach (short featureId2 in _featureIds)
			{
				if (!IgnoreFeature(featureId2))
				{
					cValuePercentBonus += (CValuePercentBonus)CharacterFeature.Instance[featureId2].QiDisorderDebuffPercent;
				}
			}
		}
		num *= cValuePercentBonus.StaySymbol();
		if (num < 0)
		{
			return num + num / 2 * GetRecoveryOfQiDisorder() / 1000;
		}
		return num - num / 2 * GetRecoveryOfQiDisorder() / 1000;
	}

	public void ChangeDisorderOfQiRandomRecovery(DataContext context, int delta)
	{
		delta = CFormula.RandomCalcDisorderOfQiDelta(context.Random, delta);
		ChangeDisorderOfQi(context, delta);
	}

	public void ChangeInjury(DataContext context, sbyte bodyPartType, bool isInnerInjury, sbyte delta)
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		if (isInnerInjury ? characterItem.InnerInjuryImmunity : characterItem.OuterInjuryImmunity)
		{
			return;
		}
		_injuries.Change(bodyPartType, isInnerInjury, delta);
		SetInjuries(_injuries, context);
		if (_id == DomainManager.Taiwu.GetTaiwuCharId() && delta != 0)
		{
			InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
			if (delta > 0)
			{
				instantNotificationCollection.AddInjuryIncreased(_id, bodyPartType, (sbyte)(isInnerInjury ? 1 : 0));
			}
			else
			{
				instantNotificationCollection.AddInjuryDecreased(_id, bodyPartType, (sbyte)(isInnerInjury ? 1 : 0));
			}
		}
	}

	public void ChangeInjuries(DataContext context, Injuries delta)
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		_injuries.Change(delta, characterItem.OuterInjuryImmunity, characterItem.InnerInjuryImmunity);
		SetInjuries(_injuries, context);
	}

	public DamageStepCollection CalcBaseDamageSteps()
	{
		DamageStepCollection damageStepCollection = new DamageStepCollection(GetDamageSteps());
		if (!IsTaiwu())
		{
			return damageStepCollection;
		}
		CharacterPropertyBonus taiwuPropertyPermanentBonus = DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(ECharacterPropertyReferencedType.BaseDamageStep);
		for (sbyte b = 0; b < 7; b++)
		{
			damageStepCollection.OuterDamageSteps[b] *= taiwuPropertyPermanentBonus + CalcMysteryBonusBaseDamageStepOuter(b);
			damageStepCollection.InnerDamageSteps[b] *= taiwuPropertyPermanentBonus + CalcMysteryBonusBaseDamageStepInner(b);
		}
		damageStepCollection.FatalDamageStep *= taiwuPropertyPermanentBonus + CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepFatal);
		damageStepCollection.MindDamageStep *= taiwuPropertyPermanentBonus + CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepMind);
		return damageStepCollection;
	}

	public void ChangeConsummateLevel(DataContext context, int delta)
	{
		sbyte consummateLevel = (sbyte)Math.Clamp(_consummateLevel + delta, 0, GlobalConfig.Instance.MaxConsummateLevel);
		SetConsummateLevel(consummateLevel, context);
	}

	public sbyte GetCombatSkillSlotCountWithGeneric(sbyte equipType)
	{
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			byte[] genericGridAllocation = DomainManager.Taiwu.GetGenericGridAllocation();
			byte orDefault = genericGridAllocation.GetOrDefault(equipType - 1);
			return (sbyte)(GetCombatSkillSlotCount(equipType) + orDefault);
		}
		Span<sbyte> slotCounts = stackalloc sbyte[5];
		GetCombatSkillSlotCountsWithGeneric(slotCounts);
		return slotCounts[equipType];
	}

	public int GetCombatSkillSlotCountsWithGeneric(Span<sbyte> slotCounts)
	{
		sbyte combatSkillSlotCounts = GetCombatSkillSlotCounts(slotCounts);
		return ApplyGenericCombatSkillSlotAllocations(slotCounts, combatSkillSlotCounts);
	}

	public int ApplyGenericCombatSkillSlotAllocations(Span<sbyte> slotCounts, int genericCount)
	{
		if (IsTaiwu())
		{
			byte[] genericGridAllocation = DomainManager.Taiwu.GetGenericGridAllocation();
			for (sbyte b = 1; b < 5; b++)
			{
				sbyte b2 = (sbyte)genericGridAllocation[b - 1];
				slotCounts[b] += b2;
				int genericAllocationTotalCost = CombatSkillHelper.GetGenericAllocationTotalCost(b, b2);
				genericCount -= genericAllocationTotalCost;
			}
		}
		else if (_leaderId == DomainManager.Taiwu.GetTaiwuCharId())
		{
			CharacterCombatSkillConfiguration characterCombatSkillConfiguration = DomainManager.Extra.TryGetCharacterCombatSkillConfiguration(_id);
			if (characterCombatSkillConfiguration == null)
			{
				return genericCount;
			}
			byte[] genericGridAllocation2 = characterCombatSkillConfiguration.CurrentEquipPlan.GenericGridAllocation;
			for (sbyte b3 = 1; b3 < 5; b3++)
			{
				sbyte b4 = (sbyte)genericGridAllocation2[b3 - 1];
				slotCounts[b3] += b4;
				int genericAllocationTotalCost2 = CombatSkillHelper.GetGenericAllocationTotalCost(b3, b4);
				genericCount -= genericAllocationTotalCost2;
			}
		}
		else
		{
			for (sbyte b5 = 1; b5 < 5; b5++)
			{
				sbyte b6 = (sbyte)GetCombatSkillTypeRequireGrid(b5);
				if (b6 > slotCounts[b5])
				{
					sbyte b7 = (sbyte)(b6 - slotCounts[b5]);
					int genericAllocationTotalCost3 = CombatSkillHelper.GetGenericAllocationTotalCost(b5, b7);
					if (b7 <= genericAllocationTotalCost3)
					{
						slotCounts[b5] = b6;
						genericCount -= genericAllocationTotalCost3;
					}
				}
			}
		}
		return genericCount;
	}

	public sbyte GetCombatSkillSlotCounts(Span<sbyte> slotCounts)
	{
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		return GetCombatSkillSlotCounts(slotCounts, combatSkillEquipment.Neigong);
	}

	public sbyte GetCombatSkillSlotCounts(Span<sbyte> slotCounts, ArraySegmentList<short> neigongList)
	{
		for (sbyte b = 0; b < 5; b++)
		{
			slotCounts[b] = GetCombatSkillSlotCount(b, neigongList);
		}
		return GetCombatSkillBasicSlotCount(5, neigongList);
	}

	public void GetCombatSkillExtraSlotCounts(Span<sbyte> slotCounts)
	{
		for (sbyte b = 0; b < 5; b++)
		{
			slotCounts[b] = GetCombatSkillExtraSlotCount(b);
		}
	}

	private sbyte GetCombatSkillSlotCount(sbyte equipType)
	{
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		return GetCombatSkillSlotCount(equipType, combatSkillEquipment.Neigong);
	}

	private sbyte GetCombatSkillSlotCount(sbyte equipType, ArraySegmentList<short> neigongList)
	{
		if (equipType == 0)
		{
			return GetCombatSkillSlotCountNeigong();
		}
		int combatSkillBasicSlotCount = GetCombatSkillBasicSlotCount(equipType, neigongList);
		combatSkillBasicSlotCount += GetCombatSkillExtraSlotCount(equipType);
		return (sbyte)Math.Clamp(combatSkillBasicSlotCount, 0, 99);
	}

	public sbyte GetCombatSkillSlotCountNeigong()
	{
		int num = GlobalConfig.Instance.CombatSkillInitialEquipSlotCounts[0];
		num += GetCombatSkillExtraSlotCount(0);
		return (sbyte)Math.Clamp(num, 0, 99);
	}

	private sbyte GetCombatSkillGenericSlotCount()
	{
		return GetCombatSkillBasicSlotCount(5);
	}

	private sbyte GetCombatSkillBasicSlotCount(sbyte equipType)
	{
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		return GetCombatSkillBasicSlotCount(equipType, combatSkillEquipment.Neigong);
	}

	public sbyte GetCombatSkillBasicSlotCount(sbyte equipType, ArraySegmentList<short> neigongList)
	{
		if (equipType == 0)
		{
			return GlobalConfig.Instance.CombatSkillInitialEquipSlotCounts[0];
		}
		bool flag = equipType == 5;
		int num = GlobalConfig.Instance.CombatSkillInitialEquipSlotCounts[equipType];
		sbyte b = MixedPoisonType.FromCombatSkillEquipType(equipType);
		if (b != -1)
		{
			num -= Math.Max(0, GetRealMixedPoisonTypeRelatedMarkCount(b) - 2);
		}
		if (flag && IsTaiwu())
		{
			num *= DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(ECharacterPropertyReferencedType.InnateGenericGrid);
		}
		sbyte b2 = GetCombatSkillSlotCountNeigong();
		ArraySegmentList<short>.Enumerator enumerator = neigongList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			short current = enumerator.Current;
			if (current >= 0)
			{
				sbyte combatSkillGridCost = GetCombatSkillGridCost(current);
				if (combatSkillGridCost <= b2 && GetCombatSkillCanAffectBasic(current))
				{
					b2 -= combatSkillGridCost;
					GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills((_id, current));
					num += (flag ? element_CombatSkills.GetGenericGridCount() : element_CombatSkills.GetSpecificGridCount(equipType));
				}
			}
		}
		sbyte max = (flag ? sbyte.MaxValue : CombatSkillHelper.MaxSlotCounts[equipType]);
		return (sbyte)Math.Clamp(num, 0, max);
	}

	private sbyte GetCombatSkillExtraSlotCount(sbyte equipType)
	{
		int num = 0;
		foreach (short featureId in _featureIds)
		{
			num += CharacterFeature.Instance[featureId].CombatSkillSlotBonuses[equipType];
		}
		if (IsTaiwu())
		{
			num *= DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus((ECharacterPropertyReferencedType)(156 + equipType));
		}
		sbyte[] extraCombatSkillGrids = Template.ExtraCombatSkillGrids;
		sbyte[] extraCombatSkillGrids2 = OrganizationDomain.GetOrgMemberConfig(_organizationInfo).ExtraCombatSkillGrids;
		if (CanAffectedByCombatDifficulty)
		{
			byte combatDifficulty = DomainManager.World.GetCombatDifficulty();
			CValuePercent cValuePercent = Config.CombatDifficulty.Instance[combatDifficulty].ExtraCombatSkillGrids;
			num += extraCombatSkillGrids[equipType] + extraCombatSkillGrids2[equipType] * cValuePercent;
		}
		else
		{
			num += extraCombatSkillGrids[equipType] + extraCombatSkillGrids2[equipType];
		}
		return (sbyte)Math.Clamp(num, 0, 127);
	}

	public void ResetCombatStatus(DataContext context)
	{
		ClearEatingItems(context);
		_injuries.Initialize();
		SetInjuries(_injuries, context);
		_poisoned.Initialize();
		SetPoisoned(ref _poisoned, context);
		SetDisorderOfQi(0, context);
		SetHealth(GetLeftMaxHealth(), context);
	}

	public int CalcNeiliAllocationStepCount(ECharacterPropertyReferencedType type)
	{
		NeiliAllocation neiliAllocation = GetNeiliAllocation();
		NeiliAllocation allocatedNeiliEffects = GetAllocatedNeiliEffects();
		return type.CalcNeiliAllocationStepCount(neiliAllocation, allocatedNeiliEffects);
	}

	public int CalcNeiliAllocationBonus(ECharacterPropertyReferencedType type)
	{
		sbyte neiliType = GetNeiliType();
		NeiliTypeItem config = NeiliType.Instance[neiliType];
		int mapping = config.GetMapping(type);
		if (mapping == 0)
		{
			return 0;
		}
		int num = CalcNeiliAllocationStepCount(type);
		int num2 = mapping * num;
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		foreach (short item in combatSkillEquipment)
		{
			if (item >= 0 && DomainManager.CombatSkill.TryGetElement_CombatSkills((_id, item), out var element))
			{
				num2 += element.CalcNeiliAllocationBonus(type, num);
			}
		}
		return num2;
	}

	public short GetRandomFavorability(IRandomSource random)
	{
		CharacterItem characterItem = Config.Character.Instance[_templateId];
		int randomIndex = RandomUtils.GetRandomIndex(characterItem.RandomEnemyFavorability, random);
		(short, short) tuple = RandomFavorabilityRanges[randomIndex];
		return (short)random.Next(tuple.Item1, tuple.Item2 + 1);
	}

	public sbyte CalcWeaponInnerRatio(short weaponTemplateId, sbyte expectRatio)
	{
		WeaponItem weaponItem = Config.Weapon.Instance[weaponTemplateId];
		int defaultInnerRatio = weaponItem.DefaultInnerRatio;
		int num = weaponItem.InnerRatioAdjustRange * GetInnerRatio() / 100;
		int min = Math.Max(defaultInnerRatio - num, 0);
		int max = Math.Min(defaultInnerRatio + num, 100);
		return (sbyte)Math.Clamp(expectRatio, min, max);
	}

	private int GetPureMaxNeili()
	{
		int num = ((!IsGearMate) ? GlobalConfig.Instance.CharacterInitialNeili : 0);
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (var (item, combatSkill2) in charCombatSkills)
		{
			Tester.Assert(_learnedCombatSkills.Contains(item));
			if (!combatSkill2.GetRevoked())
			{
				num += combatSkill2.GetObtainedNeili();
			}
		}
		num += _extraNeili;
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			CharacterPropertyBonus taiwuPropertyPermanentBonus = DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(ECharacterPropertyReferencedType.MaxNeili);
			num *= (CValueModify)taiwuPropertyPermanentBonus;
		}
		if (DomainManager.Extra.TryGetElement_SectZhujianGearMates(_id, out var value))
		{
			num += value.Neili;
		}
		return num;
	}

	private bool TryGetFixedSubAttributeValue(out short fixedSubAttributeValue)
	{
		bool flag = DomainManager.SpecialEffect.ModifyData(_id, -1, 17, dataValue: false);
		bool flag2 = DomainManager.SpecialEffect.ModifyData(_id, -1, 18, dataValue: false);
		bool flag3 = flag != flag2;
		if (flag3)
		{
			fixedSubAttributeValue = (short)(flag ? 1000 : 0);
		}
		else
		{
			fixedSubAttributeValue = -1;
		}
		return flag3;
	}

	private int CalcOverloadBonus(int value, IReadOnlyList<int> configBonus)
	{
		if (DomainManager.SpecialEffect.ModifyData(_id, -1, 278, dataValue: false))
		{
			return value;
		}
		int currEquipmentLoad = GetCurrEquipmentLoad();
		int maxEquipmentLoad = GetMaxEquipmentLoad();
		if (currEquipmentLoad <= maxEquipmentLoad || maxEquipmentLoad <= 0)
		{
			return value;
		}
		int index = Math.Min((currEquipmentLoad - 1) / maxEquipmentLoad - 1, configBonus.Count - 1);
		CValuePercent cValuePercent = configBonus[index];
		return value * cValuePercent;
	}

	private int CalcTreasuryGuardBonus(int value)
	{
		return value * (CValuePercent)GlobalConfig.Instance.TreasuryGuardPropertyPercent;
	}

	private bool IsFeatureMakeRelated()
	{
		for (int i = 0; i < _featureIds.Count; i++)
		{
			if (CharacterFeature.Instance[_featureIds[i]].MakeConsummateLevelRelated)
			{
				return true;
			}
		}
		return false;
	}

	private int CalcMainAttributeRelatedConsummateLevel(ushort affectedDataFieldId, sbyte mainAttributeType, int hitOrInnerType, int divisor)
	{
		bool flag = DomainManager.SpecialEffect.ModifyData(_id, -1, affectedDataFieldId, dataValue: false, mainAttributeType, hitOrInnerType);
		short maxMainAttribute = GetMaxMainAttribute(mainAttributeType);
		int num = 100 + maxMainAttribute / 2;
		int num2 = maxMainAttribute / divisor * _consummateLevel;
		if (flag)
		{
			num += num2;
		}
		if (IsFeatureMakeRelated())
		{
			num += num2;
		}
		return num;
	}

	public void AddEquippedCombatSkill(DataContext context, short skillTemplateId)
	{
		if (skillTemplateId >= 0)
		{
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[skillTemplateId];
			sbyte equipType = combatSkillItem.EquipType;
			GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(_id, skillTemplateId));
			if (element_CombatSkills.GetRevoked())
			{
				throw new Exception($"Combat skill {combatSkillItem.Name} of character {this} is revoked");
			}
			sbyte combatSkillGridCost = GetCombatSkillGridCost(skillTemplateId);
			int num = GetCombatSkillSlotCountWithGeneric(equipType) - GetCombatSkillTypeRequireGrid(equipType);
			if (num < combatSkillGridCost)
			{
				throw new Exception($"Combat skill {combatSkillItem.Name} exceed slot count: {num} available, {combatSkillGridCost} required.");
			}
		}
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		combatSkillEquipment.OfflineAddSkill(skillTemplateId);
		ApplyCombatSkillEquipmentModification(context, combatSkillEquipment);
	}

	public void RemoveEquippedCombatSkill(DataContext context, short skillTemplateId)
	{
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		if (combatSkillEquipment.OfflineRemoveSkill(skillTemplateId))
		{
			ApplyCombatSkillEquipmentModification(context, combatSkillEquipment);
		}
	}

	public void ClearCombatSkillEquipment(DataContext context)
	{
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		SetEquippedCombatSkills(_equippedCombatSkills, context);
		DomainManager.Extra.RemoveCharacterEquippedCombatSkills(context, _id);
		DomainManager.SpecialEffect.UpdateEquippedSkillEffect(context, this);
		if (IsTaiwu())
		{
			byte[] genericGridAllocation = DomainManager.Taiwu.GetGenericGridAllocation();
			Array.Fill(genericGridAllocation, (byte)0);
			DomainManager.Taiwu.SetGenericGridAllocation(context, genericGridAllocation);
		}
		else if (_leaderId == DomainManager.Taiwu.GetTaiwuCharId())
		{
			CharacterCombatSkillConfiguration characterCombatSkillConfiguration = DomainManager.Extra.TryGetCharacterCombatSkillConfiguration(_id);
			if (characterCombatSkillConfiguration != null)
			{
				Array.Fill(characterCombatSkillConfiguration.CurrentEquipPlan.GenericGridAllocation, (byte)0);
				DomainManager.Extra.SetCharacterCombatSkillConfiguration(context, _id, characterCombatSkillConfiguration);
			}
		}
	}

	public bool ClearExceededCombatSkills(DataContext context, sbyte equipType)
	{
		Span<sbyte> slotCounts = stackalloc sbyte[5];
		GetCombatSkillSlotCountsWithGeneric(slotCounts);
		return ClearExceededCombatSkills(context, equipType, slotCounts[equipType]);
	}

	public bool ClearExceededCombatSkills(DataContext context, sbyte equipType, int slotCount)
	{
		int num = GetCombatSkillTypeRequireGrid(equipType);
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		bool flag = false;
		while (num > slotCount)
		{
			short num2 = combatSkillEquipment.OfflineRemoveLastSkill(equipType);
			if (num2 < 0)
			{
				break;
			}
			num -= GetCombatSkillGridCost(num2);
			flag = true;
		}
		if (flag)
		{
			ApplyCombatSkillEquipmentModification(context, combatSkillEquipment);
		}
		return flag;
	}

	public void UpdateAllocatedGenericGrids(DataContext context)
	{
		int num = GetCombatSkillGenericSlotCount();
		CharacterCombatSkillConfiguration characterCombatSkillConfiguration = DomainManager.Extra.TryGetCharacterCombatSkillConfiguration(_id);
		bool flag = IsTaiwu();
		byte[] array = (flag ? DomainManager.Taiwu.GetGenericGridAllocation() : characterCombatSkillConfiguration?.CurrentEquipPlan.GenericGridAllocation);
		if (array == null)
		{
			return;
		}
		bool flag2 = false;
		for (int i = 0; i < array.Length; i++)
		{
			sbyte b = (sbyte)(i + 1);
			byte b2 = array[i];
			sbyte b3 = CombatSkillHelper.MaxSlotCounts[b];
			byte b4 = (byte)(b3 - GetCombatSkillBasicSlotCount(b));
			if (b2 > b4)
			{
				b2 = (array[i] = b4);
				flag2 = true;
			}
			int genericAllocationTotalCost = CombatSkillHelper.GetGenericAllocationTotalCost(b, b2);
			if (num >= genericAllocationTotalCost)
			{
				num -= genericAllocationTotalCost;
				continue;
			}
			do
			{
				b2--;
				genericAllocationTotalCost = CombatSkillHelper.GetGenericAllocationTotalCost(b, b2);
			}
			while (num < genericAllocationTotalCost && b2 > 0);
			array[i] = b2;
			num -= genericAllocationTotalCost;
			flag2 = true;
		}
		if (flag2)
		{
			if (flag)
			{
				DomainManager.Taiwu.SetGenericGridAllocation(context, array);
			}
			else
			{
				DomainManager.Extra.SetCharacterCombatSkillConfiguration(context, _id, characterCombatSkillConfiguration);
			}
		}
	}

	public void ApplyCombatSkillEquipmentModification(DataContext context, CombatSkillEquipment combatSkillEquipment)
	{
		SetEquippedCombatSkills(_equippedCombatSkills, context);
		CombatSkillPlan sourceObject = combatSkillEquipment.GetSourceObject<CombatSkillPlan>();
		if (sourceObject != null)
		{
			DomainManager.Extra.SetCharacterEquippedCombatSkills(context, _id, sourceObject);
		}
		else
		{
			DomainManager.Extra.RemoveCharacterEquippedCombatSkills(context, _id);
		}
		UpdateAllocatedGenericGrids(context);
		DomainManager.SpecialEffect.UpdateEquippedSkillEffect(context, this);
	}

	public bool IsCombatSkillEquipped(short skillTemplateId)
	{
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		return combatSkillEquipment.IsCombatSkillEquipped(skillTemplateId);
	}

	internal void CopyCombatSkillEquipmentFrom(DataContext context, Character other)
	{
		SetEquippedCombatSkills(other._equippedCombatSkills.ToArray(), context);
		if (DomainManager.Extra.TryGetCharacterEquippedCombatSkills(other._id, out var plan))
		{
			if (DomainManager.Extra.TryGetCharacterEquippedCombatSkills(_id, out var plan2))
			{
				plan2.Assign(plan);
			}
			else
			{
				plan2 = new CombatSkillPlan(plan);
			}
			DomainManager.Extra.SetCharacterEquippedCombatSkills(context, _id, plan2);
		}
		else
		{
			DomainManager.Extra.RemoveCharacterEquippedCombatSkills(context, _id);
		}
		DomainManager.SpecialEffect.UpdateEquippedSkillEffect(context, this);
	}

	public sbyte GetCombatSkillGridCost(short skillTemplateId)
	{
		sbyte b = Config.CombatSkill.Instance[skillTemplateId].GridCost;
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			b = (sbyte)DomainManager.SpecialEffect.ModifyData(_id, skillTemplateId, 211, b);
		}
		if (DomainManager.Extra.IsCombatSkillMasteredByCharacter(_id, skillTemplateId))
		{
			b--;
		}
		return Math.Max(b, 1);
	}

	public int GetCombatSkillTypeRequireGrid(sbyte combatSkillEquipType)
	{
		int num = 0;
		ArraySegmentList<short> arraySegmentList = GetCombatSkillEquipment()[combatSkillEquipType];
		ArraySegmentList<short>.Enumerator enumerator = arraySegmentList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			short current = enumerator.Current;
			if (current >= 0)
			{
				num += GetCombatSkillGridCost(current);
			}
		}
		return num;
	}

	public bool GetCombatSkillCanAffect(short skillTemplateId)
	{
		if (skillTemplateId < 0)
		{
			return false;
		}
		if (_leaderId < 0 || _leaderId != DomainManager.Taiwu.GetTaiwuCharId())
		{
			return true;
		}
		sbyte equipType = Config.CombatSkill.Instance[skillTemplateId].EquipType;
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		int num = combatSkillEquipment[equipType].IndexOf(skillTemplateId);
		if (num < 0)
		{
			return true;
		}
		if (!GetCombatSkillCanAffectBasic(skillTemplateId))
		{
			return false;
		}
		sbyte combatSkillSlotCountWithGeneric = GetCombatSkillSlotCountWithGeneric(equipType);
		int num2 = 0;
		ArraySegmentList<short> arraySegmentList = combatSkillEquipment[equipType];
		for (int i = 0; i < arraySegmentList.Count; i++)
		{
			short num3 = arraySegmentList[i];
			num2 += GetCombatSkillGridCost(num3);
			if (num3 == skillTemplateId)
			{
				return num2 <= combatSkillSlotCountWithGeneric;
			}
		}
		return false;
	}

	private bool GetCombatSkillCanAffectBasic(short skillTemplateId)
	{
		return !IsTaiwu() || DomainManager.Extra.GetConflictCombatSkill(skillTemplateId) == null;
	}

	public GameData.Domains.CombatSkill.CombatSkill LearnNewCombatSkill(DataContext context, short combatSkillTemplateId, ushort readingState)
	{
		CombatSkillKey objectId = new CombatSkillKey(_id, combatSkillTemplateId);
		if (DomainManager.CombatSkill.TryGetElement_CombatSkills(objectId, out var element))
		{
			return element;
		}
		element = DomainManager.CombatSkill.CreateCombatSkill(_id, combatSkillTemplateId, readingState);
		_learnedCombatSkills.Add(combatSkillTemplateId);
		SetLearnedCombatSkills(_learnedCombatSkills, context);
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			DomainManager.Taiwu.RegisterCombatSkill(context, element);
			DomainManager.Taiwu.AddLegacyPoint(context, 20);
		}
		return element;
	}

	private void ReadCombatSkillPage(DataContext context, GameData.Domains.CombatSkill.CombatSkill combatSkill, GameData.Domains.Item.SkillBook skillBook, byte pageId)
	{
		byte pageTypes = skillBook.GetPageTypes();
		ushort readingState = combatSkill.GetReadingState();
		if (pageId == 0)
		{
			sbyte normalPageType = SkillBookStateHelper.GetNormalPageType(pageTypes, pageId);
			byte normalPageInternalIndex = CombatSkillStateHelper.GetNormalPageInternalIndex(normalPageType, pageId);
			readingState = CombatSkillStateHelper.SetPageRead(readingState, normalPageInternalIndex);
			combatSkill.SetReadingState(readingState, context);
			DomainManager.CombatSkill.TryActivateCombatSkillBookPageWhenSetReadingState(context, _id, skillBook.GetCombatSkillTemplateId(), normalPageInternalIndex);
		}
		else
		{
			sbyte outlinePageType = SkillBookStateHelper.GetOutlinePageType(pageTypes);
			byte outlinePageInternalIndex = CombatSkillStateHelper.GetOutlinePageInternalIndex(outlinePageType);
			readingState = CombatSkillStateHelper.SetPageRead(readingState, outlinePageInternalIndex);
			combatSkill.SetReadingState(readingState, context);
			DomainManager.CombatSkill.TryActivateCombatSkillBookPageWhenSetReadingState(context, _id, skillBook.GetCombatSkillTemplateId(), outlinePageInternalIndex);
		}
	}

	public void GetLearnedCombatSkillsFromSect(List<short> result, sbyte orgTemplateId, sbyte minGrade = 0, sbyte maxGrade = 8)
	{
		result.Clear();
		foreach (short learnedCombatSkill in _learnedCombatSkills)
		{
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[learnedCombatSkill];
			if (combatSkillItem.SectId == orgTemplateId && combatSkillItem.Grade >= minGrade && combatSkillItem.Grade <= maxGrade)
			{
				result.Add(learnedCombatSkill);
			}
		}
	}

	public sbyte GetLearnedCombatSkillMaxGradeByType(sbyte combatSkillType)
	{
		sbyte b = 0;
		int i = 0;
		for (int count = _learnedCombatSkills.Count; i < count; i++)
		{
			short index = _learnedCombatSkills[i];
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[index];
			if (combatSkillItem.Type == combatSkillType && combatSkillItem.Grade > b)
			{
				b = combatSkillItem.Grade;
			}
		}
		return b;
	}

	public int GetLearnedCombatSkillTotalValue(sbyte lifeSkillType)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		int num = 0;
		foreach (var (num3, combatSkill2) in charCombatSkills)
		{
			if (combatSkill2.Template.Type == lifeSkillType)
			{
				int baseValue = ItemTemplateHelper.GetBaseValue(10, combatSkill2.Template.BookId);
				int num4 = baseValue * combatSkill2.GetReadNormalPagesCount() / 5;
				num += num4;
			}
		}
		return num;
	}

	public unsafe short GetCombatSkillAttainment(sbyte combatSkillType)
	{
		return GetCombatSkillAttainments().Items[combatSkillType];
	}

	public unsafe short GetCombatSkillQualification(sbyte combatSkillType)
	{
		return GetCombatSkillQualifications().Items[combatSkillType];
	}

	public int GetSkillBreakoutStepsMaxPower(short combatSkillTemplateId)
	{
		GameData.Domains.CombatSkill.CombatSkill element;
		if (IsTaiwu())
		{
			return DomainManager.CombatSkill.TryGetElement_CombatSkills((_id, combatSkillTemplateId), out element) ? element.GetPlateAddMaxPower() : 0;
		}
		if (IsGearMate)
		{
			GearMate gearMateById = DomainManager.Extra.GetGearMateById(_id);
			CombatSkillKey objectId = new CombatSkillKey(_id, combatSkillTemplateId);
			if (!DomainManager.CombatSkill.TryGetElement_CombatSkills(objectId, out var element2))
			{
				return 0;
			}
			if (!CombatSkillStateHelper.IsBrokenOut(element2.GetActivationState()))
			{
				return 0;
			}
			if (gearMateById.SkillBreakMaxPowerDict.TryGetValue(combatSkillTemplateId, out var value))
			{
				return value;
			}
		}
		CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[combatSkillTemplateId];
		int skillBreakoutStepsPercentage = GetSkillBreakoutStepsPercentage(combatSkillTemplateId);
		return combatSkillItem.SkillBreakPlate.TotalMaxPower * skillBreakoutStepsPercentage / 100;
	}

	public int GetSkillBreakoutStepsPercentage(short combatSkillTemplateId)
	{
		sbyte skillBreakoutAvailableStepsCount = GetSkillBreakoutAvailableStepsCount(combatSkillTemplateId);
		return skillBreakoutAvailableStepsCount * 100 / GlobalConfig.Instance.BreakoutBaseAvailableStepsCount;
	}

	public sbyte GetSkillBreakoutAvailableStepsCount(short combatSkillTemplateId, CombatSkillBreakAvailableStepsDisplayData displayData = null, bool applyCommandBonus = true)
	{
		if (_creatingType != 1)
		{
			sbyte breakoutSpecialNpcStepsCount = GlobalConfig.Instance.BreakoutSpecialNpcStepsCount;
			if (displayData != null)
			{
				displayData.BaseAvailableSteps = breakoutSpecialNpcStepsCount;
				displayData.BaseBaseAvailableSteps = breakoutSpecialNpcStepsCount;
			}
			return breakoutSpecialNpcStepsCount;
		}
		CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[combatSkillTemplateId];
		SkillGradeDataItem skillGradeDataItem = SkillGradeData.Instance[combatSkillItem.Grade];
		bool flag = IsTaiwu();
		short practiceQualificationRequirement = skillGradeDataItem.PracticeQualificationRequirement;
		short num = GetCombatSkillQualification(combatSkillItem.Type);
		if (flag)
		{
			num = DomainManager.Taiwu.GetQualificationWithSectApprovalBonus(combatSkillItem.SectId, num, practiceQualificationRequirement);
		}
		int num2 = ((num >= practiceQualificationRequirement) ? GlobalConfig.Instance.BreakoutBaseAvailableStepsCount : ((num >= practiceQualificationRequirement / 2) ? Math.Min(15 * num / Math.Max((short)1, practiceQualificationRequirement), 15) : Math.Min(10 * num / Math.Max((short)1, practiceQualificationRequirement), 10)));
		if (IsTaiwu())
		{
			ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(119 + combatSkillItem.Type);
			num2 *= DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(propertyType);
		}
		if (displayData != null)
		{
			displayData.BaseBaseAvailableSteps = (sbyte)num2;
		}
		Location validLocation = GetValidLocation();
		if (_creatingType == 1)
		{
			sbyte b = (sbyte)DomainManager.Building.GetBuildingBlockEffect(validLocation, EBuildingScaleEffect.BreakOutSteps);
			num2 += b;
			if (displayData != null)
			{
				displayData.BuildingBonus = b;
			}
		}
		sbyte effectiveConsummateLevel = GetEffectiveConsummateLevel();
		sbyte b2 = (sbyte)ConsummateLevel.Instance[effectiveConsummateLevel].AddBreakStepCount;
		num2 += b2;
		if (displayData != null)
		{
			displayData.ConsummateLevelBonus = b2;
		}
		if (!flag)
		{
			sbyte b3 = (sbyte)(GetInteractionGrade() - 3);
			num2 += b3;
			if (displayData != null)
			{
				displayData.InteractionGradeBonus = b3;
			}
		}
		else if (combatSkillItem.SectId != 0)
		{
			short settlementIdByOrgTemplateId = DomainManager.Organization.GetSettlementIdByOrgTemplateId(combatSkillItem.SectId);
			Sect element_Sects = DomainManager.Organization.GetElement_Sects(settlementIdByOrgTemplateId);
			short num3 = element_Sects.CalcApprovingRate();
			if (num3 >= 700)
			{
				num2 += 3;
				if (displayData != null)
				{
					displayData.OrganizationBonus = 3;
				}
			}
		}
		if (applyCommandBonus && DomainManager.Taiwu.TryGetElement_NextBreakoutStepBaseBonus(new CombatSkillKey(_id, -1), out var value))
		{
			num2 += value;
		}
		sbyte b4 = (sbyte)Math.Clamp(num2, GlobalConfig.Instance.BreakoutMinAvailableStepsCount, GlobalConfig.Instance.BreakoutMaxAvailableStepsCount);
		if (displayData != null)
		{
			displayData.BaseAvailableSteps = b4;
		}
		return b4;
	}

	public unsafe int GetPropertyValue(ECharacterPropertyReferencedType type)
	{
		switch (type)
		{
		case ECharacterPropertyReferencedType.Strength:
		case ECharacterPropertyReferencedType.Dexterity:
		case ECharacterPropertyReferencedType.Concentration:
		case ECharacterPropertyReferencedType.Vitality:
		case ECharacterPropertyReferencedType.Energy:
		case ECharacterPropertyReferencedType.Intelligence:
		{
			MainAttributes maxMainAttributes = GetMaxMainAttributes();
			int num4 = (int)(0 + type - 0);
			return maxMainAttributes.Items[num4];
		}
		case ECharacterPropertyReferencedType.AttainmentMusic:
		case ECharacterPropertyReferencedType.AttainmentChess:
		case ECharacterPropertyReferencedType.AttainmentPoem:
		case ECharacterPropertyReferencedType.AttainmentPainting:
		case ECharacterPropertyReferencedType.AttainmentMath:
		case ECharacterPropertyReferencedType.AttainmentAppraisal:
		case ECharacterPropertyReferencedType.AttainmentForging:
		case ECharacterPropertyReferencedType.AttainmentWoodworking:
		case ECharacterPropertyReferencedType.AttainmentMedicine:
		case ECharacterPropertyReferencedType.AttainmentToxicology:
		case ECharacterPropertyReferencedType.AttainmentWeaving:
		case ECharacterPropertyReferencedType.AttainmentJade:
		case ECharacterPropertyReferencedType.AttainmentTaoism:
		case ECharacterPropertyReferencedType.AttainmentBuddhism:
		case ECharacterPropertyReferencedType.AttainmentCooking:
		case ECharacterPropertyReferencedType.AttainmentEclectic:
		{
			ref LifeSkillShorts lifeSkillAttainments = ref GetLifeSkillAttainments();
			int num3 = (int)(0 + type - 50);
			return lifeSkillAttainments.Items[num3];
		}
		case ECharacterPropertyReferencedType.AttainmentNeigong:
		case ECharacterPropertyReferencedType.AttainmentPosing:
		case ECharacterPropertyReferencedType.AttainmentStunt:
		case ECharacterPropertyReferencedType.AttainmentFistAndPalm:
		case ECharacterPropertyReferencedType.AttainmentFinger:
		case ECharacterPropertyReferencedType.AttainmentLeg:
		case ECharacterPropertyReferencedType.AttainmentThrow:
		case ECharacterPropertyReferencedType.AttainmentSword:
		case ECharacterPropertyReferencedType.AttainmentBlade:
		case ECharacterPropertyReferencedType.AttainmentPolearm:
		case ECharacterPropertyReferencedType.AttainmentSpecial:
		case ECharacterPropertyReferencedType.AttainmentWhip:
		case ECharacterPropertyReferencedType.AttainmentControllableShot:
		case ECharacterPropertyReferencedType.AttainmentCombatMusic:
		{
			ref CombatSkillShorts combatSkillAttainments = ref GetCombatSkillAttainments();
			int num2 = (int)(0 + type - 80);
			return combatSkillAttainments.Items[num2];
		}
		case ECharacterPropertyReferencedType.PersonalityCalm:
		case ECharacterPropertyReferencedType.PersonalityClever:
		case ECharacterPropertyReferencedType.PersonalityEnthusiastic:
		case ECharacterPropertyReferencedType.PersonalityBrave:
		case ECharacterPropertyReferencedType.PersonalityFirm:
		case ECharacterPropertyReferencedType.PersonalityLucky:
		case ECharacterPropertyReferencedType.PersonalityPerceptive:
		{
			Personalities personalities = GetPersonalities();
			int num = (int)(0 + type - 94);
			return personalities.Items[num];
		}
		case ECharacterPropertyReferencedType.AttainmentDivinePower:
			return DomainManager.Character.GetCharacterDivinePower(_id);
		case ECharacterPropertyReferencedType.AttainmentGhostTechnique:
			return DomainManager.Character.GetCharacterGhostTechnique(_id);
		default:
			throw new Exception($"Cannot get value of character property type {type}");
		}
	}

	public unsafe void ModifyBasePropertyValue(DataContext context, ECharacterPropertyReferencedType type, int delta)
	{
		switch (type)
		{
		case ECharacterPropertyReferencedType.Strength:
		case ECharacterPropertyReferencedType.Dexterity:
		case ECharacterPropertyReferencedType.Concentration:
		case ECharacterPropertyReferencedType.Vitality:
		case ECharacterPropertyReferencedType.Energy:
		case ECharacterPropertyReferencedType.Intelligence:
		{
			int num3 = (int)(0 + type - 0);
			int num4 = _baseMainAttributes.Items[num3] + delta;
			if (num4 < 0)
			{
				num4 = 0;
			}
			_baseMainAttributes.Items[num3] = (short)num4;
			SetBaseMainAttributes(_baseMainAttributes, context);
			break;
		}
		case ECharacterPropertyReferencedType.QualificationMusic:
		case ECharacterPropertyReferencedType.QualificationChess:
		case ECharacterPropertyReferencedType.QualificationPoem:
		case ECharacterPropertyReferencedType.QualificationPainting:
		case ECharacterPropertyReferencedType.QualificationMath:
		case ECharacterPropertyReferencedType.QualificationAppraisal:
		case ECharacterPropertyReferencedType.QualificationForging:
		case ECharacterPropertyReferencedType.QualificationWoodworking:
		case ECharacterPropertyReferencedType.QualificationMedicine:
		case ECharacterPropertyReferencedType.QualificationToxicology:
		case ECharacterPropertyReferencedType.QualificationWeaving:
		case ECharacterPropertyReferencedType.QualificationJade:
		case ECharacterPropertyReferencedType.QualificationTaoism:
		case ECharacterPropertyReferencedType.QualificationBuddhism:
		case ECharacterPropertyReferencedType.QualificationCooking:
		case ECharacterPropertyReferencedType.QualificationEclectic:
		{
			int num5 = (int)(0 + type - 34);
			int num6 = _baseLifeSkillQualifications.Items[num5] + delta;
			if (num6 < 0)
			{
				num6 = 0;
			}
			_baseLifeSkillQualifications.Items[num5] = (short)num6;
			SetBaseLifeSkillQualifications(ref _baseLifeSkillQualifications, context);
			break;
		}
		case ECharacterPropertyReferencedType.QualificationNeigong:
		case ECharacterPropertyReferencedType.QualificationPosing:
		case ECharacterPropertyReferencedType.QualificationStunt:
		case ECharacterPropertyReferencedType.QualificationFistAndPalm:
		case ECharacterPropertyReferencedType.QualificationFinger:
		case ECharacterPropertyReferencedType.QualificationLeg:
		case ECharacterPropertyReferencedType.QualificationThrow:
		case ECharacterPropertyReferencedType.QualificationSword:
		case ECharacterPropertyReferencedType.QualificationBlade:
		case ECharacterPropertyReferencedType.QualificationPolearm:
		case ECharacterPropertyReferencedType.QualificationSpecial:
		case ECharacterPropertyReferencedType.QualificationWhip:
		case ECharacterPropertyReferencedType.QualificationControllableShot:
		case ECharacterPropertyReferencedType.QualificationCombatMusic:
		{
			int num = (int)(0 + type - 66);
			int num2 = _baseCombatSkillQualifications.Items[num] + delta;
			if (num2 < 0)
			{
				num2 = 0;
			}
			_baseCombatSkillQualifications.Items[num] = (short)num2;
			SetBaseCombatSkillQualifications(ref _baseCombatSkillQualifications, context);
			break;
		}
		default:
			throw new Exception($"Cannot get value of character property type {type}");
		}
	}

	public static bool IsCharacterIdValid(int charId)
	{
		return charId >= 0;
	}

	public static bool IsOppositeGender(Character characterA, Character characterB)
	{
		return characterA._transgender || characterB.CheckGenderMeetsRequirement(Gender.Flip(characterA._gender));
	}

	public int GetAdjustedResourceSatisfyingThreshold(sbyte resourceType)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		return orgMemberConfig.GetAdjustedResourceSatisfyingThreshold(resourceType);
	}

	public int GetAdjustedResourceSatisfyingAmount(sbyte resourceType)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		return orgMemberConfig.GetAdjustedResourceSatisfyingAmount(resourceType);
	}

	public bool IdentifyCanCraftItem(sbyte itemType, short itemTemplateId)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		return orgMemberConfig.CanCraftItem(itemType, itemTemplateId);
	}

	public int GetExpPerMonth()
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		int num = orgMemberConfig.ExpPerMonth;
		if (_organizationInfo.SettlementId >= 0 && OrganizationDomain.IsSect(_organizationInfo.OrgTemplateId))
		{
			Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
			num = num * settlement.GetMemberSelfImproveSpeedFactor() / 100;
		}
		return num;
	}

	public int GetContributionPerMonth()
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		int num = orgMemberConfig.ContributionPerMonth;
		if (_organizationInfo.SettlementId >= 0 && OrganizationDomain.IsSect(_organizationInfo.OrgTemplateId))
		{
			Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
			num = num * settlement.GetMemberSelfImproveSpeedFactor() / 100;
		}
		return num;
	}

	public int GetTotalTreasuryContribution()
	{
		if (_organizationInfo.SettlementId < 0)
		{
			return 0;
		}
		SettlementTreasury treasury = DomainManager.Organization.GetTreasury(_organizationInfo);
		return treasury.GetMemberContribution(this);
	}

	public bool OrgAndMonkTypeAllowMarriage()
	{
		return _monkType == 0 && OrganizationDomain.GetOrgMemberConfig(_organizationInfo).ChildGrade >= 0;
	}

	public sbyte GetLegendaryBookOwnerState()
	{
		if (DomainManager.LegendaryBook.IsLegendaryBookConsumed(_id))
		{
			return 3;
		}
		if (DomainManager.LegendaryBook.GetCharOwnedBookTypes(_id) == null)
		{
			return -1;
		}
		if (_featureIds.Contains(214))
		{
			return 1;
		}
		if (_featureIds.Contains(215))
		{
			return 2;
		}
		return 0;
	}

	public bool IsOwningBook()
	{
		return GetLegendaryBookOwnerState() >= 0;
	}

	public bool IsEscapeCertainly()
	{
		return IsCompletelyInfected() || IsOwningBook();
	}

	public bool IsCreatedWithFixedTemplate()
	{
		return CreatingType.IsFixedPresetType(_creatingType);
	}

	public int GetSrcCharId()
	{
		return _srcCharId;
	}

	public sbyte GetAgeGroup()
	{
		return AgeGroup.GetAgeGroup(_currAge);
	}

	public EMarriageAgeGroup GetMarriageAgeGroup()
	{
		return MarriageAgeGroupHelper.GetMarriageAgeGroup(_currAge);
	}

	public bool CheckGenderMeetsRequirement(sbyte requiredGender)
	{
		return _gender == requiredGender || _transgender;
	}

	public bool CheckSexualOrientationMeetsRequirement(sbyte sexualOrientation)
	{
		return sexualOrientation == -1 || (sexualOrientation == 1 && _bisexual) || (sexualOrientation == 0 && !_bisexual);
	}

	public sbyte GetDisplayingGender()
	{
		return _transgender ? Gender.Flip(_gender) : _gender;
	}

	public sbyte GetInteractionGrade(bool targetIsTaiwu = false)
	{
		if (DomainManager.Taiwu.GetTaiwuCharId() == _id)
		{
			return MathUtils.Clamp(DomainManager.World.GetXiangshuLevel(), (sbyte)0, (sbyte)8);
		}
		return _organizationInfo.GetGrade(targetIsTaiwu);
	}

	public sbyte GetInteractionGrade(Character targetChar)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		return (taiwuCharId == _id) ? MathUtils.Clamp(DomainManager.World.GetXiangshuLevel(), (sbyte)0, (sbyte)8) : _organizationInfo.GetGrade(targetChar != null && targetChar.GetId() == taiwuCharId);
	}

	public bool IsInTaiwuGroup()
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		return _id == taiwuCharId || _leaderId == taiwuCharId;
	}

	public bool IsTaiwu()
	{
		return _id == DomainManager.Taiwu.GetTaiwuCharId();
	}

	public bool IsInteractableAsIntelligentCharacter()
	{
		return CharacterMatcher.DefValue.CanInteractAsIntelligentCharacter.Match(this);
	}

	public bool IsNaturalDeathForbidden()
	{
		if (_creatingType != 1)
		{
			return true;
		}
		if (DomainManager.Character.IsTemporaryIntelligentCharacter(_id))
		{
			return true;
		}
		if (_featureIds.Contains(680))
		{
			return true;
		}
		if (Template.CreatingType == 0 && _location.AreaId == 137)
		{
			return true;
		}
		return false;
	}

	public bool IsTreasuryGuard()
	{
		return GetGroupFeature(691) >= 0;
	}

	public void TryRetireTreasuryGuard(DataContext context)
	{
		if (IsTreasuryGuard() && _organizationInfo.OrgTemplateId >= 0 && OrganizationDomain.IsSect(_organizationInfo.OrgTemplateId) && DomainManager.Organization.TryGetElement_Sects(_organizationInfo.SettlementId, out var element))
		{
			SettlementLayeredTreasuries treasuries = element.Treasuries;
			if (treasuries.TryRemoveGuard(_id, out var _))
			{
				RemoveFeatureGroup(context, 691);
				element.ForceUpdateTreasuryGuards(context);
			}
		}
	}

	public bool NeedToAvoidCombat(CombatType combatType)
	{
		int defeatMarksCountOutOfCombat = CombatDomain.GetDefeatMarksCountOutOfCombat(this);
		return defeatMarksCountOutOfCombat >= AiHelper.CombatRelatedConstants.AvoidCombatDefeatMarkCount[(int)combatType];
	}

	public bool ReachFallenInCombat(CombatType combatType)
	{
		int defeatMarksCountOutOfCombat = CombatDomain.GetDefeatMarksCountOutOfCombat(this);
		return defeatMarksCountOutOfCombat >= GlobalConfig.NeedDefeatMarkCount[(int)combatType];
	}

	public unsafe int GetPoisonResist(sbyte poisonType)
	{
		return GetPoisonResists().Items[poisonType];
	}

	public bool HasPoisonImmunity(sbyte poisonType)
	{
		return Config.Character.Instance[_templateId].PoisonImmunities[poisonType] || GetPoisonResist(poisonType) >= 1000 || DomainManager.Extra.HasPoisonImmunity(_id, poisonType);
	}

	public bool HasInnatePoisonImmunity(sbyte poisonType)
	{
		return Config.Character.Instance[_templateId].PoisonImmunities[poisonType] || DomainManager.Extra.HasPoisonImmunity(_id, poisonType);
	}

	public bool HasAcquiredPoisonImmunity(sbyte poisonType)
	{
		return GetPoisonResist(poisonType) >= 1000;
	}

	public unsafe int GetPoisonMarkCount()
	{
		int num = 0;
		CharacterItem characterCfg = Config.Character.Instance[_templateId];
		byte poisonImmunities = DomainManager.Extra.GetPoisonImmunities(_id);
		ref PoisonInts poisonResists = ref GetPoisonResists();
		for (sbyte b = 0; b < 6; b++)
		{
			if (!SharedMethods.HasPoisonImmunity(b, characterCfg, ref poisonResists, poisonImmunities))
			{
				num += PoisonsAndLevels.CalcPoisonedLevel(_poisoned.Items[b]);
			}
		}
		return num;
	}

	public sbyte GetRandomInjuredBodyPartToHeal(IRandomSource random, bool isInnerInjury, sbyte maxVal)
	{
		List<sbyte> list = ObjectPool<List<sbyte>>.Instance.Get();
		list.Clear();
		for (sbyte b = 0; b < 7; b++)
		{
			var (b2, b3) = _injuries.Get(b);
			if (isInnerInjury)
			{
				if (b3 > 0 && b3 <= maxVal)
				{
					list.Add(b);
				}
			}
			else if (b2 > 0 && b2 <= maxVal)
			{
				list.Add(b);
			}
		}
		int num = ((list.Count > 0) ? list.GetRandom(random) : (-1));
		ObjectPool<List<sbyte>>.Instance.Return(list);
		return (sbyte)num;
	}

	public unsafe sbyte GetRandomPoisonTypeToDetox(IRandomSource random, int maxLevel)
	{
		List<sbyte> list = ObjectPool<List<sbyte>>.Instance.Get();
		list.Clear();
		for (sbyte b = 0; b < 6; b++)
		{
			int poisoned = _poisoned.Items[b];
			sbyte b2 = PoisonsAndLevels.CalcPoisonedLevel(poisoned);
			if (_poisoned.Items[b] > 0 && b2 <= maxLevel)
			{
				list.Add(b);
			}
		}
		int num = ((list.Count > 0) ? list.GetRandom(random) : (-1));
		ObjectPool<List<sbyte>>.Instance.Return(list);
		return (sbyte)num;
	}

	public unsafe void TakeRandomDamage(DataContext context, int damage)
	{
		IRandomSource random = context.Random;
		Span<sbyte> span = stackalloc sbyte[14];
		SpanList<sbyte> spanList = span;
		spanList.Clear();
		for (sbyte b = 0; b < 14; b++)
		{
			if (_injuries.Items[b] < 6)
			{
				spanList.Add(b);
			}
		}
		for (int i = 0; i < damage; i++)
		{
			if (spanList.Count == 0)
			{
				break;
			}
			int index = random.Next(spanList.Count);
			sbyte b2 = spanList[index];
			ref sbyte reference = ref _injuries.Items[b2];
			reference++;
			if (_injuries.Items[b2] >= 6)
			{
				spanList.RemoveAt(index);
			}
		}
		SetInjuries(_injuries, context);
	}

	public unsafe void TakeDamageRandomParts(DataContext context, int damage, bool innerInjury)
	{
		IRandomSource random = context.Random;
		Span<sbyte> span = stackalloc sbyte[14];
		SpanList<sbyte> spanList = span;
		spanList.Clear();
		for (sbyte b = 0; b < 14; b++)
		{
			if (_injuries.Items[b] < 6)
			{
				spanList.Add(b);
			}
		}
		for (int i = 0; i < damage; i++)
		{
			if (spanList.Count == 0)
			{
				break;
			}
			int num = random.Next(spanList.Count / 2);
			num = num * 2 + (innerInjury ? 1 : 0);
			sbyte b2 = spanList[num];
			ref sbyte reference = ref _injuries.Items[b2];
			reference++;
			if (_injuries.Items[b2] >= 6)
			{
				spanList.RemoveAt(num);
			}
		}
		SetInjuries(_injuries, context);
	}

	public void ReduceRandomDamage(DataContext context, int reduceCount)
	{
		List<sbyte> list = ObjectPool<List<sbyte>>.Instance.Get();
		List<sbyte> list2 = ObjectPool<List<sbyte>>.Instance.Get();
		for (int i = 0; i < reduceCount; i++)
		{
			list.Clear();
			list2.Clear();
			CRandom.GenerateValueInjuryPool(_injuries, list2, list);
			if (list.Count == 0 && list2.Count == 0)
			{
				break;
			}
			bool flag = context.Random.RandomIsInner(list2.Count > 0, list.Count > 0);
			List<sbyte> list3 = (flag ? list2 : list);
			sbyte random = list3.GetRandom(context.Random);
			_injuries.Change(random, flag, -1);
		}
		ObjectPool<List<sbyte>>.Instance.Return(list);
		ObjectPool<List<sbyte>>.Instance.Return(list2);
		SetInjuries(_injuries, context);
	}

	public void TakeRandomDamage(DataContext context, int damage, bool isInnerInjury)
	{
		IRandomSource random = context.Random;
		Span<sbyte> span = stackalloc sbyte[7];
		SpanList<sbyte> spanList = span;
		spanList.Clear();
		for (sbyte b = 0; b < 7; b++)
		{
			if (_injuries.Get(b, isInnerInjury) < 6)
			{
				spanList.Add(b);
			}
		}
		for (int i = 0; i < damage; i++)
		{
			if (spanList.Count == 0)
			{
				break;
			}
			int index = random.Next(spanList.Count);
			sbyte bodyPartType = spanList[index];
			_injuries.Change(bodyPartType, isInnerInjury, 1);
			if (_injuries.Get(bodyPartType, isInnerInjury) >= 6)
			{
				spanList.RemoveAt(index);
			}
		}
		SetInjuries(_injuries, context);
	}

	public int GetBirthDate()
	{
		return CharacterDomain.CalcBirthDate(_actualAge, _birthMonth);
	}

	public short GetLeftMaxHealth()
	{
		if (_srcCharId >= 0)
		{
			return GetMaxHealth();
		}
		int num = ((!IsCompletelyInfected()) ? CharacterDomain.GetLivedMonths(_currAge, _birthMonth) : (_currAge * 12));
		return (short)Math.Clamp(0, GetMaxHealth() - num, 32767);
	}

	public EHealthType GetHealthType()
	{
		return HealthTypeHelper.CalcType(_featureIds, _health, GetLeftMaxHealth());
	}

	public static bool GetMakeLoveRole(IRandomSource random, ref Character father, ref Character mother)
	{
		bool flag = father.GetFeatureIds().Contains(170);
		bool flag2 = mother.GetFeatureIds().Contains(170);
		if (!flag && !flag2 && father.GetGender() == mother.GetGender())
		{
			return false;
		}
		if (1 == 0)
		{
		}
		bool flag3 = ((!flag) ? (father.GetGender() == 0) : ((!flag2) ? (mother.GetGender() != 0) : random.CheckPercentProb(50)));
		if (1 == 0)
		{
		}
		if (flag3)
		{
			Character character = mother;
			Character character2 = father;
			father = character;
			mother = character2;
		}
		return true;
	}

	public static bool CheckMakeLoveRole(Character father, Character mother)
	{
		return (father.GetGender() == 1 || father.GetFeatureIds().Contains(170)) && (mother.GetGender() == 0 || mother.GetFeatureIds().Contains(170));
	}

	public void MakeLove(DataContext context, Character targetChar, bool isRape)
	{
		Character father = this;
		Character mother = targetChar;
		GetMakeLoveRole(context.Random, ref father, ref mother);
		bool flag = OfflineMakeLove(context.Random, father, mother, isRape);
		father.SetFeatureIds(father._featureIds, context);
		mother.SetFeatureIds(mother._featureIds, context);
		PeriAdvanceMonthFixedActionModification.MakeLoveState makeLoveState = (isRape ? PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeSucceed : ((!DomainManager.Character.HasRelation(father.GetId(), mother.GetId(), 1024)) ? PeriAdvanceMonthFixedActionModification.MakeLoveState.Illegal : PeriAdvanceMonthFixedActionModification.MakeLoveState.Legal));
		Events.RaiseMakeLove(context, father, mother, (sbyte)makeLoveState);
		if (flag)
		{
			DomainManager.Character.CreatePregnantState(context, mother, father, isRape);
		}
	}

	public short CalcChangedHealth(short health, int delta)
	{
		short leftMaxHealth = GetLeftMaxHealth();
		delta = CalcHealthDelta(delta);
		return (short)((leftMaxHealth >= 0) ? ((short)Math.Clamp(health + delta, 0, leftMaxHealth)) : 0);
	}

	public void ChangeHealth(DataContext context, int delta)
	{
		_health = CalcChangedHealth(_health, delta);
		SetHealth(_health, context);
		if (IsTaiwu() && delta < 0)
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 331);
		}
	}

	public void ChangeBaseMaxHealth(DataContext context, int delta, bool autoAdjustHealth = true)
	{
		short leftMaxHealth = GetLeftMaxHealth();
		short baseMaxHealth = (short)Math.Clamp(_baseMaxHealth + delta, 0, 32767);
		SetBaseMaxHealth(baseMaxHealth, context);
		if (autoAdjustHealth)
		{
			short leftMaxHealth2 = GetLeftMaxHealth();
			if (leftMaxHealth2 != leftMaxHealth)
			{
				ChangeHealth(context, leftMaxHealth2 - leftMaxHealth);
			}
		}
	}

	public void ChangeCurrAge(DataContext context, int delta)
	{
		sbyte ageGroup = GetAgeGroup();
		short currAge = _currAge;
		short num = (short)Math.Clamp(_currAge + delta, 0, 2730);
		SetCurrAge(num, context);
		Events.RaiseCharacterAgeChanged(context, this, currAge, num);
		sbyte ageGroup2 = GetAgeGroup();
		if (ageGroup != ageGroup2)
		{
			ReAdjustClothingByAge(context);
		}
	}

	public void ReAdjustClothingByAge(DataContext context)
	{
		sbyte ageGroup = GetAgeGroup();
		short templateId = _equipment[4].TemplateId;
		if (templateId >= 0)
		{
			ClothingItem clothingItem = Config.Clothing.Instance[templateId];
			if (clothingItem.AgeGroup == ageGroup)
			{
				return;
			}
			if (clothingItem.Detachable)
			{
				ChangeEquipment(context, 4, -1, ItemKey.Invalid);
			}
		}
		if (1 == 0)
		{
		}
		short num = ageGroup switch
		{
			0 => 64, 
			1 => 65, 
			_ => OrganizationDomain.GetRandomOrgMemberClothing(context.Random, OrganizationDomain.GetOrgMemberConfig(_organizationInfo)), 
		};
		if (1 == 0)
		{
		}
		short newClothingTemplateId = num;
		ForceReplaceClothing(context, newClothingTemplateId);
	}

	public int CalcHealthDeltaAfterSpecialEffect(DataContext context, int delta)
	{
		int num = 100 + DomainManager.SpecialEffect.GetModifyValue(_id, 54, EDataModifyType.AddPercent);
		delta = delta * num / 100;
		return delta;
	}

	public int CalcHealthDelta(int delta)
	{
		if (delta > 0)
		{
			int num = 100;
			foreach (short featureId in _featureIds)
			{
				num += CharacterFeature.Instance[featureId].HealthRecovery;
			}
			delta = delta * num / 100;
		}
		else if (delta < 0)
		{
			int num2 = 100 + DomainManager.SpecialEffect.GetModifyValue(_id, 54, EDataModifyType.AddPercent);
			num2 -= DomainManager.Building.GetBuildingBlockEffect(_location, EBuildingScaleEffect.HealthDecreaseReduction);
			if (num2 < 0)
			{
				num2 = 0;
			}
			delta = delta * num2 / 100;
		}
		return delta;
	}

	public void AdjustLifespan(DataContext context)
	{
		int characterLifeSpanFactor = DomainManager.World.GetCharacterLifeSpanFactor();
		int num = 36 * characterLifeSpanFactor / 100;
		for (int num2 = CharacterDomain.GetLivedMonths(_actualAge, _birthMonth) + num - GetMaxHealth(); num2 > 0; num2 = CharacterDomain.GetLivedMonths(_actualAge, _birthMonth) + num - GetMaxHealth())
		{
			int maxValue = 84 * characterLifeSpanFactor / 100;
			int num3 = _baseMaxHealth + num2 + context.Random.Next(maxValue);
			if (num3 > 32767)
			{
				SetBaseMaxHealth(short.MaxValue, context);
				break;
			}
			SetBaseMaxHealth((short)num3, context);
		}
		short leftMaxHealth = GetLeftMaxHealth();
		if (leftMaxHealth < 0)
		{
			throw new Exception($"Character {_id}: left max health must equal or greater than zero");
		}
		_health = Math.Clamp(_health, (short)0, leftMaxHealth);
		SetHealth(_health, context);
	}

	public void GetTitles(List<short> titleIds)
	{
		switch (GetXiangshuType())
		{
		case 1:
			titleIds.Add(0);
			break;
		case 2:
			titleIds.Add(1);
			break;
		case 3:
			titleIds.Add(2);
			break;
		}
		List<sbyte> charOwnedBookTypes = DomainManager.LegendaryBook.GetCharOwnedBookTypes(_id);
		if (charOwnedBookTypes != null)
		{
			int i = 0;
			for (int count = charOwnedBookTypes.Count; i < count; i++)
			{
				sbyte b = charOwnedBookTypes[i];
				short item = (short)(3 + b);
				titleIds.Add(item);
			}
		}
		DomainManager.Character.FillCharacterExtraTitles(_id, titleIds);
	}

	public bool HasTitle(short templateId)
	{
		switch (templateId)
		{
		case 0:
			return GetXiangshuType() == 1;
		case 1:
			return GetXiangshuType() == 2;
		case 2:
			return GetXiangshuType() == 3;
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
			return DomainManager.LegendaryBook.GetCharOwnedBookTypes(_id)?.Contains((sbyte)(templateId - 3)) ?? false;
		default:
			return DomainManager.Character.GetExtraTitleExpireDate(_id, templateId) >= 0;
		}
	}

	public unsafe void ChangeBaseMainAttributes(DataContext context, MainAttributes delta)
	{
		for (int i = 0; i < 6; i++)
		{
			int num = _baseMainAttributes.Items[i] + delta.Items[i];
			if (num < 0)
			{
				num = 0;
			}
			_baseMainAttributes.Items[i] = (short)num;
		}
		SetBaseMainAttributes(_baseMainAttributes, context);
	}

	public void ChangeBaseMainAttribute(DataContext context, sbyte mainAttributeType, short delta)
	{
		Tester.Assert(mainAttributeType >= 0 && mainAttributeType < 6);
		_baseMainAttributes[mainAttributeType] = (short)Math.Clamp(_baseMainAttributes[mainAttributeType] + delta, 0, GlobalConfig.Instance.MaxValueOfMaxMainAttributes);
		SetBaseMainAttributes(_baseMainAttributes, context);
	}

	public unsafe sbyte GetPersonality(sbyte personalityType)
	{
		Personalities personalities = GetPersonalities();
		return personalities.Items[personalityType];
	}

	public unsafe short GetMaxMainAttribute(sbyte mainAttributeType)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		return maxMainAttributes.Items[mainAttributeType];
	}

	public unsafe short GetCurrMainAttribute(sbyte mainAttributeType)
	{
		MainAttributes currMainAttributes = GetCurrMainAttributes();
		return currMainAttributes.Items[mainAttributeType];
	}

	public void ChangeCurrMainAttribute(DataContext context, sbyte mainAttributeType, int delta)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		_currMainAttributes[mainAttributeType] = (short)Math.Clamp(_currMainAttributes[mainAttributeType] + delta, 0, maxMainAttributes[mainAttributeType]);
		SetCurrMainAttributes(_currMainAttributes, context);
		if (IsTaiwu() && delta < 0)
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 265);
		}
	}

	public unsafe void ChangeCurrMainAttributes(DataContext context, MainAttributes delta)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		for (sbyte b = 0; b < 6; b++)
		{
			_currMainAttributes.Items[b] = (short)Math.Clamp(_currMainAttributes.Items[b] + delta.Items[b], 0, maxMainAttributes.Items[b]);
		}
		SetCurrMainAttributes(_currMainAttributes, context);
	}

	public unsafe void ChangeBaseLifeSkillQualifications(DataContext context, ref LifeSkillShorts delta)
	{
		for (int i = 0; i < 16; i++)
		{
			int num = _baseLifeSkillQualifications.Items[i] + delta.Items[i];
			if (num < 0)
			{
				num = 0;
			}
			_baseLifeSkillQualifications.Items[i] = (short)num;
		}
		SetBaseLifeSkillQualifications(ref _baseLifeSkillQualifications, context);
	}

	public unsafe void ChangeBaseLifeSkillQualification(DataContext context, sbyte skillType, int delta)
	{
		Tester.Assert(skillType >= 0 && skillType < 16);
		_baseLifeSkillQualifications.Items[skillType] = (short)Math.Clamp(_baseLifeSkillQualifications.Items[skillType] + delta, 0, 32767);
		SetBaseLifeSkillQualifications(ref _baseLifeSkillQualifications, context);
	}

	public unsafe void ChangeBaseCombatSkillQualifications(DataContext context, ref CombatSkillShorts delta)
	{
		for (int i = 0; i < 14; i++)
		{
			int num = _baseCombatSkillQualifications.Items[i] + delta.Items[i];
			if (num < 0)
			{
				num = 0;
			}
			_baseCombatSkillQualifications.Items[i] = (short)num;
		}
		SetBaseCombatSkillQualifications(ref _baseCombatSkillQualifications, context);
	}

	public unsafe void ChangeBaseCombatSkillQualification(DataContext context, sbyte skillType, int delta)
	{
		Tester.Assert(skillType >= 0 && skillType < 14);
		_baseCombatSkillQualifications.Items[skillType] = (short)Math.Clamp(_baseCombatSkillQualifications.Items[skillType] + delta, 0, 32767);
		SetBaseCombatSkillQualifications(ref _baseCombatSkillQualifications, context);
	}

	public sbyte GetLifeSkillQualificationAgeAdjust()
	{
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(_actualAge);
		AgeEffectItem ageEffectItem = AgeEffect.Instance[clampedAgeOfAgeEffect];
		sbyte lifeSkillQualificationGrowthType = _lifeSkillQualificationGrowthType;
		if (1 == 0)
		{
		}
		sbyte result = lifeSkillQualificationGrowthType switch
		{
			0 => ageEffectItem.SkillQualificationAverage, 
			1 => ageEffectItem.SkillQualificationPrecocious, 
			2 => ageEffectItem.SkillQualificationLateBlooming, 
			_ => throw new Exception($"Unsupported GrowthType {_lifeSkillQualificationGrowthType}"), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public sbyte GetCombatSkillQualificationAgeAdjust()
	{
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(_actualAge);
		AgeEffectItem ageEffectItem = AgeEffect.Instance[clampedAgeOfAgeEffect];
		sbyte combatSkillQualificationGrowthType = _combatSkillQualificationGrowthType;
		if (1 == 0)
		{
		}
		sbyte result = combatSkillQualificationGrowthType switch
		{
			0 => ageEffectItem.SkillQualificationAverage, 
			1 => ageEffectItem.SkillQualificationPrecocious, 
			2 => ageEffectItem.SkillQualificationLateBlooming, 
			_ => throw new Exception($"Unsupported GrowthType {_lifeSkillQualificationGrowthType}"), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public sbyte GetBodyType()
	{
		return _avatar.GetBodyType();
	}

	public void SetBodyType(DataContext context, sbyte bodyType)
	{
		_avatar.ChangeBodyType(bodyType);
		SetAvatar(_avatar, context);
	}

	public sbyte GetHappinessType()
	{
		return HappinessType.GetHappinessType(_happiness);
	}

	public void ChangeHappiness(DataContext context, int delta)
	{
		_happiness = (sbyte)Math.Clamp(_happiness + delta, -119, 119);
		SetHappiness(_happiness, context);
		Events.RaiseHappinessChanged(context, this);
	}

	public sbyte GetBehaviorType()
	{
		return BehaviorType.GetBehaviorType(GetMorality());
	}

	public short GetFixedMorality()
	{
		sbyte legendaryBookOwnerState = GetLegendaryBookOwnerState();
		if (legendaryBookOwnerState == 1 || _featureIds.Contains(210))
		{
			return -250;
		}
		if (legendaryBookOwnerState >= 2 || _featureIds.Contains(211))
		{
			return -438;
		}
		Location forceRebelLocation = DomainManager.Character.GetForceRebelLocation();
		if (forceRebelLocation.IsValid() && forceRebelLocation.AreaId == _location.AreaId)
		{
			byte areaSize = DomainManager.Map.GetAreaSize(_location.AreaId);
			ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(forceRebelLocation.BlockId, areaSize);
			ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize);
			if (byteCoordinate.GetManhattanDistance(byteCoordinate2) <= 3)
			{
				return -250;
			}
		}
		Location forceKindLocation = DomainManager.Character.GetForceKindLocation();
		if (forceKindLocation.IsValid() && forceKindLocation.AreaId == _location.AreaId)
		{
			byte areaSize2 = DomainManager.Map.GetAreaSize(_location.AreaId);
			ByteCoordinate byteCoordinate3 = ByteCoordinate.IndexToCoordinate(forceKindLocation.BlockId, areaSize2);
			ByteCoordinate byteCoordinate4 = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize2);
			if (byteCoordinate3.GetManhattanDistance(byteCoordinate4) <= 3)
			{
				return 250;
			}
		}
		for (int i = 0; i < _featureIds.Count; i++)
		{
			switch (_featureIds[i])
			{
			case 740:
				return 250;
			case 741:
				return -250;
			}
		}
		return short.MaxValue;
	}

	public void ChangeBaseMorality(DataContext context, int delta)
	{
		_baseMorality = (short)Math.Clamp(_baseMorality + delta, -500, 500);
		SetBaseMorality(_baseMorality, context);
	}

	public void ChangeHobby(DataContext context)
	{
		OfflineChangeHobby(context.Random);
		CommitChangingHobby(context);
	}

	public void ChangeLovingItem(DataContext context)
	{
		short item = GenerateRandomHobby(context.Random).lovingItemSubType;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(_id, DomainManager.Taiwu.GetTaiwuCharId()));
		bool flag = false;
		if (favorabilityType < 3)
		{
			SetLovingItemRevealed(lovingItemRevealed: false, context);
		}
		else if (DomainManager.Extra.IsCharacterLovingItemRevealed(_id))
		{
			flag = true;
		}
		_lovingItemSubType = (short)((item == _hatingItemSubType) ? (-1) : item);
		SetLovingItemSubType(_lovingItemSubType, context);
		if (flag)
		{
			DomainManager.Extra.SetCharacterRevealedHobbies(context, _id, isLovingItem: true);
		}
	}

	public void ChangeHatingItem(DataContext context)
	{
		short item = GenerateRandomHobby(context.Random).hatingItemSubType;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(_id, DomainManager.Taiwu.GetTaiwuCharId()));
		bool flag = false;
		if (favorabilityType < 3)
		{
			SetHatingItemRevealed(hatingItemRevealed: false, context);
		}
		else if (DomainManager.Extra.IsCharacterHatingItemRevealed(_id))
		{
			flag = true;
		}
		_hatingItemSubType = (short)((item == _lovingItemSubType) ? (-1) : item);
		SetHatingItemSubType(_hatingItemSubType, context);
		if (flag)
		{
			DomainManager.Extra.SetCharacterRevealedHobbies(context, _id, isLovingItem: false);
		}
	}

	public void UpdateHobbyExpirationDate(DataContext context)
	{
		OfflineUpdateHobbyExpirationDate();
		SetHobbyExpirationDate(_hobbyExpirationDate, context);
	}

	public int GetCharacterWorth()
	{
		throw new NotImplementedException();
	}

	public bool CanBeXiangshuInfected()
	{
		sbyte b = (sbyte)((_id != DomainManager.Taiwu.GetTaiwuCharId()) ? _organizationInfo.Grade : 0);
		sbyte maxGradeOfXiangshuInfection = DomainManager.World.GetMaxGradeOfXiangshuInfection();
		return b <= maxGradeOfXiangshuInfection;
	}

	public bool CanHaveProfession()
	{
		return GetAgeGroup() == 2;
	}

	public void ChangeXiangshuInfection(DataContext context, int delta)
	{
		_xiangshuInfection = (byte)Math.Clamp(_xiangshuInfection + delta, 0, 200);
		SetXiangshuInfection(_xiangshuInfection, context);
	}

	public void UpdateXiangshuInfectionState(DataContext context)
	{
		if (!TryGetInfectionFeatureIdThatShouldBe(out var featureId))
		{
			return;
		}
		bool flag = _id == DomainManager.Taiwu.GetTaiwuCharId();
		bool flag2 = flag;
		if (flag2)
		{
			bool flag3 = ((featureId == 211 || featureId == 814) ? true : false);
			flag2 = flag3;
		}
		if (!flag2)
		{
			AddFeature(context, featureId, removeMutexFeature: true);
			if (_creatingType == 1)
			{
				Events.RaiseXiangshuInfectionFeatureChanged(context, this, featureId);
			}
		}
	}

	private bool TryGetInfectionFeatureIdThatShouldBe(out short featureId)
	{
		short groupFeature = GetGroupFeature(209);
		if (groupFeature == 802)
		{
			featureId = groupFeature;
			return false;
		}
		featureId = XiangshuInfectionTypeHelper.GetInfectionFeatureIdThatShouldBe(_xiangshuInfection);
		if (groupFeature == featureId)
		{
			return false;
		}
		if (featureId == 209 || featureId == 210)
		{
			return true;
		}
		if (groupFeature == 814)
		{
			featureId = groupFeature;
			return false;
		}
		if (_featureIds.Contains(733))
		{
			return false;
		}
		return true;
	}

	public void ChangeExp(DataContext context, int delta)
	{
		_exp = Math.Clamp(_exp + delta, 0, 999999999);
		SetExp(_exp, context);
		if (IsTaiwu() && delta > 0)
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 302);
		}
	}

	public unsafe int GetResource(sbyte resourceType)
	{
		return _resources.Items[resourceType];
	}

	public unsafe void SpecifyResource(DataContext context, sbyte resourceType, int value)
	{
		if (value < 0)
		{
			throw new Exception($"{_id}'s resource amount cannot be negative: {resourceType}, {value}");
		}
		_resources.Items[resourceType] = value;
		SetResources(ref _resources, context);
	}

	public unsafe void SpecifyResources(DataContext context, ref ResourceInts values)
	{
		for (int i = 0; i < 8; i++)
		{
			int num = values.Items[i];
			if (num < 0)
			{
				throw new Exception($"{_id}'s resource amount cannot be negative: {i}, {num}");
			}
			_resources.Items[i] = num;
		}
		SetResources(ref _resources, context);
	}

	public unsafe void ChangeResource(DataContext context, sbyte resourceType, int delta)
	{
		int num = _resources.Items[resourceType] + delta;
		if (num < 0)
		{
			AdaptableLog.TagWarning("Character", $"{_id}'s resource amount cannot be negative: {resourceType}, {num} (delta {delta})\n{Environment.StackTrace}");
			num = 0;
		}
		else if (num > 999999999)
		{
			num = 999999999;
		}
		_resources.Items[resourceType] = num;
		SetResources(ref _resources, context);
		if (delta > 0 && _id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			ResourceInvokeGuidingTrigger(context, resourceType);
		}
	}

	public unsafe void ChangeResources(DataContext context, ref ResourceInts delta)
	{
		for (int i = 0; i < 8; i++)
		{
			int num = _resources.Items[i] + delta.Items[i];
			if (num < 0)
			{
				AdaptableLog.TagWarning("Character", $"{_id}'s resource amount cannot be negative: {i}, {num} (delta {delta})\n{Environment.StackTrace}");
				num = 0;
			}
			else if (num > 999999999)
			{
				num = 999999999;
			}
			_resources.Items[i] = num;
		}
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			for (sbyte b = 0; b < 8; b++)
			{
				int num2 = _resources.Items[b];
				if (num2 > 0)
				{
					ResourceInvokeGuidingTrigger(context, b);
				}
			}
		}
		SetResources(ref _resources, context);
	}

	private void ResourceInvokeGuidingTrigger(DataContext context, sbyte resourceType)
	{
		DomainManager.Global.InvokeGuidingTrigger(context, 25);
		switch (resourceType)
		{
		case 6:
			DomainManager.Global.InvokeGuidingTrigger(context, 26);
			break;
		case 7:
			DomainManager.Global.InvokeGuidingTrigger(context, 27);
			break;
		}
	}

	public bool CheckResources(DataContext context, ref ResourceInts resource)
	{
		return _resources.CheckIsMeet(ref resource);
	}

	public bool CheckResources(DataContext context, sbyte type, int value)
	{
		return _resources.CheckIsMeet(type, value);
	}

	public unsafe void ChangeResourceWithoutChecking(DataContext context, sbyte resourceType, int delta)
	{
		int num = _resources.Items[resourceType] + delta;
		if (num < 0)
		{
			num = 0;
		}
		_resources.Items[resourceType] = num;
		SetResources(ref _resources, context);
	}

	public unsafe void ChangeResourcesWithoutChecking(DataContext context, ref ResourceInts delta)
	{
		for (int i = 0; i < 8; i++)
		{
			int num = _resources.Items[i] + delta.Items[i];
			if (num < 0)
			{
				num = 0;
			}
			_resources.Items[i] = num;
		}
		SetResources(ref _resources, context);
	}

	public Location GetValidLocation()
	{
		if (_location.IsValid())
		{
			return _location;
		}
		if (_kidnapperId >= 0)
		{
			if (DomainManager.Character.TryGetElement_Objects(_kidnapperId, out var element))
			{
				Location location = element.GetLocation();
				if (location.IsValid())
				{
					return location;
				}
				if (element._kidnapperId >= 0)
				{
					throw new Exception($"Nested kidnapping detected: {this} => {_kidnapperId} => {element._kidnapperId}.");
				}
				return element.GetValidLocation();
			}
			Grave element_Graves = DomainManager.Character.GetElement_Graves(_kidnapperId);
			return element_Graves.GetLocation();
		}
		if (IsActiveExternalRelationState(32uL))
		{
			sbyte prisonerSect = DomainManager.Organization.GetPrisonerSect(_id);
			Settlement settlementByOrgTemplateId = DomainManager.Organization.GetSettlementByOrgTemplateId(prisonerSect);
			return settlementByOrgTemplateId.GetLocation();
		}
		if (DomainManager.Character.TryGetElement_CrossAreaMoveInfos((_leaderId >= 0) ? _leaderId : _id, out var value))
		{
			Location result = DomainManager.Map.CrossAreaTravelInfoToLocation(value);
			if (result.IsValid())
			{
				return result;
			}
			throw new Exception($"Character {this} is traveling outside of the planned route.");
		}
		if (DomainManager.Taiwu.GetTaiwuCharId() == _id || DomainManager.Taiwu.IsInGroup(_id))
		{
			if (DomainManager.Adventure.GetAdventureTaiwu().InAdventure)
			{
				return DomainManager.Adventure.GetAdventureTaiwu().Adventure.MapLocation;
			}
			return DomainManager.Map.GetTravelCurrLocation();
		}
		if (DomainManager.Extra.GetKidnappedTravelData().HunterCharId == _id)
		{
			return DomainManager.Map.GetTravelCurrLocation();
		}
		throw new Exception($"Character {this} is in invalid location for unknown reasons.");
	}

	public bool IsMoralityLocked()
	{
		sbyte legendaryBookOwnerState = GetLegendaryBookOwnerState();
		if (legendaryBookOwnerState == 1 || _featureIds.Contains(210))
		{
			return true;
		}
		if (legendaryBookOwnerState >= 2 || _featureIds.Contains(211))
		{
			return true;
		}
		Location forceRebelLocation = DomainManager.Character.GetForceRebelLocation();
		if (IsNearbyLocation(forceRebelLocation, 3))
		{
			return true;
		}
		Location forceKindLocation = DomainManager.Character.GetForceKindLocation();
		if (IsNearbyLocation(forceKindLocation, 3))
		{
			return true;
		}
		return false;
	}

	public bool IsNearbyLocation(Location location, int steps)
	{
		if (!location.IsValid())
		{
			return false;
		}
		if (location.AreaId != _location.AreaId)
		{
			return false;
		}
		byte areaSize = DomainManager.Map.GetAreaSize(_location.AreaId);
		ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(location.BlockId, areaSize);
		ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize);
		return byteCoordinate.GetManhattanDistance(byteCoordinate2) <= steps;
	}

	public bool IsForbiddenToDrinkingWines()
	{
		return Config.Organization.Instance[_organizationInfo.OrgTemplateId].NoDrinking || IsMonkType(2);
	}

	public bool IsForbiddenToEatMeat()
	{
		return Config.Organization.Instance[_organizationInfo.OrgTemplateId].NoMeatEating || _monkType != 0;
	}

	public bool IsMonkType(byte monkType)
	{
		return (_monkType & monkType) != 0;
	}

	public void BecomeMonkType(DataContext context, byte monkType)
	{
		Tester.Assert((monkType & 0x80) == 0);
		_monkType |= monkType;
		SetMonkType(_monkType, context);
	}

	public void RemoveMonkType(DataContext context, byte monkType)
	{
		Tester.Assert((monkType & 0x80) == 0);
		Tester.Assert((_monkType & 0x80) == 0);
		_monkType &= (byte)(~monkType);
		SetMonkType(_monkType, context);
	}

	public bool IsActiveExternalRelationState(ulong type)
	{
		return (_externalRelationState & type) != 0;
	}

	public void ActiveExternalRelationState(DataContext context, ulong type)
	{
		_externalRelationState |= type;
		SetExternalRelationState(_externalRelationState, context);
	}

	public bool SetDisableAiMove(DataContext context, bool disableAiMove)
	{
		bool flag = IsActiveExternalRelationState(64uL);
		if (disableAiMove)
		{
			if (!flag)
			{
				ActiveExternalRelationState(context, 64uL);
			}
		}
		else if (flag)
		{
			DeactivateExternalRelationState(context, 64uL);
		}
		return true;
	}

	public int GetKidnappingEnemyNestAdventure()
	{
		AdventureRuntime adventure = GetKidnappingAdventure();
		if (adventure == null || EnemyNest.Instance.All((EnemyNestItem x) => x.AdventureId != adventure.CoreId))
		{
			return 0;
		}
		return adventure.CoreId;
	}

	public AdventureRuntime GetKidnappingAdventure()
	{
		if (!IsActiveExternalRelationState(4uL))
		{
			return null;
		}
		foreach (IAdventureRuntime item in DomainManager.Adventure.QueryAnyInLocation(_location))
		{
			if (!(item is AdventureRuntime adventureRuntime))
			{
				continue;
			}
			foreach (AdventureElement item2 in adventureRuntime.GetElementsByTag("CSPreset_Kidnapping"))
			{
				if (item2.CharacterId == _id)
				{
					return adventureRuntime;
				}
			}
		}
		return null;
	}

	public void DeactivateExternalRelationState(DataContext context, ulong type)
	{
		_externalRelationState &= (byte)(~type);
		SetExternalRelationState(_externalRelationState, context);
	}

	public bool IsInvincibleInNpcCombat()
	{
		short groupFeature = GetGroupFeature(740);
		return groupFeature >= 0;
	}

	public short GetBelongMapArea()
	{
		if (_organizationInfo.SettlementId < 0)
		{
			return -1;
		}
		return DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId)?.GetLocation().AreaId ?? (-1);
	}

	public sbyte GetBelongMapState()
	{
		short belongMapArea = GetBelongMapArea();
		if (belongMapArea < 0)
		{
			return -1;
		}
		return DomainManager.Map.GetStateIdByAreaId(belongMapArea);
	}

	public override string ToString()
	{
		(string, string) realName = CharacterDomain.GetRealName(this);
		return $"{_organizationInfo}-{realName.Item1}{realName.Item2}({_id})";
	}

	public bool IsOnCityTown()
	{
		Location location = GetLocation();
		if (location.AreaId >= 0 && location.BlockId >= 0)
		{
			MapBlockData block = DomainManager.Map.GetBlock(location);
			return block.IsCityTown();
		}
		return false;
	}

	public short GetIdealClothingTemplateId()
	{
		if (_organizationInfo.OrgTemplateId == 16)
		{
			VillagerRoleBase villagerRole = DomainManager.Extra.GetVillagerRole(_id);
			if (villagerRole != null)
			{
				return villagerRole.RoleConfig.Clothing;
			}
		}
		return OrganizationDomain.GetOrgMemberConfig(_organizationInfo).Clothing.TemplateId;
	}

	public static short GetSectRandomEnemyTemplateIdByGrade(sbyte orgTemplateId, sbyte grade)
	{
		OrganizationItem organizationItem = Config.Organization.Instance[orgTemplateId];
		return organizationItem.RandomEnemyTemplateIds[grade];
	}

	public int GetExtraNameTextTemplateId()
	{
		short templateId = _templateId;
		if (templateId >= 598 && templateId <= 602 && DomainManager.Extra.TryGetHeavenlyTreeById(_id, out var tree))
		{
			return GameData.Domains.Extra.SharedMethods.GetTreeExtraNameTextTemplateId(tree.TemplateId);
		}
		return -1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public sbyte GetEffectiveConsummateLevel()
	{
		return (sbyte)((!IsLoseConsummateBonusByFeature()) ? Math.Min(_consummateLevel, GlobalConfig.Instance.MaxConsummateLevel) : 0);
	}

	public ProfessionData GetCurrentProfession()
	{
		return DomainManager.Character.GetCharacterCurrentProfession(_id);
	}

	public int GetMaxProfessionSeniority(int professionId)
	{
		if (IsTaiwu())
		{
			return 3000000;
		}
		short professionBestAttainment = GetProfessionBestAttainment(professionId);
		int attainmentCanUnlockProfessionSkill = GetAttainmentCanUnlockProfessionSkill(professionBestAttainment);
		int skillId = GameData.Domains.Taiwu.Profession.SharedMethods.GetSkillId(professionId, attainmentCanUnlockProfessionSkill);
		return GameData.Domains.Taiwu.Profession.SharedMethods.GetSkillUnlockSeniority(skillId);
	}

	public short GetProfessionBestAttainment(int professionId)
	{
		short num = 0;
		ProfessionItem professionItem = Profession.Instance[professionId];
		if (professionItem.BonusLifeSkills != null)
		{
			foreach (sbyte bonusLifeSkill in professionItem.BonusLifeSkills)
			{
				short lifeSkillAttainment = GetLifeSkillAttainment(bonusLifeSkill);
				if (lifeSkillAttainment > num)
				{
					num = lifeSkillAttainment;
				}
			}
		}
		if (professionItem.BonusCombatSkills != null)
		{
			foreach (sbyte bonusCombatSkill in professionItem.BonusCombatSkills)
			{
				short combatSkillAttainment = GetCombatSkillAttainment(bonusCombatSkill);
				if (combatSkillAttainment > num)
				{
					num = combatSkillAttainment;
				}
			}
		}
		return num;
	}

	private static int GetAttainmentCanUnlockProfessionSkill(short attainment)
	{
		int[] maxSeniorityAttainmentThresholds = ProfessionRelatedConstants.MaxSeniorityAttainmentThresholds;
		for (int num = maxSeniorityAttainmentThresholds.Length - 1; num >= 0; num--)
		{
			int num2 = maxSeniorityAttainmentThresholds[num];
			if (attainment >= num2)
			{
				return num;
			}
		}
		return 0;
	}

	public void ReadBookPage(DataContext context, GameData.Domains.Item.SkillBook skillBook, byte pageId)
	{
		if (IsTaiwu())
		{
			DomainManager.Taiwu.ReadSkillBookPageAndSetComplete(context, skillBook, pageId);
			return;
		}
		if (skillBook.IsCombatSkillBook())
		{
			short combatSkillTemplateId = skillBook.GetCombatSkillTemplateId();
			Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
			if (!charCombatSkills.TryGetValue(combatSkillTemplateId, out var value))
			{
				value = LearnNewCombatSkill(context, combatSkillTemplateId, 0);
			}
			ReadCombatSkillPage(context, value, skillBook, pageId);
			return;
		}
		short lifeSkillTemplateId = skillBook.GetLifeSkillTemplateId();
		int num = FindLearnedLifeSkillIndex(lifeSkillTemplateId);
		if (num < 0)
		{
			LearnNewLifeSkill(context, lifeSkillTemplateId, 0);
			num = _learnedLifeSkills.Count - 1;
		}
		ReadLifeSkillPage(context, num, pageId);
	}

	private CValueModify CalcPropertyModify(ECharacterPropertyReferencedType propertyType, EDataSumType valueSumType = EDataSumType.All)
	{
		CValueModify cValueModify = CValueModify.Zero.ChangeA(CalcMainAttributeAddValue(propertyType));
		cValueModify = (cValueModify + GetPropertyBonusOfFeatures(propertyType)).ChangeA(CalcTreasureGuardAddValue(propertyType)).ChangeA(CalcXiangshuInfectedDemonBonus(propertyType)).ChangeA(valueSumType.Sum(CalcNeiliAllocationBonus(propertyType)));
		if (IsTaiwu())
		{
			cValueModify = cValueModify.ChangeA(CalcProfessionAddValue(propertyType));
		}
		if (IsTaiwu())
		{
			cValueModify += (CValueModify)DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(propertyType);
		}
		cValueModify = cValueModify.ChangeA(CalcPreexistenceAddValue(propertyType)).ChangeA(CalcAgeEffectAddValue(propertyType));
		cValueModify += GetPropertyBonusOfEquipments(propertyType);
		cValueModify += _eatingItems.GetCharacterPropertyBonus(propertyType, IsTaiwu());
		if (IsTaiwu())
		{
			cValueModify += DomainManager.Extra.CalcLegendaryBookAddPropertyValue(propertyType);
		}
		cValueModify = cValueModify.ChangeA(CalcChickenAddValue(propertyType));
		if (IsTaiwu())
		{
			cValueModify = cValueModify.ChangeA(CalcSamsaraPlatformAddValue(propertyType));
		}
		if (IsTaiwu())
		{
			cValueModify = cValueModify.ChangeA(CalcSectXuannvUnlockedMusicAddValue(propertyType));
		}
		return cValueModify.ChangeA(GetPropertyBonusOfCombatSkillEquippingAndBreakout(propertyType));
	}

	private int CalcMainAttributeAddValue(ECharacterPropertyReferencedType propertyType)
	{
		sbyte mainAttributeType = propertyType.GetMainAttributeType();
		if (mainAttributeType == 6)
		{
			return 0;
		}
		ushort mainAttributeConsummateFieldId = propertyType.GetMainAttributeConsummateFieldId();
		int mainAttributeConsummateDivisor = propertyType.GetMainAttributeConsummateDivisor();
		int hitOrInnerType;
		sbyte avoidType;
		bool penetrateIsInner;
		if (propertyType.TryParseHitType(out var hitType))
		{
			hitOrInnerType = hitType;
		}
		else if (propertyType.TryParseAvoidType(out avoidType))
		{
			hitOrInnerType = avoidType;
		}
		else if (propertyType.TryParsePenetrateIsInner(out penetrateIsInner))
		{
			hitOrInnerType = (penetrateIsInner ? 1 : 0);
		}
		else
		{
			if (!propertyType.TryParsePenetrateResistIsInner(out var penetrateResistIsInner))
			{
				return 0;
			}
			hitOrInnerType = (penetrateResistIsInner ? 1 : 0);
		}
		return CalcMainAttributeRelatedConsummateLevel(mainAttributeConsummateFieldId, mainAttributeType, hitOrInnerType, mainAttributeConsummateDivisor);
	}

	private int CalcXiangshuInfectedDemonBonus(ECharacterPropertyReferencedType propertyType)
	{
		if (!Template.XiangshuInfectedDemonBonus)
		{
			return 0;
		}
		if (1 == 0)
		{
		}
		int result = propertyType switch
		{
			ECharacterPropertyReferencedType.PenetrateOfOuter => DomainManager.Character.GetXiangshuInfectedDemonsPenetrationsBonus().Outer, 
			ECharacterPropertyReferencedType.PenetrateOfInner => DomainManager.Character.GetXiangshuInfectedDemonsPenetrationsBonus().Inner, 
			ECharacterPropertyReferencedType.PenetrateResistOfOuter => DomainManager.Character.GetXiangshuInfectedDemonsPenetrationResistsBonus().Outer, 
			ECharacterPropertyReferencedType.PenetrateResistOfInner => DomainManager.Character.GetXiangshuInfectedDemonsPenetrationResistsBonus().Inner, 
			_ => 0, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	private int CalcTreasureGuardAddValue(ECharacterPropertyReferencedType propertyType)
	{
		EventArgBox globalEventArgumentBox = DomainManager.TaiwuEvent.GetGlobalEventArgumentBox();
		bool arg = false;
		globalEventArgumentBox.Get("IsGuardCombat", ref arg);
		if (!arg || !IsTreasuryGuard() || !HitAvoidAttackDefendPropertyTypes.Contains(propertyType))
		{
			return 0;
		}
		int num = 0;
		foreach (CombatCharacter teammateCharacter in DomainManager.Combat.GetTeammateCharacters(_id))
		{
			int value = 0;
			sbyte avoidType;
			bool penetrateIsInner;
			bool penetrateResistIsInner;
			if (propertyType.TryParseHitType(out var hitType))
			{
				value = teammateCharacter.GetCharacter().GetHitValues()[hitType];
			}
			else if (propertyType.TryParseAvoidType(out avoidType))
			{
				value = teammateCharacter.GetCharacter().GetAvoidValues()[avoidType];
			}
			else if (propertyType.TryParsePenetrateIsInner(out penetrateIsInner))
			{
				value = teammateCharacter.GetCharacter().GetPenetrations().Get(penetrateIsInner);
			}
			else if (propertyType.TryParsePenetrateResistIsInner(out penetrateResistIsInner))
			{
				value = teammateCharacter.GetCharacter().GetPenetrationResists().Get(penetrateResistIsInner);
			}
			num += CalcTreasuryGuardBonus(value);
		}
		return num;
	}

	private int CalcProfessionAddValue(ECharacterPropertyReferencedType propertyType)
	{
		if (!propertyType.TryParseMainAttributeType(out var mainAttributeType))
		{
			return 0;
		}
		int professionId = ProfessionRelatedConstants.MainAttributeRecoverProfessionIds[mainAttributeType];
		if (!DomainManager.Extra.IsProfessionalSkillUnlocked(professionId, 0))
		{
			return 0;
		}
		ProfessionData professionData = DomainManager.Extra.GetProfessionData(professionId);
		return professionData.GetSeniorityMainAttributeAdditional();
	}

	private unsafe int CalcPreexistenceAddValue(ECharacterPropertyReferencedType propertyType)
	{
		if (_preexistenceCharIds.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		int i = 0;
		for (int count = _preexistenceCharIds.Count; i < count; i++)
		{
			int charId = _preexistenceCharIds.CharIds[i];
			DeadCharacter deadCharacter = DomainManager.Character.TryGetDeadCharacter(charId);
			if (deadCharacter != null)
			{
				sbyte lifeSkillType;
				sbyte combatSkillType;
				if (propertyType.TryParseMainAttributeType(out var mainAttributeType))
				{
					num += deadCharacter.BaseMainAttributes[mainAttributeType];
				}
				else if (propertyType.TryParseLifeSkillQualificationType(out lifeSkillType))
				{
					num += deadCharacter.BaseLifeSkillQualifications[lifeSkillType];
				}
				else if (propertyType.TryParseCombatSkillQualificationType(out combatSkillType))
				{
					num += deadCharacter.BaseCombatSkillQualifications[combatSkillType];
				}
			}
		}
		return num / 10;
	}

	private int CalcAgeEffectAddValue(ECharacterPropertyReferencedType propertyType)
	{
		bool flag;
		if (propertyType.TryParseLifeSkillQualificationType(out var lifeSkillType))
		{
			flag = true;
		}
		else
		{
			if (!propertyType.TryParseCombatSkillQualificationType(out lifeSkillType))
			{
				return 0;
			}
			flag = false;
		}
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(_actualAge);
		AgeEffectItem ageEffectItem = AgeEffect.Instance[clampedAgeOfAgeEffect];
		sbyte b = (flag ? _lifeSkillQualificationGrowthType : _combatSkillQualificationGrowthType);
		if (1 == 0)
		{
		}
		sbyte b2 = b switch
		{
			0 => ageEffectItem.SkillQualificationAverage, 
			1 => ageEffectItem.SkillQualificationPrecocious, 
			2 => ageEffectItem.SkillQualificationLateBlooming, 
			_ => throw new Exception($"Unsupported GrowthType {b}"), 
		};
		if (1 == 0)
		{
		}
		sbyte b3 = b2;
		sbyte b4 = (sbyte)((!flag) ? 1 : 0);
		int i = 0;
		for (int count = _skillQualificationBonuses.Count; i < count; i++)
		{
			SkillQualificationBonus skillQualificationBonus = _skillQualificationBonuses[i];
			var (b5, b6) = skillQualificationBonus.GetSkillGroupAndType();
			if (b5 == b4 && b6 == lifeSkillType)
			{
				b3 += skillQualificationBonus.Bonus;
			}
		}
		return b3;
	}

	private int CalcChickenAddValue(ECharacterPropertyReferencedType propertyType)
	{
		if (!propertyType.TryParsePersonalityType(out var personalityType))
		{
			return 0;
		}
		int num = 0;
		short templateId = OrganizationDomain.GetOrgMemberConfig(_organizationInfo).TemplateId;
		foreach (GameData.Domains.Building.Chicken fulongChicken in DomainManager.Building.GetFulongChickens(templateId))
		{
			ChickenItem chickenItem = Config.Chicken.Instance[fulongChicken.TemplateId];
			if (chickenItem.PersonalityType == personalityType)
			{
				num += chickenItem.PersonalityValue;
			}
		}
		return num;
	}

	private int CalcSamsaraPlatformAddValue(ECharacterPropertyReferencedType propertyType)
	{
		if (propertyType.TryParseMainAttributeType(out var mainAttributeType))
		{
			return DomainManager.Building.GetSamsaraPlatformAddMainAttributes()[mainAttributeType];
		}
		if (propertyType.TryParseLifeSkillQualificationType(out var lifeSkillType))
		{
			return DomainManager.Building.GetSamsaraPlatformAddLifeSkillQualifications()[lifeSkillType];
		}
		if (propertyType.TryParseCombatSkillQualificationType(out var combatSkillType))
		{
			return DomainManager.Building.GetSamsaraPlatformAddCombatSkillQualifications()[combatSkillType];
		}
		return 0;
	}

	private int CalcSectXuannvUnlockedMusicAddValue(ECharacterPropertyReferencedType propertyType)
	{
		if ((propertyType != ECharacterPropertyReferencedType.HitRateMind && propertyType != ECharacterPropertyReferencedType.AvoidRateMind) || 1 == 0)
		{
			return 0;
		}
		int num = 0;
		bool flag = propertyType == ECharacterPropertyReferencedType.HitRateMind;
		foreach (short sectXuannvUnlockedMusic in DomainManager.Extra.GetSectXuannvUnlockedMusicList())
		{
			MusicItem musicItem = Music.Instance[sectXuannvUnlockedMusic];
			num += (flag ? musicItem.HitRateMind : musicItem.AvoidRateMind);
		}
		return num;
	}

	private int CalcAvatarAttraction()
	{
		if (!IsCreatedWithFixedTemplate() && string.IsNullOrEmpty(Template.FixedAvatarName))
		{
			return _avatar.GetCharm(GetPhysiologicalAge(), GetClothingDisplayIdForCharm());
		}
		ProfessionData professionData = DomainManager.Extra.GetProfessionData(1);
		HunterSkillsData skillsData = professionData.GetSkillsData<HunterSkillsData>();
		if (skillsData.AnimalCharIdToItemKey != null && skillsData.AnimalCharIdToItemKey.TryGetValue(_id, out var value) && skillsData.AnimalCharIdToAttraction != null && skillsData.AnimalCharIdToAttraction.TryGetValue(value, out var value2))
		{
			return value2;
		}
		return Template.BaseAttraction;
	}

	private int GetReversedFeatureBonus(ECharacterPropertyReferencedType propertyType, int originBonus, short featureId)
	{
		if (!BonusPropertyTypes.Contains(propertyType))
		{
			return originBonus;
		}
		CharacterFeatureItem config = CharacterFeature.Instance[featureId];
		int modifyValue = DomainManager.SpecialEffect.GetModifyValue(_id, 292, EDataModifyType.Add);
		if ((originBonus < 0 && modifyValue > 0 && config.IsBad()) || (originBonus > 0 && modifyValue < 0 && config.IsGood()))
		{
			return -originBonus;
		}
		return originBonus;
	}

	private CValueModify GetPropertyBonusOfFeatures(ECharacterPropertyReferencedType propertyType)
	{
		int num = 0;
		int num2 = 0;
		bool featureStandardIsAdd = CharacterPropertyReferenced.Instance[(int)propertyType].FeatureStandardIsAdd;
		foreach (short featureId in _featureIds)
		{
			if (!IgnoreFeature(featureId))
			{
				CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
				int characterPropertyBonusInt = characterFeatureItem.GetCharacterPropertyBonusInt(propertyType);
				characterPropertyBonusInt = GetReversedFeatureBonus(propertyType, characterPropertyBonusInt, featureId);
				if (featureStandardIsAdd)
				{
					num += characterPropertyBonusInt;
				}
				else
				{
					num2 += characterPropertyBonusInt;
				}
				int num3 = num2;
				if (1 == 0)
				{
				}
				int num4 = propertyType switch
				{
					ECharacterPropertyReferencedType.Attraction => characterFeatureItem.AttractionPercentBonus, 
					ECharacterPropertyReferencedType.MaxHealth => characterFeatureItem.MaxHealthPercentBonus, 
					_ => 0, 
				};
				if (1 == 0)
				{
				}
				num2 = num3 + num4;
			}
		}
		return new CValueModify(num, num2);
	}

	private CValueModify GetPropertyBonusOfEquipments(ECharacterPropertyReferencedType propertyType)
	{
		int num = 0;
		for (int i = 0; i < 17; i++)
		{
			ItemKey itemKey = _equipment[i];
			if (itemKey.IsValid())
			{
				int characterPropertyBonus = DomainManager.Item.GetCharacterPropertyBonus(itemKey, propertyType);
				num += DomainManager.SpecialEffect.ModifyValue(_id, 308, characterPropertyBonus, itemKey.ItemType, itemKey.Id, (int)propertyType);
			}
		}
		return CalcMysteryBonus(propertyType).ChangeA(num);
	}

	private int GetPropertyBonusOfCombatSkillEquippingAndBreakout(ECharacterPropertyReferencedType propertyType)
	{
		int num = 0;
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		foreach (short item in combatSkillEquipment)
		{
			if (item >= 0 && GetCombatSkillCanAffect(item))
			{
				if (!charCombatSkills.ContainsKey(item))
				{
					AdaptableLog.Warning($"character {this} has never learned combat skill {item}({Config.CombatSkill.Instance[item].Name}) but is trying to access it.");
				}
				else
				{
					num += charCombatSkills[item].GetCharPropertyBonus(propertyType);
				}
			}
		}
		return num;
	}

	private void OfflineUpdateHobbyExpirationDate()
	{
		int num = DomainManager.World.GetCurrYear() + GetHobbyChangingPeriod();
		int hobbyExpirationDate = num * 12 + _birthMonth;
		_hobbyExpirationDate = hobbyExpirationDate;
	}

	private void OfflineChangeHobby(IRandomSource random)
	{
		(short, short) tuple = GenerateRandomHobby(random);
		_lovingItemSubType = tuple.Item1;
		_hatingItemSubType = tuple.Item2;
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetFavorability(_id, DomainManager.Taiwu.GetTaiwuCharId()));
		if (favorabilityType < 3)
		{
			_lovingItemRevealed = false;
			_hatingItemRevealed = false;
		}
		else
		{
			_lovingItemRevealed = true;
			_hatingItemRevealed = true;
		}
		OfflineUpdateHobbyExpirationDate();
	}

	private void CommitChangingHobby(DataContext context)
	{
		SetLovingItemSubType(_lovingItemSubType, context);
		SetHatingItemSubType(_hatingItemSubType, context);
		SetLovingItemRevealed(_lovingItemRevealed, context);
		SetHatingItemRevealed(_hatingItemRevealed, context);
		SetHobbyExpirationDate(_hobbyExpirationDate, context);
		ChangeMerchantType(context, GetOrganizationInfo());
	}

	public bool IgnoreFeature(short featureId)
	{
		if (featureId == 739 && IsTaiwu())
		{
			sbyte stateTemplateIdByAreaId = DomainManager.Map.GetStateTemplateIdByAreaId(GetValidLocation().AreaId);
			if (stateTemplateIdByAreaId != 11)
			{
				return true;
			}
		}
		return HideAndDisableFeature(featureId);
	}

	public bool HideAndDisableFeature(short featureId)
	{
		if ((uint)(featureId - 691) <= 3u)
		{
			return !CanInteractTreasury();
		}
		return false;
	}

	public bool IsMerchant(OrganizationInfo organizationInfo)
	{
		OrganizationItem organizationItem = Config.Organization.Instance[organizationInfo.OrgTemplateId];
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(organizationInfo);
		List<sbyte> identityInteractConfig = orgMemberConfig.IdentityInteractConfig;
		if (organizationItem.IsCivilian && organizationInfo.Grade == 4 && identityInteractConfig != null && identityInteractConfig.Contains(4))
		{
			return true;
		}
		return false;
	}

	public void ChangeMerchantType(DataContext context, OrganizationInfo organizationInfo)
	{
		if (organizationInfo.OrgTemplateId == 16)
		{
			VillagerRoleBase villagerRole = DomainManager.Extra.GetVillagerRole(_id);
			if (!(villagerRole is VillagerRoleMerchant villagerRoleMerchant))
			{
				RemoveMerchantType(context);
				return;
			}
			sbyte b = villagerRoleMerchant.CurrentMerchantType;
			if (b == 7)
			{
				b = villagerRoleMerchant.SelfDecideMerchantType;
			}
			AddOrSetMerchantType(b, context);
		}
		else if (IsMerchant(organizationInfo))
		{
			sbyte type = (sbyte)context.Random.Next(7);
			AddOrSetMerchantType(type, context);
		}
		else
		{
			RemoveMerchantType(context);
		}
	}

	public void AddOrSetMerchantType(sbyte type, DataContext context)
	{
		if (DomainManager.Extra.TryGetMerchantCharToType(_id, out var _))
		{
			DomainManager.Extra.SetMerchantCharToType(_id, type, context);
		}
		else
		{
			DomainManager.Extra.AddMerchantCharToType(_id, type, context);
		}
	}

	public void RemoveMerchantType(DataContext context)
	{
		if (DomainManager.Extra.TryGetMerchantCharToType(_id, out var _))
		{
			DomainManager.Extra.RemoveMerchantCharToType(_id, context);
		}
	}

	public void RemoveMerchantExp(DataContext context)
	{
		if (DomainManager.Merchant.TryGetMerchantExpData(_id, out var _))
		{
			DomainManager.Merchant.RemoveMerchantExpData(context, _id);
		}
	}

	public short GetPreviewLeftMaxHealth(short offset)
	{
		short baseMaxHealth = GetBaseMaxHealth();
		baseMaxHealth -= offset;
		int num = baseMaxHealth * CalcPropertyModify(ECharacterPropertyReferencedType.MaxHealth);
		num += DomainManager.SpecialEffect.GetModifyValue(_id, 53, EDataModifyType.Add);
		if (IsTaiwu())
		{
			num += ProfessionSkillHandle.TravelingTaoistMonkSkill_GetMaxHealthBonus();
		}
		int num2 = ((!IsCompletelyInfected()) ? CharacterDomain.GetLivedMonths(_currAge, _birthMonth) : (_currAge * 12));
		return (short)Math.Clamp(0, num - num2, 32767);
	}

	[Obsolete("This method is obsolete, and will be removed in future. Use ChangeCurrMainAttribute instead.")]
	public void ChangeCurrMainAttributeWithoutSpecialEffect(DataContext context, sbyte mainAttributeType, int delta)
	{
		ChangeCurrMainAttribute(context, mainAttributeType, delta);
	}

	[Obsolete("This method is obsolete, and will be removed in future. Use ChangeCurrMainAttributes instead.")]
	public void ChangeCurrMainAttributesWithoutSpecialEffect(DataContext context, MainAttributes delta)
	{
		ChangeCurrMainAttributes(context, delta);
	}

	public void OfflineInheritCrossArchiveCharacter(Character crossArchiveChar)
	{
		_templateId = crossArchiveChar._templateId;
		_creatingType = crossArchiveChar._creatingType;
		_genome = crossArchiveChar._genome;
		_gender = crossArchiveChar._gender;
		_transgender = crossArchiveChar._transgender;
		_bisexual = crossArchiveChar._bisexual;
		_actualAge = crossArchiveChar._actualAge;
		_currAge = crossArchiveChar._currAge;
		_birthMonth = crossArchiveChar._birthMonth;
		_avatar = crossArchiveChar._avatar;
		_fullName = crossArchiveChar._fullName;
		_monasticTitle = crossArchiveChar._monasticTitle;
		_monkType = crossArchiveChar._monkType;
		_baseMaxHealth = crossArchiveChar._baseMaxHealth;
		_health = crossArchiveChar._health;
		_baseMorality = crossArchiveChar._baseMorality;
		_happiness = crossArchiveChar._happiness;
		_baseMainAttributes = crossArchiveChar._baseMainAttributes;
		_currMainAttributes = crossArchiveChar._currMainAttributes;
		_featureIds = new List<short>(crossArchiveChar._featureIds);
		_featureIds.RemoveAll((short featureId) => !CharacterFeature.Instance[featureId].CanCrossArchive);
		_potentialFeatureIds = crossArchiveChar._potentialFeatureIds;
		_extraNeili = crossArchiveChar._extraNeili;
		_baseCombatSkillQualifications = crossArchiveChar._baseCombatSkillQualifications;
		_baseLifeSkillQualifications = crossArchiveChar._baseLifeSkillQualifications;
		_combatSkillQualificationGrowthType = crossArchiveChar._combatSkillQualificationGrowthType;
		_lifeSkillQualificationGrowthType = crossArchiveChar._lifeSkillQualificationGrowthType;
		_skillQualificationBonuses = new List<SkillQualificationBonus>(crossArchiveChar._skillQualificationBonuses);
		_mainAttributeInterest = crossArchiveChar._mainAttributeInterest;
		_combatSkillTypeInterest = crossArchiveChar._combatSkillTypeInterest;
		_lifeSkillTypeInterest = crossArchiveChar._lifeSkillTypeInterest;
		_idealSect = crossArchiveChar._idealSect;
		_lovingItemSubType = crossArchiveChar._lovingItemSubType;
		_hatingItemSubType = crossArchiveChar._hatingItemSubType;
		_lovingItemRevealed = crossArchiveChar._lovingItemRevealed;
		_hatingItemRevealed = crossArchiveChar._hatingItemRevealed;
		_hobbyExpirationDate = crossArchiveChar._hobbyExpirationDate;
		_baseNeiliProportionOfFiveElements = crossArchiveChar._baseNeiliProportionOfFiveElements;
		_preexistenceCharIds = crossArchiveChar._preexistenceCharIds;
		_extraNeiliAllocation = crossArchiveChar._extraNeiliAllocation;
		_extraNeiliAllocationProgress = crossArchiveChar._extraNeiliAllocationProgress.ToArray();
		_injuries.Initialize();
		_poisoned.Initialize();
		_disorderOfQi = 0;
	}

	public void AddDarkAsh(DataContext context, LifeRecordCollection lifeRecordCollection = null, int baseTime = int.MinValue)
	{
		if (baseTime == int.MinValue)
		{
			int characterLifeSpanFactor = DomainManager.World.GetCharacterLifeSpanFactor();
			baseTime = (GlobalConfig.Instance.DarkAshDurationBase * characterLifeSpanFactor + context.Random.Next(characterLifeSpanFactor * GlobalConfig.Instance.DarkAshDurationRangeMax - (characterLifeSpanFactor - 100))) / 100;
		}
		int currDate = DomainManager.World.GetCurrDate();
		int num = currDate + _consummateLevel;
		int expireDate = num + baseTime;
		AddFeature(context, 216);
		DomainManager.Character.RegisterCharacterTemporaryFeature(context, _id, 216, expireDate);
		if (DomainManager.Character.TryGetDarkAshCounterData(_id, out var _))
		{
			AdaptableLog.Warning($"DarkAsh counter May duplicate for char {this}, please check the call stack:\n{new StackTrace()}");
			DomainManager.Character.SetDarkAshCounterData(context, _id, new DarkAshCounterData(currDate, _consummateLevel));
		}
		else
		{
			DomainManager.Character.AddDarkAshCounterData(context, _id, new DarkAshCounterData(currDate, _consummateLevel));
		}
		lifeRecordCollection?.AddGetInfected(_id, currDate, _location);
	}

	public void DirectlyChangeDarkAshDuration(DataContext context, int currDate, int baseTime, int consummateTime, int faithTime)
	{
		DomainManager.Character.RegisterCharacterTemporaryFeature(context, _id, 216, currDate + baseTime + consummateTime + faithTime);
		if (DomainManager.Character.TryGetDarkAshCounterData(_id, out var _))
		{
			DomainManager.Character.SetDarkAshCounterData(context, _id, new DarkAshCounterData(currDate, consummateTime, faithTime));
		}
		else
		{
			DomainManager.Character.AddDarkAshCounterData(context, _id, new DarkAshCounterData(currDate, consummateTime, faithTime));
		}
	}

	public void SavedFromInfected(DataContext context, bool batchMode = false)
	{
		int saveFromInfectedGainFaith = SaveFromInfectedGainFaith;
		DomainManager.Character.AddFuyuFaith(context, saveFromInfectedGainFaith);
		if (!batchMode && saveFromInfectedGainFaith > 0)
		{
			DomainManager.World.GetInstantNotificationCollection().AddGainFuyuFaith1(_id, saveFromInfectedGainFaith);
		}
	}

	public void RemoveDarkAsh(DataContext context)
	{
		RemoveFeature(context, 216);
		DomainManager.Character.UnregisterCharacterTemporaryFeature(context, _id, 216);
		DomainManager.Character.RemoveDarkAshCounterData(context, _id);
	}

	public DarkAshCounter GetDarkAshCounter()
	{
		DarkAshCounterData data;
		return DomainManager.Character.TryGetDarkAshCounterData(_id, out data) ? new DarkAshCounter(DarkAshDuration + DomainManager.World.GetCurrDate(), DomainManager.World.GetCurrDate(), data) : new DarkAshCounter(DarkAshDuration + DomainManager.World.GetCurrDate(), DomainManager.World.GetCurrDate());
	}

	public bool ShouldNotifyDarkAshInfected(out int duration)
	{
		int num = (duration = DarkAshDuration);
		return num <= 6 && num > 0;
	}

	public void ExtendDarkAshWithFuyuFaith(DataContext context, int delta, LifeRecordCollection lifeRecordCollection = null)
	{
		int currDate = DomainManager.World.GetCurrDate();
		CharacterDomain character = DomainManager.Character;
		int id = _id;
		int temporaryFeatureExpireDate = DomainManager.Character.GetTemporaryFeatureExpireDate(_id, 216);
		character.RegisterCharacterTemporaryFeature(context, id, 216, (temporaryFeatureExpireDate != -1) ? (temporaryFeatureExpireDate + delta) : (currDate + delta));
		if (DomainManager.Character.TryGetDarkAshCounterData(_id, out var data))
		{
			DomainManager.Character.SetDarkAshCounterData(context, _id, data.OfflineApplyFaithChangeToExtraData(currDate, delta));
		}
		else
		{
			DomainManager.Character.AddDarkAshCounterData(context, _id, new DarkAshCounterData(currDate, 0, delta));
		}
		DomainManager.Character.AddFuyuFaith(context, -delta);
		lifeRecordCollection?.AddExtendDarkAshTime(_id, currDate, _location);
	}

	public void DivineFlameTryAddRelation_Adore(DataContext context, HashSet<int> charSet)
	{
		if (GetAgeGroup() == 0 || DomainManager.LegendaryBook.IsCharacterActingCrazy(this))
		{
			return;
		}
		PotentialRelatedCharacters obj = context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Occupy();
		PotentialRelatedCharacters obj2 = context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Occupy();
		List<Character> list = new List<Character>();
		DomainManager.Character.GetPotentialRelatedCharactersInSet(obj, obj2, list, this, charSet);
		foreach (Character item in list)
		{
			DomainManager.Character.TryCreateGeneralRelation(context, this, item);
		}
		Personalities selfPersonalities = GetPersonalities();
		IRandomSource random = context.Random;
		Character startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 2, obj.Adored, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			RelatedCharacter relation = DomainManager.Character.GetRelation(_id, startOrEndRelationTarget.GetId());
			RelatedCharacter relation2 = DomainManager.Character.GetRelation(startOrEndRelationTarget.GetId(), _id);
			int startRelationSuccessRate_Adored = AiHelper.Relation.GetStartRelationSuccessRate_Adored(this, startOrEndRelationTarget, relation, relation2);
			if (random.CheckProb(startRelationSuccessRate_Adored, 100))
			{
				sbyte behaviorType = GetBehaviorType();
				bool selfIsTaiwuPeople = DomainManager.Character.IsTaiwuPeople(GetId());
				bool targetIsTaiwuPeople = DomainManager.Character.IsTaiwuPeople(startOrEndRelationTarget.GetId());
				int startRelationSuccessRate_Adored2 = AiHelper.Relation.GetStartRelationSuccessRate_Adored(startOrEndRelationTarget, this, relation, relation2);
				bool targetLovesBack = random.CheckPercentProb(startRelationSuccessRate_Adored2);
				ApplyAddRelation_Adore(context, this, startOrEndRelationTarget, behaviorType, targetLovesBack, selfIsTaiwuPeople, targetIsTaiwuPeople);
				int currDate = DomainManager.World.GetCurrDate();
				DomainManager.LifeRecord.GetLifeRecordCollection().AddYiyihouGood(_id, currDate, GetLocation(), startOrEndRelationTarget.GetId());
				DomainManager.World.GetInstantNotificationCollection().AddYiyihouGood(_id, startOrEndRelationTarget.GetId());
			}
		}
		context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Release(ref obj);
		context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Release(ref obj2);
	}

	public void DivineFlameTryAddRelation_Enemy(DataContext context, HashSet<int> charSet)
	{
		if (GetAgeGroup() == 0 || DomainManager.LegendaryBook.IsCharacterActingCrazy(this))
		{
			return;
		}
		PotentialRelatedCharacters obj = context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Occupy();
		PotentialRelatedCharacters obj2 = context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Occupy();
		List<Character> list = new List<Character>();
		DomainManager.Character.GetPotentialRelatedCharactersInSet(obj, obj2, list, this, charSet);
		foreach (Character item in list)
		{
			DomainManager.Character.TryCreateGeneralRelation(context, this, item);
		}
		Personalities selfPersonalities = GetPersonalities();
		IRandomSource random = context.Random;
		Character startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 0, obj.Enemies, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			sbyte behaviorType = startOrEndRelationTarget.GetBehaviorType();
			bool selfIsTaiwuPeople = DomainManager.Character.IsTaiwuPeople(GetId());
			bool selfIsTaiwuPeople2 = DomainManager.Character.IsTaiwuPeople(startOrEndRelationTarget.GetId());
			bool flag = random.CheckPercentProb(AiHelper.RelationsRelatedConstants.SeverEnemyNotMutuallyChance[behaviorType]);
			ApplyAddRelation_Enemy(context, this, startOrEndRelationTarget, selfIsTaiwuPeople, 0);
			if (flag)
			{
				ApplyAddRelation_Enemy(context, startOrEndRelationTarget, this, selfIsTaiwuPeople2, 0);
			}
			int currDate = DomainManager.World.GetCurrDate();
			DomainManager.LifeRecord.GetLifeRecordCollection().AddYiyihouBad(_id, currDate, GetLocation(), startOrEndRelationTarget.GetId());
			DomainManager.World.GetInstantNotificationCollection().AddYiyihouBad(_id, startOrEndRelationTarget.GetId());
		}
		context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Release(ref obj);
		context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Release(ref obj2);
	}

	public unsafe sbyte GetCurrMaxEatingSlotsCount()
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		short maxVitality = maxMainAttributes.Items[3];
		return EatingItems.CalcMaxEatingSlotsCount(maxVitality);
	}

	public void AddEatingItem(DataContext context, ItemKey itemKey, IReadOnlyList<sbyte> targetBodyParts = null, bool reduceMainAttribute = true)
	{
		Tester.Assert(itemKey.IsValid());
		if (itemKey.ItemType == 8)
		{
			MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
			if (medicineItem.InstantAffect)
			{
				ApplyEatingItemInstantEffects(context, itemKey.ItemType, itemKey.TemplateId, targetBodyParts, itemKey.Id);
				if (medicineItem.Duration == 0)
				{
					TryApplyAttachedPoison(context, itemKey);
				}
			}
			if (medicineItem.Duration > 0)
			{
				AddEatingItemWithoutInstantEffects(context, itemKey);
			}
			sbyte requiredMainAttributeType = medicineItem.RequiredMainAttributeType;
			if (requiredMainAttributeType >= 0 && reduceMainAttribute)
			{
				sbyte requiredMainAttributeValue = medicineItem.RequiredMainAttributeValue;
				short num = GetCurrMainAttributes()[requiredMainAttributeType];
				if (num < requiredMainAttributeValue)
				{
					AdaptableLog.TagWarning($"Character {_id}", $"Current main attribute {requiredMainAttributeType} ({num}/{requiredMainAttributeValue}) is not enough to apply medicine {medicineItem.Name}.");
					return;
				}
				ChangeCurrMainAttribute(context, requiredMainAttributeType, -requiredMainAttributeValue);
			}
		}
		else
		{
			ApplyEatingItemInstantEffects(context, itemKey.ItemType, itemKey.TemplateId, targetBodyParts, itemKey.Id);
			AddEatingItemWithoutInstantEffects(context, itemKey);
		}
		if (_id == DomainManager.Taiwu.GetTaiwuCharId() && itemKey.ItemType == 9)
		{
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			int value = baseItem.GetValue();
			if (ItemTemplateHelper.GetItemSubType(itemKey.ItemType, itemKey.TemplateId) == 900)
			{
				ProfessionFormulaItem formulaCfg = ProfessionFormula.Instance[100];
				int baseDelta = formulaCfg.Calculate(value);
				DomainManager.Extra.ChangeProfessionSeniority(context, 16, baseDelta);
			}
			else
			{
				ProfessionFormulaItem formulaCfg2 = ProfessionFormula.Instance[49];
				int baseDelta2 = formulaCfg2.Calculate(value);
				DomainManager.Extra.ChangeProfessionSeniority(context, 7, baseDelta2);
			}
		}
		if (IsTaiwu() && itemKey.ItemType != 9)
		{
			int value2 = DomainManager.Item.GetValue(itemKey);
			int baseDelta3 = ProfessionFormulaImpl.Calculate(63, value2);
			DomainManager.Extra.ChangeProfessionSeniority(context, 9, baseDelta3);
		}
	}

	public void ApplyEatingItemInstantEffects(DataContext context, sbyte itemType, short templateId, IReadOnlyList<sbyte> targetBodyParts = null, int itemId = -1)
	{
		switch (itemType)
		{
		case 7:
		{
			FoodItem config = Config.Food.Instance[templateId];
			ApplyFoodInstantEffect(context, config);
			break;
		}
		case 8:
		{
			MedicineItem medicineItem = Config.Medicine.Instance[templateId];
			if (medicineItem.EffectType != EMedicineEffectType.Invalid)
			{
				MedicineEatingInstantEffect effect3 = new MedicineEatingInstantEffect(medicineItem, targetBodyParts);
				ApplyMedicineInstantEffect(context, ref effect3, itemId);
			}
			ApplySpecialMedicineEffect(context, templateId);
			break;
		}
		case 9:
		{
			TeaWineItem config2 = Config.TeaWine.Instance[templateId];
			ApplyTeaWineInstantEffect(context, config2);
			break;
		}
		case 12:
		{
			MiscItem miscItem = Config.Misc.Instance[templateId];
			if (miscItem.Neili != 0)
			{
				ChangeCurrNeili(context, miscItem.Neili);
			}
			if (miscItem.MaxNeili != 0)
			{
				ChangeExtraNeili(context, miscItem.MaxNeili);
			}
			int first = miscItem.FiveElementTransfer.First;
			if (first < 0 || first >= 5 || miscItem.FiveElementTransfer.Second <= 0)
			{
				break;
			}
			sbyte b = (sbyte)miscItem.FiveElementTransfer.First;
			int num = Math.Min(miscItem.FiveElementTransfer.Second, 100 - _baseNeiliProportionOfFiveElements[b]);
			int val = miscItem.FiveElementTransfer.Second / 4;
			while (num > 0)
			{
				for (sbyte b2 = 0; b2 < 5; b2++)
				{
					if (b2 != b)
					{
						sbyte b3 = (sbyte)Math.Min(_baseNeiliProportionOfFiveElements[b2], val);
						if (b3 > 0)
						{
							num -= b3;
							_baseNeiliProportionOfFiveElements[b2] -= b3;
							_baseNeiliProportionOfFiveElements[b] += b3;
							SetBaseNeiliProportionOfFiveElements(_baseNeiliProportionOfFiveElements, context);
						}
					}
				}
			}
			if (GetId() == DomainManager.Taiwu.GetTaiwuCharId())
			{
				DomainManager.Global.CheckFiveElementConflictGuidingTrigger(context, GetNeiliType());
			}
			break;
		}
		case 5:
		{
			MaterialItem materialItem = Config.Material.Instance[templateId];
			short baseMaxHealthDelta = materialItem.BaseMaxHealthDelta;
			if (baseMaxHealthDelta != 0)
			{
				ChangeBaseMaxHealth(context, baseMaxHealthDelta);
			}
			if (materialItem.PrimaryEffectType >= EMedicineEffectType.RecoverOuterInjury)
			{
				MedicineEatingInstantEffect effect = new MedicineEatingInstantEffect(materialItem, primary: true);
				ApplyMedicineInstantEffect(context, ref effect, itemId);
			}
			if (materialItem.SecondaryEffectType >= EMedicineEffectType.RecoverOuterInjury)
			{
				MedicineEatingInstantEffect effect2 = new MedicineEatingInstantEffect(materialItem, primary: false);
				ApplyMedicineInstantEffect(context, ref effect2, itemId);
			}
			break;
		}
		default:
			throw new Exception($"Invalid item type: {itemType}");
		}
	}

	public void AddEatingItemWithoutInstantEffects(DataContext context, ItemKey itemKey)
	{
		DomainManager.Item.SetPoisonsIdentified(context, itemKey, isIdentified: true);
		DomainManager.Item.SetOwner(itemKey, ItemOwnerType.CharacterEatingItem, _id);
		IItemConfig config = itemKey.GetConfig();
		bool flag = config.IsEat();
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		int num = (flag ? _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount) : (-1));
		if (num < 0 && flag)
		{
			throw new Exception($"Character {_id}: EatingItems slots are full");
		}
		short itemSubType = ItemTemplateHelper.GetItemSubType(itemKey.ItemType, itemKey.TemplateId);
		short eatableItemDuration = ItemTemplateHelper.GetEatableItemDuration(itemKey.ItemType, itemKey.TemplateId);
		if (num >= 0)
		{
			_eatingItems.Set(num, itemKey, eatableItemDuration);
			if (_id != DomainManager.Taiwu.GetTaiwuCharId() || ((itemSubType != 900 || !DomainManager.Extra.IsProfessionalSkillUnlocked(16, 1)) && (itemSubType != 901 || !DomainManager.Extra.IsProfessionalSkillUnlocked(7, 1))))
			{
				short deltaDuration = TryApplyAttachedPoison(context, itemKey);
				_eatingItems.ChangeDuration(context, num, deltaDuration);
			}
			SetEatingItems(ref _eatingItems, context);
		}
		else if (itemKey.ItemType == 12)
		{
			TryApplyAttachedPoison(context, itemKey);
			DomainManager.Item.RemoveItem(context, itemKey);
		}
		else if (itemKey.ItemType == 8 && Config.Medicine.Instance[itemKey.TemplateId].WugGrowthType == 5)
		{
			AddWug(context, itemKey, -1);
		}
		Events.RaiseEatingItem(context, this, itemKey);
		if (1 == 0)
		{
		}
		bool flag2 = itemSubType switch
		{
			701 => IsForbiddenToEatMeat(), 
			901 => IsForbiddenToDrinkingWines(), 
			_ => false, 
		};
		if (1 == 0)
		{
		}
		if (flag2)
		{
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			int currDate = DomainManager.World.GetCurrDate();
			Location location = GetLocation();
			lifeRecordCollection.AddMonkBreakRule(_id, currDate, location, itemKey.ItemType, itemKey.TemplateId);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddMonkBreakRule(_id, (ulong)itemKey);
			SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
	}

	public void ApplyTopicalMedicine(DataContext context, ItemKey itemKey, bool reduceMainAttribute = true)
	{
		Tester.Assert(itemKey.IsValid());
		if (itemKey.ItemType != 8)
		{
			throw new Exception($"Invalid item type: {itemKey.ItemType}");
		}
		MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
		if (medicineItem.EffectType != 0 && medicineItem.EffectType != EMedicineEffectType.RecoverInnerInjury)
		{
			throw new Exception($"Invalid EffectType: {medicineItem.EffectType}");
		}
		OfflineApplyTopicalMedicineInternal(context.Random, medicineItem, reduceMainAttribute, itemKey.Id);
		SetCurrMainAttributes(_currMainAttributes, context);
		SetInjuries(_injuries, context);
		TryApplyAttachedPoison(context, itemKey);
	}

	public void ApplySpecialMedicineEffect(DataContext context, short templateId)
	{
		switch (templateId)
		{
		case 78:
			_injuries.Initialize();
			SetInjuries(_injuries, context);
			break;
		case 79:
			SetXiangshuInfection(0, context);
			UpdateXiangshuInfectionState(context);
			break;
		case 81:
			SetXiangshuInfection(100, context);
			UpdateXiangshuInfectionState(context);
			break;
		case 346:
			if (_currAge >= GlobalConfig.Instance.AgeBaby)
			{
				bool flag = GetAgeGroup() != 1;
				short currAge = _currAge;
				SetCurrAge((short)GlobalConfig.Instance.AgeBaby, context);
				Events.RaiseCharacterAgeChanged(context, this, currAge, _currAge);
				if (flag)
				{
					ItemKey itemKey = DomainManager.Item.CreateClothing(context, 65, _gender);
					AddInventoryItem(context, itemKey, 1);
					ChangeEquipment(context, -1, 4, itemKey);
				}
			}
			break;
		case 387:
			AddFeature(context, 680);
			break;
		}
	}

	public void AddWug(DataContext context, short medicineTemplateId, short specifyDuration = -1)
	{
		ItemKey wugItemKey = new ItemKey(8, 0, medicineTemplateId, -1);
		AddWug(context, wugItemKey, specifyDuration);
	}

	public void AddWug(DataContext context, ItemKey wugItemKey, short specifyDuration = -1)
	{
		Tester.Assert(wugItemKey.ItemType == 8);
		MedicineItem medicineItem = Config.Medicine.Instance[wugItemKey.TemplateId];
		Tester.Assert(medicineItem.ItemSubType == 802);
		int num = _eatingItems.IndexOfWug(medicineItem);
		if ((num >= 0) ? OfflineReplaceWug(context, num, wugItemKey, specifyDuration) : OfflineAddNewWug(context, wugItemKey, specifyDuration))
		{
			SetEatingItems(ref _eatingItems, context);
		}
		if (IsTaiwu())
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 158);
		}
	}

	public void RemoveWug(DataContext context, short medicineTemplateId)
	{
		MedicineItem medicineItem = Config.Medicine.Instance[medicineTemplateId];
		int num = _eatingItems.IndexOfWug(medicineItem);
		if (num >= 0)
		{
			ItemKey itemKey = _eatingItems.Get(num);
			_eatingItems.Clear(num);
			_eatingItems.SortWugs();
			SetEatingItems(ref _eatingItems, context);
			if (itemKey.IsValid())
			{
				DomainManager.Item.RemoveItem(context, itemKey);
			}
			Events.RaiseRemoveWug(context, _id, medicineItem.TemplateId);
		}
	}

	public void OnDeathTransferWugKings(DataContext context, Location charLocation)
	{
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		OnDeathTransferWugKings(context, list);
		InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		foreach (ItemKey item in list)
		{
			_inventory.OfflineAdd(item, 1);
			if (DomainManager.World.GetAdvancingMonthState() != 0)
			{
				monthlyNotificationCollection.AddWugKingParasitiferDead(item.ItemType, item.TemplateId, charLocation, _id);
			}
			else
			{
				instantNotificationCollection.AddWugKingParasitiferDead(item.ItemType, item.TemplateId, charLocation, _id);
			}
		}
	}

	public void OnDeathTransferWugKings(DataContext context, List<ItemKey> wugKings)
	{
		for (int i = 0; i < 9; i++)
		{
			ItemKey itemKey = _eatingItems.Get(i);
			if (EatingItems.IsWugKing(itemKey))
			{
				_eatingItems.Clear(i);
				wugKings.Add(itemKey);
				Events.RaiseRemoveWug(context, _id, itemKey.TemplateId);
			}
		}
	}

	public unsafe void ClearEatingItems(DataContext context)
	{
		Character taiwu = DomainManager.Taiwu.GetTaiwu();
		Location validLocation = taiwu.GetValidLocation();
		MapBlockData block = DomainManager.Map.GetBlock(validLocation);
		InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
		for (int num = 8; num >= 0; num--)
		{
			ItemKey itemKey = (ItemKey)_eatingItems.ItemKeys[num];
			if (EatingItems.IsWug(itemKey))
			{
				Events.RaiseRemoveWug(context, _id, itemKey.TemplateId);
			}
			if (EatingItems.IsWugKing(itemKey) && Template.AllowDropWugKing)
			{
				DomainManager.Map.AddBlockItem(context, block, itemKey, 1);
				if (DomainManager.Combat.GetIsPuppetCombat())
				{
					instantNotificationCollection.AddWugKingEscape2(itemKey.ItemType, itemKey.TemplateId, validLocation);
				}
				else
				{
					instantNotificationCollection.AddWugKingEscape1(itemKey.ItemType, itemKey.TemplateId, _templateId, validLocation);
				}
			}
			else if (itemKey.IsValid())
			{
				DomainManager.Item.RemoveItem(context, itemKey);
			}
			_eatingItems.Clear(num);
		}
		SetEatingItems(ref _eatingItems, context);
	}

	public unsafe void ClearSlotEatingItem(DataContext context, int index)
	{
		Character taiwu = DomainManager.Taiwu.GetTaiwu();
		Location validLocation = taiwu.GetValidLocation();
		MapBlockData block = DomainManager.Map.GetBlock(validLocation);
		InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
		Tester.Assert(index >= 0 && index < 9);
		ItemKey itemKey = (ItemKey)_eatingItems.ItemKeys[index];
		if (EatingItems.IsWug(itemKey))
		{
			Events.RaiseRemoveWug(context, _id, itemKey.TemplateId);
		}
		if (EatingItems.IsWugKing(itemKey) && Template.AllowDropWugKing)
		{
			DomainManager.Map.AddBlockItem(context, block, itemKey, 1);
			if (DomainManager.Combat.GetIsPuppetCombat())
			{
				instantNotificationCollection.AddWugKingEscape2(itemKey.ItemType, itemKey.TemplateId, validLocation);
			}
			else
			{
				instantNotificationCollection.AddWugKingEscape1(itemKey.ItemType, itemKey.TemplateId, _templateId, validLocation);
			}
		}
		else if (itemKey.IsValid())
		{
			DomainManager.Item.RemoveItem(context, itemKey);
		}
		_eatingItems.Clear(index);
		SetEatingItems(ref _eatingItems, context);
	}

	public unsafe short TryApplyAttachedPoison(DataContext context, ItemKey itemKey)
	{
		if (!ModificationStateHelper.IsActive(itemKey.ModificationState, 1) || !DomainManager.Item.PoisonEffects.TryGetValue(itemKey.Id, out var value))
		{
			return 0;
		}
		DomainManager.Item.SetPoisonsIdentified(context, itemKey, isIdentified: true);
		PoisonsAndLevels delta = value.GetAllPoisonsAndLevels();
		for (sbyte b = 0; b < 6; b++)
		{
			delta.Values[b] = (short)(delta.Values[b] * 10 * delta.Levels[b]);
		}
		ChangePoisoned(context, ref delta);
		short medicineTemplateId = value.GetMedicineTemplateId();
		ApplyMixedPoisonInstantEffects(context);
		if (IsTaiwu())
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 270);
		}
		return Config.Medicine.Instance[medicineTemplateId].Duration;
	}

	private void ApplyMixedPoisonInstantEffects(DataContext context)
	{
		for (sbyte b = 15; b <= 34; b++)
		{
			ApplyMixedPoisonInstantEffect(context, b);
		}
	}

	private void ApplyMixedPoisonInstantEffect(DataContext context, sbyte mixedPoisonType)
	{
		if (GetMixedPoisonTypeRelatedMarkCount(mixedPoisonType) == 0)
		{
			return;
		}
		short index = MixedPoisonType.ToMixPoisonEffectTemplateId(mixedPoisonType);
		MixPoisonEffectItem mixPoisonEffectItem = MixPoisonEffect.Instance[index];
		if (mixPoisonEffectItem.InstantEffect)
		{
			if (_creatingType == 1)
			{
				LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
				lifeRecordCollection.AddMixedPoisonEffectRecord(this, mixPoisonEffectItem);
			}
			sbyte b = MixedPoisonType.ToCombatSkillEquipType(mixedPoisonType);
			if (b != -1 && IsTaiwu())
			{
				DomainManager.Taiwu.ClearExceedCombatSkills(context);
				DomainManager.Global.InvokeGuidingTrigger(context, 237);
			}
		}
	}

	private void MakeExistingInjuriesWorse(DataContext context, bool isInnerInjury, sbyte delta)
	{
		Injuries injuries = GetInjuries();
		for (sbyte b = 0; b < 7; b++)
		{
			sbyte b2 = injuries.Get(b, isInnerInjury);
			if (b2 > 0)
			{
				injuries.Change(b, isInnerInjury, delta);
			}
		}
		SetInjuries(injuries, context);
	}

	public unsafe int GetMixedPoisonTypeRelatedMarkCount(sbyte mixedPoisonType)
	{
		sbyte[] array = MixedPoisonType.ToPoisonTypes[mixedPoisonType];
		PoisonInts poisoned = _poisoned;
		int num = 0;
		foreach (sbyte b in array)
		{
			sbyte b2 = PoisonsAndLevels.CalcPoisonedLevel(poisoned.Items[b]);
			if (b2 == 0 || HasPoisonImmunity(b))
			{
				return 0;
			}
			num += b2;
		}
		return num;
	}

	public int GetRealMixedPoisonTypeRelatedMarkCount(sbyte mixedPoisonType)
	{
		sbyte[] array = MixedPoisonType.ToPoisonTypes[mixedPoisonType];
		PoisonInts poisoned = _poisoned;
		int num = 0;
		foreach (sbyte b in array)
		{
			sbyte b2 = PoisonsAndLevels.CalcPoisonedLevel(poisoned[b]);
			if (b2 == 0 || GetPoisonImmunities()[b] || DomainManager.Extra.HasPoisonImmunity(_id, b))
			{
				return 0;
			}
			num += b2;
		}
		return num;
	}

	private void ApplyMedicineInstantEffect(DataContext context, ref MedicineEatingInstantEffect effect, int itemId)
	{
		switch (effect.EffectType)
		{
		case EMedicineEffectType.RecoverOuterInjury:
		{
			IReadOnlyList<sbyte> targetBodyParts = effect.TargetBodyParts;
			if (targetBodyParts != null && targetBodyParts.Count > 0)
			{
				CalcMedicineEffect_RecoverInjury(ref _injuries, effect.TargetBodyParts, inner: false, ref effect, itemId);
			}
			else
			{
				CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: false, ref effect, itemId);
			}
			SetInjuries(_injuries, context);
			break;
		}
		case EMedicineEffectType.RecoverInnerInjury:
		{
			IReadOnlyList<sbyte> targetBodyParts = effect.TargetBodyParts;
			if (targetBodyParts != null && targetBodyParts.Count > 0)
			{
				CalcMedicineEffect_RecoverInjury(ref _injuries, effect.TargetBodyParts, inner: true, ref effect, itemId);
			}
			else
			{
				CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: true, ref effect, itemId);
			}
			SetInjuries(_injuries, context);
			break;
		}
		case EMedicineEffectType.RecoverHealth:
			CalcMedicineEffect_RecoverHealth(ref _health, ref effect, itemId);
			SetHealth(_health, context);
			break;
		case EMedicineEffectType.ChangeDisorderOfQi:
			CalcMedicineEffect_RecoverDisorderOfQi(ref _disorderOfQi, ref effect, itemId);
			SetDisorderOfQi(_disorderOfQi, context);
			break;
		case EMedicineEffectType.DetoxPoison:
			CalcMedicineEffect_DetoxPoison(ref _poisoned, ref effect, itemId);
			SetPoisoned(ref _poisoned, context);
			break;
		case EMedicineEffectType.DetoxWug:
		{
			sbyte detoxWugType2 = effect.DetoxWugType;
			ApplyMedicineInstantEffect_DetoxWug(context, detoxWugType2, effect.Grade);
			break;
		}
		case EMedicineEffectType.ApplyPoison:
		{
			CalcMedicineEffect_ApplyPoison(ref _poisoned, ref effect, itemId);
			SetPoisoned(ref _poisoned, context);
			ApplyMixedPoisonInstantEffects(context);
			sbyte detoxWugType = effect.DetoxWugType;
			ApplyMedicineInstantEffect_DetoxWug(context, detoxWugType, effect.Grade);
			break;
		}
		}
	}

	public void CalcMedicineEffect_RecoverHealth(ref short health, ref MedicineEatingInstantEffect effect, int itemId)
	{
		int delta = CalcMedicineEffectDelta(GetLeftMaxHealth(), effect.EffectValue, effect.EffectIsPercentage, itemId);
		health = CalcChangedHealth(health, delta);
	}

	public int CalcMedicineHealInjuryTimes(int effectValue, int itemId)
	{
		CValuePercent cValuePercent = GetSpecialEffectModifiedMedicineEffectValue(100, itemId);
		return Math.Max(effectValue * cValuePercent, 1);
	}

	public int GetSpecialEffectModifiedMedicineEffectValue(int effectValue, int itemId)
	{
		int extraAddPercent = 0;
		if (itemId >= 0 && DomainManager.Item.TryGetElement_MedicineExtraAddPercent(itemId, out var value))
		{
			extraAddPercent = value;
		}
		return DomainManager.SpecialEffect.ModifyValue(_id, 260, effectValue, -1, -1, -1, 0, extraAddPercent);
	}

	public int GetTotalMedicineEffectValue(EatingItems eatingItems, EMedicineEffectSubType subType)
	{
		int num = 0;
		for (int i = 0; i < 9; i++)
		{
			ItemKey item = eatingItems.GetItem(i);
			if (item.IsValid() && item.ItemType == 8)
			{
				MedicineItem medicineItem = Config.Medicine.Instance[item.TemplateId];
				if (medicineItem.EffectSubType == subType)
				{
					int specialEffectModifiedMedicineEffectValue = GetSpecialEffectModifiedMedicineEffectValue(medicineItem.EffectValue, item.Id);
					num += specialEffectModifiedMedicineEffectValue;
				}
			}
		}
		return num;
	}

	public int CalcMedicineEffectDelta(int fullRangeValue, short effectValue, bool isPercentage, int itemId)
	{
		return GetSpecialEffectModifiedMedicineEffectValue(EMedicineEffectSubTypeExtension.EffectValue(fullRangeValue, effectValue, isPercentage), itemId);
	}

	public int CalcMedicineEffectDelta_RecoverDisorderOfQi(short effectValue, bool isPercentage, int itemId)
	{
		return -CalcMedicineEffectDelta(DisorderLevelOfQi.MaxValue, effectValue, isPercentage, itemId);
	}

	public void CalcMedicineEffect_RecoverDisorderOfQi(ref short disorderOfQi, ref MedicineEatingInstantEffect effect, int itemId)
	{
		int delta = CalcMedicineEffectDelta_RecoverDisorderOfQi(effect.EffectValue, effect.EffectIsPercentage, itemId);
		disorderOfQi = CalcChangedDisorderOfQiWithoutEffect(disorderOfQi, delta);
	}

	public unsafe void CalcMedicineEffect_DetoxPoison(ref PoisonInts poison, ref MedicineEatingInstantEffect effect, int itemId)
	{
		sbyte poisonType = effect.PoisonType;
		sbyte b = (sbyte)effect.EffectThresholdValue;
		if (b >= PoisonsAndLevels.CalcPoisonedLevel(poison.Items[poisonType]))
		{
			int delta = -CalcMedicineEffectDelta(poison.Items[poisonType], effect.EffectValue, effect.EffectIsPercentage, itemId);
			CalcChangedPoisoned(ref poison, poisonType, b, delta);
		}
	}

	public unsafe void CalcMedicineEffect_ApplyPoison(ref PoisonInts poison, ref MedicineEatingInstantEffect effect, int itemId)
	{
		sbyte poisonType = effect.PoisonType;
		sbyte b = (sbyte)effect.EffectThresholdValue;
		int num = CalcMedicineEffectDelta(poison.Items[poisonType], effect.EffectValue, effect.EffectIsPercentage, itemId);
		short delta = PoisonsAndLevels.CalcApplyItemPoisonAmount((short)num, b);
		CalcChangedPoisoned(ref poison, poisonType, b, delta);
	}

	private void ApplyTeaWineInstantEffect(DataContext context, TeaWineItem config)
	{
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			short directChangeOfQiDisorder = config.DirectChangeOfQiDisorder;
			if (config.ItemSubType == 900)
			{
				if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(66))
				{
					int num = ProfessionSkillHandle.TeaTasterSkill_GetActionPointGained();
					int val = GlobalConfig.Instance.ProfessionSkillRecoverActionPointLimit - num;
					int actionPointRecover = config.ActionPointRecover;
					int num2 = Math.Min(actionPointRecover, val);
					ProfessionSkillHandle.TeaTasterSkill_SetActionPointGained(context, num + num2);
					DomainManager.Extra.ChangeActionPoint(context, num2);
					if (num2 > 0)
					{
						DomainManager.World.GetInstantNotificationCollection().AddDrinkTeaRecharge(_id, num2 / 10);
					}
				}
				ChangeDisorderOfQiRandomRecovery(context, directChangeOfQiDisorder);
			}
			else if (!DomainManager.Extra.IsProfessionalSkillUnlocked(7, 1))
			{
				ChangeDisorderOfQiRandomRecovery(context, directChangeOfQiDisorder);
			}
		}
		else
		{
			ChangeDisorderOfQiRandomRecovery(context, config.DirectChangeOfQiDisorder);
		}
	}

	private void ApplyFoodInstantEffect(DataContext context, FoodItem config)
	{
		ChangeCurrMainAttributes(context, config.MainAttributesRegen);
	}

	public void CalcMedicineEffect_RecoverInjury(ref Injuries injuries, IRandomSource random, bool inner, ref MedicineEatingInstantEffect config, int itemId)
	{
		List<sbyte> list = ObjectPool<List<sbyte>>.Instance.Get();
		List<sbyte> list2 = ObjectPool<List<sbyte>>.Instance.Get();
		int num = CalcMedicineHealInjuryTimes(config.InjuryRecoveryTimes, itemId);
		while (num > 0)
		{
			list2.Clear();
			int num2 = 0;
			for (sbyte b = 0; b < 7; b++)
			{
				sbyte b2 = injuries.Get(b, inner);
				if (b2 <= config.EffectThresholdValue && b2 > 0 && !list.Contains(b))
				{
					if (b2 > num2)
					{
						num2 = b2;
						list2.Clear();
					}
					if (b2 == num2)
					{
						list2.Add(b);
					}
				}
			}
			if (list2.Count == 0)
			{
				break;
			}
			int num3 = Math.Min(num, list2.Count);
			num -= num3;
			foreach (sbyte item in RandomUtils.GetRandomUnrepeated(random, num3, list2))
			{
				list.Add(item);
			}
		}
		CalcMedicineEffect_RecoverInjury(ref injuries, list, inner, ref config, itemId);
		ObjectPool<List<sbyte>>.Instance.Return(list);
		ObjectPool<List<sbyte>>.Instance.Return(list2);
	}

	public void CalcMedicineEffect_RecoverInjury(ref Injuries injuries, IReadOnlyList<sbyte> bodyParts, bool inner, ref MedicineEatingInstantEffect config, int itemId)
	{
		foreach (sbyte bodyPart in bodyParts)
		{
			int specialEffectModifiedMedicineEffectValue = GetSpecialEffectModifiedMedicineEffectValue(config.EffectValue, itemId);
			injuries.Change(bodyPart, inner, -specialEffectModifiedMedicineEffectValue);
		}
	}

	private void ApplyMedicineInstantEffect_DetoxWug(DataContext context, sbyte wugType, sbyte medicineGrade)
	{
		int num = _eatingItems.IndexOfWug(wugType);
		if (num >= 0)
		{
			short deltaWugDuration = GameData.Domains.Item.Medicine.GetDeltaWugDuration(medicineGrade);
			short templateId = _eatingItems.Get(num).TemplateId;
			_eatingItems.ChangeDuration(context, num, deltaWugDuration);
			SetEatingItems(ref _eatingItems, context);
			if (_eatingItems.Get(num) == ItemKey.Invalid)
			{
				Events.RaiseRemoveWug(context, _id, templateId);
			}
		}
	}

	private unsafe void OfflineApplyTopicalMedicineInternal(IRandomSource random, MedicineItem config, bool reduceMainAttribute = true, int itemId = -1)
	{
		MedicineEatingInstantEffect config2 = new MedicineEatingInstantEffect(config);
		bool inner = config2.EffectType == EMedicineEffectType.RecoverInnerInjury;
		CalcMedicineEffect_RecoverInjury(ref _injuries, random, inner, ref config2, itemId);
		sbyte requiredMainAttributeType = config.RequiredMainAttributeType;
		if (requiredMainAttributeType >= 0 && reduceMainAttribute)
		{
			sbyte requiredMainAttributeValue = config.RequiredMainAttributeValue;
			MainAttributes currMainAttributes = GetCurrMainAttributes();
			short num = currMainAttributes.Items[requiredMainAttributeType];
			if (num < requiredMainAttributeValue)
			{
				AdaptableLog.TagWarning($"Character {_id}", $"Current main attribute {requiredMainAttributeType} ({num}/{requiredMainAttributeValue}) is not enough to apply topical medicine {config.Name}.");
			}
			else
			{
				ref short reference = ref _currMainAttributes.Items[requiredMainAttributeType];
				reference -= requiredMainAttributeValue;
			}
		}
	}

	private bool OfflineReplaceWug(DataContext context, int index, ItemKey wugItemKey, short specifyDuration = -1)
	{
		ItemKey itemKey = _eatingItems.Get(index);
		if (!EatingItems.IsWug(itemKey) || !EatingItems.IsWug(wugItemKey))
		{
			throw new Exception($"cannot replace {itemKey} to {wugItemKey} as wug");
		}
		short duration = _eatingItems.GetDuration(index);
		MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
		MedicineItem medicineItem2 = Config.Medicine.Instance[wugItemKey.TemplateId];
		_eatingItems.Clear(index);
		_eatingItems.Set(index, wugItemKey, (specifyDuration < 0) ? duration : specifyDuration);
		Events.RaiseRemoveWug(context, _id, medicineItem.TemplateId);
		Events.RaiseAddWug(context, _id, medicineItem2.TemplateId, medicineItem.TemplateId);
		if (itemKey.IsValid())
		{
			DomainManager.Item.RemoveItem(context, itemKey);
		}
		return true;
	}

	private unsafe bool OfflineAddNewWug(DataContext context, ItemKey wugItemKey, short specifyDuration = -1)
	{
		sbyte slotForNewWug = _eatingItems.GetSlotForNewWug();
		if (slotForNewWug < 0)
		{
			throw new Exception($"Character {_id}: There is no potential available eating slot");
		}
		MedicineItem medicineItem = Config.Medicine.Instance[wugItemKey.TemplateId];
		if (((ItemKey)_eatingItems.ItemKeys[slotForNewWug]).IsValid())
		{
			_eatingItems.Clear(slotForNewWug);
		}
		_eatingItems.Set(slotForNewWug, wugItemKey, (specifyDuration < 0) ? medicineItem.Duration : specifyDuration);
		Events.RaiseAddWug(context, _id, wugItemKey.TemplateId, -1);
		return true;
	}

	public void ApplyLoopingExtraNeiliAllocationProgressModify(DataContext context, int[] extraNeiliAllocationProgress)
	{
		int[] extraNeiliAllocationProgress2 = GetExtraNeiliAllocationProgress();
		NeiliAllocation delta = default(NeiliAllocation);
		for (int i = 0; i < 4; i++)
		{
			int num = extraNeiliAllocationProgress2[i];
			int neiliAllocationMaxProgress = GetNeiliAllocationMaxProgress();
			int num2 = extraNeiliAllocationProgress[i];
			if (num2 > 0 && num >= neiliAllocationMaxProgress)
			{
				num2 = 0;
			}
			extraNeiliAllocationProgress2[i] = Math.Max(0, num + num2);
			int newProgress = extraNeiliAllocationProgress2[i];
			int num3 = CalculateDeltaNeiliAllocation(num, newProgress);
			delta[i] = (short)num3;
		}
		SetExtraNeiliAllocationProgressWithHooks(extraNeiliAllocationProgress2, context);
		ChangeExtraNeiliAllocation(context, delta);
	}

	private static int CalculateDeltaNeiliAllocation(int currentProgress, int newProgress)
	{
		if (newProgress > currentProgress)
		{
			return GetNeiliAllocationProgressMilestoneCount(currentProgress, newProgress);
		}
		return -GetNeiliAllocationProgressMilestoneCount(newProgress, currentProgress);
	}

	[Obsolete]
	private static List<int> GenerateNeiliAllocationProgressMinestones(int currentProgress, int newProgress)
	{
		int num = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatio * 100;
		int num2 = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatioGrowth * 100;
		int num3 = 0;
		int num4 = num;
		List<int> list = new List<int>();
		while (num3 <= newProgress)
		{
			if (num3 > currentProgress)
			{
				list.Add(num3);
			}
			num3 += num4;
			num4 += num2;
		}
		return list;
	}

	private static int GetNeiliAllocationProgressMilestoneCount(int currentProgress, int newProgress)
	{
		int num = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatio * 100;
		int num2 = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatioGrowth * 100;
		int num3 = 0;
		int num4 = num;
		int num5 = 0;
		while (num3 <= newProgress)
		{
			if (num3 > currentProgress)
			{
				num5++;
			}
			num3 += num4;
			num4 += num2;
		}
		return num5;
	}

	private static int GetNeiliAllocationProgressMilestoneByIndex(int currentProgress, int newProgress, int index)
	{
		int num = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatio * 100;
		int num2 = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatioGrowth * 100;
		int num3 = 0;
		int num4 = num;
		int num5 = -1;
		while (num3 <= newProgress)
		{
			if (num3 > currentProgress)
			{
				num5++;
				if (num5 == index)
				{
					return num3;
				}
			}
			num3 += num4;
			num4 += num2;
		}
		throw new ArgumentOutOfRangeException("index", "下标超出了可用进度节点的范围");
	}

	public static int GetExtraNeiliAllocationByProgress(int currentProgress)
	{
		int num = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatio * 100;
		int num2 = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatioGrowth * 100;
		int num3 = 0;
		int num4 = num;
		int num5 = 0;
		while (num3 <= currentProgress)
		{
			if (num3 > 0)
			{
				num5++;
			}
			num3 += num4;
			num4 += num2;
		}
		return num5;
	}

	public static int GetNeiliAllocationMaxProgress()
	{
		short maxExtraNeiliAllocation = GlobalConfig.Instance.MaxExtraNeiliAllocation;
		return GetExtraNeiliAllocationProgressByExtraNeiliAllocation(maxExtraNeiliAllocation);
	}

	public static int GetExtraNeiliAllocationProgressByExtraNeiliAllocation(int extraNeiliAllocation)
	{
		int num = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatio * 100;
		int num2 = GlobalConfig.Instance.ExtraNeiliAllocationFromProgressRatioGrowth * 100;
		return num * extraNeiliAllocation + num2 * (extraNeiliAllocation * (extraNeiliAllocation - 1)) / 2;
	}

	public unsafe void SetExtraNeiliAllocationAndProgress(DataContext context, int[] extraNeiliAllocationProgress, bool canOverMax = false)
	{
		int neiliAllocationMaxProgress = GetNeiliAllocationMaxProgress();
		NeiliAllocation extraNeiliAllocation = default(NeiliAllocation);
		extraNeiliAllocation.Initialize();
		for (int i = 0; i < 4; i++)
		{
			int currentProgress = (canOverMax ? extraNeiliAllocationProgress[i] : Math.Clamp(extraNeiliAllocationProgress[i], 0, neiliAllocationMaxProgress));
			extraNeiliAllocation.Items[i] = (short)GetExtraNeiliAllocationByProgress(currentProgress);
		}
		SetExtraNeiliAllocationProgressWithHooks(extraNeiliAllocationProgress, context);
		SetExtraNeiliAllocation(extraNeiliAllocation, context);
	}

	public unsafe short AddExtraNeiliAllocationProgressToGainExtraNeiliAllocation(DataContext context, byte neiliAllocationType, int deltaNeiliAllocation, bool allowOverMax = false)
	{
		int newProgress = GetNeiliAllocationMaxProgress();
		if (allowOverMax)
		{
			newProgress = int.MaxValue;
		}
		int[] extraNeiliAllocationProgress = GetExtraNeiliAllocationProgress();
		int neiliAllocationProgressMilestoneCount = GetNeiliAllocationProgressMilestoneCount(extraNeiliAllocationProgress[neiliAllocationType], newProgress);
		int num = Math.Min(neiliAllocationProgressMilestoneCount - 1, deltaNeiliAllocation - 1);
		int neiliAllocationProgressMilestoneByIndex = GetNeiliAllocationProgressMilestoneByIndex(extraNeiliAllocationProgress[neiliAllocationType], newProgress, num);
		NeiliAllocation extraNeiliAllocation = GetExtraNeiliAllocation();
		extraNeiliAllocationProgress[neiliAllocationType] = neiliAllocationProgressMilestoneByIndex;
		short num2 = (short)(num + 1);
		ref short reference = ref extraNeiliAllocation.Items[(int)neiliAllocationType];
		reference += num2;
		SetExtraNeiliAllocation(extraNeiliAllocation, context);
		SetExtraNeiliAllocationProgressWithHooks(extraNeiliAllocationProgress, context);
		return num2;
	}

	public void SetExtraNeiliAllocationProgressWithHooks(int[] extraNeiliAllocationProgress, DataContext context)
	{
		SetExtraNeiliAllocationProgress(extraNeiliAllocationProgress, context);
		CheckExtraNeiliAllocationMaxAchievements(extraNeiliAllocationProgress, context);
	}

	private void CheckExtraNeiliAllocationMaxAchievements(int[] extraNeiliAllocationProgress, DataContext context)
	{
		if (!IsTaiwu())
		{
			return;
		}
		int neiliAllocationMaxProgress = GetNeiliAllocationMaxProgress();
		for (int i = 0; i < 4; i++)
		{
			if (extraNeiliAllocationProgress[i] >= neiliAllocationMaxProgress)
			{
				if (1 == 0)
				{
				}
				short num = i switch
				{
					0 => 83, 
					1 => 84, 
					2 => 85, 
					_ => 86, 
				};
				if (1 == 0)
				{
				}
				short statId = num;
				AchievementManager.RequestSetStat(context, statId, 1);
			}
		}
	}

	public sbyte GetFameType()
	{
		sbyte fameType = FameType.GetFameType(GetFame());
		if (fameType != 3)
		{
			return fameType;
		}
		return (sbyte)(IsBothGoodAndBad() ? (-2) : 3);
	}

	public void RecordFameAction(DataContext context, short fameActionId, int targetCharId = -1, short fameMultiplier = 1, bool jumpAccordingToTargetFame = true)
	{
		FameActionItem fameActionItem = FameAction.Instance[fameActionId];
		if (targetCharId >= 0 && fameActionItem.HasJump && jumpAccordingToTargetFame)
		{
			sbyte targetFameType = 3;
			if (DomainManager.Character.TryGetElement_Objects(targetCharId, out var element))
			{
				targetFameType = element.GetFameType();
			}
			else
			{
				DeadCharacter deadCharacter = DomainManager.Character.TryGetDeadCharacter(targetCharId);
				if (deadCharacter != null)
				{
					targetFameType = deadCharacter.FameType;
				}
			}
			RecordFameAction(context, fameActionId, targetFameType, fameMultiplier);
		}
		else
		{
			RecordFameActionInternal(context, fameActionId, fameMultiplier);
		}
	}

	public void RecordFameAction(DataContext context, short fameActionId, sbyte targetFameType, short fameMultiplier = 1)
	{
		FameActionItem fameActionItem = FameAction.Instance[fameActionId];
		if (targetFameType >= 0 && fameActionItem.HasJump)
		{
			fameActionId = ((targetFameType == 3 || targetFameType == -2) ? fameActionItem.NormalJumpId : ((targetFameType >= 3) ? fameActionItem.GoodJumpId : fameActionItem.BadJumpId));
			if (fameActionId < 0)
			{
				return;
			}
		}
		RecordFameActionInternal(context, fameActionId, fameMultiplier);
	}

	private bool IsBothGoodAndBad()
	{
		if (_creatingType != 1)
		{
			return false;
		}
		var (num, num2) = SharedMethods.GetFame(_featureIds, _fameActionRecords, _organizationInfo, DomainManager.World.GetCurrDate(), IsTaiwu());
		return num + num2 >= GlobalConfig.Instance.FameAbsValueForBothGoodAndBad;
	}

	private void RecordFameActionInternal(DataContext context, short fameActionId, short fameMultiplier)
	{
		FameActionItem fameActionItem = FameAction.Instance[fameActionId];
		int currDate = DomainManager.World.GetCurrDate();
		int num = -1;
		int i = 0;
		for (int num2 = _fameActionRecords.Count; i < num2; i++)
		{
			FameActionRecord fameActionRecord = _fameActionRecords[i];
			if (fameActionRecord.EndDate <= currDate)
			{
				CollectionUtils.SwapAndRemove(_fameActionRecords, i);
				i--;
				num2--;
			}
			else if (fameActionRecord.Id == fameActionId)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			FameActionRecord value = _fameActionRecords[num];
			int num3 = value.Value + fameActionItem.Fame * fameMultiplier;
			int num4 = fameActionItem.Fame * fameActionItem.MaxStackCount;
			num3 = ((fameActionItem.Fame <= 0) ? ((num3 < num4) ? num4 : num3) : ((num3 > num4) ? num4 : num3));
			value.Value = (short)num3;
			if (fameActionItem.RepeatType == 0)
			{
				value.EndDate = currDate + fameActionItem.Duration;
			}
			else
			{
				value.EndDate += fameActionItem.Duration;
			}
			_fameActionRecords[num] = value;
		}
		else
		{
			short value2 = (short)(fameActionItem.Fame * Math.Min(fameMultiplier, fameActionItem.MaxStackCount));
			FameActionRecord item = new FameActionRecord(fameActionId, value2, currDate + fameActionItem.Duration);
			_fameActionRecords.Add(item);
		}
		if (DomainManager.Extra.IsCharacterCanGetExtraLegacyPoints(_id))
		{
			switch (Config.Organization.Instance[_organizationInfo.OrgTemplateId].Goodness)
			{
			case 1:
				DomainManager.Extra.AddSectJieqingNpcExtraLegacyPoints(context, _id, fameActionItem.GoodSectExtraLegacyPoint);
				break;
			case -1:
				DomainManager.Extra.AddSectJieqingNpcExtraLegacyPoints(context, _id, fameActionItem.EvilSectExtraLegacyPoint);
				break;
			default:
				DomainManager.Extra.AddSectJieqingNpcExtraLegacyPoints(context, _id, (fameActionItem.EvilSectExtraLegacyPoint + fameActionItem.GoodSectExtraLegacyPoint) / 2);
				break;
			}
		}
		SetFameActionRecords(_fameActionRecords, context);
		Events.RaiseFameActionRecorded(context, this, fameActionId);
	}

	public bool AddFeature(DataContext context, short featureId, bool removeMutexFeature = false)
	{
		bool flag = OfflineAddFeature(featureId, removeMutexFeature);
		if (flag)
		{
			SetFeatureIds(_featureIds, context);
			Events.RaiseCharacterFeatureAdded(context, this, featureId);
		}
		return flag;
	}

	public void RevertFeatures(DataContext context, List<ShortListModification> modifications)
	{
		for (int num = modifications.Count - 1; num >= 0; num--)
		{
			ShortListModification shortListModification = modifications[num];
			if (shortListModification.ModificationType == 0)
			{
				if (shortListModification.Index < _featureIds.Count && _featureIds[shortListModification.Index] == shortListModification.Element)
				{
					_featureIds.RemoveAt(shortListModification.Index);
				}
				else
				{
					_featureIds.Remove(shortListModification.Element);
				}
			}
			else if (shortListModification.Index <= _featureIds.Count)
			{
				_featureIds.Insert(shortListModification.Index, shortListModification.Element);
			}
			else
			{
				_featureIds.Add(shortListModification.Element);
			}
		}
		CheckForMutexFeatures();
		SetFeatureIds(_featureIds, context);
	}

	public void RemoveFeature(DataContext context, short featureId)
	{
		if (_featureIds.Remove(featureId))
		{
			SetFeatureIds(_featureIds, context);
			Events.RaiseCharacterFeatureRemoved(context, this, featureId);
		}
	}

	public void ClearGeneticFeatures(DataContext context)
	{
		for (int num = _featureIds.Count - 1; num >= 0; num--)
		{
			short num2 = _featureIds[num];
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[num2];
			if (characterFeatureItem.GeneticProb != 0)
			{
				_featureIds.RemoveAt(num);
				DomainManager.SpecialEffect.RemoveFeatureEffect(context, _id, num2);
			}
		}
		SetFeatureIds(_featureIds, context);
	}

	public bool RemoveFeatureGroup(DataContext context, short featureGroupId)
	{
		CharacterFeature instance = CharacterFeature.Instance;
		int i = 0;
		for (int count = _featureIds.Count; i < count; i++)
		{
			short index = _featureIds[i];
			CharacterFeatureItem characterFeatureItem = instance[index];
			if (characterFeatureItem.MutexGroupId == featureGroupId)
			{
				_featureIds.RemoveAt(i);
				SetFeatureIds(_featureIds, context);
				return true;
			}
		}
		return false;
	}

	public short GetGroupFeature(short featureGroupId)
	{
		CharacterFeature instance = CharacterFeature.Instance;
		int i = 0;
		for (int count = _featureIds.Count; i < count; i++)
		{
			short num = _featureIds[i];
			short mutexGroupId = instance[num].MutexGroupId;
			if (mutexGroupId == featureGroupId)
			{
				return num;
			}
		}
		return -1;
	}

	public void CalcGroupFeatures(Dictionary<short, short> groupToFeatures)
	{
		groupToFeatures.Clear();
		int i = 0;
		for (int count = _featureIds.Count; i < count; i++)
		{
			short num = _featureIds[i];
			short mutexGroupId = CharacterFeature.Instance[num].MutexGroupId;
			if (mutexGroupId >= 0)
			{
				groupToFeatures.Add(mutexGroupId, num);
			}
		}
	}

	public bool ChangeFeatureByWugKing(IRandomSource random)
	{
		Dictionary<short, short> dictionary = ObjectPool<Dictionary<short, short>>.Instance.Get();
		List<short> list = ObjectPool<List<short>>.Instance.Get();
		List<short> list2 = ObjectPool<List<short>>.Instance.Get();
		List<short> list3 = ObjectPool<List<short>>.Instance.Get();
		List<short> list4 = ObjectPool<List<short>>.Instance.Get();
		CalcGroupFeatures(dictionary);
		list.Clear();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		foreach (CharacterFeatureItem item in (IEnumerable<CharacterFeatureItem>)CharacterFeature.Instance)
		{
			if (!item.IsNormal() || item.IsNeutral())
			{
				continue;
			}
			if (dictionary.TryGetValue(item.MutexGroupId, out var value))
			{
				if (value == item.TemplateId)
				{
					if (item.IsGood())
					{
						(item.IsLowest() ? list4 : list3).Add(item.TemplateId);
					}
					else if (item.IsBad() && !item.IsHighest())
					{
						list2.Add(item.TemplateId);
					}
				}
			}
			else if (item.IsBad() && item.IsLowest())
			{
				list.Add(item.TemplateId);
			}
		}
		bool flag = true;
		if (list.Count > 0)
		{
			_featureIds.Add(list.GetRandom(random));
		}
		else if (list2.Count > 0)
		{
			short random2 = list2.GetRandom(random);
			_featureIds.Remove(random2);
			_featureIds.Add(CharacterFeature.Instance[random2].Upgrade().TemplateId);
		}
		else if (list3.Count > 0)
		{
			short random3 = list3.GetRandom(random);
			_featureIds.Remove(random3);
			_featureIds.Add(CharacterFeature.Instance[random3].Degrade().TemplateId);
		}
		else if (list4.Count > 0)
		{
			_featureIds.Remove(list4.GetRandom(random));
		}
		else
		{
			flag = false;
		}
		ObjectPool<Dictionary<short, short>>.Instance.Return(dictionary);
		ObjectPool<List<short>>.Instance.Return(list);
		ObjectPool<List<short>>.Instance.Return(list2);
		ObjectPool<List<short>>.Instance.Return(list3);
		ObjectPool<List<short>>.Instance.Return(list4);
		if (flag)
		{
			_featureIds.Sort(CharacterFeatureHelper.FeatureComparer);
		}
		return flag;
	}

	public int GetFeatureMedalValue(sbyte medalType)
	{
		int result = CharacterFeatureHelper.CalcFeatureMedalValue(_featureIds, medalType);
		if (medalType == 2)
		{
			result *= CalcMysteryBonus(ECharacterPropertyReferencedType.Wisdom);
		}
		return result;
	}

	public bool IsCompletelyInfected()
	{
		return _organizationInfo.OrgTemplateId == 20;
	}

	public bool IsPartiallyInfected()
	{
		return GetGroupFeature(209) == 210;
	}

	public bool HasVirginity()
	{
		return _featureIds.Contains(196);
	}

	public void LoseVirginity(DataContext context)
	{
		AddFeature(context, 197, removeMutexFeature: true);
	}

	public void GetInscribableFeatureIds(List<short> featureIds)
	{
		int i = 0;
		for (int count = _featureIds.Count; i < count; i++)
		{
			short num = _featureIds[i];
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[num];
			if (characterFeatureItem.Inscribable)
			{
				featureIds.Add(num);
			}
		}
	}

	public List<short> GetChickenFeatures()
	{
		return _featureIds.Where((short f) => CharacterFeature.Instance[f].IsChickenFeature).ToList();
	}

	public CValueModifyDelta GetFeatureBonusHealOuterInjury()
	{
		int num = 0;
		foreach (short featureId in _featureIds)
		{
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
			if (characterFeatureItem.HealOuterBonus != 0)
			{
				num += characterFeatureItem.HealOuterBonus;
			}
		}
		return new CValueModifyDelta(EDataModifyType.AddPercent, num);
	}

	public CValueModifyDelta GetFeatureBonusHealInnerInjury()
	{
		int num = 0;
		foreach (short featureId in _featureIds)
		{
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
			if (characterFeatureItem.HealInnerBonus != 0)
			{
				num += characterFeatureItem.HealInnerBonus;
			}
		}
		return new CValueModifyDelta(EDataModifyType.AddPercent, num);
	}

	public CValueModifyDelta GetFeatureBonusDetoxPoison(sbyte poisonType)
	{
		return new CValueModifyDelta(EDataModifyType.AddPercent, GetFeatureBonusDetoxPoisonValue(poisonType));
	}

	public CValueModifyDelta GetFeatureBonusAttachPoison(sbyte poisonType)
	{
		return new CValueModifyDelta(EDataModifyType.AddPercent, GetFeatureBonusAttachPoisonValue(poisonType));
	}

	public int GetFeatureBonusDetoxPoisonValue(sbyte poisonType)
	{
		int num = 0;
		foreach (short featureId in _featureIds)
		{
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
			if (characterFeatureItem.DetoxPoisonBonus == poisonType)
			{
				num += GlobalConfig.Instance.SolarTermAddHealPoison;
			}
		}
		return num;
	}

	public int GetFeatureBonusAttachPoisonValue(sbyte poisonType)
	{
		int num = 0;
		foreach (short featureId in _featureIds)
		{
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
			if (characterFeatureItem.AttachPoisonBonus == poisonType)
			{
				num += GlobalConfig.Instance.SolarTermAddPoisonEffect;
			}
		}
		return num;
	}

	private bool OfflineAddFeature(short featureId, bool removeMutexFeature, bool removeLowerOnly = false)
	{
		CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
		if (characterFeatureItem.Gender != -1 && characterFeatureItem.Gender != _gender)
		{
			return false;
		}
		short mutexGroupId = characterFeatureItem.MutexGroupId;
		bool flag = false;
		int i = 0;
		for (int count = _featureIds.Count; i < count; i++)
		{
			short index = _featureIds[i];
			CharacterFeatureItem characterFeatureItem2 = CharacterFeature.Instance[index];
			if (characterFeatureItem2.MutexGroupId == mutexGroupId)
			{
				if (!removeMutexFeature)
				{
					return false;
				}
				if (removeLowerOnly && characterFeatureItem2.Level >= characterFeatureItem.Level)
				{
					return false;
				}
				_featureIds[i] = featureId;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			int num = _featureIds.BinarySearch(featureId, CharacterFeatureHelper.FeatureComparer);
			if (num < 0)
			{
				num = ~num;
			}
			if (num >= _featureIds.Count)
			{
				_featureIds.Add(featureId);
			}
			else
			{
				_featureIds.Insert(num, featureId);
			}
		}
		return true;
	}

	private void CheckForMutexFeatures()
	{
		CharacterFeature instance = CharacterFeature.Instance;
		int count = _featureIds.Count;
		HashSet<short> hashSet = new HashSet<short>(count);
		for (int i = 0; i < count; i++)
		{
			short index = _featureIds[i];
			short mutexGroupId = instance[index].MutexGroupId;
			if (!hashSet.Add(mutexGroupId))
			{
				throw new Exception($"Character {_id}: contains mutex features: {mutexGroupId}");
			}
		}
	}

	public bool IsLoseConsummateBonusByFeature()
	{
		return _featureIds.Any((short f) => CharacterFeature.Instance[f].LoseConsummateBonus);
	}

	public bool NeedHealAction(EHealActionType type)
	{
		if (1 == 0)
		{
		}
		bool result = type switch
		{
			EHealActionType.Healing => _injuries.HasAnyInjury(), 
			EHealActionType.Detox => _poisoned.IsNonZero(), 
			EHealActionType.Breathing => _disorderOfQi > 0, 
			EHealActionType.Recover => _health < GetLeftMaxHealth(), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public int CalcHealCostHerb(EHealActionType type, bool isExpensiveHeal = false)
	{
		if (1 == 0)
		{
		}
		int num = type switch
		{
			EHealActionType.Healing => CombatDomain.GetHealInjuryCostHerb(_injuries), 
			EHealActionType.Detox => CombatDomain.GetHealPoisonCostHerb(_poisoned), 
			EHealActionType.Breathing => CombatDomain.GetHealQiDisorderCostHerb(_disorderOfQi), 
			EHealActionType.Recover => CombatDomain.GetHealHealthCostHerb(GetHealthType()), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
		if (1 == 0)
		{
		}
		int num2 = num;
		return isExpensiveHeal ? (2 * num2) : num2;
	}

	public int CalcHealCostMoney(EHealActionType type, sbyte doctorBehaviorType, bool isExpensiveHeal = false)
	{
		if (1 == 0)
		{
		}
		int num = type switch
		{
			EHealActionType.Healing => CombatDomain.GetHealInjuryCostMoney(_injuries, doctorBehaviorType), 
			EHealActionType.Detox => CombatDomain.GetHealPoisonCostMoney(_poisoned, doctorBehaviorType), 
			EHealActionType.Breathing => CombatDomain.GetHealQiDisorderCostMoney(_disorderOfQi, doctorBehaviorType), 
			EHealActionType.Recover => CombatDomain.GetHealHealthCostMoney(GetHealthType(), doctorBehaviorType), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
		if (1 == 0)
		{
		}
		int num2 = num;
		return isExpensiveHeal ? (2 * num2) : num2;
	}

	public int CalcHealCostSpiritualDebt(EHealActionType type)
	{
		if (1 == 0)
		{
		}
		int result = type switch
		{
			EHealActionType.Healing => CombatDomain.GetHealInjuryCostSpiritualDebt(_injuries), 
			EHealActionType.Detox => CombatDomain.GetHealPoisonCostSpiritualDebt(_poisoned), 
			EHealActionType.Breathing => CombatDomain.GetHealQiDisorderCostSpiritualDebt(_disorderOfQi), 
			EHealActionType.Recover => CombatDomain.GetHealHealthCostSpiritualDebt(GetHealthType()), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public int CalcHealAttainment(EHealActionType type)
	{
		LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
		if (1 == 0)
		{
		}
		short result = type switch
		{
			EHealActionType.Healing => lifeSkillAttainments[8], 
			EHealActionType.Detox => lifeSkillAttainments[9], 
			EHealActionType.Breathing => Math.Max(lifeSkillAttainments[8], lifeSkillAttainments[9]), 
			EHealActionType.Recover => Math.Max(lifeSkillAttainments[8], lifeSkillAttainments[9]), 
			_ => throw new ArgumentOutOfRangeException("type", type, null), 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public int CalcHealEffect(EHealActionType type, Character patient, out int maxRequireAttainment, bool isExpensiveHeal = false)
	{
		maxRequireAttainment = 0;
		int id = patient.GetId();
		int healMarkCount;
		switch (type)
		{
		case EHealActionType.Healing:
		{
			maxRequireAttainment = DomainManager.Combat.GetHealInjuryMaxRequireAttainment(id);
			DomainManager.Combat.HealInjury(id, this, out var _, out var allHealMarkCount, out healMarkCount, canHealOld: true, getCost: true, checkHerb: false, null, null, isExpensiveHeal);
			return allHealMarkCount;
		}
		case EHealActionType.Detox:
		{
			maxRequireAttainment = DomainManager.Combat.GetHealPoisonMaxRequireAttainment(id);
			DomainManager.Combat.HealPoison(id, this, out healMarkCount, out var healPoisonValue, canHealOld: true, getCost: true, checkHerb: false, isExpensiveHeal);
			return healPoisonValue;
		}
		case EHealActionType.Breathing:
		{
			maxRequireAttainment = DomainManager.Combat.GetHealQiDisorderRequireAttainment(id);
			short disorderOfQi = patient.GetDisorderOfQi();
			short num2 = DomainManager.Combat.HealQiDisorder(id, this, isExpensiveHeal);
			return disorderOfQi - num2;
		}
		case EHealActionType.Recover:
		{
			maxRequireAttainment = DomainManager.Combat.GetHealHealthRequireAttainment(id);
			short health = patient.GetHealth();
			short num = DomainManager.Combat.HealHealth(id, this, isExpensiveHeal);
			return num - health;
		}
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
	}

	public bool DoHealAction(DataContext context, EHealActionType type, Character patient, bool canGetProfessionSeniority = false, bool isExpensiveHeal = false)
	{
		int id = patient.GetId();
		switch (type)
		{
		case EHealActionType.Healing:
		{
			Injuries injuries = patient.GetInjuries();
			Injuries injuries2 = DomainManager.Combat.HealInjury(id, this, isExpensiveHeal);
			patient.SetInjuries(injuries2, context);
			Injuries injuries3 = injuries.Subtract(injuries2);
			if (canGetProfessionSeniority)
			{
				ProfessionFormulaItem formulaCfg3 = ProfessionFormula.Instance[86];
				int num3 = 0;
				for (sbyte b3 = 0; b3 < 7; b3++)
				{
					sbyte b4 = injuries3.Get(b3, isInnerInjury: true);
					if (b4 > 0)
					{
						num3 += formulaCfg3.Calculate(b4 - 1);
					}
					b4 = injuries3.Get(b3, isInnerInjury: false);
					if (b4 > 0)
					{
						num3 += formulaCfg3.Calculate(b4 - 1);
					}
					if (num3 > 0)
					{
						DomainManager.Extra.ChangeProfessionSeniority(context, 13, num3);
					}
				}
			}
			return injuries3.GetSum() != 0;
		}
		case EHealActionType.Detox:
		{
			PoisonInts poisoned = patient.GetPoisoned();
			PoisonInts poisoned2 = DomainManager.Combat.HealPoison(id, this, isExpensiveHeal);
			patient.SetPoisoned(ref poisoned2, context);
			if (canGetProfessionSeniority)
			{
				ProfessionFormulaItem formulaCfg2 = ProfessionFormula.Instance[87];
				for (sbyte b = 0; b < 6; b++)
				{
					int poisoned3 = poisoned[b] - poisoned2[b];
					sbyte b2 = PoisonsAndLevels.CalcPoisonedLevel(poisoned3);
					if (b2 > 0)
					{
						DomainManager.Extra.ChangeProfessionSeniority(context, 13, formulaCfg2.Calculate(b2 - 1));
					}
				}
			}
			return poisoned.Subtract(ref poisoned2).IsNonZero();
		}
		case EHealActionType.Breathing:
		{
			short disorderOfQi = patient.GetDisorderOfQi();
			short num4 = DomainManager.Combat.HealQiDisorder(id, this, isExpensiveHeal);
			patient.SetDisorderOfQi(num4, context);
			int num5 = disorderOfQi - num4;
			if (canGetProfessionSeniority)
			{
				ProfessionFormulaItem formulaCfg4 = ProfessionFormula.Instance[88];
				int baseDelta2 = formulaCfg4.Calculate(num5);
				DomainManager.Extra.ChangeProfessionSeniority(context, 13, baseDelta2);
			}
			return num5 > 0;
		}
		case EHealActionType.Recover:
		{
			short health = patient.GetHealth();
			short num = DomainManager.Combat.HealHealth(id, this, isExpensiveHeal);
			patient.SetHealth(num, context);
			int num2 = num - health;
			if (canGetProfessionSeniority)
			{
				ProfessionFormulaItem formulaCfg = ProfessionFormula.Instance[89];
				int baseDelta = formulaCfg.Calculate(num2);
				DomainManager.Extra.ChangeProfessionSeniority(context, 13, baseDelta);
			}
			return num2 > 0;
		}
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
	}

	public short GetClothingDisplayId()
	{
		if (DomainManager.LegendaryBook.IsLegendaryBookConsumed(_id))
		{
			return 10003;
		}
		if (Template.ShowLegendaryBookConsumedCloth)
		{
			return 10003;
		}
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (DomainManager.Character.TryGetRelation(taiwuCharId, _id, out var relation) && (relation.RelationType & 2u) != 0)
		{
			short physiologicalAge = GetPhysiologicalAge();
			if (physiologicalAge < GlobalConfig.Instance.AgeBaby)
			{
				return 10;
			}
			if (physiologicalAge < 16)
			{
				return 19;
			}
		}
		ItemKey itemKey = _equipment[4];
		if (itemKey.IsValid() && !DomainManager.Item.GetBaseItem(itemKey).IsDurabilityRunningOut())
		{
			short num = DomainManager.Taiwu.GetActualClothingDisplayId(itemKey);
			OrganizationInfo organizationInfo = GetOrganizationInfo();
			short physiologicalAge2 = GetPhysiologicalAge();
			bool flag = physiologicalAge2 >= GlobalConfig.Instance.AgeBaby && physiologicalAge2 < 16;
			bool flag2 = organizationInfo.OrgTemplateId >= 1 && organizationInfo.OrgTemplateId <= 15;
			bool flag3 = organizationInfo.OrgTemplateId >= 21 && organizationInfo.OrgTemplateId <= 35;
			if (flag)
			{
				if (flag2)
				{
					int num2 = organizationInfo.OrgTemplateId - 1;
					num = (short)(4 + num2);
				}
				else
				{
					num = (short)(num % 3 + 1);
				}
			}
			if (physiologicalAge2 < GlobalConfig.Instance.AgeBaby)
			{
				if (flag2)
				{
					sbyte grade = organizationInfo.Grade;
					if (1 == 0)
					{
					}
					short num3;
					switch (grade)
					{
					case 0:
					case 1:
					case 2:
						num3 = 4;
						break;
					case 3:
					case 4:
					case 5:
						num3 = 5;
						break;
					case 6:
					case 7:
					case 8:
						num3 = 6;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					if (1 == 0)
					{
					}
					num = num3;
				}
				else if (flag3)
				{
					sbyte grade2 = organizationInfo.Grade;
					if (1 == 0)
					{
					}
					short num3;
					switch (grade2)
					{
					case 0:
					case 1:
					case 2:
						num3 = 7;
						break;
					case 3:
					case 4:
					case 5:
						num3 = 8;
						break;
					case 6:
					case 7:
					case 8:
						num3 = 9;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					if (1 == 0)
					{
					}
					num = num3;
				}
				else
				{
					num = (short)(num % 3 + 1);
				}
			}
			return num;
		}
		return (short)((DomainManager.Character.GetSkeletonSourceGraveId(_id) >= 0) ? 20003 : 0);
	}

	private short GetClothingDisplayIdForCharm()
	{
		if (DomainManager.LegendaryBook.IsLegendaryBookConsumed(_id))
		{
			return 10003;
		}
		if (Template.ShowLegendaryBookConsumedCloth)
		{
			return 10003;
		}
		ItemKey itemKey = _equipment[4];
		if (itemKey.IsValid() && !DomainManager.Item.GetBaseItem(itemKey).IsDurabilityRunningOut())
		{
			return Config.Clothing.Instance[itemKey.TemplateId].DisplayId;
		}
		return (short)((DomainManager.Character.GetSkeletonSourceGraveId(_id) >= 0) ? 20003 : 0);
	}

	[IteratorStateMachine(typeof(<GetValidCarrierEquipment>d__575))]
	public IEnumerable<ItemKey> GetValidCarrierEquipment()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetValidCarrierEquipment>d__575(-2)
		{
			<>4__this = this
		};
	}

	[IteratorStateMachine(typeof(<GetValidAnimalEquipment>d__590))]
	public IEnumerable<ItemKey> GetValidAnimalEquipment()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetValidAnimalEquipment>d__590(-2)
		{
			<>4__this = this
		};
	}

	[IteratorStateMachine(typeof(<GetAnimalEquipmentIndexes>d__591))]
	public IEnumerable<sbyte> GetAnimalEquipmentIndexes()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetAnimalEquipmentIndexes>d__591(-2)
		{
			<>4__this = this
		};
	}

	public bool HasEquippedItem(sbyte itemType, short templateId)
	{
		for (int i = 0; i < _equipment.Length; i++)
		{
			if (_equipment[i].TemplateEquals(itemType, templateId))
			{
				return true;
			}
		}
		return false;
	}

	public bool UnequipItem(DataContext context, ItemKey itemKey)
	{
		int num = _equipment.IndexOf(itemKey);
		if (num < 0)
		{
			return false;
		}
		ChangeEquipment(context, (sbyte)num, -1, itemKey);
		return true;
	}

	public void ChangeEquipment(DataContext context, sbyte srcSlot, sbyte destSlot, ItemKey srcItemKey)
	{
		if (srcSlot >= 0)
		{
			srcItemKey = _equipment[srcSlot];
			_equipment[srcSlot] = ItemKey.Invalid;
		}
		else
		{
			_inventory.OfflineRemove(srcItemKey, 1);
		}
		EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(srcItemKey);
		baseEquipment.ResetOwner();
		ItemKey itemKey;
		if (destSlot >= 0)
		{
			itemKey = _equipment[destSlot];
			_equipment[destSlot] = srcItemKey;
			baseEquipment.SetEquippedCharId(_id, context);
			baseEquipment.SetOwner(ItemOwnerType.CharacterEquipment, _id);
		}
		else
		{
			itemKey = ItemKey.Invalid;
			_inventory.OfflineAdd(srcItemKey, 1);
			baseEquipment.SetEquippedCharId(-1, context);
			baseEquipment.SetOwner(ItemOwnerType.CharacterInventory, _id);
		}
		DomainManager.Item.UpdateMysteryEffect(context, srcItemKey.Id);
		if (itemKey.IsValid())
		{
			EquipmentBase baseEquipment2 = DomainManager.Item.GetBaseEquipment(itemKey);
			if (srcSlot >= 0)
			{
				_equipment[srcSlot] = itemKey;
				baseEquipment2.SetOwner(ItemOwnerType.CharacterEquipment, _id);
			}
			else
			{
				_inventory.OfflineAdd(itemKey, 1);
				baseEquipment2.SetEquippedCharId(-1, context);
				baseEquipment2.RemoveOwner(ItemOwnerType.CharacterEquipment, _id);
				baseEquipment2.SetOwner(ItemOwnerType.CharacterInventory, _id);
				DomainManager.Item.UpdateMysteryEffect(context, itemKey.Id);
			}
		}
		SetEquipment(_equipment, context);
		SetInventory(_inventory, context);
	}

	public void ChangeEquipment(DataContext context, ItemKey[] equipment)
	{
		for (int i = 0; i < 17; i++)
		{
			ItemKey itemKey = _equipment[i];
			if (itemKey.IsValid())
			{
				EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(itemKey);
				baseEquipment.RemoveOwner(ItemOwnerType.CharacterEquipment, _id);
				baseEquipment.SetOwner(ItemOwnerType.CharacterInventory, _id);
				baseEquipment.SetEquippedCharId(-1, context);
				_inventory.OfflineAdd(itemKey, 1);
			}
		}
		for (int j = 0; j < 17; j++)
		{
			ItemKey itemKey2 = equipment[j];
			if (itemKey2.IsValid())
			{
				EquipmentBase baseEquipment2 = DomainManager.Item.GetBaseEquipment(itemKey2);
				baseEquipment2.RemoveOwner(ItemOwnerType.CharacterInventory, _id);
				baseEquipment2.SetOwner(ItemOwnerType.CharacterEquipment, _id);
				baseEquipment2.SetEquippedCharId(_id, context);
				_inventory.OfflineRemove(itemKey2, 1);
			}
		}
		for (int k = 0; k < 17; k++)
		{
			_equipment[k] = equipment[k];
		}
		SetEquipment(_equipment, context);
		SetInventory(_inventory, context);
	}

	public int GetEquipmentCombatPowerValue()
	{
		return _equipment.Zip(GlobalConfig.EquipmentSlotCombatPower, (ItemKey key, int value) => ItemTemplateHelper.GetBaseCombatPowerValue(key.ItemType, key.TemplateId) * value / 100).Sum();
	}

	public void ForceReplaceClothing(DataContext context, short newClothingTemplateId)
	{
		ItemKey itemKey = _equipment[4];
		if (itemKey.IsValid())
		{
			DomainManager.Item.RemoveItem(context, itemKey);
		}
		if (newClothingTemplateId >= 0)
		{
			_equipment[4] = DomainManager.Item.CreateClothing(context, newClothingTemplateId, _gender);
			EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(_equipment[4]);
			baseEquipment.SetEquippedCharId(_id, context);
			baseEquipment.SetOwner(ItemOwnerType.CharacterEquipment, _id);
		}
		else
		{
			_equipment[4] = ItemKey.Invalid;
		}
		SetEquipment(_equipment, context);
	}

	public void CreateInventoryItem(DataContext context, sbyte itemType, short templateId, int amount)
	{
		OfflineCreateInventoryItem(context, itemType, templateId, amount);
		SetInventory(_inventory, context);
		if (itemType == 12 && Config.Misc.Instance[templateId].ItemSubType == 1202)
		{
			sbyte b = (sbyte)(templateId - 240);
			DomainManager.LegendaryBook.RegisterOwner(context, this, b);
			ItemKey legendaryBookItem = DomainManager.LegendaryBook.GetLegendaryBookItem(b);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddGainQiBook(_id, (ulong)legendaryBookItem);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		if (itemType == 3)
		{
			DomainManager.Taiwu.RecordOwnedClothing(context, templateId);
		}
	}

	public bool AddInventoryItem(DataContext context, ItemKey itemKey, int amount, bool offLine = false, EItemAutoOperationSource source = EItemAutoOperationSource.Other)
	{
		bool flag = _id == DomainManager.Taiwu.GetTaiwuCharId();
		if (flag && source > EItemAutoOperationSource.Invalid && DomainManager.Taiwu.TryItemAutoOperation(context, itemKey, source))
		{
			return false;
		}
		_inventory.OfflineAdd(itemKey, amount);
		if (!offLine)
		{
			SetInventory(_inventory, context);
		}
		if (itemKey.ItemType == 12 && Config.Misc.Instance[itemKey.TemplateId].ItemSubType == 1202)
		{
			int num = itemKey.TemplateId - 240;
			DomainManager.LegendaryBook.RegisterOwner(context, this, (sbyte)num);
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			if (baseItem.Owner.OwnerType == ItemOwnerType.System)
			{
				baseItem.RemoveOwner(ItemOwnerType.System, 11);
			}
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddGainQiBook(_id, (ulong)itemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (IsTaiwu())
			{
				DomainManager.Taiwu.RecordLifeSummary(context, 83);
			}
		}
		DomainManager.Item.SetOwner(itemKey, ItemOwnerType.CharacterInventory, _id);
		if (flag)
		{
			Events.RaiseTaiwuItemModified(context, itemKey);
		}
		if (IsTaiwu() && EatingItems.IsWugKing(itemKey))
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 290);
		}
		if (IsTaiwu() && itemKey.ItemType == 10)
		{
			DomainManager.World.ApplyChallengeModeAutoReadBook(context, itemKey);
		}
		return true;
	}

	public bool AddInventoryItem(DataContext context, List<ItemKey> keyList, EItemAutoOperationSource source = EItemAutoOperationSource.Other)
	{
		Tester.Assert(keyList != null);
		Tester.Assert(keyList.Count > 0);
		bool result = false;
		foreach (ItemKey key in keyList)
		{
			if (AddInventoryItem(context, key, 1, offLine: true, source))
			{
				result = true;
			}
		}
		SetInventory(_inventory, context);
		return result;
	}

	public bool AddInventoryItem(DataContext context, Inventory inventory, EItemAutoOperationSource source = EItemAutoOperationSource.Other)
	{
		Tester.Assert(inventory != null);
		bool result = false;
		foreach (var (itemKey2, amount) in inventory.Items)
		{
			if (AddInventoryItem(context, itemKey2, amount, offLine: true, source))
			{
				result = true;
			}
		}
		SetInventory(_inventory, context);
		return result;
	}

	public void RemoveMultiInventoryItem(DataContext context, sbyte itemType, short templateId, int count)
	{
		if (count <= 0)
		{
			return;
		}
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		while (count > 0)
		{
			ItemKey inventoryItemKey = _inventory.GetInventoryItemKey(itemType, templateId);
			int num = Math.Min(count, _inventory.Items[inventoryItemKey]);
			count -= num;
			_inventory.OfflineRemove(inventoryItemKey, num);
			if (!_inventory.Items.ContainsKey(inventoryItemKey))
			{
				list.Add(inventoryItemKey);
			}
			Events.RaiseItemRemovedFromInventory(context, this, inventoryItemKey, num);
		}
		SetInventory(_inventory, context);
		foreach (ItemKey item in list)
		{
			DomainManager.Character.ClearItemUsingState(context, item, _id);
			DomainManager.Item.RemoveItem(context, item);
		}
		ObjectPool<List<ItemKey>>.Instance.Return(list);
	}

	public void RemoveInventoryItem(DataContext context, ItemKey itemKey, int amount, bool deleteItem, bool offLine = false)
	{
		if (amount > 0)
		{
			DomainManager.Character.ClearItemUsingState(context, itemKey, _id);
			_inventory.OfflineRemove(itemKey, amount);
			Events.RaiseItemRemovedFromInventory(context, this, itemKey, amount);
			if (!offLine)
			{
				SetInventory(_inventory, context);
			}
			if (deleteItem)
			{
				DomainManager.Item.RemoveItem(context, itemKey);
			}
		}
	}

	public void RemoveInventoryItem(DataContext context, List<ItemKey> keyList, bool deleteItem)
	{
		Tester.Assert(keyList != null);
		Tester.Assert(keyList.Count > 0);
		foreach (ItemKey key in keyList)
		{
			RemoveInventoryItem(context, key, 1, deleteItem, offLine: true);
		}
		SetInventory(_inventory, context);
	}

	public void RemoveInventoryItem(DataContext context, Inventory inventory, bool deleteItem)
	{
		Tester.Assert(inventory != null);
		foreach (var (itemKey2, amount) in inventory.Items)
		{
			RemoveInventoryItem(context, itemKey2, amount, deleteItem, offLine: true);
		}
		SetInventory(_inventory, context);
	}

	public bool TryDetectAttachedPoisons(ItemKey itemKey)
	{
		if (!ModificationStateHelper.IsActive(itemKey.ModificationState, 1))
		{
			return false;
		}
		PoisonsAndLevels attachedPoisons = DomainManager.Item.GetAttachedPoisons(itemKey);
		short lifeSkillAttainment = GetLifeSkillAttainment(9);
		for (sbyte b = 0; b < 6; b++)
		{
			sbyte grade = attachedPoisons.GetGrade(b);
			if (grade >= 0)
			{
				short num = GlobalConfig.Instance.PoisonAttainments[grade];
				if (lifeSkillAttainment >= num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public (ItemKey, bool KeyChanged) AttachPoisonsToInventoryItem(DataContext context, ItemKey targetItemKey, ItemKey[] poisonsToAdd)
	{
		bool flag = false;
		ItemBase itemBase = DomainManager.Item.GetBaseItem(targetItemKey);
		if (poisonsToAdd == null)
		{
			return (itemBase.GetItemKey(), false);
		}
		for (int i = 0; i < poisonsToAdd.Length; i++)
		{
			ItemKey itemKey = poisonsToAdd[i];
			if (itemKey.IsValid() && _inventory.Items.ContainsKey(itemKey))
			{
				var (itemBase2, flag2) = DomainManager.Item.SetAttachedPoisons(context, itemBase, itemKey.TemplateId, add: true);
				RemoveInventoryItem(context, itemKey, 1, deleteItem: true);
				if (flag2)
				{
					flag = true;
					itemBase = itemBase2;
				}
			}
		}
		if (flag)
		{
			ItemKey itemKey2 = itemBase.GetItemKey();
			_inventory.OfflineRemove(targetItemKey, 1);
			_inventory.OfflineAdd(itemKey2, 1);
			DomainManager.Item.SetOwner(itemKey2, ItemOwnerType.CharacterInventory, _id);
			SetInventory(_inventory, context);
			if (itemKey2.Id != targetItemKey.Id)
			{
				DomainManager.Item.RemoveItem(context, targetItemKey);
			}
		}
		return (itemBase.GetItemKey(), flag);
	}

	private ItemKey SelectInventoryPoisonToAdd(sbyte requiredType)
	{
		short lifeSkillAttainment = GetLifeSkillAttainment(9);
		int num = 16129;
		ItemKey result = ItemKey.Invalid;
		foreach (ItemKey key in _inventory.Items.Keys)
		{
			if (key.ItemType != 8)
			{
				continue;
			}
			MedicineItem medicineItem = Config.Medicine.Instance[key.TemplateId];
			if (medicineItem.EffectType != EMedicineEffectType.ApplyPoison)
			{
				continue;
			}
			sbyte poisonType = medicineItem.PoisonType;
			short num2 = GlobalConfig.Instance.PoisonAttainments[medicineItem.Grade];
			if (poisonType == requiredType && lifeSkillAttainment >= num2)
			{
				int num3 = medicineItem.Grade - _organizationInfo.Grade;
				int num4 = num3 * num3;
				if (num4 <= num)
				{
					num = num4;
					result = key;
				}
			}
		}
		return result;
	}

	public ItemKey[] SelectInventoryPoisonsToAdd(IRandomSource random, ItemKey itemToAttachPoisonOn)
	{
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			return null;
		}
		Span<ItemKey> span = stackalloc ItemKey[6];
		SpanList<ItemKey> selectedPoisons = span;
		short lifeSkillAttainment = GetLifeSkillAttainment(9);
		_inventory.SelectPoisonsToAdd(random, lifeSkillAttainment, _organizationInfo.Grade, itemToAttachPoisonOn, ref selectedPoisons);
		return selectedPoisons.ToArray();
	}

	public void FindItems(Predicate<ItemBase> predicate, List<(ItemKey itemKey, int amount)> items, bool searchInventory, bool searchEquipment)
	{
		if (searchInventory)
		{
			foreach (KeyValuePair<ItemKey, int> item2 in _inventory.Items)
			{
				item2.Deconstruct(out var key, out var value);
				ItemKey itemKey = key;
				int item = value;
				ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
				if (predicate(baseItem))
				{
					items.Add((itemKey, item));
				}
			}
		}
		if (!searchEquipment)
		{
			return;
		}
		for (int i = 0; i < 17; i++)
		{
			ItemKey itemKey2 = _equipment[i];
			if (itemKey2.IsValid())
			{
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(itemKey2);
				if (predicate(baseItem2))
				{
					items.Add((itemKey2, 1));
				}
			}
		}
	}

	public void FindItems(List<Predicate<ItemBase>> predicates, List<(ItemKey itemKey, int amount)> items, bool searchInventory, bool searchEquipment)
	{
		if (searchInventory)
		{
			foreach (KeyValuePair<ItemKey, int> item2 in _inventory.Items)
			{
				item2.Deconstruct(out var key, out var value);
				ItemKey itemKey = key;
				int item = value;
				ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
				if (ItemMatchers.MatchAll(baseItem, predicates))
				{
					items.Add((itemKey, item));
				}
			}
		}
		if (!searchEquipment)
		{
			return;
		}
		for (int i = 0; i < 17; i++)
		{
			ItemKey itemKey2 = _equipment[i];
			if (itemKey2.IsValid())
			{
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(itemKey2);
				if (ItemMatchers.MatchAll(baseItem2, predicates))
				{
					items.Add((itemKey2, 1));
				}
			}
		}
	}

	public bool HasReadableBook()
	{
		foreach (var (itemKey2, _) in GetInventory().Items)
		{
			if (itemKey2.ItemType != 10 || !BookIsReadable(itemKey2))
			{
				continue;
			}
			return true;
		}
		return false;
	}

	public void GetReadableBookList(List<ItemKey> list)
	{
		list.Clear();
		foreach (var (itemKey2, _) in GetInventory().Items)
		{
			if (itemKey2.ItemType == 10 && BookIsReadable(itemKey2))
			{
				list.Add(itemKey2);
			}
		}
	}

	public bool BookIsReadable(ItemKey itemKey)
	{
		if (!DomainManager.Item.TryGetElement_SkillBooks(itemKey.Id, out var element))
		{
			return false;
		}
		if (TryDetectAttachedPoisons(itemKey))
		{
			return false;
		}
		if (element.IsCombatSkillBook())
		{
			byte item = GetCombatSkillBookCurrReadingInfo(element).readingPage;
			if (item == 6)
			{
				return false;
			}
		}
		else
		{
			byte item = GetLifeSkillBookCurrReadingInfo(element).readingPage;
			if (item == 5)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsBookRead(ItemKey itemKey)
	{
		if (!DomainManager.Item.TryGetElement_SkillBooks(itemKey.Id, out var element))
		{
			return false;
		}
		if (element.IsCombatSkillBook())
		{
			byte item = GetCombatSkillBookCurrReadingInfo(element).readingPage;
			if (item == 6)
			{
				return true;
			}
		}
		else
		{
			byte item = GetLifeSkillBookCurrReadingInfo(element).readingPage;
			if (item == 5)
			{
				return true;
			}
		}
		return false;
	}

	public void VillagerReturnNotReadableBooks(DataContext context)
	{
		short taiwuVillageSettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
		if (_organizationInfo.SettlementId != taiwuVillageSettlementId)
		{
			return;
		}
		IReadOnlyDictionary<ItemKey, int> readOnlyDictionary = (DomainManager.Taiwu.IsInGroup(_id) ? DomainManager.Extra.GetTaiwuGiftItems(_id) : Inventory.Empty);
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		foreach (var (itemKey2, _) in _inventory.Items)
		{
			if (itemKey2.ItemType == 10 && !readOnlyDictionary.ContainsKey(itemKey2) && !BookIsReadable(itemKey2))
			{
				list.Add(itemKey2);
			}
		}
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		using (List<ItemKey>.Enumerator enumerator2 = list.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				ItemKey current = enumerator2.Current;
				RemoveInventoryItem(context, current, 1, deleteItem: false);
				if (IsBookRead(current))
				{
					DomainManager.Taiwu.VillagerStoreItemInTreasury(context, this, current, 1, addLifeSkillRecord: false);
					lifeRecordCollection.AddTaiwuVillagerFinishedReading(_id, currDate, current.ItemType, current.TemplateId);
				}
				else
				{
					DomainManager.Taiwu.VillagerStoreItemInTreasury(context, this, current, 1);
				}
			}
		}
		ObjectPool<List<ItemKey>>.Instance.Return(list);
	}

	public void ReturnVillagerRoleClothing(DataContext context, bool forceReturn = true)
	{
		short idealClothingTemplateId = GetIdealClothingTemplateId();
		bool flag = false;
		if (forceReturn)
		{
			ItemKey equipment = GetEquipment()[4];
			if (equipment.IsValid())
			{
				bool flag2 = VillagerRole.Instance.Any((VillagerRoleItem r) => r.Clothing == equipment.TemplateId);
				bool flag3 = idealClothingTemplateId == equipment.TemplateId;
				if (flag2 && !flag3)
				{
					ChangeEquipment(context, 4, -1, equipment);
					flag = true;
				}
			}
		}
		else
		{
			EventHelper.SelectAndEquipClothing(_id);
		}
		IReadOnlyDictionary<ItemKey, int> readOnlyDictionary = (DomainManager.Taiwu.IsInGroup(_id) ? DomainManager.Extra.GetTaiwuGiftItems(_id) : Inventory.Empty);
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		foreach (KeyValuePair<ItemKey, int> item in _inventory.Items)
		{
			var (itemKey, _) = (KeyValuePair<ItemKey, int>)(ref item);
			if (itemKey.ItemType == 3 && !readOnlyDictionary.ContainsKey(itemKey))
			{
				bool flag4 = VillagerRole.Instance.Any((VillagerRoleItem r) => r.Clothing == itemKey.TemplateId);
				bool flag5 = idealClothingTemplateId == itemKey.TemplateId;
				if (flag4 && !flag5)
				{
					list.Add(itemKey);
				}
			}
		}
		foreach (ItemKey item2 in list)
		{
			RemoveInventoryItem(context, item2, 1, deleteItem: false);
			DomainManager.Taiwu.VillagerStoreItemInTreasury(context, this, item2, 1);
		}
		if (flag)
		{
			EventHelper.SelectAndEquipClothing(_id);
		}
		ObjectPool<List<ItemKey>>.Instance.Return(list);
	}

	public void GenerateBequest(DataContext context)
	{
		List<int> list = ObjectPool<List<int>>.Instance.Get();
		Dictionary<ItemKey, int> dictionary = new Dictionary<ItemKey, int>();
		GenerateBequestBooks(context, dictionary, list);
		DivideBequest(context, dictionary, list);
		ObjectPool<List<int>>.Instance.Return(list);
	}

	private void GenerateBequestBooks(DataContext context, Dictionary<ItemKey, int> tempBooks, List<int> canChoosePages)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (GameData.Domains.CombatSkill.CombatSkill value in charCombatSkills.Values)
		{
			ushort readingState = value.GetReadingState();
			if (!CombatSkillStateHelper.HasReadOutlinePages(readingState) || !CombatSkillStateHelper.IsReadNormalPagesMeetConditionOfBreakout(readingState) || !context.Random.CheckPercentProb(GlobalConfig.Instance.BequestGenerateBookPercent))
			{
				continue;
			}
			byte b = 0;
			ushort pageIncompleteState = SkillBookStateHelper.SetPageIncompleteState(0, 0, 0);
			short num = _combatSkillAttainments[value.Template.Type];
			byte b2 = (byte)(1 << (int)GetBehaviorType());
			if ((readingState & b2) != 0)
			{
				b |= b2;
			}
			else
			{
				canChoosePages.Clear();
				for (int i = 0; i < 5; i++)
				{
					if ((readingState & (1 << i)) != 0)
					{
						canChoosePages.Add(i);
					}
				}
				b |= (byte)(1 << canChoosePages.GetRandom(context.Random));
			}
			for (byte b3 = 1; b3 < 6; b3++)
			{
				byte normalPageInternalIndex = CombatSkillStateHelper.GetNormalPageInternalIndex(0, b3);
				byte normalPageInternalIndex2 = CombatSkillStateHelper.GetNormalPageInternalIndex(1, b3);
				byte b4 = (CombatSkillStateHelper.IsPageRead(readingState, normalPageInternalIndex) ? (CombatSkillStateHelper.IsPageRead(readingState, normalPageInternalIndex2) ? (context.Random.NextBool() ? normalPageInternalIndex : normalPageInternalIndex2) : normalPageInternalIndex) : normalPageInternalIndex2);
				b |= (byte)(1 << (int)b4);
				sbyte state = (sbyte)((!context.Random.CheckPercentProb(num / GlobalConfig.Instance.BequestBookPageCompleteFactor)) ? ((!context.Random.CheckPercentProb(GlobalConfig.Instance.BequestBookPageLostFactor)) ? 1 : 2) : 0);
				pageIncompleteState = SkillBookStateHelper.SetPageIncompleteState(pageIncompleteState, b3, state);
			}
			ItemKey itemKey = DomainManager.Item.CreateSkillBook(context, value.Template.BookId, b, pageIncompleteState);
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			baseItem.SetOwner(ItemOwnerType.BequestBook, -1);
			tempBooks.Add(itemKey, 1);
		}
		foreach (LifeSkillItem learnedLifeSkill in _learnedLifeSkills)
		{
			if (learnedLifeSkill.IsAllPagesRead() && context.Random.CheckPercentProb(GlobalConfig.Instance.BequestGenerateBookPercent))
			{
				Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[learnedLifeSkill.SkillTemplateId];
				short num2 = _lifeSkillAttainments[lifeSkillItem.Type];
				ushort pageIncompleteState2 = 0;
				for (byte b5 = 0; b5 < 5; b5++)
				{
					sbyte state2 = (sbyte)((!context.Random.CheckPercentProb(num2 / GlobalConfig.Instance.BequestBookPageCompleteFactor)) ? ((!context.Random.CheckPercentProb(GlobalConfig.Instance.BequestBookPageLostFactor)) ? 1 : 2) : 0);
					pageIncompleteState2 = SkillBookStateHelper.SetPageIncompleteState(pageIncompleteState2, b5, state2);
				}
				ItemKey itemKey2 = DomainManager.Item.CreateSkillBook(context, lifeSkillItem.SkillBookId, 0, pageIncompleteState2);
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(itemKey2);
				baseItem2.SetOwner(ItemOwnerType.BequestBook, -1);
				tempBooks.Add(itemKey2, 1);
			}
		}
	}

	private void DivideBequest(DataContext context, Dictionary<ItemKey, int> bequests, List<int> candidates)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		sbyte behaviorType = GetBehaviorType();
		int num = GlobalConfig.Instance.BequestPrivatePercent[behaviorType];
		int num2 = GlobalConfig.Instance.BequestPublicPercent[behaviorType];
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		for (sbyte b = 0; b < _equipment.Length; b++)
		{
			ItemKey itemKey = _equipment[b];
			if (itemKey.IsValid() && b != 4)
			{
				ChangeEquipment(context, b, -1, ItemKey.Invalid);
			}
		}
		ItemKey key;
		int value;
		foreach (KeyValuePair<ItemKey, int> item3 in _inventory.Items)
		{
			item3.Deconstruct(out key, out value);
			ItemKey itemKey2 = key;
			int value2 = value;
			if (ItemDomain.CanItemBeLost(itemKey2))
			{
				bequests.Add(itemKey2, value2);
			}
		}
		if (bequests.Count == 0 || (num == 0 && num2 == 0))
		{
			return;
		}
		int num3 = 0;
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		list.Clear();
		foreach (KeyValuePair<ItemKey, int> bequest in bequests)
		{
			bequest.Deconstruct(out key, out value);
			ItemKey item = key;
			int num4 = value;
			num3 += num4;
			list.Add(item);
		}
		list.Sort(CompareBequests);
		int num5 = num3 * num2 / 100;
		if (num > 0)
		{
			candidates.Clear();
			if (_organizationInfo.SettlementId >= 0)
			{
				DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId).GetOrganizationMemberPotentialSuccessorsForDisplay(_id, _organizationInfo, candidates);
				if (candidates.Count > 0)
				{
					int item2 = candidates[0];
					candidates.Clear();
					candidates.Add(item2);
					candidates.Add(item2);
				}
			}
			ushort num6 = 26623;
			HashSet<int> hashSet = ObjectPool<HashSet<int>>.Instance.Get();
			hashSet.Clear();
			DomainManager.Character.GetAllRelatedCharIds(_id, hashSet, includeGeneral: false);
			foreach (int item4 in hashSet)
			{
				if (DomainManager.Character.TryGetElement_Objects(item4, out var _) && GetBequestRelationValue(item4) > GlobalConfig.Instance.BequestRelationThreshold)
				{
					ushort relationType = DomainManager.Character.GetRelation(_id, item4).RelationType;
					if (relationType != ushort.MaxValue && relationType != 0 && (num6 & relationType) != 0)
					{
						candidates.Add(item4);
					}
				}
			}
			ObjectPool<HashSet<int>>.Instance.Return(hashSet);
		}
		if (candidates.Count > 0)
		{
			int num7 = num3 * num / 100 / candidates.Count;
			candidates.Sort(CompareBequestCandidates);
			foreach (int candidate in candidates)
			{
				if (!DomainManager.Character.TryGetElement_Objects(candidate, out var element2))
				{
					continue;
				}
				int num8 = 0;
				sbyte grade = element2.GetOrganizationInfo().Grade;
				Location location = element2.GetLocation();
				for (int num9 = list.Count - 1; num9 >= 0; num9--)
				{
					ItemKey itemKey3 = list[num9];
					int num10 = bequests[itemKey3];
					ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey3);
					ItemOwnerKey owner = baseItem.Owner;
					bool flag = owner.OwnerType == ItemOwnerType.BequestBook && owner.OwnerId < 0;
					sbyte grade2 = ItemTemplateHelper.GetGrade(itemKey3.ItemType, itemKey3.TemplateId);
					int percentProb = (GlobalConfig.Instance.BequestProbabilityFactor1 + grade - grade2) * GlobalConfig.Instance.BequestProbabilityFactor2;
					for (int i = 0; i < num10; i++)
					{
						if (context.Random.CheckPercentProb(percentProb))
						{
							if (!flag)
							{
								RemoveInventoryItem(context, itemKey3, 1, deleteItem: false);
							}
							else
							{
								baseItem.RemoveOwner(ItemOwnerType.BequestBook, -1);
							}
							if (candidate == taiwuCharId)
							{
								DomainManager.Taiwu.AddBequest(_id, itemKey3);
							}
							else
							{
								baseItem.SetOwner(ItemOwnerType.CharacterInventory, candidate);
								element2.AddInventoryItem(context, itemKey3, 1);
								lifeRecordCollection.AddInheritLegacy(candidate, currDate, _id, location, itemKey3.ItemType, itemKey3.TemplateId);
							}
							key = itemKey3;
							value = --bequests[key];
							if (value == 0)
							{
								list.RemoveAt(num9);
							}
							if (++num8 == num7)
							{
								break;
							}
						}
					}
					if (num8 >= num7)
					{
						break;
					}
				}
			}
		}
		for (int num11 = list.Count - 1; num11 >= 0; num11--)
		{
			ItemKey itemKey4 = list[num11];
			ItemBase baseItem2 = DomainManager.Item.GetBaseItem(itemKey4);
			ItemOwnerKey owner = baseItem2.Owner;
			if (owner.OwnerType == ItemOwnerType.BequestBook && owner.OwnerId < 0)
			{
				DomainManager.Item.RemoveItem(context, itemKey4);
				list.RemoveAt(num11);
			}
		}
		num3 = 0;
		foreach (KeyValuePair<ItemKey, int> bequest2 in bequests)
		{
			bequest2.Deconstruct(out key, out value);
			ItemKey itemKey5 = key;
			int num12 = value;
			num3 += num12;
		}
		if (num5 > 0 && list.Count > 0 && _organizationInfo.SettlementId >= 0)
		{
			for (int num13 = list.Count - 1; num13 >= 0; num13--)
			{
				ItemKey itemKey6 = list[num13];
				int num14 = bequests[itemKey6];
				int num15 = ((num14 > num5) ? num5 : num14);
				RemoveInventoryItem(context, itemKey6, 1, deleteItem: false);
				DomainManager.Organization.StoreItemInTreasury(context, _organizationInfo.SettlementId, this, itemKey6, num15, -1, isBequest: true);
				num5 -= num15;
				if (num5 <= 0)
				{
					break;
				}
			}
		}
		ObjectPool<List<ItemKey>>.Instance.Return(list);
	}

	private int GetBequestRelationIndex(int id)
	{
		ushort relationType = DomainManager.Character.GetRelation(_id, id).RelationType;
		if (RelationType.HasRelation(relationType, 73))
		{
			return 0;
		}
		if (RelationType.HasRelation(relationType, 292))
		{
			return 1;
		}
		if (RelationType.HasRelation(relationType, 512))
		{
			return 2;
		}
		if (RelationType.HasRelation(relationType, 6144))
		{
			return 3;
		}
		if (RelationType.HasRelation(relationType, 1024))
		{
			return 4;
		}
		if (RelationType.HasRelation(relationType, 146))
		{
			return 5;
		}
		if (RelationType.HasRelation(relationType, 16384))
		{
			return 7;
		}
		return 6;
	}

	private int GetBequestRelationValue(int id)
	{
		sbyte favorabilityType = DomainManager.Character.GetFavorabilityType(_id, id);
		int num = GlobalConfig.Instance.BequestBehaviorRelationFactor[GetBehaviorType()][GetBequestRelationIndex(id)];
		return (favorabilityType > 0) ? (favorabilityType * num * GlobalConfig.Instance.BequestRelationPositiveFinalFactor) : (favorabilityType * num + GlobalConfig.Instance.BequestRelationNegativeFinalFactor);
	}

	private int CompareBequestCandidates(int a, int b)
	{
		return -GetBequestRelationValue(a).CompareTo(GetBequestRelationValue(b));
	}

	private int CompareBequests(ItemKey a, ItemKey b)
	{
		sbyte grade = ItemTemplateHelper.GetGrade(a.ItemType, a.TemplateId);
		sbyte grade2 = ItemTemplateHelper.GetGrade(b.ItemType, b.TemplateId);
		if (grade != grade2)
		{
			return grade.CompareTo(grade2);
		}
		int value = DomainManager.Item.GetValue(a);
		int value2 = DomainManager.Item.GetValue(b);
		if (value != value2)
		{
			return value.CompareTo(value2);
		}
		return a.TemplateId.CompareTo(b.TemplateId);
	}

	public unsafe ResourceInts GetResourcesAboveSatisfyingThreshold()
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		ResourceInts result = default(ResourceInts);
		for (sbyte b = 0; b < 8; b++)
		{
			int adjustedResourceSatisfyingAmount = orgMemberConfig.GetAdjustedResourceSatisfyingAmount(b);
			result.Items[b] = Math.Max(_resources.Items[b] - adjustedResourceSatisfyingAmount, 0);
		}
		return result;
	}

	public ItemKey GetMaxGradeItemToLose(IRandomSource random)
	{
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		list.Clear();
		sbyte currMaxGrade2 = -1;
		bool flag = GetAgeGroup() != 2;
		for (int i = 0; i < _equipment.Length; i++)
		{
			ItemKey itemKey2 = _equipment[i];
			if (itemKey2.IsValid() && (flag || i != 4))
			{
				currMaxGrade2 = AddItemToLose(itemKey2, currMaxGrade2, list);
			}
		}
		foreach (ItemKey key in _inventory.Items.Keys)
		{
			if (ItemDomain.CanItemBeLost(key))
			{
				currMaxGrade2 = AddItemToLose(key, currMaxGrade2, list);
			}
		}
		ItemKey result = ((list.Count > 0) ? list.GetRandom(random) : ItemKey.Invalid);
		ObjectPool<List<ItemKey>>.Instance.Return(list);
		return result;
		static sbyte AddItemToLose(ItemKey itemKey, sbyte currMaxGrade, List<ItemKey> itemsToLose)
		{
			sbyte grade = ItemTemplateHelper.GetGrade(itemKey.ItemType, itemKey.TemplateId);
			if (grade < currMaxGrade)
			{
				return currMaxGrade;
			}
			if (grade > currMaxGrade)
			{
				currMaxGrade = grade;
				itemsToLose.Clear();
			}
			itemsToLose.Add(itemKey);
			return currMaxGrade;
		}
	}

	public void GetItemsToLose(List<ItemKey> result, sbyte minGrade = 0, sbyte maxGrade = 8)
	{
		result.Clear();
		bool flag = GetAgeGroup() == 2;
		for (int i = 0; i < _equipment.Length; i++)
		{
			ItemKey item = _equipment[i];
			if (item.IsValid() && (flag || i != 4))
			{
				sbyte grade = ItemTemplateHelper.GetGrade(item.ItemType, item.TemplateId);
				if (grade >= minGrade && grade <= maxGrade)
				{
					result.Add(item);
				}
			}
		}
		foreach (ItemKey key in _inventory.Items.Keys)
		{
			if (ItemDomain.CanItemBeLost(key))
			{
				sbyte grade2 = ItemTemplateHelper.GetGrade(key.ItemType, key.TemplateId);
				if (grade2 >= minGrade && grade2 <= maxGrade)
				{
					result.Add(key);
				}
			}
		}
	}

	private void OfflineCreateInventoryOnCharacterCreation(DataContext context, sbyte itemType, short templateId, int amount)
	{
		if (amount <= 1 || ItemTemplateHelper.IsStackable(itemType, templateId))
		{
			ItemKey itemKey = DomainManager.Item.CreateItem(context, itemType, templateId);
			_inventory.OfflineAdd(itemKey, amount);
			return;
		}
		for (int i = 0; i < amount; i++)
		{
			ItemKey key = DomainManager.Item.CreateItem(context, itemType, templateId);
			_inventory.Items.Add(key, 1);
		}
	}

	private void OfflineCreateInventoryItem(DataContext context, sbyte itemType, short templateId, int amount)
	{
		if (amount <= 1 || ItemTemplateHelper.IsStackable(itemType, templateId))
		{
			ItemKey itemKey = DomainManager.Item.CreateItem(context, itemType, templateId);
			DomainManager.Item.SetOwner(itemKey, ItemOwnerType.CharacterInventory, _id);
			_inventory.OfflineAdd(itemKey, amount);
			return;
		}
		for (int i = 0; i < amount; i++)
		{
			ItemKey itemKey2 = DomainManager.Item.CreateItem(context, itemType, templateId);
			DomainManager.Item.SetOwner(itemKey2, ItemOwnerType.CharacterInventory, _id);
			_inventory.Items.Add(itemKey2, 1);
		}
	}

	public ItemKey GetInventoryRope(DataContext context, sbyte grade)
	{
		if (context.Random.CheckPercentProb(50))
		{
			foreach (var (result, _) in _inventory.Items)
			{
				if (result.ItemType == 12 && ItemTemplateHelper.GetItemSubType(result.ItemType, result.TemplateId) == 1206 && ItemTemplateHelper.GetGrade(result.ItemType, result.TemplateId) >= grade)
				{
					return result;
				}
			}
		}
		sbyte b = ItemDomain.GenerateRandomItemGrade(context.Random, grade);
		ItemKey itemKey2 = DomainManager.Item.CreateMisc(context, (short)(82 + b));
		AddInventoryItem(context, itemKey2, 1);
		return itemKey2;
	}

	public int GetKidnapMaxSlotCount()
	{
		return GlobalConfig.Instance.KidnapSlotBaseMaxCount + WorkingCarrierKidnapMaxSlotCount;
	}

	public LifeSkillItem LearnNewLifeSkill(DataContext context, short lifeSkillTemplateId, byte readingState)
	{
		int num = FindLearnedLifeSkillIndex(lifeSkillTemplateId);
		if (num >= 0)
		{
			return _learnedLifeSkills[num];
		}
		LifeSkillItem lifeSkillItem = new LifeSkillItem(lifeSkillTemplateId);
		lifeSkillItem.ReadingState = readingState;
		_learnedLifeSkills.Add(lifeSkillItem);
		SetLearnedLifeSkills(_learnedLifeSkills, context);
		if (lifeSkillItem.IsAllPagesRead())
		{
			DomainManager.Information.GainLifeSkillInformationToCharacter(context, _id, LifeSkill.Instance[lifeSkillTemplateId].Type);
		}
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			DomainManager.Taiwu.RegisterLifeSkill(context, lifeSkillItem);
			DomainManager.Taiwu.AddLegacyPoint(context, 14);
		}
		return lifeSkillItem;
	}

	public void UpdateLifeSkillReadingState(DataContext context, int learnedSkillIndex, byte readingState)
	{
		LifeSkillItem value = _learnedLifeSkills[learnedSkillIndex];
		bool flag = value.IsAllPagesRead();
		value.ReadingState = readingState;
		_learnedLifeSkills[learnedSkillIndex] = value;
		SetLearnedLifeSkills(_learnedLifeSkills, context);
		sbyte type = LifeSkill.Instance[value.SkillTemplateId].Type;
		if (!flag && value.IsAllPagesRead())
		{
			DomainManager.Information.GainLifeSkillInformationToCharacter(context, _id, type);
		}
	}

	public void ReadLifeSkillPage(DataContext context, int learnedSkillIndex, byte pageId)
	{
		LifeSkillItem value = _learnedLifeSkills[learnedSkillIndex];
		bool flag = value.IsAllPagesRead();
		value.SetPageRead(pageId);
		_learnedLifeSkills[learnedSkillIndex] = value;
		SetLearnedLifeSkills(_learnedLifeSkills, context);
		sbyte type = LifeSkill.Instance[value.SkillTemplateId].Type;
		if (!flag && value.IsAllPagesRead())
		{
			DomainManager.Information.GainLifeSkillInformationToCharacter(context, _id, type);
		}
	}

	public unsafe short GetLifeSkillAttainment(sbyte lifeSkillType)
	{
		return GetLifeSkillAttainments().Items[lifeSkillType];
	}

	public unsafe short GetLifeSkillQualification(sbyte lifeSkillType)
	{
		return GetLifeSkillQualifications().Items[lifeSkillType];
	}

	public unsafe short GetMaxLifeSkillAttainment()
	{
		ref LifeSkillShorts lifeSkillAttainments = ref GetLifeSkillAttainments();
		short num = 0;
		for (int i = 0; i < 16; i++)
		{
			if (lifeSkillAttainments.Items[i] > num)
			{
				num = lifeSkillAttainments.Items[i];
			}
		}
		return num;
	}

	public short GetMaxCombatSkillAttainment()
	{
		return GetCombatSkillAttainments().GetMaxCombatSkillValue();
	}

	public unsafe (sbyte, short) GetMaxCombatSkillAttainmentType()
	{
		ref CombatSkillShorts combatSkillAttainments = ref GetCombatSkillAttainments();
		sbyte maxCombatSkillType = combatSkillAttainments.GetMaxCombatSkillType();
		return (maxCombatSkillType, combatSkillAttainments.Items[maxCombatSkillType]);
	}

	public bool TryGetLearnedLifeSkill(short templateId, out LifeSkillItem lifeSkill)
	{
		int num = FindLearnedLifeSkillIndex(templateId);
		if (num < 0)
		{
			lifeSkill = default(LifeSkillItem);
			return false;
		}
		lifeSkill = _learnedLifeSkills[num];
		return true;
	}

	public int FindLearnedLifeSkillIndex(short skillTemplateId)
	{
		for (int i = 0; i < _learnedLifeSkills.Count; i++)
		{
			if (_learnedLifeSkills[i].SkillTemplateId == skillTemplateId)
			{
				return i;
			}
		}
		return -1;
	}

	public sbyte GetMaxLifeSkillAttainmentType(DataContext context)
	{
		return GetLifeSkillAttainments().GetMaxLifeSkillType(context.Random);
	}

	private unsafe LifeSkillShorts GetPredictLifeSkillAttainments(short skillTemplateId, int count)
	{
		LifeSkillShorts value = default(LifeSkillShorts);
		value.Initialize();
		GetLifeSkillBaseAttainment(ref value);
		Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[skillTemplateId];
		int num = GlobalConfig.Instance.AddAttainmentPerGrade[lifeSkillItem.Grade] / 5 * count;
		ref short reference = ref value.Items[lifeSkillItem.Type];
		reference += (short)num;
		GetLifeSkillAttainmentAddOns(ref value);
		return value;
	}

	public unsafe short GetPredictLifeSkillAttainment(short type, short skillTemplateId, int count)
	{
		LifeSkillShorts predictLifeSkillAttainments = GetPredictLifeSkillAttainments(skillTemplateId, count);
		return predictLifeSkillAttainments.Items[type];
	}

	public unsafe void GetLifeSkillBaseAttainment(ref LifeSkillShorts value)
	{
		int i = 0;
		for (int count = _learnedLifeSkills.Count; i < count; i++)
		{
			LifeSkillItem lifeSkillItem = _learnedLifeSkills[i];
			Config.LifeSkillItem lifeSkillItem2 = LifeSkill.Instance[lifeSkillItem.SkillTemplateId];
			int readPagesCount = lifeSkillItem.GetReadPagesCount();
			int num = GlobalConfig.Instance.AddAttainmentPerGrade[lifeSkillItem2.Grade] / 5 * readPagesCount;
			ref short reference = ref value.Items[lifeSkillItem2.Type];
			reference += (short)num;
		}
	}

	public sbyte GetLearnedLifeSkillMaxGradeByType(sbyte lifeSkillType)
	{
		sbyte b = 0;
		int i = 0;
		for (int count = _learnedLifeSkills.Count; i < count; i++)
		{
			LifeSkillItem lifeSkillItem = _learnedLifeSkills[i];
			Config.LifeSkillItem lifeSkillItem2 = LifeSkill.Instance[lifeSkillItem.SkillTemplateId];
			if (lifeSkillItem2.Type == lifeSkillType && lifeSkillItem2.Grade > b)
			{
				b = lifeSkillItem2.Grade;
			}
		}
		return b;
	}

	public int GetLearnedLifeSkillTotalValue(sbyte lifeSkillType)
	{
		int num = 0;
		int i = 0;
		for (int count = _learnedLifeSkills.Count; i < count; i++)
		{
			LifeSkillItem lifeSkillItem = _learnedLifeSkills[i];
			Config.LifeSkillItem lifeSkillItem2 = LifeSkill.Instance[lifeSkillItem.SkillTemplateId];
			if (lifeSkillItem2.Type == lifeSkillType)
			{
				int baseValue = ItemTemplateHelper.GetBaseValue(10, lifeSkillItem2.SkillBookId);
				int num2 = baseValue * lifeSkillItem.GetReadPagesCount() / 5;
				num += num2;
			}
		}
		return num;
	}

	public unsafe void GetLifeSkillAttainmentAddOns(ref LifeSkillShorts value)
	{
		ref LifeSkillShorts lifeSkillQualifications = ref GetLifeSkillQualifications();
		for (int i = 0; i < 16; i++)
		{
			int num = value.Items[i];
			int num2 = DomainManager.World.ApplyChallengeModeAttainment(lifeSkillQualifications.Items[i]);
			value.Items[i] = (short)(num2 * (100 + num) / 100 + num);
		}
		IBuildingEffectValue buildingBlockEffectObject = DomainManager.Building.GetBuildingBlockEffectObject(_location, EBuildingScaleEffect.LifeSkillAttainment);
		if (buildingBlockEffectObject != null)
		{
			for (int j = 0; j < 16; j++)
			{
				value[j] += (short)buildingBlockEffectObject.Get(j);
			}
		}
		for (int k = 0; k < 16; k++)
		{
			if (value.Items[k] < 0)
			{
				value.Items[k] = 0;
			}
		}
	}

	public List<short> GetUnlockedDebateStrategyList()
	{
		List<short> list = new List<short>();
		List<LifeSkillItem> learnedLifeSkills = GetLearnedLifeSkills();
		foreach (LifeSkillItem item in learnedLifeSkills)
		{
			if (CheckLearnedBookHasUnlockedDebateStrategy(item, out var strategyTemplateId, out var _) && !list.Contains(strategyTemplateId))
			{
				list.Add(strategyTemplateId);
			}
		}
		list.Sort();
		return list;
	}

	public Dictionary<sbyte, int> GetHasUnlockedDebateStrategyLearnedBookCountDict(int strategyLevel)
	{
		Dictionary<sbyte, int> dictionary = new Dictionary<sbyte, int>();
		List<LifeSkillItem> learnedLifeSkills = GetLearnedLifeSkills();
		foreach (LifeSkillItem item in learnedLifeSkills)
		{
			if (CheckLearnedBookHasUnlockedDebateStrategy(item, out var strategyTemplateId, out var lifeSkillType) && DebateStrategy.Instance[strategyTemplateId].Level == strategyLevel)
			{
				dictionary.TryGetValue(lifeSkillType, out var value);
				value = (dictionary[lifeSkillType] = value + 1);
			}
		}
		return dictionary;
	}

	public short GetUnlockedDebateStrategy(LifeSkillItem learnedLifeSkill, Dictionary<sbyte, int> oldUnlockCountDict)
	{
		if (!CheckLearnedBookHasUnlockedDebateStrategy(learnedLifeSkill, out var strategyTemplateId, out var lifeSkillType))
		{
			return -1;
		}
		DebateStrategyItem debateStrategyItem = DebateStrategy.Instance[strategyTemplateId];
		Dictionary<sbyte, int> hasUnlockedDebateStrategyLearnedBookCountDict = GetHasUnlockedDebateStrategyLearnedBookCountDict(debateStrategyItem.Level);
		oldUnlockCountDict.TryGetValue(lifeSkillType, out var value);
		hasUnlockedDebateStrategyLearnedBookCountDict.TryGetValue(lifeSkillType, out var value2);
		if (value == 0 && value2 == 1)
		{
			return strategyTemplateId;
		}
		return -1;
	}

	public bool CheckLearnedBookHasUnlockedDebateStrategy(LifeSkillItem learnedLifeSkill, out short strategyTemplateId, out sbyte lifeSkillType)
	{
		lifeSkillType = -1;
		strategyTemplateId = -1;
		Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[learnedLifeSkill.SkillTemplateId];
		SkillBookItem bookConfig = Config.SkillBook.Instance[lifeSkillItem.SkillBookId];
		sbyte grade = bookConfig.Grade;
		if (1 == 0)
		{
		}
		int num;
		switch (grade)
		{
		case 0:
		case 1:
		case 2:
			num = 1;
			break;
		case 3:
		case 4:
		case 5:
			num = 2;
			break;
		case 6:
		case 7:
		case 8:
			num = 3;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (1 == 0)
		{
		}
		int strategyLevel = num;
		strategyTemplateId = DebateStrategy.Instance.FirstOrDefault((DebateStrategyItem s) => s.LifeSkillType == bookConfig.LifeSkillType && s.Level == strategyLevel)?.TemplateId ?? (-1);
		lifeSkillType = bookConfig.LifeSkillType;
		if (!learnedLifeSkill.IsAllPagesRead())
		{
			return false;
		}
		return strategyTemplateId >= 0;
	}

	public int GetAllPagesReadCookingSkillBookCount()
	{
		return GetFinishedLifeSkillBookCountByType(14);
	}

	public int GetFinishedLifeSkillBookCountByType(sbyte lifeSkillType)
	{
		List<LifeSkillItem> learnedLifeSkills = GetLearnedLifeSkills();
		int num = 0;
		foreach (LifeSkillItem item in learnedLifeSkills)
		{
			if (item.IsAllPagesRead())
			{
				Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[item.SkillTemplateId];
				if (lifeSkillItem.Type == lifeSkillType)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void GetCanImproveLifeSkillTypes(ref SpanList<sbyte> canImproveLifeSkillTypes)
	{
		for (sbyte b = 0; b < 16; b++)
		{
			if (GetLifeSkillQualification(b) < 90)
			{
				canImproveLifeSkillTypes.Add(b);
			}
		}
	}

	internal void AddNoMindGuyFeature(DataContext context, bool resetAge)
	{
		OfflineSetTemplateId(1114);
		_organizationInfo.Grade = 0;
		_organizationInfo.Principal = true;
		_organizationInfo.OrgTemplateId = 16;
		_organizationInfo.SettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
		DomainManager.Organization.JoinOrganization(context, this, _organizationInfo, charIsCreating: false);
		if (resetAge)
		{
			SetCurrAge(16, context);
		}
		AddFeature(context, 860, removeMutexFeature: true);
		ItemKey itemKey = GetEquipment()[4];
		if (itemKey.IsValid())
		{
			ChangeEquipment(context, 4, -1, ItemKey.Invalid);
			RemoveInventoryItem(context, itemKey, 1, deleteItem: true, offLine: true);
		}
		itemKey = DomainManager.Item.CreateClothing(context, 101, GetGender());
		AddInventoryItem(context, itemKey, 1, offLine: true);
		ChangeEquipment(context, -1, 4, itemKey);
	}

	public int CalcMoveTimePercent()
	{
		return (IsOverweight ? CalcOverweightSanctionPercent() : 100) * CalcCarrierTimeBonus();
	}

	public int CalcOverweightSanctionPercent()
	{
		int currInventoryLoad = GetCurrInventoryLoad();
		int maxInventoryLoad = GetMaxInventoryLoad();
		return 300 + CValuePercent.ParseInt(currInventoryLoad - maxInventoryLoad, maxInventoryLoad);
	}

	public CValuePercentBonus CalcCarrierTimeBonus()
	{
		return -WorkingCarrierTimeBonus;
	}

	public sbyte GetValidOrganizationStateId()
	{
		if (_organizationInfo.SettlementId < 0)
		{
			return 0;
		}
		Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
		Location location = settlement.GetLocation();
		return DomainManager.Map.GetStateTemplateIdByAreaId(location.AreaId);
	}

	public Location CalcFurthestEscapeDestination(IRandomSource random)
	{
		short areaId = GetValidLocation().AreaId;
		int num = -1;
		short num2 = -1;
		for (short num3 = 0; num3 < 135; num3++)
		{
			if (num3 != areaId)
			{
				int totalTimeCost = DomainManager.Map.GetTotalTimeCost(this, areaId, num3);
				if (totalTimeCost > num)
				{
					num = totalTimeCost;
					num2 = num3;
				}
			}
		}
		MapAreaData element_Areas = DomainManager.Map.GetElement_Areas(num2);
		short blockId = element_Areas.StationBlockId;
		if (num2 < 45)
		{
			Span<short> span = stackalloc short[element_Areas.SettlementInfos.Length];
			SpanList<short> spanList = span;
			SettlementInfo[] settlementInfos = element_Areas.SettlementInfos;
			for (int i = 0; i < settlementInfos.Length; i++)
			{
				SettlementInfo settlementInfo = settlementInfos[i];
				if (settlementInfo.SettlementId >= 0)
				{
					spanList.Add(settlementInfo.BlockId);
				}
			}
			blockId = spanList.GetRandom(random);
		}
		return new Location(num2, blockId);
	}

	public CharacterMissionData GetMission(ECharacterMissionGroup missionGroup)
	{
		return ActionPlanningData.Missions[(int)missionGroup];
	}

	public void PostAdvanceMonth_UpdateMissions(DataContext context)
	{
		bool flag = false;
		int currDate = DomainManager.World.GetCurrDate();
		CharacterMissionData[] array = ActionPlanningData.Missions;
		int num = 4;
		if (array.Length < num)
		{
			CharacterMissionData[] array2 = new CharacterMissionData[num];
			Array.Copy(array, array2, array.Length);
			array = array2;
			ActionPlanningData.Missions = array;
		}
		for (int i = 0; i < array.Length; i++)
		{
			CharacterMissionData characterMissionData = array[i];
			if (characterMissionData != null)
			{
				if (characterMissionData.InKeepDuration)
				{
					if (characterMissionData.CanRemove)
					{
						array[i] = null;
						flag = true;
					}
					continue;
				}
				if (!characterMissionData.IsComplete && !characterMissionData.IsTimeout)
				{
					continue;
				}
				characterMissionData.EndDate = currDate;
				flag = true;
			}
			if (array[i] == null)
			{
				flag = OfflineCreateMission(context, (ECharacterMissionGroup)i) || flag;
			}
		}
		if (flag)
		{
			context.ParallelModificationsRecorder.RecordType(ParallelModificationType.PostAdvanceMonthUpdateMissions);
			context.ParallelModificationsRecorder.RecordParameterClass(this);
		}
	}

	public static void ComplementPostAdvanceMonth_UpdateMissions(DataContext context, Character character)
	{
		character.SetActionPlanningModified(context);
	}

	private bool OfflineCreateMission(DataContext context, ECharacterMissionGroup group)
	{
		if (!IsInteractableAsIntelligentCharacter())
		{
			return false;
		}
		IReadOnlyList<ECharacterMissionType> missionTypesInGroup = DomainManager.Character.GetMissionTypesInGroup(group);
		CharacterMissionItem characterMissionItem = null;
		foreach (ECharacterMissionType item in missionTypesInGroup)
		{
			ICharacterMissionCollection missionCollection = DomainManager.Character.GetMissionCollection(item);
			CharacterMissionItem mission = missionCollection.GetMission(context.Random, this);
			if (mission != null && (characterMissionItem == null || CompareMissionPriority(characterMissionItem, mission) < 0))
			{
				characterMissionItem = mission;
			}
		}
		if (characterMissionItem == null)
		{
			return false;
		}
		int currDate = DomainManager.World.GetCurrDate();
		CharacterMissionData[] missions = ActionPlanningData.Missions;
		if (missions[(int)group] == null)
		{
			missions[(int)group] = new CharacterMissionData();
		}
		CharacterMissionData characterMissionData = ActionPlanningData.Missions[(int)group];
		characterMissionData.Initialize(characterMissionItem.TemplateId, currDate);
		for (int num = characterMissionData.Goals.Count - 1; num >= 0; num--)
		{
			CharacterGoalData characterGoalData = characterMissionData.Goals[num];
			if (!characterGoalData.TemplateNode.CheckCanBeAdded(context, this))
			{
				characterMissionData.Goals.RemoveAt(num);
			}
			if (IsTemplateGoalComplete(context, characterGoalData.Template))
			{
				characterGoalData.SetAchieved(currDate - 1);
			}
		}
		return true;
	}

	private int CompareMissionPriority(CharacterMissionItem missionA, CharacterMissionItem missionB)
	{
		int maxPersonalityInTypes = GetMaxPersonalityInTypes(missionA.PersonalityTypes);
		int maxPersonalityInTypes2 = GetMaxPersonalityInTypes(missionB.PersonalityTypes);
		return (maxPersonalityInTypes != maxPersonalityInTypes2) ? maxPersonalityInTypes.CompareTo(maxPersonalityInTypes2) : missionA.Priority.CompareTo(missionB.Priority);
	}

	private int GetMaxPersonalityInTypes(IReadOnlyList<sbyte> personalityTypes)
	{
		Personalities personalities = GetPersonalities();
		int num = -1;
		foreach (sbyte personalityType in personalityTypes)
		{
			num = Math.Max(num, personalities[personalityType]);
		}
		return num;
	}

	private bool IsMissionComplete(DataContext context, CharacterMissionItem mission)
	{
		int[] goals = mission.Goals;
		if (goals == null || goals.Length <= 0)
		{
			return true;
		}
		int[] goals2 = mission.Goals;
		foreach (int index in goals2)
		{
			if (!IsTemplateGoalComplete(context, PlanningGoal.Instance[index]))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTemplateGoalComplete(DataContext context, PlanningGoalItem goal)
	{
		CharacterPlanningAgent planningAgent = context.PlanningAgent;
		planningAgent.Initialize(context, this, null);
		StateConditionAndValue<StateKey>[] preconditions = goal.Preconditions;
		foreach (StateConditionAndValue<StateKey> condition in preconditions)
		{
			if (!planningAgent.Memory.CheckCondition(planningAgent, condition))
			{
				return false;
			}
		}
		return true;
	}

	public CValueModify CalcMysteryBonus(ECharacterPropertyReferencedType propertyType)
	{
		CValueModify zero = CValueModify.Zero;
		ItemKey[] equipment = GetEquipment();
		foreach (ItemKey itemKey in equipment)
		{
			zero += DomainManager.Item.CalcMysteryBonus(itemKey, propertyType);
		}
		return zero;
	}

	public CValueModify CalcMysteryBonusCombatSkillPower(sbyte equipType)
	{
		if (1 == 0)
		{
		}
		CValueModify result = equipType switch
		{
			0 => CalcMysteryBonus(ECharacterPropertyReferencedType.SkillPowerNeigong), 
			1 => CalcMysteryBonus(ECharacterPropertyReferencedType.SkillPowerAttack), 
			2 => CalcMysteryBonus(ECharacterPropertyReferencedType.SkillPowerAgile), 
			3 => CalcMysteryBonus(ECharacterPropertyReferencedType.SkillPowerDefense), 
			4 => CalcMysteryBonus(ECharacterPropertyReferencedType.SkillPowerAssist), 
			_ => CValueModify.Zero, 
		};
		if (1 == 0)
		{
		}
		return result;
	}

	public CValueModify CalcMysteryBonusBaseDamageStepOuter(sbyte bodyPart)
	{
		if (1 == 0)
		{
		}
		CValueModify result;
		switch (bodyPart)
		{
		case 2:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepOuterHead);
			break;
		case 0:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepOuterChest);
			break;
		case 3:
		case 4:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepOuterHand);
			break;
		case 1:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepOuterBelly);
			break;
		case 5:
		case 6:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepOuterLeg);
			break;
		default:
			result = CValueModify.Zero;
			break;
		}
		if (1 == 0)
		{
		}
		return result;
	}

	public CValueModify CalcMysteryBonusBaseDamageStepInner(sbyte bodyPart)
	{
		if (1 == 0)
		{
		}
		CValueModify result;
		switch (bodyPart)
		{
		case 2:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepInnerHead);
			break;
		case 0:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepInnerChest);
			break;
		case 3:
		case 4:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepInnerHand);
			break;
		case 1:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepInnerBelly);
			break;
		case 5:
		case 6:
			result = CalcMysteryBonus(ECharacterPropertyReferencedType.BaseDamageStepInnerLeg);
			break;
		default:
			result = CValueModify.Zero;
			break;
		}
		if (1 == 0)
		{
		}
		return result;
	}

	public void AddMysteryCompatibility(DataContext context)
	{
		int mysteryMinCompatibilityPerCombat = GlobalConfig.Instance.MysteryMinCompatibilityPerCombat;
		int mysteryMaxCompatibilityPerCombat = GlobalConfig.Instance.MysteryMaxCompatibilityPerCombat;
		ItemKey[] equipment = GetEquipment();
		for (int i = 0; i < equipment.Length; i++)
		{
			ItemKey itemKey = equipment[i];
			if (itemKey.IsValid() && itemKey.GetConfig().MysteryEffect != null)
			{
				DomainManager.Item.ChangeMysteryCompatibility(context, itemKey, _id, context.Random.Next(mysteryMinCompatibilityPerCombat, mysteryMaxCompatibilityPerCombat + 1));
			}
		}
	}

	public void OfflinePossession(DataContext context, DeadCharacter deadCharacter, List<short> featureIds)
	{
		context.SwitchRandomSource((ulong)(((long)(_id ^ deadCharacter.BirthDate) << 32) ^ deadCharacter.DeathDate));
		_happiness = deadCharacter.Happiness;
		_baseMorality = deadCharacter.Morality;
		_preexistenceCharIds = deadCharacter.PreexistenceCharIds;
		_baseLifeSkillQualifications = deadCharacter.BaseLifeSkillQualifications;
		_baseCombatSkillQualifications = deadCharacter.BaseCombatSkillQualifications;
		_baseMainAttributes = deadCharacter.BaseMainAttributes;
		_featureIds.RemoveAll((short id) => !CharacterFeature.Instance[id].BodyTransform);
		if (GetFameType() >= 4)
		{
			_featureIds.Add(740);
		}
		else
		{
			sbyte fameType = GetFameType();
			if (fameType >= 0 && fameType < 3)
			{
				_featureIds.Add(741);
			}
		}
		if (featureIds != null && featureIds.Count != 0)
		{
			foreach (short featureId in featureIds)
			{
				OfflineAddFeature(featureId, removeMutexFeature: true);
			}
		}
		else
		{
			foreach (short featureId2 in deadCharacter.FeatureIds)
			{
				if (CharacterFeature.Instance[featureId2].MutexGroupId != 590 && CharacterFeature.Instance[featureId2].SoulTransform)
				{
					OfflineAddFeature(featureId2, removeMutexFeature: true, removeLowerOnly: true);
				}
			}
		}
		_featureIds.Sort(CharacterFeatureHelper.CompareFeature);
		context.RestoreRandomSource();
	}

	public static RecruitCharacterData GenerateRecruitCharacterData(IRandomSource random, sbyte peopleLevel, BuildingBlockKey blockKey, BuildingBlockData blockData)
	{
		Character taiwu = DomainManager.Taiwu.GetTaiwu();
		Location taiwuVillageLocation = DomainManager.Taiwu.GetTaiwuVillageLocation();
		BuildingBlockItem configData = blockData.ConfigData;
		sbyte random2 = Gender.GetRandom(random);
		bool flag = false;
		short num = (short)random.Next(18, 25);
		sbyte stateTemplateIdByAreaId = DomainManager.Map.GetStateTemplateIdByAreaId(taiwuVillageLocation.AreaId);
		sbyte sectID = MapState.Instance[stateTemplateIdByAreaId].SectID;
		short characterTemplateId = OrganizationDomain.GetCharacterTemplateId(sectID, stateTemplateIdByAreaId, random2);
		short memberId = OrganizationDomain.GetMemberId(taiwu.GetOrganizationInfo().OrgTemplateId, peopleLevel);
		OrganizationMemberItem item = OrganizationMember.Instance.GetItem(memberId);
		CharacterItem characterItem = Config.Character.Instance[characterTemplateId];
		short num2 = ((blockData.TemplateId == 217) ? ((short)Math.Min(random.Next(500, 751) + 25 * peopleLevel, 900)) : GenerateRandomAttraction(random, -1));
		short[] combatSkillsAdjust = configData.RecruitCombatSkillsAdjust;
		if (DomainManager.Building.IsDependKungfuPracticeRoom(configData))
		{
			List<short[]> adjusts = new List<short[]>();
			DomainManager.Building.BuildingBlockDependencies(blockKey, delegate(BuildingBlockData dependData, int _, BuildingBlockKey dependKey)
			{
				if (dependData.TemplateId == 52)
				{
					DomainManager.Building.BuildingBlockInfluences(dependKey, delegate(BuildingBlockData influenceData, int _)
					{
						adjusts.Add(influenceData.ConfigData.RecruitCombatSkillsAdjust);
					});
				}
			});
			combatSkillsAdjust = CharacterCreation.MergeAdjusts(adjusts, 14);
		}
		FeatureCreationContext featureCreationContext = new FeatureCreationContext
		{
			FeatureIds = new List<short>(),
			PotentialFeatureIds = new List<short>(),
			Gender = random2,
			BirthMonth = (sbyte)random.Next(0, 11),
			CurrAge = num,
			RandomFeaturesAtCreating = true,
			PotentialFeaturesAge = -1,
			DestinyType = -1,
			AllGoodBasicFeature = false,
			IsProtagonist = false
		};
		CharacterCreation.CreateFeatures(random, ref featureCreationContext);
		short randomOrgMemberClothing = OrganizationDomain.GetRandomOrgMemberClothing(random, item);
		AvatarData randomAvatar;
		short charm;
		do
		{
			randomAvatar = AvatarManager.Instance.GetRandomAvatar(random, random2, flag, characterItem.PresetBodyType, num2);
			bool flag2 = item.MonkType != 130;
			bool flag3 = random2 == 1 && !flag && !featureCreationContext.FeatureIds.Contains(168);
			for (sbyte b = 0; b < 7; b++)
			{
				if (1 == 0)
				{
				}
				bool flag4 = b switch
				{
					0 => flag2, 
					1 => num >= GlobalConfig.Instance.AgeShowBeard1 && flag3, 
					2 => flag3, 
					3 => SharedMethods.IsAbleToGrowWrinkle1(num), 
					4 => SharedMethods.IsAbleToGrowWrinkle2(num), 
					5 => SharedMethods.IsAbleToGrowWrinkle3(num), 
					6 => IsAbleToGrowEyebrow(), 
					_ => false, 
				};
				if (1 == 0)
				{
				}
				bool flag5 = flag4;
				randomAvatar.SetGrowableElementShowingAbility(b, flag5);
				randomAvatar.SetGrowableElementShowingState(b, flag5);
			}
			charm = randomAvatar.GetCharm(num, Config.Clothing.Instance[randomOrgMemberClothing].DisplayId);
		}
		while (Math.Abs(num2 - charm) > 100);
		num2 = charm;
		int num3 = 0;
		foreach (short featureId in featureCreationContext.FeatureIds)
		{
			int characterPropertyBonus = CharacterFeature.GetCharacterPropertyBonus(featureId, ECharacterPropertyReferencedType.Attraction);
			num3 = EDataSumType.All.Sum(num3, characterPropertyBonus);
		}
		short num4 = (short)(num2 + num3);
		short num5 = 0;
		foreach (short featureId2 in featureCreationContext.FeatureIds)
		{
			num5 += CharacterFeature.Instance[featureId2].AttractionPercentBonus;
		}
		num4 = (short)(num4 * (100 + num5) / 100);
		List<sbyte> list = new List<sbyte>();
		ExtraDomain.GetRandomCmdTypes(random, list, CalcMedalCount);
		RecruitCharacterData recruitCharacterData = new RecruitCharacterData
		{
			TemplateId = characterTemplateId,
			PeopleLevel = peopleLevel,
			Age = num,
			BirthMonth = featureCreationContext.BirthMonth,
			FullName = CharacterDomain.GenerateRandomHanName(random, -1, -1, random2, 0),
			BaseAttraction = num2,
			FinalAttraction = num4,
			AvatarData = randomAvatar,
			MainAttributes = CharacterCreation.CreateMainAttributes(random, peopleLevel, item.MainAttributesAdjust, null, 0),
			FeatureIds = featureCreationContext.FeatureIds,
			Gender = random2,
			Transgender = flag,
			CombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, peopleLevel, combatSkillsAdjust, null, 0),
			CombatSkillQualificationGrowthType = (sbyte)random.Next(3),
			LifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, peopleLevel, configData.RecruitLifeSkillsAdjust, null, 0),
			LifeSkillQualificationGrowthType = (sbyte)random.Next(3),
			ClothingTemplateId = randomOrgMemberClothing,
			TeammateCommands = list
		};
		recruitCharacterData.Recalculate();
		return recruitCharacterData;
		int CalcMedalCount(sbyte medalType)
		{
			return CharacterFeatureHelper.CalcFeatureMedalValue(featureCreationContext.FeatureIds, medalType);
		}
	}

	[IteratorStateMachine(typeof(<GetInvokedSolarTerm>d__679))]
	public IEnumerable<SolarTermItem> GetInvokedSolarTerm()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new <GetInvokedSolarTerm>d__679(-2)
		{
			<>4__this = this
		};
	}

	public CValuePercentBonus GetSolarTermBonus(int value)
	{
		return GetSolarTermValue(value);
	}

	public int GetSolarTermValue(int value)
	{
		if (DomainManager.Taiwu.GetTaiwuCharId() != _id)
		{
			return value;
		}
		if (!DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(30))
		{
			return value;
		}
		List<short> list = ObjectPool<List<short>>.Instance.Get();
		for (int i = 0; i < 9; i++)
		{
			ItemKey itemKey = _eatingItems.Get(i);
			if (itemKey.ItemType == 9)
			{
				TeaWineItem teaWineItem = Config.TeaWine.Instance[itemKey.TemplateId];
				if (teaWineItem.ItemSubType == 901 && !list.Contains(itemKey.TemplateId))
				{
					list.Add(itemKey.TemplateId);
				}
			}
		}
		int count = list.Count;
		ObjectPool<List<short>>.Instance.Return(list);
		ProfessionData professionData = DomainManager.Extra.GetProfessionData(7);
		return value * professionData.GetSeniorityToWineTasterSolarTermBonus(count);
	}

	public CValueModifyDelta GetSolarTermBonusHealInjury(bool inner)
	{
		int num = 0;
		sbyte value = (inner ? GlobalConfig.Instance.SolarTermAddHealInnerInjury : GlobalConfig.Instance.SolarTermAddHealOuterInjury);
		foreach (SolarTermItem item in GetInvokedSolarTerm())
		{
			if (inner ? item.InnerHealingBuff : item.OuterHealingBuff)
			{
				num += GetSolarTermValue(value);
			}
		}
		return new CValueModifyDelta(EDataModifyType.AddPercent, num);
	}

	public CValueModifyDelta GetSolarTermBonusHealPoison(sbyte poisonType)
	{
		int num = 0;
		foreach (SolarTermItem item in GetInvokedSolarTerm())
		{
			if (item.DetoxBuffType == poisonType)
			{
				num += GetSolarTermValue(GlobalConfig.Instance.SolarTermAddHealPoison);
			}
		}
		return new CValueModifyDelta(EDataModifyType.AddPercent, num);
	}

	public CValueModifyDelta GetSolarTermBonusAddPoison(sbyte poisonType)
	{
		int num = 0;
		foreach (SolarTermItem item in GetInvokedSolarTerm())
		{
			if (item.PoisonBuffType == poisonType)
			{
				num += GetSolarTermValue(GlobalConfig.Instance.SolarTermAddPoisonEffect);
			}
		}
		return new CValueModifyDelta(EDataModifyType.AddPercent, num);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void ActivateAdvanceMonthStatus(byte statusType)
	{
		_advanceMonthStatus |= statusType;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void DeactivateAdvanceMonthStatus(byte statusType)
	{
		_advanceMonthStatus &= (byte)(~statusType);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal bool IsActiveAdvanceMonthStatus(byte statusType)
	{
		return (_advanceMonthStatus & statusType) != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal void ResetAdvanceMonthStatus()
	{
		_advanceMonthStatus = 0;
	}

	public void PeriAdvanceMonth_UpdateStatus(DataContext context)
	{
		PeriAdvanceMonthUpdateStatusModification periAdvanceMonthUpdateStatusModification = new PeriAdvanceMonthUpdateStatusModification(this);
		IRandomSource random = context.Random;
		OfflineChangeXiangshuInfection(periAdvanceMonthUpdateStatusModification);
		OfflineIncreaseAge(context, periAdvanceMonthUpdateStatusModification);
		if (!OfflineUpdatePregnantState(context, periAdvanceMonthUpdateStatusModification))
		{
			context.ParallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdateStatus);
			context.ParallelModificationsRecorder.RecordParameterClass(periAdvanceMonthUpdateStatusModification);
			return;
		}
		OfflineUpdateEatingItemEffect(context, periAdvanceMonthUpdateStatusModification);
		OfflineUpdateFeaturePoisons(context, periAdvanceMonthUpdateStatusModification);
		if (_xiangshuInfection < 200)
		{
			OfflineAutoRecoverCurrNeili(periAdvanceMonthUpdateStatusModification);
			OfflineChangeQiDisorder(periAdvanceMonthUpdateStatusModification);
			DomainManager.World.ApplyChallengeModeAdvanceMonthWorsen(random, this, ref _injuries, ref _poisoned, periAdvanceMonthUpdateStatusModification);
			OfflineChangeInjuries(context.Random, periAdvanceMonthUpdateStatusModification);
			OfflineAutoRecoverPoisoned(periAdvanceMonthUpdateStatusModification);
			OfflineAutoRecoverMainAttributes();
		}
		else
		{
			OfflineRecoverAllForXiangshuInfected(periAdvanceMonthUpdateStatusModification);
		}
		OfflineUpdateHappiness(periAdvanceMonthUpdateStatusModification);
		if (_id != DomainManager.Taiwu.GetTaiwuCharId() && GetAgeGroup() != 0 && _kidnapperId < 0)
		{
			OfflineUseResourcesForHealingAndDetox(periAdvanceMonthUpdateStatusModification);
			context.AdvanceMonthRelatedData.CategorizedRegenItems(_inventory.Items);
			OfflineUseMedicineForHealingAndDetox(context, periAdvanceMonthUpdateStatusModification);
			OfflineUpdateHealth();
			OfflineUseResourcesForHealth(periAdvanceMonthUpdateStatusModification);
			OfflineUseMedicineForHealth(context, periAdvanceMonthUpdateStatusModification);
			OfflineUseMedicineForWug(context, periAdvanceMonthUpdateStatusModification);
			OfflineUseItemForNeili(context, periAdvanceMonthUpdateStatusModification);
			OfflineUseFoodForMainAttributes(context, periAdvanceMonthUpdateStatusModification);
			OfflineUseTeaWineForHappiness(context, periAdvanceMonthUpdateStatusModification);
			context.AdvanceMonthRelatedData.ReleaseCategorizedRegenItems();
		}
		else
		{
			OfflineUpdateHealth();
		}
		OfflineUpdateEatingItems(context, periAdvanceMonthUpdateStatusModification);
		ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
		parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdateStatus);
		parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthUpdateStatusModification);
	}

	public static void ComplementPeriAdvanceMonth_UpdateStatus(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		Character character = mod.Character;
		if (mod.ResourcesChanged)
		{
			character.SetResources(ref character.GetResources(), context);
		}
		if (mod.EatingItemsChanged)
		{
			character.SetEatingItems(ref character.GetEatingItems(), context);
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			if (mod.RemovedWugKings != null)
			{
				foreach (ItemKey removedWugKing in mod.RemovedWugKings)
				{
					monthlyNotificationCollection.AddWugKingDead(character.GetId(), removedWugKing.ItemType, removedWugKing.TemplateId);
				}
			}
			if (mod.RemovedSafetyWugKings != null)
			{
				foreach (ItemKey removedSafetyWugKing in mod.RemovedSafetyWugKings)
				{
					monthlyNotificationCollection.AddWugKingDeadSpecial(character.GetId(), removedSafetyWugKing.ItemType, removedSafetyWugKing.TemplateId);
				}
			}
			if (mod.RemovedWugs != null)
			{
				foreach (short removedWug in mod.RemovedWugs)
				{
					Events.RaiseRemoveWug(context, character._id, removedWug);
				}
			}
		}
		character.SetCurrMainAttributes(character.GetCurrMainAttributes(), context);
		if (mod.CurrNeiliChanged)
		{
			character.SetCurrNeili(character.GetCurrNeili(), context);
		}
		if (mod.QiDisorderChanged)
		{
			character.SetDisorderOfQi(character.GetDisorderOfQi(), context);
		}
		if (mod.InjuriesChanged)
		{
			character.SetInjuries(character.GetInjuries(), context);
		}
		if (mod.PoisonedChanged)
		{
			character.SetPoisoned(ref character.GetPoisoned(), context);
		}
		if (mod.InventoryChanged)
		{
			character.SetInventory(character.GetInventory(), context);
		}
		if (mod.HappinessChanged)
		{
			character.SetHappiness(character.GetHappiness(), context);
		}
		if (mod.XiangshuInfectionChanged)
		{
			character.SetXiangshuInfection(character._xiangshuInfection, context);
		}
		if (character.IsTaiwu())
		{
			MonthlyNotificationCollection monthlyNotificationCollection2 = DomainManager.World.GetMonthlyNotificationCollection();
			OuterAndInnerInts challengeModeWorsenInjuryCount = mod.ChallengeModeWorsenInjuryCount;
			var (num3, num4) = (OuterAndInnerInts)(ref challengeModeWorsenInjuryCount);
			if (num3 > 0)
			{
				monthlyNotificationCollection2.AddChallengeModeAdvanceMonthWorsenInjuryOuter(num3);
			}
			if (num4 > 0)
			{
				monthlyNotificationCollection2.AddChallengeModeAdvanceMonthWorsenInjuryInner(num4);
			}
			if (mod.ChallengeModeWorsenAnyPoison)
			{
				monthlyNotificationCollection2.AddChallengeModeAdvanceMonthWorsenPoison();
			}
		}
		if (mod.CurrAgeChanged)
		{
			character.SetCurrAge(character._currAge, context);
			AvatarData avatar = character.GetAvatar();
			if (avatar.UpdateGrowableElementsShowingAbilities(character))
			{
				character.SetAvatar(avatar, context);
			}
			Events.RaiseCharacterAgeChanged(context, character, character._currAge - 1, character._currAge);
		}
		if (mod.HealthChanged)
		{
			character.SetHealth(character._health, context);
		}
		if (mod.MaxHealthChanged)
		{
			character.SetBaseMaxHealth(character._baseMaxHealth, context);
		}
		if (mod.ActualAgeChanged)
		{
			character.SetActualAge(character._actualAge, context);
		}
		character.TryGrowAvatarElements(context);
		if (mod.HobbyChanged)
		{
			character.CommitChangingHobby(context);
			if (mod.FavorabilitiesOfRelatedChars != null)
			{
				DomainManager.Character.ApplyFavorabilitiesOfRelatedCharsWhenChangingHobby(context, character.GetId(), mod.FavorabilitiesOfRelatedChars);
			}
		}
		if (mod.PregnantStateModification != null)
		{
			DomainManager.Character.ApplyPregnantStateChange(context, character, mod.PregnantStateModification);
		}
		if (mod.ConsumedForbiddenFoodsOrWines != null)
		{
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			foreach (ItemKey consumedForbiddenFoodsOrWine in mod.ConsumedForbiddenFoodsOrWines)
			{
				lifeRecordCollection.AddMonkBreakRule(character._id, currDate, character._location, consumedForbiddenFoodsOrWine.ItemType, consumedForbiddenFoodsOrWine.TemplateId);
				SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
				int dataOffset = secretInformationCollection.AddMonkBreakRule(character._id, (ulong)consumedForbiddenFoodsOrWine);
				DomainManager.Information.AddSecretInformation(context, dataOffset);
			}
		}
		if (mod.FeaturesChanged)
		{
			character.SetFeatureIds(character.GetFeatureIds(), context);
		}
		DomainManager.Extra.TryRegenerateTeammateCommand(context, character);
		if (character._id != DomainManager.Taiwu.GetTaiwuCharId() && character.GetAgeGroup() != 0)
		{
			DomainManager.Extra.UpdateCombatSkillProficiency(context, character);
		}
		if (mod.PersonalNeedsChanged)
		{
			character.SetActionPlanningModified(context);
		}
		if (mod.NewClothingTemplateId != -1)
		{
			character.ForceReplaceClothing(context, mod.NewClothingTemplateId);
		}
		short health = character.GetHealth();
		character.SetHealth(health, context);
		if (mod.CurrMainAttributesChanged)
		{
			character.SetCurrMainAttributes(character._currMainAttributes, context);
		}
		if (mod.UsedHealingCount > 0)
		{
			DomainManager.Character.UseCombatResources(context, character._id, EHealActionType.Healing, mod.UsedHealingCount);
		}
		if (mod.UsedDetoxCount > 0)
		{
			DomainManager.Character.UseCombatResources(context, character._id, EHealActionType.Detox, mod.UsedDetoxCount);
		}
		if (mod.UsedBreathingCount > 0)
		{
			DomainManager.Character.UseCombatResources(context, character._id, EHealActionType.Breathing, mod.UsedBreathingCount);
		}
		if (mod.UsedRecoverCount > 0)
		{
			DomainManager.Character.UseCombatResources(context, character._id, EHealActionType.Recover, mod.UsedRecoverCount);
		}
		if (character.GetId() == DomainManager.Taiwu.GetTaiwuCharId())
		{
			if (mod.XiangshuInfectionFeatureChanged == 211)
			{
				DomainManager.World.SetTaiwuGettingCompletelyInfected();
			}
			else if (mod.XiangshuInfectionFeatureChanged == 210)
			{
				MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
				monthlyEventCollection.AddTaiwuInfectedPartially(character.GetId(), character._location);
				Events.RaiseXiangshuInfectionFeatureChanged(context, character, mod.XiangshuInfectionFeatureChanged);
			}
			else if (character.GetXiangshuInfection() >= 200 && character._featureIds.Contains(733))
			{
				MonthlyEventCollection monthlyEventCollection2 = DomainManager.World.GetMonthlyEventCollection();
				monthlyEventCollection2.AddMirrorCreatedImpostureXiangshuInfected(character._id, character._location);
			}
			PregnantStateModification pregnantStateModification = mod.PregnantStateModification;
			if (pregnantStateModification != null && pregnantStateModification.LostMother)
			{
				DomainManager.World.SetTaiwuDying(isTaiwuDyingOfDystocia: true);
			}
		}
		else
		{
			if (mod.XiangshuInfectionFeatureChanged >= 0)
			{
				Events.RaiseXiangshuInfectionFeatureChanged(context, character, mod.XiangshuInfectionFeatureChanged);
			}
			PregnantStateModification pregnantStateModification = mod.PregnantStateModification;
			if (pregnantStateModification != null && pregnantStateModification.LostMother)
			{
				DomainManager.Character.MakeCharacterDead(context, character, 2);
			}
		}
	}

	private void ApplyItemLost(DataContext context, List<(MapBlockData block, ItemKey itemKey, int amount)> itemsToBeLost)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		SetInventory(_inventory, context);
		SetHappiness(_happiness, context);
		bool flag = false;
		ItemKey itemKey = ItemKey.Invalid;
		int i = 0;
		for (int count = itemsToBeLost.Count; i < count; i++)
		{
			var (mapBlockData, itemKey2, amount) = itemsToBeLost[i];
			DomainManager.Item.RemoveOwner(itemKey2, ItemOwnerType.CharacterInventory, _id);
			if (mapBlockData != null)
			{
				DomainManager.Map.AddBlockItem(context, mapBlockData, itemKey2, amount);
			}
			else
			{
				DomainManager.Item.RemoveItem(context, itemKey2);
			}
			lifeRecordCollection.AddLoseOverloadingItem(_id, currDate, _location, itemKey2.ItemType, itemKey2.TemplateId);
			if (!flag && ItemTemplateHelper.GetGrade(itemKey2.ItemType, itemKey2.TemplateId) >= 6)
			{
				flag = true;
				if (!itemKey.IsValid() || ItemTemplateHelper.GetBaseValue(itemKey.ItemType, itemKey.TemplateId) < ItemTemplateHelper.GetBaseValue(itemKey2.ItemType, itemKey2.TemplateId))
				{
					itemKey = itemKey2;
				}
			}
		}
		if (flag)
		{
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddLoseOverloadingItem(_id, (ulong)itemKey, _location);
			DomainManager.Information.AddSecretInformationWithNecessity(context, dataOffset, withInitialDistribute: true, necessarily: false, null);
		}
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			int j = 0;
			for (int num = Math.Min(100, itemsToBeLost.Count); j < num; j++)
			{
				ItemKey item = itemsToBeLost[j].itemKey;
				monthlyNotificationCollection.AddLoseItemCausedByInventoryFull(_id, item.ItemType, item.TemplateId);
			}
		}
	}

	public void PeriAdvanceMonth_SelfImprovement(DataContext context)
	{
		if (GetAgeGroup() != 0)
		{
			PeriAdvanceMonthSelfImprovementModification periAdvanceMonthSelfImprovementModification = new PeriAdvanceMonthSelfImprovementModification(this);
			OfflineUpdateConsummateLevel(context, periAdvanceMonthSelfImprovementModification);
			OfflineApplyLoopNeigong(context, periAdvanceMonthSelfImprovementModification);
			OfflineIncreaseQualifications(context, periAdvanceMonthSelfImprovementModification);
			PeriAdvanceMonth_SelfImprovement_LearnNewSkills(context);
			if (periAdvanceMonthSelfImprovementModification.IsChanged)
			{
				ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
				parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthSelfImprovement);
				parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthSelfImprovementModification);
			}
		}
	}

	private void OfflineUpdateConsummateLevel(DataContext context, PeriAdvanceMonthSelfImprovementModification mod)
	{
		sbyte maxConsummateLevel = GetMaxConsummateLevel();
		if (_consummateLevel >= maxConsummateLevel)
		{
			return;
		}
		int characterConsummateLevelProgress = DomainManager.Extra.GetCharacterConsummateLevelProgress(_id);
		characterConsummateLevelProgress += GlobalConfig.Instance.ConsummateLevelProgressSpeed[_organizationInfo.Grade];
		do
		{
			int num = GlobalConfig.Instance.ConsummateLevelProgressThreshold[_consummateLevel];
			if (characterConsummateLevelProgress >= num)
			{
				_consummateLevel++;
				mod.ConsummateLevelChanged = true;
				characterConsummateLevelProgress -= num;
				continue;
			}
			break;
		}
		while (_consummateLevel < maxConsummateLevel);
		mod.ConsummateLevelProgress = characterConsummateLevelProgress;
	}

	private void OfflineApplyLoopNeigong(DataContext context, PeriAdvanceMonthSelfImprovementModification mod)
	{
		if (_loopingNeigong >= 0)
		{
			CombatSkillItem skillCfg = Config.CombatSkill.Instance[_loopingNeigong];
			(short neili, short qiDisorder, int[] extraNeiliAllocationProgress) tuple = CombatSkillDomain.CalcNeigongLoopingEffect(context.Random, this, skillCfg);
			short item = tuple.neili;
			short item2 = tuple.qiDisorder;
			int[] item3 = tuple.extraNeiliAllocationProgress;
			mod.LoopingNeigong = (_loopingNeigong, item, item2);
			mod.ExtraNeiliAllocationProgress = item3;
		}
		short num = CalcExpectedNeili();
		if (_extraNeili < num)
		{
			_extraNeili = num;
			mod.ExtraNeiliChanged = true;
		}
	}

	private void OfflineIncreaseQualifications(DataContext context, PeriAdvanceMonthSelfImprovementModification mod)
	{
		if (_usedQualificationPotential >= GlobalConfig.Instance.TaiwuVillagerMaxPotential || GetAgeGroup() != 2 || _organizationInfo.OrgTemplateId == 0 || _organizationInfo.OrgTemplateId == 16)
		{
			return;
		}
		IRandomSource random = context.Random;
		int percentProb = AdvancingMonthFormula.DefValue.QualificationGrowthTriggerChance.Calculate();
		if (!random.CheckPercentProb(percentProb))
		{
			return;
		}
		_usedQualificationPotential++;
		EQualificationImproveSources eQualificationImproveSources = EQualificationImproveSources.None;
		if (AdvancingMonthFormula.DefValue.QualificationGrowthGuaranteed.Calculate(_usedQualificationPotential) == 0)
		{
			eQualificationImproveSources |= EQualificationImproveSources.Guaranteed;
		}
		(sbyte, bool) randomSkillTypeByAdjust = GetRandomSkillTypeByAdjust(context);
		Personalities personalities = GetPersonalities();
		HashSet<int> relatedCharIds = DomainManager.Character.GetRelatedCharIds(_id, 2048);
		int item = -1;
		short num = 0;
		sbyte personalityType;
		short arg;
		if (randomSkillTypeByAdjust.Item2)
		{
			personalityType = Config.CombatSkillType.Instance[randomSkillTypeByAdjust.Item1].PersonalityType;
			arg = GetCombatSkillQualification(randomSkillTypeByAdjust.Item1);
			if (relatedCharIds.Count > 0)
			{
				foreach (int item2 in relatedCharIds)
				{
					if (DomainManager.Character.TryGetElement_Objects(item2, out var element))
					{
						short combatSkillQualification = element.GetCombatSkillQualification(randomSkillTypeByAdjust.Item1);
						if (combatSkillQualification >= num)
						{
							num = combatSkillQualification;
							item = item2;
						}
					}
				}
			}
		}
		else
		{
			personalityType = Config.LifeSkillType.Instance[randomSkillTypeByAdjust.Item1].PersonalityType;
			arg = GetLifeSkillQualification(randomSkillTypeByAdjust.Item1);
			if (relatedCharIds.Count > 0)
			{
				foreach (int item3 in relatedCharIds)
				{
					if (DomainManager.Character.TryGetElement_Objects(item3, out var element2))
					{
						short lifeSkillQualification = element2.GetLifeSkillQualification(randomSkillTypeByAdjust.Item1);
						if (lifeSkillQualification >= num)
						{
							num = lifeSkillQualification;
							item = item3;
						}
					}
				}
			}
		}
		int percentProb2 = AdvancingMonthFormula.DefValue.QualificationGrowthPersonality.Calculate(personalities[personalityType]);
		if (context.Random.CheckPercentProb(percentProb2))
		{
			eQualificationImproveSources |= EQualificationImproveSources.Personality;
		}
		int percentProb3 = AdvancingMonthFormula.DefValue.QualificationGrowthMentor.Calculate(num, arg);
		if (context.Random.CheckPercentProb(percentProb3))
		{
			eQualificationImproveSources |= EQualificationImproveSources.Mentor;
		}
		mod.ImprovedSkillQualification = (randomSkillTypeByAdjust.Item1, randomSkillTypeByAdjust.Item2, eQualificationImproveSources, item);
	}

	private (sbyte skillType, bool isCombatSkill) GetRandomSkillTypeByAdjust(DataContext context)
	{
		Span<(sbyte, bool)> span = stackalloc(sbyte, bool)[30];
		SpanList<(sbyte, bool)> spanList = span;
		Span<(sbyte, bool, short)> span2 = stackalloc(sbyte, bool, short)[30];
		SpanList<(sbyte, bool, short)> weights2 = span2;
		OrganizationMemberItem orgMemberConfig = _organizationInfo.GetOrgMemberConfig();
		weights2.Add((-1, false, 6));
		weights2.Add((-1, true, 6));
		for (sbyte b = 0; b < 14; b++)
		{
			short num = orgMemberConfig.CombatSkillsAdjust[b];
			if (num >= 0)
			{
				weights2.Add((b, true, num));
			}
			else
			{
				spanList.Add((b, true));
			}
		}
		for (sbyte b2 = 0; b2 < 16; b2++)
		{
			short num2 = orgMemberConfig.LifeSkillsAdjust[b2];
			if (num2 >= 0)
			{
				weights2.Add((b2, false, num2));
			}
			else
			{
				spanList.Add((b2, false));
			}
		}
		(sbyte, bool) tuple = GetRandomResult(weights2, context.Random);
		return (tuple.Item1 < 0) ? spanList.GetRandom(context.Random) : tuple;
		(sbyte skillType, bool isCombatSkill) GetRandomResult(SpanList<(sbyte skillType, bool isCombatSkill, short weight)> weights, IRandomSource random)
		{
			int num3 = 0;
			SpanList<(sbyte, bool, short)>.Enumerator enumerator = weights.GetEnumerator();
			while (enumerator.MoveNext())
			{
				(sbyte, bool, short) current = enumerator.Current;
				num3 += current.Item3;
			}
			int num4 = random.Next(0, num3);
			SpanList<(sbyte, bool, short)>.Enumerator enumerator2 = weights.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				(sbyte, bool, short) current2 = enumerator2.Current;
				num4 -= current2.Item3;
				if (num4 < 0)
				{
					return (current2.Item1, current2.Item2);
				}
			}
			throw new Exception($"Unable to get random skill type {this}.");
		}
	}

	public void PeriAdvanceMonth_SelfImprovement_Taiwu(DataContext context)
	{
		PeriAdvanceMonthSelfImprovementModification periAdvanceMonthSelfImprovementModification = new PeriAdvanceMonthSelfImprovementModification(this);
		if (GenerateNeigongLoopingImprovementForTaiwu(context, out var neili, out var qiDisorder, out var extraNeiliAllocationProgress))
		{
			periAdvanceMonthSelfImprovementModification.LoopingNeigong = (_loopingNeigong, neili, qiDisorder);
			periAdvanceMonthSelfImprovementModification.ExtraNeiliAllocationProgress = extraNeiliAllocationProgress;
		}
		if (periAdvanceMonthSelfImprovementModification.IsChanged)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthSelfImprovement);
			parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthSelfImprovementModification);
		}
	}

	public bool GenerateNeigongLoopingImprovementForTaiwu(DataContext context, out short neili, out short qiDisorder, out int[] extraNeiliAllocationProgress)
	{
		if (_loopingNeigong >= 0)
		{
			CombatSkillItem skillCfg = Config.CombatSkill.Instance[_loopingNeigong];
			(short, short, int[]) tuple = CombatSkillDomain.CalcNeigongLoopingEffect(context.Random, this, skillCfg);
			neili = tuple.Item1;
			qiDisorder = tuple.Item2;
			extraNeiliAllocationProgress = tuple.Item3;
			byte loopingDifficulty = DomainManager.World.GetLoopingDifficulty();
			short num = WorldCreation.Instance[(byte)4].InfluenceFactors[loopingDifficulty];
			neili = (short)(neili * num / 100);
			return true;
		}
		neili = 0;
		qiDisorder = 0;
		extraNeiliAllocationProgress = null;
		return false;
	}

	private short CalcExpectedNeili()
	{
		int num = _extraNeili;
		for (sbyte b = _organizationInfo.Grade; b >= 0; b--)
		{
			OrganizationInfo organizationInfo = _organizationInfo;
			organizationInfo.Grade = b;
			OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(organizationInfo);
			if (orgMemberConfig.ConsummateLevel <= _consummateLevel)
			{
				if (orgMemberConfig.ConsummateLevel == _consummateLevel || b == _organizationInfo.Grade)
				{
					num = orgMemberConfig.Neili;
					break;
				}
				organizationInfo.Grade++;
				OrganizationMemberItem orgMemberConfig2 = OrganizationDomain.GetOrgMemberConfig(organizationInfo);
				num = _consummateLevel * (orgMemberConfig.Neili + orgMemberConfig2.Neili) / (orgMemberConfig.ConsummateLevel + orgMemberConfig2.ConsummateLevel);
				break;
			}
		}
		return (short)num;
	}

	public static void ComplementPeriAdvanceMonth_SelfImprovement(DataContext context, PeriAdvanceMonthSelfImprovementModification mod)
	{
		Character character = mod.Character;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		if (mod.LoopingNeigong.combatSkillTemplateId >= 0)
		{
			DomainManager.CombatSkill.ApplyNeigongLoopingEffect(context, character, mod.LoopingNeigong.combatSkillTemplateId, mod.LoopingNeigong.neili, mod.ExtraNeiliAllocationProgress);
			if (mod.LoopingNeigong.qiDisorder != 0)
			{
				character.ChangeDisorderOfQiRandomRecovery(context, mod.LoopingNeigong.qiDisorder);
			}
		}
		if (mod.ResourcesChanged)
		{
			character.SetResources(ref character.GetResources(), context);
		}
		if (mod.ConsummateLevelChanged)
		{
			lifeRecordCollection.AddConsummateLevelIncreased(character._id, currDate, location);
			character.SetConsummateLevel(character._consummateLevel, context);
		}
		if (mod.ConsummateLevelProgress >= 0)
		{
			DomainManager.Extra.SetCharacterConsummateLevelProgress(context, character._id, mod.ConsummateLevelProgress);
		}
		if (mod.ExtraNeiliChanged)
		{
			character.SetExtraNeili(character.GetExtraNeili(), context);
		}
		if (!mod.ImprovedSkillQualification.HasValue)
		{
			return;
		}
		(sbyte, bool, EQualificationImproveSources, int) value = mod.ImprovedSkillQualification.Value;
		character.SetUsedQualificationPotential(character._usedQualificationPotential, context);
		int num = 0;
		if ((value.Item3 | EQualificationImproveSources.Guaranteed) == value.Item3)
		{
			if (value.Item2)
			{
				lifeRecordCollection.AddCombatSkillQualificationGrowthGuaranteed(character._id, currDate, location, value.Item1);
			}
			else
			{
				lifeRecordCollection.AddLifeSkillQualificationGrowthGuaranteed(character._id, currDate, location, value.Item1);
			}
			num++;
		}
		if ((value.Item3 | EQualificationImproveSources.Personality) == value.Item3)
		{
			if (value.Item2)
			{
				lifeRecordCollection.AddCombatSkillQualificationGrowthPersonality(character._id, currDate, location, Config.CombatSkillType.Instance[value.Item1].PersonalityType, value.Item1);
			}
			else
			{
				lifeRecordCollection.AddLifeSkillQualificationGrowthPersonality(character._id, currDate, location, Config.LifeSkillType.Instance[value.Item1].PersonalityType, value.Item1);
			}
			num++;
		}
		if ((value.Item3 | EQualificationImproveSources.Mentor) == value.Item3)
		{
			if (value.Item2)
			{
				lifeRecordCollection.AddCombatSkillQualificationGrowthMentor(character._id, currDate, value.Item4, location, value.Item1);
			}
			else
			{
				lifeRecordCollection.AddLifeSkillQualificationGrowthMentor(character._id, currDate, value.Item4, location, value.Item1);
			}
			num++;
		}
		if (num > 0)
		{
			if (value.Item2)
			{
				character.ChangeBaseCombatSkillQualification(context, value.Item1, num);
			}
			else
			{
				character.ChangeBaseLifeSkillQualification(context, value.Item1, num);
			}
		}
	}

	public unsafe void PeriAdvanceMonth_SelfImprovement_LearnNewSkills(DataContext context)
	{
		if (GetAgeGroup() == 0)
		{
			return;
		}
		OrganizationItem organizationItem = Config.Organization.Instance[_organizationInfo.OrgTemplateId];
		if (!organizationItem.IsSect && organizationItem.TemplateId != 16)
		{
			return;
		}
		Personalities personalities = GetPersonalities();
		sbyte cleverness = personalities.Items[1];
		(short, short, byte) combatSkillToLearn = GetCombatSkillToLearn();
		if (combatSkillToLearn.Item1 >= 0)
		{
			CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
			CombatSkillShorts combatSkillQualifications = GetCombatSkillQualifications();
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[combatSkillToLearn.Item1];
			int taughtNewSkillSuccessRate = GetTaughtNewSkillSuccessRate(combatSkillItem.Grade, combatSkillQualifications.Items[combatSkillItem.Type], combatSkillAttainments.Items[combatSkillItem.Type], cleverness);
			if (!context.Random.CheckPercentProb(2 * taughtNewSkillSuccessRate))
			{
				combatSkillToLearn.Item1 = -1;
			}
		}
		if (combatSkillToLearn.Item2 >= 0)
		{
			CombatSkillShorts combatSkillAttainments2 = GetCombatSkillAttainments();
			CombatSkillItem combatSkillItem2 = Config.CombatSkill.Instance[combatSkillToLearn.Item2];
			int readingSuccessRate = GetReadingSuccessRate(combatSkillItem2.Grade, 0, combatSkillAttainments2.Items[combatSkillItem2.Type], cleverness);
			if (!context.Random.CheckPercentProb(readingSuccessRate))
			{
				combatSkillToLearn.Item2 = -1;
			}
		}
		(short, short, byte) lifeSkillToLearn = GetLifeSkillToLearn();
		if (lifeSkillToLearn.Item1 >= 0)
		{
			LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
			LifeSkillShorts lifeSkillQualifications = GetLifeSkillQualifications();
			Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[lifeSkillToLearn.Item1];
			int taughtNewSkillSuccessRate2 = GetTaughtNewSkillSuccessRate(lifeSkillItem.Grade, lifeSkillQualifications.Items[lifeSkillItem.Type], lifeSkillAttainments.Items[lifeSkillItem.Type], cleverness);
			if (!context.Random.CheckPercentProb(2 * taughtNewSkillSuccessRate2))
			{
				lifeSkillToLearn.Item1 = -1;
			}
		}
		if (lifeSkillToLearn.Item2 >= 0)
		{
			short skillTemplateId = _learnedLifeSkills[lifeSkillToLearn.Item2].SkillTemplateId;
			LifeSkillShorts lifeSkillAttainments2 = GetLifeSkillAttainments();
			Config.LifeSkillItem lifeSkillItem2 = LifeSkill.Instance[skillTemplateId];
			int readingSuccessRate2 = GetReadingSuccessRate(lifeSkillItem2.Grade, 0, lifeSkillAttainments2.Items[lifeSkillItem2.Type], cleverness);
			if (!context.Random.CheckPercentProb(readingSuccessRate2))
			{
				lifeSkillToLearn.Item2 = -1;
			}
		}
		if (combatSkillToLearn.Item1 >= 0 || combatSkillToLearn.Item2 >= 0 || lifeSkillToLearn.Item1 >= 0 || lifeSkillToLearn.Item2 >= 0)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthSelfImprovementLearnNewSkills);
			parallelModificationsRecorder.RecordParameterClass(this);
			parallelModificationsRecorder.RecordParameterUnmanaged<(short, short, byte)>(combatSkillToLearn);
			parallelModificationsRecorder.RecordParameterUnmanaged<(short, short, byte)>(lifeSkillToLearn);
		}
	}

	public static void ComplementPeriAdvanceMonth_SelfImprovement_LearnNewSkills(DataContext context, Character character, (short newSkillTemplateId, short newPageSkillTemplateId, byte pageId) combatSkillToLearn, (short newSkillTemplateId, short newPageSkillIndex, byte pageId) lifeSkillToLearn)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		if (combatSkillToLearn.newSkillTemplateId >= 0)
		{
			lifeRecordCollection.AddLearnCombatSkill(character._id, currDate, character.GetLocation(), combatSkillToLearn.newSkillTemplateId);
			character.LearnNewCombatSkill(context, combatSkillToLearn.newSkillTemplateId, 0);
			character.CreateInventoryItem(context, 10, Config.CombatSkill.Instance[combatSkillToLearn.newSkillTemplateId].BookId, 1);
		}
		if (combatSkillToLearn.newPageSkillTemplateId >= 0)
		{
			GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(character._id, combatSkillToLearn.newPageSkillTemplateId));
			sbyte randomDirection = CombatSkillDirection.GetRandomDirection(context.Random);
			byte normalPageInternalIndex = CombatSkillStateHelper.GetNormalPageInternalIndex(randomDirection, combatSkillToLearn.pageId);
			ushort readingState = CombatSkillStateHelper.SetPageRead(element_CombatSkills.GetReadingState(), normalPageInternalIndex);
			element_CombatSkills.SetReadingState(readingState, context);
			DomainManager.CombatSkill.TryActivateCombatSkillBookPageWhenSetReadingState(context, character.GetId(), element_CombatSkills.GetId().SkillTemplateId, normalPageInternalIndex);
		}
		if (lifeSkillToLearn.newSkillTemplateId >= 0)
		{
			lifeRecordCollection.AddLearnLifeSkill(character._id, currDate, character.GetLocation(), lifeSkillToLearn.newSkillTemplateId);
			character.LearnNewLifeSkill(context, lifeSkillToLearn.newSkillTemplateId, 1);
			character.CreateInventoryItem(context, 10, LifeSkill.Instance[lifeSkillToLearn.newSkillTemplateId].SkillBookId, 1);
		}
		if (lifeSkillToLearn.newPageSkillIndex >= 0)
		{
			character.ReadLifeSkillPage(context, lifeSkillToLearn.newPageSkillIndex, lifeSkillToLearn.pageId);
		}
	}

	private (short newSkillTemplateId, short newPageSkillIndex, byte pageId) GetLifeSkillToLearn()
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		if (_organizationInfo.OrgTemplateId == 16)
		{
			return (-1, -1, 0);
		}
		short num = -1;
		short num2 = -1;
		byte b = 0;
		for (sbyte b2 = 0; b2 < orgMemberConfig.LifeSkillsAdjust.Length; b2++)
		{
			short num3 = orgMemberConfig.LifeSkillsAdjust[b2];
			if (num3 > 0)
			{
				for (int i = 0; i <= orgMemberConfig.LifeSkillGradeLimit; i++)
				{
					short num4 = Config.LifeSkillType.Instance[b2].SkillList[i];
					int num5 = FindLearnedLifeSkillIndex(num4);
					if (num5 < 0)
					{
						if (num < 0)
						{
							num = num4;
						}
					}
					else if (num2 < 0)
					{
						LifeSkillItem lifeSkillItem = _learnedLifeSkills[num5];
						if (!lifeSkillItem.IsAllPagesRead())
						{
							num2 = (short)num5;
							b = 0;
							while (b < 5 && lifeSkillItem.IsPageRead(b))
							{
								b++;
							}
						}
					}
					if (num >= 0 && num2 >= 0)
					{
						return (num, num2, b);
					}
				}
			}
		}
		return (num, num2, b);
	}

	private (short newSkillTemplateId, short newPageSkillTemplateId, byte pageId) GetCombatSkillToLearn()
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		if (_organizationInfo.OrgTemplateId == 16)
		{
			return (-1, -1, 0);
		}
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		short num = -1;
		short num2 = -1;
		byte item = 0;
		foreach (PresetOrgMemberCombatSkill combatSkill in orgMemberConfig.CombatSkills)
		{
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[combatSkill.SkillGroupId];
			IReadOnlyList<CombatSkillItem> learnableCombatSkills = CombatSkillDomain.GetLearnableCombatSkills(combatSkillItem.SectId, combatSkillItem.Type);
			int num3 = Math.Min(combatSkill.MaxGrade, learnableCombatSkills.Count - 1);
			for (int i = 0; i <= num3; i++)
			{
				short templateId = learnableCombatSkills[i].TemplateId;
				if (!charCombatSkills.TryGetValue(templateId, out var value))
				{
					if (num < 0)
					{
						num = templateId;
					}
				}
				else if (num2 < 0)
				{
					ushort readingState = value.GetReadingState();
					byte nextPageToRead = CombatSkillStateHelper.GetNextPageToRead(readingState);
					if (nextPageToRead < 15 && !value.GetRevoked())
					{
						num2 = value.GetId().SkillTemplateId;
						item = nextPageToRead;
					}
				}
				if (num >= 0 && num2 >= 0)
				{
					return (num, num2, item);
				}
			}
		}
		return (num, num2, item);
	}

	public void PeriAdvanceMonth_SelfImprovement_Reading(DataContext context)
	{
		sbyte personality = GetPersonality(2);
		int percentProb = AdvancingMonthFormula.DefValue.ReadingTriggerChance.Calculate(personality);
		if (context.Random.CheckPercentProb(percentProb))
		{
			(GameData.Domains.Item.SkillBook, int, byte) currReadingBook = context.Equipping.GetCurrReadingBook(this);
			if (currReadingBook.Item1 != null)
			{
				sbyte value = OfflineUpdateReadingProgress(currReadingBook.Item1, currReadingBook.Item3);
				ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
				parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthSelfImprovementReading);
				parallelModificationsRecorder.RecordParameterClass(this);
				parallelModificationsRecorder.RecordParameterClass(currReadingBook.Item1);
				parallelModificationsRecorder.RecordParameterUnmanaged(currReadingBook.Item2);
				parallelModificationsRecorder.RecordParameterUnmanaged(currReadingBook.Item3);
				parallelModificationsRecorder.RecordParameterUnmanaged(value);
			}
		}
	}

	public static void ComplementPeriAdvanceMonth_SelfImprovement_Reading(DataContext context, Character character, GameData.Domains.Item.SkillBook readingBook, int learnedSkillIndex, byte readingPage, sbyte succeedPageCount)
	{
		character.ApplyBookReadingResult(context, readingBook, learnedSkillIndex, readingPage, succeedPageCount);
	}

	public bool ReadCurrBook(DataContext context)
	{
		if (IsTaiwu())
		{
			return false;
		}
		(GameData.Domains.Item.SkillBook, int, byte) currReadingBook = context.Equipping.GetCurrReadingBook(this);
		if (currReadingBook.Item1 == null)
		{
			return false;
		}
		sbyte succeedPageCount = OfflineUpdateReadingProgress(currReadingBook.Item1, currReadingBook.Item3);
		ApplyBookReadingResult(context, currReadingBook.Item1, currReadingBook.Item2, currReadingBook.Item3, succeedPageCount);
		return true;
	}

	public void PeriAdvanceMonth_ActivePreparation_GetSupply(DataContext context)
	{
		sbyte ageGroup = GetAgeGroup();
		if (ageGroup == 0)
		{
			return;
		}
		PeriAdvanceMonthGetSupplyModification periAdvanceMonthGetSupplyModification = new PeriAdvanceMonthGetSupplyModification(this);
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		context.AdvanceMonthRelatedData.SummarizeItemSubTypeStats(_inventory.Items, _equipment);
		periAdvanceMonthGetSupplyModification.ResourceChanged = OfflineGetResourcesSupply(orgMemberConfig);
		if (_location.IsValid() && _location.AreaId != 138)
		{
			OfflineGetBookSupply(context, periAdvanceMonthGetSupplyModification);
			if (_organizationInfo.OrgTemplateId != 16)
			{
				OfflineGetItemSupply(context, periAdvanceMonthGetSupplyModification, orgMemberConfig.ItemSatisfyingThreshold, orgMemberConfig.Inventory);
				OfflineGetEquipmentSupply(context, periAdvanceMonthGetSupplyModification, orgMemberConfig.Equipment);
			}
		}
		if (ageGroup == 2)
		{
			OfflineGetClothingSupply(context, periAdvanceMonthGetSupplyModification, orgMemberConfig.Clothing.TemplateId);
		}
		context.AdvanceMonthRelatedData.ReleaseItemSubTypeStats();
		if (periAdvanceMonthGetSupplyModification.IsChanged)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthActivePreparationGetSupply);
			parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthGetSupplyModification);
		}
	}

	public static void ComplementPeriAdvanceMonth_ActivePreparation_GetSupply(DataContext context, PeriAdvanceMonthGetSupplyModification mod)
	{
		Character character = mod.Character;
		List<(sbyte, short, int)> itemsToCreate = mod.ItemsToCreate;
		if (itemsToCreate != null && itemsToCreate.Count > 0)
		{
			foreach (var item in mod.ItemsToCreate)
			{
				character.OfflineCreateInventoryItem(context, item.type, item.templateId, item.amount);
			}
			character.SetInventory(character.GetInventory(), context);
		}
		if (mod.ResourceChanged)
		{
			character.SetResources(ref character._resources, context);
		}
		if (mod.PersonalNeedChanged)
		{
			character.SetActionPlanningModified(context);
		}
	}

	public void PeriAdvanceMonth_ActivePreparation_CombatSkillAndItemEquipping(DataContext context)
	{
		if (GetAgeGroup() != 0)
		{
			PeriAdvanceMonthActivePreparationModification periAdvanceMonthActivePreparationModification = new PeriAdvanceMonthActivePreparationModification(this);
			OfflineRepairEquipments(context, periAdvanceMonthActivePreparationModification);
			OfflineFeedAnimalCarrier(context.Random, periAdvanceMonthActivePreparationModification);
			bool flag = !DomainManager.Taiwu.IsInGroup(_id);
			if (flag || !DomainManager.Character.IsCombatSkillAttainmentLocked(_id))
			{
				context.Equipping.ParallelSetInitialCombatSkillAttainmentPanels(context, this);
			}
			SelectEquipmentsModification selectEquipmentsModification = context.Equipping.ParallelSelectEquipments(context, this, flag);
			OfflineAddPoisonToEquipments(context, periAdvanceMonthActivePreparationModification, selectEquipmentsModification.EquippedItems);
			if (periAdvanceMonthActivePreparationModification.IsChanged)
			{
				ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
				parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthActivePreparation);
				parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthActivePreparationModification);
			}
		}
	}

	public static void ComplementPeriAdvanceMonth_ActivePreparation(DataContext context, PeriAdvanceMonthActivePreparationModification mod)
	{
		Character character = mod.Character;
		int id = character.GetId();
		Location location = character.GetLocation();
		if (!location.IsValid())
		{
			location = character.GetValidLocation();
		}
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		if (mod.ResourcesChanged)
		{
			character.SetResources(ref character._resources, context);
		}
		if (mod.ItemsFixed != null)
		{
			foreach (ItemBase item in mod.ItemsFixed)
			{
				item.SetCurrDurability(item.GetCurrDurability(), context);
				lifeRecordCollection.AddRepairItem(id, currDate, location, item.GetItemType(), item.GetTemplateId());
			}
		}
		if (mod.CraftToolsUsed != null)
		{
			foreach (int item2 in mod.CraftToolsUsed)
			{
				GameData.Domains.Item.CraftTool element_CraftTools = DomainManager.Item.GetElement_CraftTools(item2);
				element_CraftTools.SetCurrDurability(element_CraftTools.GetCurrDurability(), context);
			}
		}
		if (mod.PersonalNeedChanged)
		{
			character.SetActionPlanningModified(context);
		}
		if (mod.FeedingCarrierKey.IsValid() && mod.FeedingFoodKey.IsValid())
		{
			DomainManager.Extra.FeedCarrier(context, character, mod.FeedingCarrierKey, mod.FeedingFoodKey);
			lifeRecordCollection.AddFeedTheAnimal(id, currDate, mod.FeedingFoodKey.ItemType, mod.FeedingFoodKey.TemplateId, mod.FeedingCarrierKey.ItemType, mod.FeedingCarrierKey.TemplateId);
		}
		if (mod.PoisonsToUse == null || mod.EquipmentSlotToAddPoison < 0)
		{
			return;
		}
		ItemKey itemKey = character._equipment[mod.EquipmentSlotToAddPoison];
		if (!itemKey.IsValid())
		{
			AdaptableLog.TagWarning($"ActivePreparation ({id})", $"Invalid item {itemKey} at slot {mod.EquipmentSlotToAddPoison} selected for adding poison.");
		}
		else
		{
			ItemKey itemKey2 = character.ApplyAddPoisonsToItem(context, itemKey, mod.PoisonsToUse);
			if (itemKey != itemKey2)
			{
				character._equipment[mod.EquipmentSlotToAddPoison] = itemKey2;
				character.SetEquipment(character._equipment, context);
			}
		}
	}

	private ItemKey ApplyAddPoisonsToItem(DataContext context, ItemKey itemKey, ItemKey[] poisonKeys)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location validLocation = GetValidLocation();
		ItemBase itemBase = DomainManager.Item.GetBaseItem(itemKey);
		if (poisonKeys.Length == 3 && poisonKeys[0].TemplateEquals(poisonKeys[1]) && poisonKeys[0].TemplateEquals(poisonKeys[2]))
		{
			ItemBase item = DomainManager.Item.SetAttachedPoisons(context, itemBase, poisonKeys[0].TemplateId, add: true, new short[2]
			{
				poisonKeys[1].TemplateId,
				poisonKeys[1].TemplateId
			}).item;
			itemBase = item;
			lifeRecordCollection.AddEnvenomedItemOverload(_id, currDate, validLocation, poisonKeys[0].ItemType, poisonKeys[0].TemplateId, poisonKeys[1].ItemType, poisonKeys[1].TemplateId, poisonKeys[2].ItemType, poisonKeys[2].TemplateId, itemKey.ItemType, itemKey.TemplateId);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddAddPoisonToItem(_id, (ulong)item.GetItemKey(), (ulong)poisonKeys[0]);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
		else
		{
			for (int i = 0; i < poisonKeys.Length; i++)
			{
				ItemKey itemKey2 = poisonKeys[i];
				if (itemKey2.IsValid() && _inventory.Items.ContainsKey(itemKey2))
				{
					MedicineItem medicineItem = Config.Medicine.Instance[itemKey2.TemplateId];
					Tester.Assert(medicineItem.EffectType == EMedicineEffectType.ApplyPoison);
					ItemBase item2 = DomainManager.Item.SetAttachedPoisons(context, itemBase, itemKey2.TemplateId, add: true).item;
					itemBase = item2;
					lifeRecordCollection.AddAddPoisonToItem(_id, currDate, validLocation, itemKey2.ItemType, itemKey2.TemplateId, itemKey.ItemType, itemKey.TemplateId);
					SecretInformationCollection secretInformationCollection2 = DomainManager.Information.GetSecretInformationCollection();
					int dataOffset2 = secretInformationCollection2.AddAddPoisonToItem(_id, (ulong)item2.GetItemKey(), (ulong)itemKey2);
					DomainManager.Information.AddSecretInformation(context, dataOffset2);
				}
			}
		}
		foreach (ItemKey itemKey3 in poisonKeys)
		{
			RemoveInventoryItem(context, itemKey3, 1, deleteItem: true);
		}
		return itemBase.GetItemKey();
	}

	public void PeriAdvanceMonth_PassivePreparation(DataContext context)
	{
		PeriAdvanceMonthLoseOverloadItemsModification periAdvanceMonthLoseOverloadItemsModification = new PeriAdvanceMonthLoseOverloadItemsModification(this);
		int num = OfflineLoseOverloadedItems(context, periAdvanceMonthLoseOverloadItemsModification);
		_happiness = (sbyte)Math.Clamp(_happiness + num, -119, 119);
		ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
		parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthLoseOverloadItems);
		parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthLoseOverloadItemsModification);
	}

	public void PeriAdvanceMonth_GearMateLoseOverLoadedItems(DataContext context)
	{
		int num = GetCurrInventoryLoad() - GetMaxInventoryLoad();
		if (num > 0)
		{
			PeriAdvanceMonthLoseOverloadItemsModification periAdvanceMonthLoseOverloadItemsModification = new PeriAdvanceMonthLoseOverloadItemsModification(this);
			OfflineLoseOverloadedItems(context, periAdvanceMonthLoseOverloadItemsModification);
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthLoseOverloadItems);
			parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthLoseOverloadItemsModification);
		}
	}

	public void PeriAdvanceMonth_GearMateUpdateStatus(DataContext context)
	{
		PeriAdvanceMonthUpdateStatusModification periAdvanceMonthUpdateStatusModification = new PeriAdvanceMonthUpdateStatusModification(this);
		OfflineUpdateEatingItemEffect(context, periAdvanceMonthUpdateStatusModification);
		OfflineAutoRecoverCurrNeili(periAdvanceMonthUpdateStatusModification);
		OfflineAutoRecoverMainAttributes();
		OfflineUpdateEatingItems(context, periAdvanceMonthUpdateStatusModification);
		ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
		parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthUpdateStatus);
		parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthUpdateStatusModification);
	}

	public static void ComplementPeriAdvanceMonth_LoseOverloadItems(DataContext context, PeriAdvanceMonthLoseOverloadItemsModification mod)
	{
		Character character = mod.Character;
		if (mod.ItemsToBeLost != null)
		{
			character.ApplyItemLost(context, mod.ItemsToBeLost);
		}
	}

	public unsafe MainAttributes GetMainAttributesRecoveries()
	{
		MainAttributes result = default(MainAttributes);
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		short physiologicalAge = GetPhysiologicalAge();
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(physiologicalAge);
		MainAttributes mainAttributesRecoveries = AgeEffect.Instance[clampedAgeOfAgeEffect].MainAttributesRecoveries;
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		int num = ((_id == taiwuCharId) ? (DomainManager.Extra.GetActionPointCurrMonth() / 10) : 0);
		for (sbyte b = 0; b < 6; b++)
		{
			short num2 = maxMainAttributes.Items[b];
			int num3 = num2 / 5 * mainAttributesRecoveries.Items[b] / 100;
			num3 = Math.Max(1, num3 * (num + 100) / 100);
			if (_id == taiwuCharId)
			{
				ExtraDomain extra = DomainManager.Extra;
				int professionId = ProfessionRelatedConstants.MainAttributeRecoverProfessionIds[b];
				if (extra.IsProfessionalSkillUnlocked(professionId, 0))
				{
					ProfessionData professionData = extra.GetProfessionData(professionId);
					num3 = professionData.GetMainAttributesRecoveryBonusAppliedRate(b, num3);
				}
				ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(112 + b);
				num3 *= DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(propertyType);
			}
			result.Items[b] = (short)num3;
		}
		return result;
	}

	public (short total, short disorderOfQiFactor, short injuryFactor, short poisonFactor, short buildingFactor, short eatItemFactor, short featureFactor, short specialEffectFactor) GetHealthRecovery(bool isCompletelyInfected)
	{
		if (IsGearMate)
		{
			return (0, -1, -1, -1, -1, -1, -1, -1);
		}
		if (isCompletelyInfected)
		{
			return (short.MaxValue, -1, -1, -1, -1, -1, -1, -1);
		}
		int num = 0;
		num += GetHealthChangeDueToInjuries(ref _injuries);
		int num2 = num;
		int num3 = num;
		num += GetHealthChangeDueToPoisons(ref _poisoned, ref GetPoisonResists());
		int num4 = num - num3;
		num3 = num;
		num += GetHealthChangeDueToDisorderOfQi(_disorderOfQi);
		int num5 = num - num3;
		num3 = num;
		num += DomainManager.Building.GetBuildingBlockEffect(_location, EBuildingScaleEffect.HealthRecovery);
		int num6 = num - num3;
		num3 = num;
		int totalMedicineEffectValue = GetTotalMedicineEffectValue(_eatingItems, EMedicineEffectSubType.RecoverHealthValue);
		num += totalMedicineEffectValue;
		totalMedicineEffectValue = GetLeftMaxHealth() * GetTotalMedicineEffectValue(_eatingItems, EMedicineEffectSubType.RecoverHealthPercentage) / 100;
		num += totalMedicineEffectValue;
		int num7 = num - num3;
		num3 = num;
		if (GetAgeGroup() == 0 && _leaderId < 0 && _location.IsValid())
		{
			MapBlockData block = DomainManager.Map.GetBlock(_location);
			int num8 = num;
			EMapBlockType blockType = block.BlockType;
			if (1 == 0)
			{
			}
			int num9 = blockType switch
			{
				EMapBlockType.City => 6, 
				EMapBlockType.Sect => 6, 
				EMapBlockType.Town => 6, 
				EMapBlockType.Station => 12, 
				EMapBlockType.Developed => 12, 
				EMapBlockType.Normal => 18, 
				_ => 24, 
			};
			if (1 == 0)
			{
			}
			num = num8 - num9;
		}
		num = DomainManager.SpecialEffect.ModifyValue(_id, 262, num);
		int num10 = num - num3;
		num3 = num;
		if (num > 0)
		{
			int num11 = 100;
			foreach (short featureId in _featureIds)
			{
				num11 += CharacterFeature.Instance[featureId].HealthRecovery;
			}
			num = num * num11 / 100;
		}
		int num12 = num - num3;
		num3 = num;
		return ((short)num, (short)num5, (short)num2, (short)num4, (short)num6, (short)num7, (short)num12, (short)num10);
	}

	public unsafe static int GetHealthChangeDueToInjuries(ref Injuries injuries)
	{
		int num = 0;
		for (int i = 0; i < 14; i++)
		{
			num += Math.Max(injuries.Items[i] / 2, 0);
		}
		return -num * 12;
	}

	public unsafe static int GetHealthChangeDueToPoisons(ref PoisonInts poisoned, ref PoisonInts poisonResists)
	{
		int num = 0;
		for (int i = 0; i < 6; i++)
		{
			num += ((poisonResists.Items[i] < 1000) ? PoisonsAndLevels.CalcPoisonedLevel(poisoned.Items[i]) : 0);
		}
		return -num * 12;
	}

	public int GetHealthChangeDueToDisorderOfQi(short disorderOfQi)
	{
		sbyte healthRecovery = DisorderLevelOfQi.GetDisorderLevelOfQiConfig(disorderOfQi).HealthRecovery;
		if (healthRecovery > 0 && !DomainManager.SpecialEffect.ModifyData(_id, -1, 294, dataValue: true))
		{
			return 0;
		}
		return healthRecovery;
	}

	public (short total, short buildingFactor, short recoveryFactor, short eatItemFactor, short featureFactor) GetChangeOfQiDisorder()
	{
		int num = -GlobalConfig.Instance.RecoveryOfQiDisorderUnitValue;
		int num2 = num;
		num -= DomainManager.Building.GetBuildingBlockEffect(_location, EBuildingScaleEffect.QiDisorderRecovery);
		int num3 = num - num2;
		num2 = num;
		int num4 = 100;
		int num5 = 0;
		foreach (short featureId in _featureIds)
		{
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
			num4 += characterFeatureItem.QiDisorderBuffPercent;
			if (characterFeatureItem.QiDisorderDelta > 0)
			{
				num5 += characterFeatureItem.QiDisorderDelta;
			}
			else
			{
				num += characterFeatureItem.QiDisorderDelta;
			}
		}
		num = num * num4 / 100;
		int num6 = num - num2;
		num2 = num;
		num += num * GetRecoveryOfQiDisorder() / 100;
		int num7 = num - num2 - GlobalConfig.Instance.RecoveryOfQiDisorderUnitValue;
		num2 = num;
		for (int i = 0; i < 9; i++)
		{
			ItemKey itemKey = _eatingItems.Get(i);
			if (itemKey.IsValid() && itemKey.ItemType == 8)
			{
				MedicineItem configAs = itemKey.GetConfigAs<MedicineItem>();
				if (configAs.EffectType == EMedicineEffectType.ChangeDisorderOfQi)
				{
					num += CalcMedicineEffectDelta_RecoverDisorderOfQi(configAs.EffectValue, configAs.EffectIsPercentage, itemKey.Id);
				}
			}
		}
		int num8 = num - num2;
		num2 = num;
		num6 += num5;
		num = Math.Clamp(num + num5, DisorderLevelOfQi.MinValue - DisorderLevelOfQi.MaxValue, DisorderLevelOfQi.MaxValue - DisorderLevelOfQi.MinValue);
		return ((short)num, (short)num3, (short)num7, (short)num8, (short)num6);
	}

	private unsafe bool OfflineGetResourcesSupply(OrganizationMemberItem orgMemberCfg)
	{
		bool result = false;
		for (sbyte b = 0; b < 8; b++)
		{
			int num = orgMemberCfg.GetAdjustedResourceSatisfyingAmount(b) * DomainManager.World.GetGainResourcePercent(12) / 100;
			int num2 = num / 2;
			int num3 = num / 40;
			int num4 = _resources.Items[b];
			if (num4 < num2)
			{
				ref int reference = ref _resources.Items[b];
				reference += num3;
				result = true;
			}
		}
		return result;
	}

	private void OfflineGetBookSupply(DataContext context, PeriAdvanceMonthGetSupplyModification mod)
	{
		HashSet<short> obj = context.AdvanceMonthRelatedData.TemplateIdSet.Occupy();
		foreach (var (itemKey2, _) in _inventory.Items)
		{
			if (itemKey2.ItemType == 10)
			{
				obj.Add(itemKey2.TemplateId);
			}
		}
		OfflineGetCombatSkillBookSupply(context, obj, mod);
		OfflineGetLifeSkillBookSupply(context, obj, mod);
		context.AdvanceMonthRelatedData.TemplateIdSet.Release(ref obj);
	}

	private unsafe void OfflineGetCombatSkillBookSupply(DataContext context, HashSet<short> ownedBooks, PeriAdvanceMonthGetSupplyModification mod)
	{
		if (!OrganizationDomain.IsSect(_organizationInfo.OrgTemplateId))
		{
			return;
		}
		List<TemplateKey> obj = context.AdvanceMonthRelatedData.ItemTemplateKeys.Occupy();
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (KeyValuePair<short, GameData.Domains.CombatSkill.CombatSkill> item in charCombatSkills)
		{
			item.Deconstruct(out var key, out var value);
			short index = key;
			GameData.Domains.CombatSkill.CombatSkill combatSkill = value;
			ushort readingState = combatSkill.GetReadingState();
			if (!combatSkill.GetRevoked() && CombatSkillStateHelper.CalcPagesToBeReadForActivation(readingState) > 0)
			{
				CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[index];
				if (combatSkillItem.SectId == _organizationInfo.OrgTemplateId && combatSkillItem.BookId >= 0 && _organizationInfo.Grade >= combatSkillItem.Grade && !ownedBooks.Contains(combatSkillItem.BookId) && context.Random.CheckPercentProb(_combatSkillQualifications.Items[combatSkillItem.Type] / 5))
				{
					obj.Add(new TemplateKey(10, combatSkillItem.BookId));
				}
			}
		}
		if (obj.Count == 0)
		{
			context.AdvanceMonthRelatedData.ItemTemplateKeys.Release(ref obj);
			return;
		}
		TemplateKey random = obj.GetRandom(context.Random);
		context.AdvanceMonthRelatedData.ItemTemplateKeys.Release(ref obj);
		mod.AddItemToCreate(random.ItemType, random.TemplateId, 1);
	}

	private unsafe void OfflineGetLifeSkillBookSupply(DataContext context, HashSet<short> ownedBooks, PeriAdvanceMonthGetSupplyModification mod)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		List<TemplateKey> obj = context.AdvanceMonthRelatedData.ItemTemplateKeys.Occupy();
		foreach (LifeSkillItem learnedLifeSkill in _learnedLifeSkills)
		{
			if (!learnedLifeSkill.IsAllPagesRead())
			{
				Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[learnedLifeSkill.SkillTemplateId];
				short num = orgMemberConfig.LifeSkillsAdjust[lifeSkillItem.Type];
				if (num > 0 && orgMemberConfig.LifeSkillGradeLimit >= lifeSkillItem.Grade && !ownedBooks.Contains(lifeSkillItem.SkillBookId) && lifeSkillItem.SkillBookId >= 0 && context.Random.CheckPercentProb(_lifeSkillQualifications.Items[lifeSkillItem.Type] / 5))
				{
					obj.Add(new TemplateKey(10, lifeSkillItem.SkillBookId));
				}
			}
		}
		if (obj.Count == 0)
		{
			context.AdvanceMonthRelatedData.ItemTemplateKeys.Release(ref obj);
			return;
		}
		TemplateKey random = obj.GetRandom(context.Random);
		context.AdvanceMonthRelatedData.ItemTemplateKeys.Release(ref obj);
		mod.AddItemToCreate(random.ItemType, random.TemplateId, 1);
	}

	private void OfflineGetItemSupply(DataContext context, PeriAdvanceMonthGetSupplyModification mod, int satisfyingThreshold, List<PresetInventoryItem> presetInventory)
	{
		if (GetInventoryTotalValue() > satisfyingThreshold)
		{
			return;
		}
		Dictionary<short, (sbyte, int)> dictionary = context.AdvanceMonthRelatedData.ItemSubTypeStats.Get();
		foreach (PresetInventoryItem item in presetInventory)
		{
			short itemSubType = ItemTemplateHelper.GetItemSubType(item.Type, item.TemplateId);
			sbyte grade = _organizationInfo.Grade;
			sbyte b = (sbyte)Math.Max(0, grade - 3);
			if ((dictionary.TryGetValue(itemSubType, out var value) && value.Item1 >= b) || !context.Random.CheckPercentProb(item.SpawnChance / 2))
			{
				continue;
			}
			short templateIdInGroup = ItemTemplateHelper.GetTemplateIdInGroup(item.Type, item.TemplateId, grade);
			mod.PersonalNeedChanged = OfflineAddGoal(238, item.Type, templateIdInGroup) || mod.PersonalNeedChanged;
			break;
		}
	}

	private void OfflineGetEquipmentSupply(DataContext context, PeriAdvanceMonthGetSupplyModification mod, PresetEquipmentItemWithProb[] presetEquipments)
	{
		Dictionary<short, (sbyte, int)> dictionary = context.AdvanceMonthRelatedData.ItemSubTypeStats.Get();
		sbyte grade = _organizationInfo.Grade;
		sbyte b = (sbyte)Math.Max(0, grade - 3);
		for (int i = 0; i < presetEquipments.Length; i++)
		{
			PresetEquipmentItemWithProb presetEquipmentItemWithProb = presetEquipments[i];
			if (presetEquipmentItemWithProb.TemplateId >= 0)
			{
				short itemSubType = ItemTemplateHelper.GetItemSubType(presetEquipmentItemWithProb.Type, presetEquipmentItemWithProb.TemplateId);
				if ((!dictionary.TryGetValue(itemSubType, out var value) || value.Item1 < b) && context.Random.CheckPercentProb(presetEquipmentItemWithProb.Prob / 2))
				{
					short templateIdInGroup = ItemTemplateHelper.GetTemplateIdInGroup(presetEquipmentItemWithProb.Type, presetEquipmentItemWithProb.TemplateId, grade);
					mod.PersonalNeedChanged = OfflineAddGoal(238, presetEquipmentItemWithProb.Type, templateIdInGroup) || mod.PersonalNeedChanged;
					break;
				}
			}
		}
		ArraySegmentList<short> attack = GetCombatSkillEquipment().Attack;
		ArraySegmentList<short>.Enumerator enumerator = attack.GetEnumerator();
		while (enumerator.MoveNext())
		{
			short current = enumerator.Current;
			if (current < 0)
			{
				continue;
			}
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[current];
			if (combatSkillItem.MostFittingWeaponID >= 0)
			{
				short itemSubType2 = Config.Weapon.Instance[combatSkillItem.MostFittingWeaponID].ItemSubType;
				if (!dictionary.TryGetValue(itemSubType2, out var value2) || value2.Item1 < b)
				{
					short templateId = ItemDomain.GenerateRandomItemTemplateId(context.Random, 0, combatSkillItem.MostFittingWeaponID, grade);
					mod.AddItemToCreate(0, templateId, 1);
					break;
				}
			}
		}
	}

	private void OfflineGetClothingSupply(DataContext context, PeriAdvanceMonthGetSupplyModification mod, short clothingId)
	{
		ClothingItem clothingItem = Config.Clothing.Instance[clothingId];
		if (clothingItem != null)
		{
			Dictionary<short, (sbyte, int)> dictionary = context.AdvanceMonthRelatedData.ItemSubTypeStats.Get();
			sbyte grade = clothingItem.Grade;
			if ((!dictionary.TryGetValue(clothingItem.ItemSubType, out var value) || value.Item1 < grade) && context.Random.CheckPercentProb(30))
			{
				mod.AddItemToCreate(3, clothingId, 1);
			}
		}
	}

	private unsafe void OfflineRepairEquipments(DataContext context, PeriAdvanceMonthActivePreparationModification mod)
	{
		List<ItemKey> list = ObjectPool<List<ItemKey>>.Instance.Get();
		List<ItemKey> list2 = ObjectPool<List<ItemKey>>.Instance.Get();
		list.Clear();
		list2.Clear();
		ItemKey[] equipment = _equipment;
		foreach (ItemKey itemKey in equipment)
		{
			if (DomainManager.Item.CheckItemNeedRepair(itemKey))
			{
				list.Add(itemKey);
			}
		}
		foreach (var (itemKey3, _) in _inventory.Items)
		{
			if (itemKey3.ItemType == 6)
			{
				ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey3);
				if (baseItem.GetCurrDurability() > 0)
				{
					list2.Add(itemKey3);
				}
			}
			else if (DomainManager.Item.CheckItemNeedRepair(itemKey3))
			{
				list.Add(itemKey3);
			}
		}
		if (list.Count > 0)
		{
			list2.Sort((ItemKey a, ItemKey b) => a.TemplateId.CompareTo(b.TemplateId));
			LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
			foreach (ItemKey item in list)
			{
				ItemBase itemObj = DomainManager.Item.GetBaseItem(item);
				short currDurability = itemObj.GetCurrDurability();
				short maxDurability = itemObj.GetMaxDurability();
				sbyte resourceType = itemObj.GetResourceType();
				sbyte lifeSkillType = ItemTemplateHelper.GetCraftRequiredLifeSkillType(item.ItemType, item.TemplateId);
				short attainmentRequired = ItemTemplateHelper.GetRepairRequiredAttainment(item.ItemType, item.TemplateId, currDurability);
				EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(item);
				ResourceInts needResources = ItemTemplateHelper.GetRepairNeedResources(baseEquipment.GetMaterialResources(), item, currDurability);
				short charAttainment = lifeSkillAttainments.Items[lifeSkillType];
				int num2 = list2.FindIndex(delegate(ItemKey key)
				{
					CraftToolItem craftToolItem2 = Config.CraftTool.Instance[key.TemplateId];
					short num4 = craftToolItem2.DurabilityCost[itemObj.GetGrade()];
					GameData.Domains.Item.CraftTool element_CraftTools = DomainManager.Item.GetElement_CraftTools(key.Id);
					return element_CraftTools.GetCurrDurability() >= num4 && charAttainment + craftToolItem2.AttainmentBonus >= attainmentRequired && craftToolItem2.RequiredLifeSkillTypes.Contains(lifeSkillType);
				});
				GameData.Domains.Item.CraftTool craftTool = ((num2 >= 0) ? DomainManager.Item.GetElement_CraftTools(list2[num2].Id) : null);
				if (craftTool == null)
				{
					sbyte b2;
					for (b2 = 0; b2 <= _organizationInfo.Grade; b2++)
					{
						CraftToolItem gradeCraftTool = ItemTemplateHelper.GetGradeCraftTool(resourceType, b2);
						if (lifeSkillAttainments.Items[lifeSkillType] + gradeCraftTool.AttainmentBonus >= attainmentRequired)
						{
							OfflineAddGoal(238, (sbyte)6, gradeCraftTool.TemplateId);
							mod.PersonalNeedChanged = true;
							break;
						}
					}
					if (b2 > _organizationInfo.Grade)
					{
						OfflineAddGoal(240, item.ItemType, item.Id);
						mod.PersonalNeedChanged = true;
					}
					continue;
				}
				if (!_resources.CheckIsMeet(ref needResources))
				{
					for (int j = 0; j < 8; j++)
					{
						int num3 = needResources.Items[j];
						if (num3 > 0)
						{
							OfflineAddGoal(236, resourceType, num3);
							mod.PersonalNeedChanged = true;
						}
					}
					continue;
				}
				CraftToolItem craftToolItem = Config.CraftTool.Instance[craftTool.GetTemplateId()];
				short durabilityCost = craftToolItem.DurabilityCost[itemObj.GetGrade()];
				ItemBase.OfflineRepairItem(craftTool, itemObj, itemObj.GetMaxDurability(), durabilityCost);
				_resources = _resources.Subtract(ref needResources);
				mod.ResourcesChanged = true;
				PeriAdvanceMonthActivePreparationModification periAdvanceMonthActivePreparationModification = mod;
				if (periAdvanceMonthActivePreparationModification.ItemsFixed == null)
				{
					periAdvanceMonthActivePreparationModification.ItemsFixed = new List<ItemBase>();
				}
				mod.ItemsFixed.Add(itemObj);
				periAdvanceMonthActivePreparationModification = mod;
				if (periAdvanceMonthActivePreparationModification.CraftToolsUsed == null)
				{
					periAdvanceMonthActivePreparationModification.CraftToolsUsed = new HashSet<int>();
				}
				mod.CraftToolsUsed.Add(craftTool.GetId());
				if (craftTool.GetCurrDurability() <= 0)
				{
					list2.Remove(craftTool.GetItemKey());
				}
			}
		}
		ObjectPool<List<ItemKey>>.Instance.Return(list);
		ObjectPool<List<ItemKey>>.Instance.Return(list2);
	}

	private void OfflineFeedAnimalCarrier(IRandomSource random, PeriAdvanceMonthActivePreparationModification mod)
	{
		int num = 0;
		ItemKey itemKey2 = _equipment[7];
		if (itemKey2.IsValid())
		{
			int num2 = GetNeedTamePoint(itemKey2);
			if (num2 > 0)
			{
				mod.FeedingCarrierKey = itemKey2;
				num = num2;
			}
		}
		ItemKey key;
		int value;
		foreach (KeyValuePair<ItemKey, int> item in _inventory.Items)
		{
			item.Deconstruct(out key, out value);
			ItemKey itemKey3 = key;
			int num3 = GetNeedTamePoint(itemKey3);
			if (num3 > num)
			{
				num = num3;
				mod.FeedingCarrierKey = itemKey3;
			}
		}
		if (!mod.FeedingCarrierKey.IsValid())
		{
			return;
		}
		int num4 = -128;
		foreach (KeyValuePair<ItemKey, int> item2 in _inventory.Items)
		{
			item2.Deconstruct(out key, out value);
			ItemKey itemKey4 = key;
			int num5 = GetFeedTamePoint(mod.FeedingCarrierKey, itemKey4);
			if (num5 > 0 && Math.Abs(num4 - num) >= Math.Abs(num5 - num))
			{
				num4 = num5;
				mod.FeedingFoodKey = itemKey4;
			}
		}
		if (!mod.FeedingFoodKey.IsValid())
		{
			CarrierItem carrierItem = Config.Carrier.Instance[mod.FeedingCarrierKey.TemplateId];
			if (carrierItem.LoveFoodType.CheckIndex(0))
			{
				short random2 = carrierItem.LoveFoodType.GetRandom(random);
				mod.PersonalNeedChanged = OfflineAddGoal(238, (sbyte)5, random2) || mod.PersonalNeedChanged;
			}
		}
		static int GetFeedTamePoint(ItemKey carrierKey, ItemKey foodKey)
		{
			if (!ItemTemplateHelper.IsFeedingAble(foodKey.ItemType, foodKey.TemplateId))
			{
				return 0;
			}
			return GameData.Domains.Extra.SharedMethods.GetFoodAddCarrierTamePoint(carrierKey.TemplateId, foodKey.TemplateId);
		}
		static int GetNeedTamePoint(ItemKey itemKey)
		{
			if (!ItemTemplateHelper.HasCarrierTame(itemKey.ItemType, itemKey.TemplateId))
			{
				return 0;
			}
			int carrierTamePoint = DomainManager.Extra.GetCarrierTamePoint(itemKey.Id);
			if (carrierTamePoint < 0)
			{
				return 0;
			}
			int carrierMaxTamePoint = DomainManager.Extra.GetCarrierMaxTamePoint(itemKey.Id);
			if (carrierTamePoint >= carrierMaxTamePoint)
			{
				return 0;
			}
			return carrierMaxTamePoint - carrierTamePoint;
		}
	}

	private unsafe void OfflineAddPoisonToEquipments(DataContext context, PeriAdvanceMonthActivePreparationModification mod, ItemKey[] equipments = null)
	{
		if (!Config.Organization.Instance[_organizationInfo.OrgTemplateId].AllowPoisoning)
		{
			return;
		}
		sbyte behaviorType = GetBehaviorType();
		bool* ptr = stackalloc bool[6];
		GetAttackSkillPoisonTypes(ptr);
		bool flag = false;
		for (int i = 0; i < 6; i++)
		{
			if (ptr[i])
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		int num = 10 + AiHelper.ActivePreparationConstants.AddPoisonBonusChance[behaviorType];
		foreach (CharacterGoalData goal in GetGoals())
		{
			if (goal.GoalTemplateId == 241 && ptr[goal.Args.PoisonType])
			{
				num = 100;
			}
		}
		short aiActionRateAdjust = DomainManager.Character.GetAiActionRateAdjust(_id, 9, -1);
		if (!context.Random.CheckPercentProb(num + aiActionRateAdjust))
		{
			return;
		}
		short lifeSkillAttainment = GetLifeSkillAttainment(9);
		ItemKey* ptr2 = stackalloc ItemKey[6];
		byte* intPtr = stackalloc byte[6];
		// IL initblk instruction
		Unsafe.InitBlock(intPtr, 255, 6);
		sbyte* ptr3 = (sbyte*)intPtr;
		int num2 = 0;
		int num3 = 0;
		foreach (var (itemKey2, _) in _inventory.Items)
		{
			if (itemKey2.ItemType != 8)
			{
				continue;
			}
			MedicineItem medicineItem = Config.Medicine.Instance[itemKey2.TemplateId];
			if (medicineItem.EffectType != EMedicineEffectType.ApplyPoison)
			{
				continue;
			}
			sbyte poisonType = medicineItem.PoisonType;
			short num5 = GlobalConfig.Instance.PoisonAttainments[medicineItem.Grade];
			if (lifeSkillAttainment < num5 || medicineItem.Grade <= ptr3[poisonType])
			{
				continue;
			}
			if (ptr3[poisonType] < 0)
			{
				if (ptr[poisonType])
				{
					num2++;
				}
				else
				{
					num3++;
				}
			}
			ptr2[poisonType] = itemKey2;
			ptr3[poisonType] = medicineItem.Grade;
		}
		if (num2 == 0)
		{
			(ItemKey, sbyte level, short value) leastPoisonedEquippedWeaponOrArmor = GetLeastPoisonedEquippedWeaponOrArmor();
			ItemKey item = leastPoisonedEquippedWeaponOrArmor.Item1;
			sbyte item2 = leastPoisonedEquippedWeaponOrArmor.level;
			short item3 = leastPoisonedEquippedWeaponOrArmor.value;
			sbyte b = AiHelper.ActivePreparationConstants.GradePoisonLevel[_organizationInfo.Grade];
			short num6 = AiHelper.ActivePreparationConstants.GradePoisonValue[_organizationInfo.Grade];
			if (b <= item2 && (b != item2 || num6 <= item3))
			{
				return;
			}
			for (sbyte b2 = 0; b2 < 6; b2++)
			{
				if (ptr[b2])
				{
					OfflineAddGoal(241, b2);
					mod.PersonalNeedChanged = true;
				}
			}
			return;
		}
		int num7 = num2 + num3;
		ItemKey* ptr4 = stackalloc ItemKey[num7];
		int num8 = 0;
		int num9 = num2;
		for (sbyte b3 = 0; b3 < 6; b3++)
		{
			if (ptr3[b3] >= 0)
			{
				ItemKey itemKey3 = ptr2[b3];
				if (ptr[b3])
				{
					ptr4[num8] = itemKey3;
					num8++;
				}
				else
				{
					ptr4[num9] = itemKey3;
					num9++;
				}
				Tester.Assert(itemKey3.ItemType == 8);
			}
		}
		Tester.Assert(num8 == num2);
		Tester.Assert(num9 == num7);
		if (num2 > 0)
		{
			CollectionUtils.Shuffle(context.Random, ptr4, num2);
		}
		if (num3 > 0)
		{
			CollectionUtils.Shuffle(context.Random, ptr4 + num2, num3);
		}
		sbyte* equipSlotArr = stackalloc sbyte[3] { 0, 1, 2 };
		(mod.EquipmentSlotToAddPoison, mod.PoisonsToUse) = SelectEquipmentSlotAndPoisonsToAdd(context.Random, ptr4, num7, equipSlotArr, 3, equipments);
		if (mod.EquipmentSlotToAddPoison < 0)
		{
			sbyte* equipSlotArr2 = stackalloc sbyte[4] { 3, 5, 6, 7 };
			(mod.EquipmentSlotToAddPoison, mod.PoisonsToUse) = SelectEquipmentSlotAndPoisonsToAdd(context.Random, ptr4, num7, equipSlotArr2, 4, equipments);
			if (mod.EquipmentSlotToAddPoison < 0)
			{
				sbyte* equipSlotArr3 = stackalloc sbyte[3] { 8, 9, 10 };
				(mod.EquipmentSlotToAddPoison, mod.PoisonsToUse) = SelectEquipmentSlotAndPoisonsToAdd(context.Random, ptr4, num7, equipSlotArr3, 3, equipments);
			}
		}
	}

	private unsafe (ItemKey, sbyte level, short value) GetLeastPoisonedEquippedWeaponOrArmor()
	{
		sbyte* ptr = stackalloc sbyte[7] { 0, 1, 2, 3, 5, 6, 7 };
		ItemKey item = ItemKey.Invalid;
		sbyte b = 3;
		short num = short.MaxValue;
		for (int i = 0; i < 7; i++)
		{
			sbyte b2 = ptr[i];
			ItemKey itemKey = _equipment[b2];
			if (!itemKey.IsValid())
			{
				continue;
			}
			if (!ModificationStateHelper.IsActive(itemKey.ModificationState, 1))
			{
				return (itemKey, 0, 0);
			}
			sbyte b3 = 0;
			short num2 = 0;
			PoisonsAndLevels attachedPoisons = DomainManager.Item.GetAttachedPoisons(itemKey);
			for (sbyte b4 = 0; b4 < 6; b4++)
			{
				if (attachedPoisons.Levels[b4] > 0)
				{
					b3 = attachedPoisons.Levels[b4];
					num2 = attachedPoisons.Values[b4];
					break;
				}
			}
			if (b3 <= b && (b3 != b || num2 <= num))
			{
				item = itemKey;
				b = b3;
				num = num2;
			}
		}
		return (item, b, num);
	}

	public unsafe void GetAttackSkillPoisonTypes(bool* poisonTypes)
	{
		for (sbyte b = 0; b < 6; b++)
		{
			poisonTypes[b] = false;
		}
		ArraySegmentList<short> attack = GetCombatSkillEquipment().Attack;
		ArraySegmentList<short>.Enumerator enumerator = attack.GetEnumerator();
		while (enumerator.MoveNext())
		{
			short current = enumerator.Current;
			if (current < 0)
			{
				continue;
			}
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[current];
			if (!combatSkillItem.Poisons.IsNonZero())
			{
				continue;
			}
			for (sbyte b2 = 0; b2 < 6; b2++)
			{
				if (combatSkillItem.Poisons.Values[b2] > 0)
				{
					poisonTypes[b2] = true;
				}
			}
		}
	}

	public unsafe sbyte SelectEquipmentInArrayToAddPoisonOn(IRandomSource random, MedicineItem poisonConfig, sbyte* equipmentArr, int length, ItemKey[] equipments = null)
	{
		if (equipments == null)
		{
			equipments = _equipment;
		}
		CollectionUtils.Shuffle(random, equipmentArr, length);
		for (int i = 0; i < length; i++)
		{
			sbyte b = equipmentArr[i];
			ItemKey itemKey = equipments[b];
			if (itemKey.IsValid() && ItemTemplateHelper.IsPoisonable(itemKey.ItemType, itemKey.TemplateId))
			{
				EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(itemKey);
				byte modificationState = baseEquipment.GetModificationState();
				if (!ModificationStateHelper.IsActive(modificationState, 1))
				{
					return b;
				}
			}
		}
		return -1;
	}

	private unsafe (sbyte, ItemKey[]) SelectEquipmentSlotAndPoisonsToAdd(IRandomSource random, ItemKey* poisonArr, int poisonLength, sbyte* equipSlotArr, int equipSlotLength, ItemKey[] equipments = null)
	{
		if (equipments == null)
		{
			equipments = _equipment;
		}
		Span<ItemKey> span = stackalloc ItemKey[3];
		SpanList<ItemKey> spanList = span;
		CollectionUtils.Shuffle(random, equipSlotArr, equipSlotLength);
		for (int i = 0; i < equipSlotLength; i++)
		{
			sbyte b = equipSlotArr[i];
			ItemKey itemKey = equipments[b];
			if (!itemKey.IsValid() || !ItemTemplateHelper.IsPoisonable(itemKey.ItemType, itemKey.TemplateId))
			{
				continue;
			}
			EquipmentBase baseEquipment = DomainManager.Item.GetBaseEquipment(itemKey);
			byte modificationState = baseEquipment.GetModificationState();
			if (ModificationStateHelper.IsActive(modificationState, 1))
			{
				FullPoisonEffects poisonEffects = DomainManager.Item.GetPoisonEffects(itemKey);
				PoisonsAndLevels allPoisonsAndLevels = poisonEffects.GetAllPoisonsAndLevels();
				int num = (poisonEffects.IsTwoPoisonsMix() ? 2 : ((!poisonEffects.IsThreePoisonsMix()) ? 1 : 3));
				if (num >= 3)
				{
					continue;
				}
				for (int j = 0; j < poisonLength; j++)
				{
					ItemKey value = poisonArr[j];
					MedicineItem medicineItem = Config.Medicine.Instance[value.TemplateId];
					sbyte poisonType = medicineItem.PoisonType;
					sbyte b2 = allPoisonsAndLevels.Levels[poisonType];
					short num2 = allPoisonsAndLevels.Values[poisonType];
					if (num2 <= 0 && (b2 < medicineItem.EffectThresholdValue || (b2 == medicineItem.EffectThresholdValue && num2 < medicineItem.EffectValue)))
					{
						spanList.Add(value);
						if (spanList.Count + num >= 3)
						{
							break;
						}
					}
				}
				if (spanList.Count > 0)
				{
					return (b, spanList.ToArray());
				}
				continue;
			}
			if (random.CheckPercentProb(GetPersonality(1)))
			{
				for (int k = 0; k < poisonLength; k++)
				{
					ItemKey key = poisonArr[k];
					int num3 = _inventory.Items[key];
					if (num3 >= 3)
					{
						spanList.Add(poisonArr[k]);
						spanList.Add(poisonArr[k]);
						spanList.Add(poisonArr[k]);
						return (b, spanList.ToArray());
					}
				}
			}
			int num4 = Math.Min(poisonLength, 3);
			for (int l = 0; l < num4; l++)
			{
				spanList.Add(poisonArr[l]);
			}
			return (b, spanList.ToArray());
		}
		return (-1, null);
	}

	private int PoisonCompare(ItemKey itemKeyA, ItemKey itemKeyB)
	{
		return Config.Medicine.Instance[itemKeyA.TemplateId].Grade.CompareTo(Config.Medicine.Instance[itemKeyB.TemplateId].Grade);
	}

	private unsafe void OfflineLoseResources(PeriAdvanceMonthUpdateStatusModification mod)
	{
		int materialResourceMaxCount = DomainManager.Taiwu.GetMaterialResourceMaxCount();
		for (sbyte b = 0; b < 6; b++)
		{
			int num = _resources.Items[b];
			if (num > materialResourceMaxCount)
			{
				int num2 = Math.Max((num - materialResourceMaxCount) / 2, 1);
				_resources.Items[b] = num - num2;
				mod.ResourcesChanged = true;
			}
		}
	}

	private int OfflineLoseOverloadedItems(DataContext context, PeriAdvanceMonthLoseOverloadItemsModification mod)
	{
		int num = GetCurrInventoryLoad() - GetMaxInventoryLoad();
		if (num <= 0)
		{
			return 0;
		}
		Location location = (_location.IsValid() ? _location : GetValidLocation());
		List<MapBlockData> list = ObjectPool<List<MapBlockData>>.Instance.Get();
		DomainManager.Map.GetRealNeighborBlocks(location.AreaId, location.BlockId, list, 2, includeCenter: true);
		List<(ItemBase, int)> obj = context.AdvanceMonthRelatedData.ItemsWithAmount.Occupy();
		CharacterDomain.GetLostItemsDueToOverload(context, num, _inventory.Items, obj, _id == DomainManager.Taiwu.GetTaiwuCharId());
		mod.ItemsToBeLost = new List<(MapBlockData, ItemKey, int)>();
		int num2 = 0;
		foreach (var item3 in obj)
		{
			ItemBase item = item3.Item1;
			int item2 = item3.Item2;
			ItemKey itemKey = item.GetItemKey();
			_inventory.OfflineRemove(itemKey, item2);
			MapBlockData random = list.GetRandom(context.Random);
			mod.ItemsToBeLost.Add((random, itemKey, item2));
			num2 += item.GetHappinessChange() * item2;
		}
		context.AdvanceMonthRelatedData.ItemsWithAmount.Release(ref obj);
		ObjectPool<List<MapBlockData>>.Instance.Return(list);
		return -num2;
	}

	private void ApplyBookReadingResult(DataContext context, GameData.Domains.Item.SkillBook book, int learnedSkillIndex, byte readingPage, sbyte succeedPageCount)
	{
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		ItemKey itemKey = book.GetItemKey();
		TryApplyAttachedPoison(context, itemKey);
		book.ChangeCurrDurability(context, -1);
		if (book.GetCurrDurability() <= 0)
		{
			RemoveInventoryItem(context, itemKey, 1, deleteItem: true);
			AddGoal(context, 238, (sbyte)10, book.GetTemplateId());
		}
		if (succeedPageCount > 0)
		{
			SetExp(_exp, context);
			byte item;
			if (book.IsCombatSkillBook())
			{
				short combatSkillTemplateId = book.GetCombatSkillTemplateId();
				byte pageTypes = book.GetPageTypes();
				if (learnedSkillIndex < 0)
				{
					learnedSkillIndex = _learnedCombatSkills.Count;
					byte pageInternalIndex = CombatSkillStateHelper.GetPageInternalIndex(SkillBookStateHelper.GetOutlinePageType(pageTypes), SkillBookStateHelper.GetNormalPageType(pageTypes, readingPage), readingPage);
					LearnNewCombatSkill(context, combatSkillTemplateId, (ushort)(1 << (int)pageInternalIndex));
					readingPage++;
					succeedPageCount--;
				}
				GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(new CombatSkillKey(_id, combatSkillTemplateId));
				while (succeedPageCount > 0 && readingPage < 6)
				{
					byte pageInternalIndex2 = CombatSkillStateHelper.GetPageInternalIndex(SkillBookStateHelper.GetOutlinePageType(pageTypes), SkillBookStateHelper.GetNormalPageType(pageTypes, readingPage), readingPage);
					element_CombatSkills.SetReadingState(CombatSkillStateHelper.SetPageRead(element_CombatSkills.GetReadingState(), pageInternalIndex2), context);
					DomainManager.CombatSkill.TryActivateCombatSkillBookPageWhenSetReadingState(context, _id, combatSkillTemplateId, pageInternalIndex2);
					readingPage++;
					succeedPageCount--;
				}
				item = GetCombatSkillBookCurrReadingInfo(book).readingPage;
			}
			else
			{
				short lifeSkillTemplateId = book.GetLifeSkillTemplateId();
				if (learnedSkillIndex < 0)
				{
					learnedSkillIndex = _learnedLifeSkills.Count;
					LearnNewLifeSkill(context, lifeSkillTemplateId, (byte)(1 << (int)readingPage));
					readingPage++;
					succeedPageCount--;
				}
				while (succeedPageCount > 0 && readingPage < 5)
				{
					ReadLifeSkillPage(context, learnedSkillIndex, readingPage);
					readingPage++;
					succeedPageCount--;
				}
				item = GetLifeSkillBookCurrReadingInfo(book).readingPage;
			}
			if (item < book.GetPageCount() && SkillBookStateHelper.GetPageIncompleteState(book.GetPageIncompleteState(), item) == 2)
			{
				AddGoal(context, 244, book.GetItemType(), book.GetId());
			}
		}
		else
		{
			short readingAttainmentRequirement = SkillGradeData.Instance[book.GetGrade()].ReadingAttainmentRequirement;
			if (book.IsCombatSkillBook())
			{
				AddGoal(context, 246, book.GetCombatSkillType(), (int)readingAttainmentRequirement);
			}
			else
			{
				AddGoal(context, 247, book.GetLifeSkillType(), (int)readingAttainmentRequirement);
			}
			AddGoal(context, 244, book.GetItemType(), book.GetId());
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddReadBookFail(_id, (ulong)itemKey);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
	}

	private sbyte OfflineUpdateReadingProgress(GameData.Domains.Item.SkillBook book, byte readingPage)
	{
		sbyte lifeSkillType = book.GetLifeSkillType();
		sbyte combatSkillType = book.GetCombatSkillType();
		short attainment = ((lifeSkillType >= 0) ? GetLifeSkillAttainment(lifeSkillType) : GetCombatSkillAttainment(combatSkillType));
		sbyte personality = GetPersonality(1);
		byte b = readingPage;
		byte pageCount = book.GetPageCount();
		int num = GetTotalReadingPoint(book.GetGrade(), attainment, personality);
		if (_organizationInfo.SettlementId >= 0 && OrganizationDomain.IsSect(_organizationInfo.OrgTemplateId))
		{
			Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
			num = num * settlement.GetMemberSelfImproveSpeedFactor() / 100;
		}
		if (DomainManager.Building.IsCharacterParticipantFeast(_id, out var value))
		{
			FeastItem feastItem = Config.Feast.Instance[value.Item1];
			int num2 = ((lifeSkillType >= 0) ? feastItem.ReadLifeSkillBook : feastItem.ReadCombatSkillBook);
			num += num * num2 / 100 * value.Item2 / 100;
		}
		if (DomainManager.SpecialEffect.ModifyData(_id, -1, 259, dataValue: true))
		{
			while (b < pageCount)
			{
				sbyte pageIncompleteState = SkillBookStateHelper.GetPageIncompleteState(book.GetPageIncompleteState(), readingPage);
				sbyte b2 = SkillBookPageIncompleteState.ReadingPointCost[pageIncompleteState];
				if (b2 > num)
				{
					break;
				}
				num -= b2;
				b++;
			}
		}
		sbyte b3 = (sbyte)(b - readingPage);
		if (b3 > 0)
		{
			_exp += SkillGradeData.Instance[book.GetGrade()].ReadingExpGainPerPage * b3;
		}
		return b3;
	}

	public (int learnedSkillIndex, byte readingPage) GetCombatSkillBookCurrReadingInfo(GameData.Domains.Item.SkillBook book)
	{
		short combatSkillTemplateId = book.GetCombatSkillTemplateId();
		int num = _learnedCombatSkills.IndexOf(combatSkillTemplateId);
		if (num < 0)
		{
			return (num, 0);
		}
		CombatSkillKey objectId = new CombatSkillKey(_id, _learnedCombatSkills[num]);
		GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(objectId);
		byte pageTypes = book.GetPageTypes();
		sbyte outlinePageType = SkillBookStateHelper.GetOutlinePageType(pageTypes);
		ushort readingState = element_CombatSkills.GetReadingState();
		for (byte b = 0; b < 6; b++)
		{
			byte pageInternalIndex = CombatSkillStateHelper.GetPageInternalIndex(outlinePageType, SkillBookStateHelper.GetNormalPageType(pageTypes, b), b);
			if (!CombatSkillStateHelper.IsPageRead(readingState, pageInternalIndex))
			{
				return (num, b);
			}
		}
		return (num, 6);
	}

	public (int learnedSkillIndex, byte readingPage) GetLifeSkillBookCurrReadingInfo(GameData.Domains.Item.SkillBook book)
	{
		short lifeSkillTemplateId = book.GetLifeSkillTemplateId();
		int num = FindLearnedLifeSkillIndex(lifeSkillTemplateId);
		if (num < 0)
		{
			return (num, 0);
		}
		LifeSkillItem lifeSkillItem = _learnedLifeSkills[num];
		for (byte b = 0; b < 5; b++)
		{
			if (!lifeSkillItem.IsPageRead(b))
			{
				return (num, b);
			}
		}
		return (num, 5);
	}

	public static int GetTaughtNewSkillSuccessRate(sbyte grade, short qualification, short attainment, sbyte cleverness)
	{
		SkillGradeDataItem skillGradeDataItem = SkillGradeData.Instance[grade];
		if (attainment > skillGradeDataItem.ReadingAttainmentRequirement)
		{
			return 100;
		}
		if (qualification > skillGradeDataItem.PracticeQualificationRequirement)
		{
			return 100;
		}
		return Math.Max((cleverness + attainment * 100 / skillGradeDataItem.ReadingAttainmentRequirement) / 2, (cleverness + qualification * 100 / skillGradeDataItem.PracticeQualificationRequirement) / 4);
	}

	public static int GetReadingSuccessRate(sbyte grade, sbyte incompleteState, short attainment, sbyte cleverness)
	{
		short readingAttainmentRequirement = SkillGradeData.Instance[grade].ReadingAttainmentRequirement;
		sbyte b = SkillBookPageIncompleteState.BaseReadingSuccessRate[incompleteState];
		if (attainment >= readingAttainmentRequirement)
		{
			return b;
		}
		return b * (cleverness + attainment * 100 / readingAttainmentRequirement) / 200;
	}

	private static int GetTotalReadingPoint(sbyte grade, short attainment, sbyte cleverness)
	{
		short readingAttainmentRequirement = SkillGradeData.Instance[grade].ReadingAttainmentRequirement;
		return 100 + (100 + cleverness) * attainment / readingAttainmentRequirement / 2;
	}

	private bool OfflineUpdatePregnantState(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (!_featureIds.Contains(198) || DomainManager.Character.TryGetElement_CrossAreaMoveInfos((_leaderId >= 0) ? _leaderId : _id, out var _))
		{
			return true;
		}
		mod.PregnantStateModification = new PregnantStateModification();
		DomainManager.Character.ParallelUpdatePregnantState(context, this, mod.PregnantStateModification);
		if (mod.PregnantStateModification.State == PregnantStateModification.ChildState.AliveHuman)
		{
			DomainManager.Character.ParallelCreateNewbornChildren(context, this, mod.PregnantStateModification.Dystocia, mod.PregnantStateModification.LostMother);
		}
		else if (mod.PregnantStateModification.State == PregnantStateModification.ChildState.Dead)
		{
			sbyte b = AiHelper.UpdateStatusConstants.LostChildHappinessChange[GetBehaviorType()];
			_happiness = (sbyte)Math.Clamp(_happiness + b, -119, 119);
			_health += -72;
			mod.HappinessChanged = true;
		}
		if (mod.PregnantStateModification.State != 0)
		{
			_featureIds.Remove(198);
			mod.FeaturesChanged = true;
			mod.PersonalNeedsChanged = true;
		}
		if (!mod.PregnantStateModification.LostMother)
		{
			return true;
		}
		_health = 0;
		return false;
	}

	private sbyte GetXiangshuInfectionDelta()
	{
		int num = DomainManager.SpecialEffect.ModifyValue(_id, 261, 0);
		if (!CanBeXiangshuInfected())
		{
			return (sbyte)Math.Clamp(num, -128, 127);
		}
		int num2 = num;
		sbyte happinessType = HappinessType.GetHappinessType(_happiness);
		if (1 == 0)
		{
		}
		int num3 = happinessType switch
		{
			0 => GlobalConfig.Instance.XiangshuInfectionAddSpeed[0], 
			1 => GlobalConfig.Instance.XiangshuInfectionAddSpeed[1], 
			2 => GlobalConfig.Instance.XiangshuInfectionAddSpeed[2], 
			_ => 0, 
		};
		if (1 == 0)
		{
		}
		num = num2 + num3;
		foreach (short featureId in _featureIds)
		{
			if (!IgnoreFeature(featureId))
			{
				CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
				num += characterFeatureItem.XiangshuInfectionChange;
			}
		}
		if (num > 127)
		{
			num = 127;
		}
		return (sbyte)num;
	}

	private void OfflineUpdateEatingItems(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (_eatingItems.UpdateDurations(context.AdvanceMonthRelatedData.WorldItemsToBeRemoved, ref mod.RemovedWugs, ref mod.RemovedWugKings))
		{
			mod.EatingItemsChanged = true;
		}
		OfflineUpdateWugKings(context, mod);
	}

	private void OfflineUpdateWugKings(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		List<ItemKey> removedWugKings = mod.RemovedWugKings;
		if (removedWugKings == null || removedWugKings.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < mod.RemovedWugKings.Count; i++)
		{
			if (ChangeFeatureByWugKing(context.Random))
			{
				mod.FeaturesChanged = true;
				continue;
			}
			if (mod.RemovedSafetyWugKings == null)
			{
				mod.RemovedSafetyWugKings = new List<ItemKey>();
			}
			mod.RemovedSafetyWugKings.Add(mod.RemovedWugKings[i]);
		}
		if (mod.RemovedSafetyWugKings == null)
		{
			return;
		}
		foreach (ItemKey removedSafetyWugKing in mod.RemovedSafetyWugKings)
		{
			mod.RemovedWugKings.Remove(removedSafetyWugKing);
		}
	}

	private unsafe void OfflineUpdateEatingItemEffect(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		for (int i = 0; i < 9; i++)
		{
			ItemKey itemKey = (ItemKey)_eatingItems.ItemKeys[i];
			if (!itemKey.IsValid())
			{
				continue;
			}
			short num = _eatingItems.Durations[i];
			short eatableItemDuration = ItemTemplateHelper.GetEatableItemDuration(itemKey.ItemType, itemKey.TemplateId);
			if (ModificationStateHelper.IsActive(itemKey.ModificationState, 1))
			{
				if (!DomainManager.Item.PoisonEffects.TryGetValue(itemKey.Id, out var value))
				{
					continue;
				}
				PoisonsAndLevels delta = value.GetAllPoisonsAndLevels();
				short medicineTemplateId = value.GetMedicineTemplateId();
				if (medicineTemplateId >= 0)
				{
					eatableItemDuration += Config.Medicine.Instance[medicineTemplateId].Duration;
					for (sbyte b = 0; b < 6; b++)
					{
						int num2 = PoisonsAndLevels.CalcApplyItemPoisonAmount(delta.Values[b], delta.Levels[b]) / 2 * num / eatableItemDuration;
						delta.Values[b] = (short)num2;
					}
					OfflineChangePoisoned(ref delta);
					mod.PoisonedChanged = true;
					if (IsTaiwu())
					{
						DomainManager.Global.InvokeGuidingTrigger(context, 270);
					}
				}
			}
			else
			{
				if (itemKey.ItemType != 8)
				{
					continue;
				}
				MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
				MedicineEatingInstantEffect config = new MedicineEatingInstantEffect(medicineItem);
				switch (medicineItem.EffectType)
				{
				case EMedicineEffectType.RecoverOuterInjury:
					CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: false, ref config, itemKey.Id);
					mod.InjuriesChanged = true;
					break;
				case EMedicineEffectType.RecoverInnerInjury:
					CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: true, ref config, itemKey.Id);
					mod.InjuriesChanged = true;
					break;
				case EMedicineEffectType.ApplyPoison:
				{
					sbyte poisonType2 = medicineItem.PoisonType;
					sbyte b3 = (sbyte)medicineItem.EffectThresholdValue;
					int delta3 = PoisonsAndLevels.CalcApplyItemPoisonAmount(medicineItem.EffectValue, b3) / 2 * num / eatableItemDuration;
					if (OfflineChangePoisoned(poisonType2, b3, delta3))
					{
						mod.PoisonedChanged = true;
					}
					break;
				}
				case EMedicineEffectType.DetoxPoison:
				{
					sbyte poisonType = config.PoisonType;
					sbyte b2 = (sbyte)config.EffectThresholdValue;
					int num3 = GetPoisoned().Items[poisonType];
					if (b2 >= PoisonsAndLevels.CalcPoisonedLevel(num3))
					{
						int delta2 = -CalcMedicineEffectDelta(num3, config.EffectValue, config.EffectIsPercentage, itemKey.Id);
						if (OfflineChangePoisoned(poisonType, b2, delta2))
						{
							mod.PoisonedChanged = true;
						}
					}
					break;
				}
				}
			}
		}
	}

	private void OfflineUpdateFeaturePoisons(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (!_featureIds.Contains(383))
		{
			return;
		}
		int num = DomainManager.Extra.GetKongsangCharacterFeaturePoisonedProb();
		if (num < GlobalConfig.Instance.KongsangCharacterFeaturePoisonedProbParm[0])
		{
			num = GlobalConfig.Instance.KongsangCharacterFeaturePoisonedProbParm[0];
		}
		if (context.Random.CheckPercentProb(num))
		{
			MedicineItem medicineItem = Config.Medicine.Instance[(short)51];
			sbyte b = (sbyte)medicineItem.EffectThresholdValue;
			short num2 = PoisonsAndLevels.CalcApplyItemPoisonAmount(medicineItem.EffectValue, b);
			sbyte b2 = (sbyte)context.Random.Next(6);
			int num3 = context.Random.Next(1, 3);
			sbyte b3 = (sbyte)(b2 + num3);
			if (b3 >= 6)
			{
				b3 -= 6;
			}
			sbyte b4 = (sbyte)(b3 + num3);
			if (b4 >= 6)
			{
				b4 -= 6;
			}
			bool flag = OfflineChangePoisoned(b2, b, num2);
			bool flag2 = OfflineChangePoisoned(b3, b, num2);
			bool flag3 = OfflineChangePoisoned(b4, b, num2);
			if (flag || flag2 || flag3)
			{
				mod.PoisonedChanged = true;
				InstantNotificationCollection instantNotifications = DomainManager.World.GetInstantNotifications();
				if (flag)
				{
					instantNotifications.AddPoisonIncreased(_id, b2, num2);
				}
				if (flag2)
				{
					instantNotifications.AddPoisonIncreased(_id, b3, num2);
				}
				if (flag3)
				{
					instantNotifications.AddPoisonIncreased(_id, b4, num2);
				}
				DomainManager.LifeRecord.GetLifeRecordCollection().AddSpiritualDebtKongsangPoisoned(_id, DomainManager.World.GetCurrDate());
			}
			num = GlobalConfig.Instance.KongsangCharacterFeaturePoisonedProbParm[0];
		}
		else
		{
			num += GlobalConfig.Instance.KongsangCharacterFeaturePoisonedProbParm[1];
		}
		DomainManager.Extra.SetKongsangCharacterFeaturePoisonedProb(num, context);
	}

	private unsafe void OfflineAutoRecoverMainAttributes()
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		short physiologicalAge = GetPhysiologicalAge();
		short clampedAgeOfAgeEffect = GetClampedAgeOfAgeEffect(physiologicalAge);
		MainAttributes mainAttributesRecoveries = AgeEffect.Instance[clampedAgeOfAgeEffect].MainAttributesRecoveries;
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		int num = ((_id == taiwuCharId) ? (DomainManager.World.GetActionPointPrevMonth() / 10) : 0);
		for (sbyte b = 0; b < 6; b++)
		{
			short num2 = maxMainAttributes.Items[b];
			int num3 = num2 / 5 * mainAttributesRecoveries.Items[b] / 100;
			num3 = Math.Max(1, num3 * (num + 100) / 100);
			if (_id == taiwuCharId)
			{
				ExtraDomain extra = DomainManager.Extra;
				int professionId = ProfessionRelatedConstants.MainAttributeRecoverProfessionIds[b];
				if (extra.IsProfessionalSkillUnlocked(professionId, 0))
				{
					ProfessionData professionData = extra.GetProfessionData(professionId);
					num3 = professionData.GetMainAttributesRecoveryBonusAppliedRate(b, num3);
				}
				ECharacterPropertyReferencedType propertyType = (ECharacterPropertyReferencedType)(112 + b);
				num3 *= DomainManager.Taiwu.GetTaiwuPropertyPermanentBonus(propertyType);
			}
			int value = _currMainAttributes.Items[b] + num3;
			_currMainAttributes.Items[b] = (short)Math.Clamp(value, 0, num2);
		}
	}

	private void OfflineAutoRecoverCurrNeili(PeriAdvanceMonthUpdateStatusModification mod)
	{
		int currNeili = _currNeili;
		int maxNeili = GetMaxNeili();
		int currNeiliRecovery = GetCurrNeiliRecovery(maxNeili);
		currNeiliRecovery = DomainManager.SpecialEffect.ModifyData(_id, -1, 297, currNeiliRecovery);
		_currNeili = Math.Clamp(_currNeili + currNeiliRecovery, 0, maxNeili);
		if (_currNeili != currNeili)
		{
			mod.CurrNeiliChanged = true;
		}
	}

	private void OfflineChangeQiDisorder(PeriAdvanceMonthUpdateStatusModification mod)
	{
		short item = GetChangeOfQiDisorder().total;
		int num = Math.Clamp(_disorderOfQi + item, DisorderLevelOfQi.MinValue, DisorderLevelOfQi.MaxValue);
		if (num != _disorderOfQi)
		{
			_disorderOfQi = (short)num;
			mod.QiDisorderChanged = true;
		}
	}

	private unsafe void OfflineChangeInjuries(IRandomSource randomSource, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (!DomainManager.SpecialEffect.ModifyData(_id, -1, 268, dataValue: true))
		{
			return;
		}
		sbyte currMonthInYear = DomainManager.World.GetCurrMonthInYear();
		List<sbyte> recoverBodyParts = Month.Instance[currMonthInYear].RecoverBodyParts;
		for (int i = 0; i < recoverBodyParts.Count; i++)
		{
			sbyte b = recoverBodyParts[i];
			(sbyte outer, sbyte inner) tuple = _injuries.Get(b);
			sbyte item = tuple.outer;
			sbyte item2 = tuple.inner;
			int num = b * 2;
			if (item > 0)
			{
				_injuries.Items[num] = (sbyte)(item - 1);
				mod.InjuriesChanged = true;
			}
			if (item2 > 0)
			{
				_injuries.Items[num + 1] = (sbyte)(item2 - 1);
				mod.InjuriesChanged = true;
			}
		}
	}

	private unsafe void OfflineAutoRecoverPoisoned(PeriAdvanceMonthUpdateStatusModification mod)
	{
		ref PoisonInts poisonResists = ref GetPoisonResists();
		for (int i = 0; i < 6; i++)
		{
			if (_poisoned.Items[i] > 0)
			{
				int num = 100 + poisonResists.Items[i];
				_poisoned.Items[i] = Math.Max(_poisoned.Items[i] - num, 0);
				mod.PoisonedChanged = true;
			}
		}
	}

	private unsafe void OfflineRecoverAllForXiangshuInfected(PeriAdvanceMonthUpdateStatusModification mod)
	{
		int maxNeili = GetMaxNeili();
		if (_currNeili != maxNeili)
		{
			_currNeili = maxNeili;
			mod.CurrNeiliChanged = true;
		}
		if (_disorderOfQi > 0)
		{
			_disorderOfQi = 0;
			mod.QiDisorderChanged = true;
		}
		for (int i = 0; i < 14; i++)
		{
			if (_injuries.Items[i] > 0)
			{
				_injuries.Items[i] = 0;
				mod.InjuriesChanged = true;
			}
		}
		for (int j = 0; j < 6; j++)
		{
			if (_poisoned.Items[j] > 0)
			{
				_poisoned.Items[j] = 0;
				mod.PoisonedChanged = true;
			}
		}
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		for (int k = 0; k < 6; k++)
		{
			short num = maxMainAttributes.Items[k];
			_currMainAttributes.Items[k] = num;
		}
	}

	private void OfflineChangeXiangshuInfection(PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (AgeGroup.GetAgeGroup(_actualAge) != 2)
		{
			return;
		}
		if (_id != DomainManager.Taiwu.GetTaiwuCharId())
		{
			sbyte xiangshuLevel = DomainManager.World.GetXiangshuLevel();
			sbyte b = GlobalConfig.Instance.XiangshuInfectionGradeUpperLimits[xiangshuLevel];
			if (b < _organizationInfo.Grade)
			{
				return;
			}
		}
		if (GetLegendaryBookOwnerState() != 3)
		{
			byte xiangshuInfection = _xiangshuInfection;
			sbyte xiangshuInfectionDelta = GetXiangshuInfectionDelta();
			byte b2 = (byte)Math.Clamp(xiangshuInfection + xiangshuInfectionDelta, 0, 200);
			if (b2 != xiangshuInfection)
			{
				_xiangshuInfection = b2;
				mod.XiangshuInfectionChanged = true;
			}
			if (TryGetInfectionFeatureIdThatShouldBe(out var featureId) && !IsActiveExternalRelationState(4uL))
			{
				OfflineAddFeature(featureId, removeMutexFeature: true);
				mod.FeaturesChanged = true;
				mod.XiangshuInfectionFeatureChanged = featureId;
			}
		}
	}

	private void OfflineIncreaseAge(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (_birthMonth != DomainManager.World.GetCurrMonthInYear())
		{
			return;
		}
		MainAttributes lackOfCurrMainAtributes = default(MainAttributes);
		RecordLacksOfCurrMainAttributes(ref lackOfCurrMainAtributes);
		_actualAge++;
		mod.ActualAgeChanged = true;
		if (!IsAgeIncreaseStopped())
		{
			_currAge++;
			mod.CurrAgeChanged = true;
			if (_id != DomainManager.Taiwu.GetTaiwuCharId() && _currAge == 1 && context.Random.CheckPercentProb(50))
			{
				short featureId = CharacterDomain.GenerateOneYearOldCatchFeature(context.Random);
				OfflineAddFeature(featureId, removeMutexFeature: true);
				mod.FeaturesChanged = true;
			}
			if (DomainManager.SpecialEffect.ModifyData(_id, -1, 265, dataValue: false))
			{
				_currAge++;
				mod.CurrAgeChanged = true;
			}
		}
		if (_hobbyExpirationDate <= DomainManager.World.GetCurrDate())
		{
			OfflineChangeHobby(context.Random);
			mod.HobbyChanged = true;
			mod.FavorabilitiesOfRelatedChars = DomainManager.Character.ChangeFavorabilitiesOfAllRelatedCharsWhenChangingHobby(context, this);
		}
		if (mod.CurrAgeChanged)
		{
			if (TryObtainPotentialFeatures())
			{
				mod.FeaturesChanged = true;
				mod.RecreateTeammateCommands = true;
			}
			mod.NewClothingTemplateId = TryGetNewClothingWhenAgeGroupChanges(context.Random, 0);
		}
		OfflineRestoreLacksOfCurrMainAttributes(context, lackOfCurrMainAtributes, mod);
	}

	private void OfflineUpdateHealth()
	{
		bool isCompletelyInfected = IsCompletelyInfected();
		int num = GetHealthRecovery(isCompletelyInfected).total - 1;
		short leftMaxHealth = GetLeftMaxHealth();
		_health = (short)((leftMaxHealth >= 0) ? ((short)Math.Clamp(_health + num, 0, leftMaxHealth)) : 0);
	}

	private unsafe void RecordLacksOfCurrMainAttributes(ref MainAttributes lackOfCurrMainAtributes)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		for (int i = 0; i < 6; i++)
		{
			short num = (short)(maxMainAttributes.Items[i] - _currMainAttributes.Items[i]);
			lackOfCurrMainAtributes.Items[i] = num;
		}
	}

	private unsafe void OfflineRestoreLacksOfCurrMainAttributes(DataContext context, MainAttributes lacksOfCurrMainAttributes, PeriAdvanceMonthUpdateStatusModification mod)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		for (int i = 0; i < 6; i++)
		{
			short num = (short)(maxMainAttributes.Items[i] - lacksOfCurrMainAttributes.Items[i]);
			if (_currMainAttributes.Items[i] != num)
			{
				_currMainAttributes.Items[i] = num;
				mod.CurrMainAttributesChanged = true;
			}
		}
	}

	private bool TryObtainPotentialFeatures()
	{
		if (_currAge > 16)
		{
			return false;
		}
		int count = _potentialFeatureIds.Count;
		int num = count * (_currAge - 1) / 16;
		int num2 = count * _currAge / 16;
		if (num >= num2)
		{
			return false;
		}
		for (int i = num; i < num2; i++)
		{
			OfflineAddFeature(_potentialFeatureIds[i], removeMutexFeature: true, removeLowerOnly: true);
		}
		return true;
	}

	private short TryGetNewClothingWhenAgeGroupChanges(IRandomSource random, sbyte shufangAgeChange)
	{
		if ((_currAge == 16 && shufangAgeChange >= 0) || (shufangAgeChange == 1 && _currAge == 17))
		{
			if (_kidnapperId >= 0)
			{
				return -2;
			}
			OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
			return OrganizationDomain.GetRandomOrgMemberClothing(random, orgMemberConfig);
		}
		if (_currAge == GlobalConfig.Instance.AgeBaby)
		{
			return 65;
		}
		return -1;
	}

	private unsafe void TryGrowAvatarElements(DataContext context)
	{
		short physiologicalAge = GetPhysiologicalAge();
		bool flag = false;
		bool flag2 = false;
		AvatarElementsGrownDates dates = default(AvatarElementsGrownDates);
		for (sbyte b = 0; b < 7; b++)
		{
			if (!_avatar.GetGrowableElementShowingState(b) && IsAbleToGrowAvatarElement(b, physiologicalAge))
			{
				if (!flag)
				{
					if (!DomainManager.Character.TryGetAvatarElementGrowthProgress(_id, out dates))
					{
						break;
					}
					flag = true;
				}
				int num = dates.Items[b];
				if (DomainManager.World.GetCurrDate() >= num)
				{
					_avatar.SetGrowableElementShowingState(b);
					dates.Items[b] = -1;
					flag2 = true;
				}
			}
		}
		if (flag2)
		{
			SetAvatar(_avatar, context);
			DomainManager.Character.SetAvatarElementGrowthProgress(context, _id, ref dates);
		}
	}

	public bool IsAgeIncreaseStopped()
	{
		bool flag = _featureIds.Contains(383);
		if (_id == DomainManager.Taiwu.GetTaiwuCharId())
		{
			if (flag)
			{
				return true;
			}
			ProfessionData professionData = DomainManager.Extra.GetProfessionData(5);
			TaoistMonkSkillsData skillsData = professionData.GetSkillsData<TaoistMonkSkillsData>();
			if (!DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(59) && skillsData.HasSurvivedAllTribulation() && !skillsData.ShouldIncreaseAge())
			{
				return true;
			}
		}
		else if (IsCompletelyInfected() || GetLegendaryBookOwnerState() > 0 || flag)
		{
			return true;
		}
		return false;
	}

	public void PeriAdvanceMonth_ExecuteFixedActions(DataContext context, HashSet<int> currBlockCharSet)
	{
		if (IsActiveAdvanceMonthStatus(4))
		{
			return;
		}
		PeriAdvanceMonthFixedActionModification periAdvanceMonthFixedActionModification = new PeriAdvanceMonthFixedActionModification(this);
		sbyte ageGroup = GetAgeGroup();
		if (ageGroup == 0)
		{
			if (!DomainManager.Taiwu.IsInGroup(_id))
			{
				OfflineExecuteFixedAction_Regroup(context.Random, currBlockCharSet, periAdvanceMonthFixedActionModification);
			}
		}
		else
		{
			if (ageGroup == 2)
			{
				OfflineExecuteFixedAction_MakeLove(context, currBlockCharSet, periAdvanceMonthFixedActionModification);
			}
			if (!DomainManager.Taiwu.IsInGroup(_id))
			{
				OfflineExecuteFixedAction_Regroup(context.Random, currBlockCharSet, periAdvanceMonthFixedActionModification);
			}
			OfflineExecuteFixedAction_ReleaseKidnappedCharacters(context.Random, periAdvanceMonthFixedActionModification);
			OfflineExecuteFixedAction_CollectResources(context.Random, periAdvanceMonthFixedActionModification);
		}
		if (periAdvanceMonthFixedActionModification.IsChanged)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthExecuteFixedActions);
			parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthFixedActionModification);
		}
	}

	public static void ComplementPeriAdvanceMonth_ExecuteFixedActions(DataContext context, PeriAdvanceMonthFixedActionModification mod)
	{
		Character character = mod.Character;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int currDate = DomainManager.World.GetCurrDate();
		Location location = character.GetLocation();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (mod.MakeLoveTargetList != null)
		{
			character.SetFeatureIds(character._featureIds, context);
			foreach (var (character2, makeLoveState, flag, flag2) in mod.MakeLoveTargetList)
			{
				character2.SetFeatureIds(character2._featureIds, context);
				character2.SetHappiness(character2._happiness, context);
				switch (makeLoveState)
				{
				case PeriAdvanceMonthFixedActionModification.MakeLoveState.Legal:
					if (character2._id == taiwuCharId)
					{
						monthlyEventCollection.AddMakeLoveWithTaiwu(character._id, location, 0);
					}
					else
					{
						lifeRecordCollection.AddMakeLoveLegal(character._id, currDate, character2._id, location);
					}
					break;
				case PeriAdvanceMonthFixedActionModification.MakeLoveState.Illegal:
				case PeriAdvanceMonthFixedActionModification.MakeLoveState.Wug:
				{
					if (character2._id == taiwuCharId)
					{
						monthlyEventCollection.AddMakeLoveWithTaiwu(character._id, location, 1);
					}
					else
					{
						lifeRecordCollection.AddMakeLoveIllegal(character._id, currDate, character2._id, location);
					}
					int dataOffset = secretInformationCollection.AddMakeLoveIllegal(character._id, character2._id);
					SecretInformationId secretInformationId = DomainManager.Information.AddSecretInformation(context, dataOffset);
					break;
				}
				case PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeSucceed:
				{
					lifeRecordCollection.AddRapeSucceed(character._id, currDate, character2._id, location);
					DomainManager.Character.AddRelation(context, character2._id, character._id, 32768, currDate);
					DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character2, character, -30000);
					int dataOffset2 = secretInformationCollection.AddRape(character._id, character2._id);
					SecretInformationId secretInformationId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
					break;
				}
				case PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeFail:
					if (character2._id == taiwuCharId)
					{
						monthlyNotificationCollection.AddRapeFailure(character._id, location, character2._id);
					}
					lifeRecordCollection.AddRapeFail(character._id, currDate, character2._id, location);
					DomainManager.Character.AddRelation(context, character2._id, character._id, 32768, currDate);
					DomainManager.Character.ChangeFavorabilityOptionalMonthlyEvolution(context, character2, character, -30000);
					break;
				}
				Events.RaiseMakeLove(context, character, character2, (sbyte)makeLoveState);
				if (flag)
				{
					Character father = (flag2 ? character2 : character);
					Character mother = (flag2 ? character : character2);
					DomainManager.Character.CreatePregnantState(context, mother, father, makeLoveState == PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeSucceed);
				}
			}
		}
		if (mod.LeaveGroup)
		{
			DomainManager.Character.LeaveGroup(context, character);
		}
		if (mod.NewGroupLeader >= 0)
		{
			character.ApplyFixedAction_JoinGroup(context, mod.NewGroupLeader, mod.NewGroupActionTemplateId);
		}
		if (mod.TravelTargetsChanged)
		{
			character.SetNpcTravelTargets(character._npcTravelTargets, context);
		}
		if (mod.ReleaseKidnappedCharList != null)
		{
			KidnappedCharacterList kidnappedCharacters = DomainManager.Character.GetKidnappedCharacters(character._id);
			bool flag3 = DomainManager.Character.IsTaiwuPeople(character._id);
			foreach (int releaseKidnappedChar in mod.ReleaseKidnappedCharList)
			{
				int slotIndex = kidnappedCharacters.IndexOf(releaseKidnappedChar);
				lifeRecordCollection.AddReleaseKidnappedCharacter(character._id, currDate, releaseKidnappedChar, location);
				DomainManager.Character.RemoveKidnappedCharacter(context, character, kidnappedCharacters, slotIndex, isEscaped: false);
				if (flag3 || DomainManager.Character.IsTaiwuPeople(releaseKidnappedChar))
				{
					monthlyNotificationCollection.AddReleasePrisoner(character._id, location, releaseKidnappedChar);
				}
				int dataOffset3 = secretInformationCollection.AddReleaseKidnappedCharacter(character._id, releaseKidnappedChar);
				DomainManager.Information.AddSecretInformation(context, dataOffset3);
			}
		}
		if (mod.ModifiedMapBlocks == null)
		{
			return;
		}
		character.SetResources(ref character._resources, context);
		foreach (MapBlockData modifiedMapBlock in mod.ModifiedMapBlocks)
		{
			DomainManager.Map.SetBlockData(context, modifiedMapBlock);
		}
	}

	private void OfflineExecuteFixedAction_MakeLove(DataContext context, HashSet<int> currBlockCharSet, PeriAdvanceMonthFixedActionModification mod)
	{
		IRandomSource random = context.Random;
		if (SpecialEffectUtils.HasAzureMarrowMakeLoveEffect(_id))
		{
			List<int> obj = context.AdvanceMonthRelatedData.CharIdList.Occupy();
			int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
			foreach (int item2 in currBlockCharSet)
			{
				if (!DomainManager.Character.TryGetRelation(_id, item2, out var relation) || !DomainManager.Character.TryGetRelation(item2, _id, out var relation2) || relation.GetFavorabilityType() < 4 || relation2.GetFavorabilityType() < 4)
				{
					continue;
				}
				Character element_Objects = DomainManager.Character.GetElement_Objects(item2);
				if (_gender != element_Objects._gender)
				{
					int startRelationSuccessRate_BoyOrGirlFriend = AiHelper.Relation.GetStartRelationSuccessRate_BoyOrGirlFriend(this, element_Objects, relation, relation2);
					DomainManager.SpecialEffect.ModifyValue(_id, 267, startRelationSuccessRate_BoyOrGirlFriend);
					startRelationSuccessRate_BoyOrGirlFriend = startRelationSuccessRate_BoyOrGirlFriend * GetFertility() * element_Objects.GetFertility() / 10000;
					if (random.CheckPercentProb(startRelationSuccessRate_BoyOrGirlFriend))
					{
						obj.Add(item2);
					}
				}
			}
			int randomOrDefault = obj.GetRandomOrDefault(random, -1);
			context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
			if (randomOrDefault >= 0)
			{
				Character element_Objects2 = DomainManager.Character.GetElement_Objects(randomOrDefault);
				Character father = this;
				Character mother = element_Objects2;
				GetMakeLoveRole(context.Random, ref father, ref mother);
				bool item = randomOrDefault != taiwuCharId && OfflineMakeLove(random, father, mother, isRape: false);
				if (mod.MakeLoveTargetList == null)
				{
					mod.MakeLoveTargetList = new List<(Character, PeriAdvanceMonthFixedActionModification.MakeLoveState, bool, bool)>();
				}
				mod.MakeLoveTargetList.Add((element_Objects2, PeriAdvanceMonthFixedActionModification.MakeLoveState.Wug, item, father.GetId() == randomOrDefault));
				return;
			}
		}
		foreach (int item3 in currBlockCharSet)
		{
			if ((DomainManager.Character.TryGetRelation(_id, item3, out var relation3) && RelationType.HasRelation(relation3.RelationType, 16384)) || RelationType.HasRelation(relation3.RelationType, 1024))
			{
				OfflineExecuteFixedAction_MakeLove_Mutual(random, item3, allowRape: false, mod);
			}
		}
	}

	private void OfflineExecuteFixedAction_MakeLove_Mutual(IRandomSource random, int targetCharId, bool allowRape, PeriAdvanceMonthFixedActionModification mod)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(targetCharId);
		if (element_Objects.GetAgeGroup() != 2)
		{
			return;
		}
		RelatedCharacter relation = DomainManager.Character.GetRelation(targetCharId, _id);
		sbyte favorabilityType = FavorabilityType.GetFavorabilityType(DomainManager.Character.GetRelation(_id, targetCharId).Favorability);
		sbyte favorabilityType2 = FavorabilityType.GetFavorabilityType(relation.Favorability);
		Character father = this;
		Character mother = element_Objects;
		GetMakeLoveRole(random, ref father, ref mother);
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (RelationType.HasRelation(relation.RelationType, 1024))
		{
			int num = 50 + 50 * (favorabilityType + favorabilityType2) / 12;
			int num2 = num * GetFertility() * element_Objects.GetFertility() / 10000;
			DomainManager.SpecialEffect.ModifyValue(_id, 267, num2);
			if (random.CheckPercentProb(num2))
			{
				bool item = element_Objects.GetId() != taiwuCharId && OfflineMakeLove(random, father, mother, isRape: false);
				PeriAdvanceMonthFixedActionModification periAdvanceMonthFixedActionModification = mod;
				if (periAdvanceMonthFixedActionModification.MakeLoveTargetList == null)
				{
					periAdvanceMonthFixedActionModification.MakeLoveTargetList = new List<(Character, PeriAdvanceMonthFixedActionModification.MakeLoveState, bool, bool)>();
				}
				mod.MakeLoveTargetList.Add((element_Objects, PeriAdvanceMonthFixedActionModification.MakeLoveState.Legal, item, father.GetId() == targetCharId));
			}
		}
		else if (RelationType.HasRelation(relation.RelationType, 16384))
		{
			int num3 = 50 + 50 * (favorabilityType + favorabilityType2) / 12;
			num3 = num3 * AiHelper.FixedActionConstants.BoyAndGirlFriendMakeLoveBaseChance[GetBehaviorType()] / 100;
			int num4 = num3 * GetFertility() * element_Objects.GetFertility() / 10000;
			num4 += DomainManager.Character.GetAiActionRateAdjust(_id, 4, 1);
			DomainManager.SpecialEffect.ModifyValue(_id, 267, num4);
			if (num4 > 0 && random.CheckPercentProb(num4))
			{
				bool item2 = element_Objects.GetId() != taiwuCharId && OfflineMakeLove(random, father, mother, isRape: false);
				PeriAdvanceMonthFixedActionModification periAdvanceMonthFixedActionModification = mod;
				if (periAdvanceMonthFixedActionModification.MakeLoveTargetList == null)
				{
					periAdvanceMonthFixedActionModification.MakeLoveTargetList = new List<(Character, PeriAdvanceMonthFixedActionModification.MakeLoveState, bool, bool)>();
				}
				mod.MakeLoveTargetList.Add((element_Objects, PeriAdvanceMonthFixedActionModification.MakeLoveState.Illegal, item2, father.GetId() == targetCharId));
			}
		}
		else
		{
			if (!allowRape)
			{
				return;
			}
			short fertility = GetFertility();
			int num5 = AiHelper.FixedActionConstants.RapeBaseChance[GetBehaviorType()] * fertility / 100;
			num5 += DomainManager.Character.GetAiActionRateAdjust(_id, 4, 3);
			DomainManager.SpecialEffect.ModifyValue(_id, 267, num5);
			if (num5 > 0 && random.CheckPercentProb(num5))
			{
				PeriAdvanceMonthFixedActionModification periAdvanceMonthFixedActionModification = mod;
				if (periAdvanceMonthFixedActionModification.MakeLoveTargetList == null)
				{
					periAdvanceMonthFixedActionModification.MakeLoveTargetList = new List<(Character, PeriAdvanceMonthFixedActionModification.MakeLoveState, bool, bool)>();
				}
				if (targetCharId != DomainManager.Taiwu.GetTaiwuCharId() && GetCombatPower() > element_Objects.GetCombatPower() && fertility > 50)
				{
					mod.MakeLoveTargetList.Add((element_Objects, PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeSucceed, OfflineMakeLove(random, father, mother, isRape: true), father.GetId() == targetCharId));
				}
				else
				{
					mod.MakeLoveTargetList.Add((element_Objects, PeriAdvanceMonthFixedActionModification.MakeLoveState.RapeFail, false, element_Objects.GetId() == targetCharId));
				}
			}
		}
	}

	private static (Character father, Character mother) GetParentalInfoOnMakeLove(Character self, Character target)
	{
		return (self._gender == 1) ? (self, target) : (target, self);
	}

	private bool OfflineMakeLove(IRandomSource random, Character father, Character mother, bool isRape)
	{
		if (!CheckMakeLoveRole(father, mother))
		{
			return false;
		}
		mother.OfflineAddFeature(197, removeMutexFeature: true);
		father.OfflineAddFeature(197, removeMutexFeature: true);
		if (!PregnantState.CheckPregnant(random, father, mother, isRape))
		{
			return false;
		}
		mother.OfflineAddFeature(198, removeMutexFeature: true);
		return true;
	}

	private unsafe void OfflineExecuteFixedAction_Regroup(IRandomSource random, HashSet<int> currBlockCharSet, PeriAdvanceMonthFixedActionModification mod)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (_leaderId == taiwuCharId)
		{
			return;
		}
		int num = _leaderId;
		if (num == _id)
		{
			if (DomainManager.Character.HasNonBabyMemberInGroup(num))
			{
				return;
			}
			num = -1;
		}
		sbyte behaviorType = GetBehaviorType();
		if (OfflineExecuteFixedAction_Regroup_Action(random, behaviorType, currBlockCharSet, mod))
		{
			return;
		}
		int num2 = -1;
		Personalities personalities = GetPersonalities();
		sbyte ageGroup = AgeGroup.GetAgeGroup(_currAge);
		if (num >= 0)
		{
			RelatedCharacter relation = DomainManager.Character.GetRelation(_id, num);
			RelatedCharacter relation2 = DomainManager.Character.GetRelation(num, _id);
			sbyte joinGroupRelationType = AiHelper.JoinGroupRelationType.GetJoinGroupRelationType(relation.RelationType, relation2.RelationType);
			switch (ageGroup)
			{
			case 1:
				if ((uint)(joinGroupRelationType - 2) > 1u)
				{
					break;
				}
				return;
			case 0:
				return;
			}
			sbyte favorabilityType = FavorabilityType.GetFavorabilityType(relation.Favorability);
			if (joinGroupRelationType == -1 || favorabilityType < AiHelper.FixedActionConstants.JoinGroupFavorabilityReq[joinGroupRelationType])
			{
				mod.LeaveGroup = true;
				return;
			}
			int num3 = DomainManager.World.GetCurrDate() - DomainManager.Character.GetElement_JoinGroupDates(_id);
			if (num3 >= AiHelper.FixedActionConstants.StayInGroupMonth[joinGroupRelationType])
			{
				int percentProb = Math.Min(AiHelper.FixedActionConstants.MaxLeaveGroupChance[joinGroupRelationType], (num3 - AiHelper.FixedActionConstants.StayInGroupMonth[joinGroupRelationType]) * AiHelper.FixedActionConstants.LeaveGroupChancePerMonth[joinGroupRelationType]);
				if (random.CheckPercentProb(percentProb))
				{
					mod.LeaveGroup = true;
				}
			}
		}
		else if (num2 >= 0)
		{
			if (currBlockCharSet.Contains(num2) && !DomainManager.Taiwu.IsInGroup(num2))
			{
				mod.NewGroupLeader = num2;
				return;
			}
			NpcTravelTarget target = new NpcTravelTarget(num2, 3);
			OfflineAddNpcTravelTarget(target);
			mod.TravelTargetsChanged = true;
		}
		else
		{
			if (currBlockCharSet.Count <= 0)
			{
				return;
			}
			List<(Character, RelatedCharacter)>[] array = new List<(Character, RelatedCharacter)>[7];
			for (int i = 0; i < 7; i++)
			{
				array[i] = new List<(Character, RelatedCharacter)>();
			}
			foreach (int item8 in currBlockCharSet)
			{
				if (DomainManager.Taiwu.IsInGroup(item8) || !DomainManager.Character.TryGetRelation(_id, item8, out var relation3) || !DomainManager.Character.TryGetRelation(item8, _id, out var relation4))
				{
					continue;
				}
				sbyte joinGroupRelationType2 = AiHelper.JoinGroupRelationType.GetJoinGroupRelationType(relation3.RelationType, relation4.RelationType);
				if (joinGroupRelationType2 == -1)
				{
					continue;
				}
				Character element_Objects = DomainManager.Character.GetElement_Objects(item8);
				if (element_Objects.GetAgeGroup() == 0 || element_Objects.GetLegendaryBookOwnerState() >= 2)
				{
					continue;
				}
				switch (ageGroup)
				{
				case 0:
				{
					bool flag = (uint)(joinGroupRelationType2 - 1) <= 2u;
					if (flag && element_Objects.GetCurrAge() > _currAge)
					{
						array[joinGroupRelationType2].Add((element_Objects, relation3));
					}
					continue;
				}
				case 1:
					if ((uint)(joinGroupRelationType2 - 2) > 1u)
					{
						break;
					}
					if (element_Objects.GetCurrAge() > _currAge)
					{
						array[joinGroupRelationType2].Add((element_Objects, relation3));
					}
					continue;
				}
				sbyte favorabilityType2 = FavorabilityType.GetFavorabilityType(relation3.Favorability);
				if (favorabilityType2 >= AiHelper.FixedActionConstants.JoinGroupFavorabilityReq[joinGroupRelationType2])
				{
					Comparison<(Character, RelatedCharacter)> comparison = AiHelper.JoinGroupRelationType.Comparisons[joinGroupRelationType2];
					bool flag = (uint)(joinGroupRelationType2 - 1) <= 1u;
					if (flag || comparison((this, relation4), (element_Objects, relation3)) <= 0)
					{
						array[joinGroupRelationType2].Add((element_Objects, relation3));
					}
				}
			}
			switch (ageGroup)
			{
			case 0:
				if (array[2].Count > 0)
				{
					List<(Character, RelatedCharacter)> list3 = array[2];
					Comparison<(Character, RelatedCharacter)> comparison4 = AiHelper.JoinGroupRelationType.Comparisons[2];
					Character item3 = list3.Max(comparison4).Item1;
					mod.NewGroupLeader = item3._id;
				}
				else if (array[3].Count > 0)
				{
					List<(Character, RelatedCharacter)> list4 = array[3];
					Comparison<(Character, RelatedCharacter)> comparison5 = AiHelper.JoinGroupRelationType.Comparisons[3];
					Character item4 = list4.Max(comparison5).Item1;
					mod.NewGroupLeader = item4._id;
				}
				else if (array[1].Count > 0)
				{
					List<(Character, RelatedCharacter)> list5 = array[1];
					Comparison<(Character, RelatedCharacter)> comparison6 = AiHelper.JoinGroupRelationType.Comparisons[1];
					Character item5 = list5.Max(comparison6).Item1;
					mod.NewGroupLeader = item5._id;
				}
				return;
			case 1:
				if (array[2].Count > 0)
				{
					List<(Character, RelatedCharacter)> list = array[2];
					Comparison<(Character, RelatedCharacter)> comparison2 = AiHelper.JoinGroupRelationType.Comparisons[2];
					Character item = list.Max(comparison2).Item1;
					mod.NewGroupLeader = item._id;
					return;
				}
				if (array[3].Count > 0)
				{
					List<(Character, RelatedCharacter)> list2 = array[3];
					Comparison<(Character, RelatedCharacter)> comparison3 = AiHelper.JoinGroupRelationType.Comparisons[3];
					Character item2 = list2.Max(comparison3).Item1;
					mod.NewGroupLeader = item2._id;
					return;
				}
				break;
			}
			sbyte[] array2 = AiHelper.JoinGroupRelationType.Priorities[behaviorType];
			foreach (sbyte b in array2)
			{
				List<(Character, RelatedCharacter)> list6 = array[b];
				if (list6.Count == 0)
				{
					continue;
				}
				sbyte b2 = AiHelper.JoinGroupRelationType.ToPersonalityType[b];
				int percentProb2 = AiHelper.FixedActionConstants.JoinGroupBaseChance[behaviorType] + personalities.Items[b2];
				if (!random.CheckPercentProb(percentProb2))
				{
					if ((uint)(b - 1) <= 1u)
					{
						Comparison<(Character, RelatedCharacter)> comparison7 = AiHelper.JoinGroupRelationType.Comparisons[b];
						Character item6 = list6.Max(comparison7).Item1;
						mod.NewGroupLeader = item6._id;
					}
					else
					{
						Character item7 = list6.GetRandom(random).Item1;
						mod.NewGroupLeader = item7._id;
					}
					break;
				}
			}
		}
	}

	private bool OfflineExecuteFixedAction_Regroup_Action(IRandomSource random, sbyte behaviorType, HashSet<int> currBlockCharSet, PeriAdvanceMonthFixedActionModification mod)
	{
		return false;
	}

	private void OfflineExecuteFixedAction_ReleaseKidnappedCharacters(IRandomSource random, PeriAdvanceMonthFixedActionModification mod)
	{
		if (!IsActiveExternalRelationState(2uL))
		{
			return;
		}
		KidnappedCharacterList kidnappedCharacters = DomainManager.Character.GetKidnappedCharacters(_id);
		sbyte behaviorType = GetBehaviorType();
		sbyte b = AiHelper.FixedActionConstants.ReleaseKidnappedCharResistanceThreshold[behaviorType];
		sbyte b2 = AiHelper.FixedActionConstants.ReleaseKidnappedCharChance[behaviorType];
		Character element_Objects = DomainManager.Character.GetElement_Objects(_id);
		foreach (KidnappedCharacter item in kidnappedCharacters.GetCollection())
		{
			int num = DomainManager.Character.CalcKidnappedCharacterTotalResistance(element_Objects, item);
			if (num < b)
			{
				continue;
			}
			short favorability = DomainManager.Character.GetFavorability(_id, item.CharId);
			int percentProb = b2 + FavorabilityType.GetFavorabilityType(favorability) * 5;
			if (random.CheckPercentProb(percentProb))
			{
				if (mod.ReleaseKidnappedCharList == null)
				{
					mod.ReleaseKidnappedCharList = new List<int>();
				}
				mod.ReleaseKidnappedCharList.Add(item.CharId);
			}
		}
	}

	private unsafe void OfflineExecuteFixedAction_CollectResources(IRandomSource random, PeriAdvanceMonthFixedActionModification mod)
	{
		foreach (CharacterGoalData goal in GetGoals())
		{
			if (goal.GoalTemplateId != 236)
			{
				continue;
			}
			sbyte resourceType = goal.Args.ResourceType;
			if (resourceType >= 6)
			{
				continue;
			}
			MapBlockData block = DomainManager.Map.GetBlock(_location);
			short num = block.CurrResources.Items[resourceType];
			if (num >= block.MaxResources.Items[resourceType] / 2)
			{
				int collectResourceAmount = DomainManager.Map.GetCollectResourceAmount(random, block, resourceType);
				ref int reference = ref _resources.Items[resourceType];
				reference += collectResourceAmount;
				ResourceTypeItem resourceTypeItem = Config.ResourceType.Instance[resourceType];
				block.CurrResources.Items[resourceType] = (short)Math.Max(num - resourceTypeItem.ResourceReducePerCollection, 0);
				block.Malice += 10;
				if (mod.ModifiedMapBlocks == null)
				{
					mod.ModifiedMapBlocks = new List<MapBlockData>();
				}
				mod.ModifiedMapBlocks.Add(block);
			}
		}
	}

	private void ApplyFixedAction_JoinGroup(DataContext context, int newGroupLeader, short actionTemplateId)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(newGroupLeader);
		if (_leaderId == _id)
		{
			if (DomainManager.Character.HasNonBabyMemberInGroup(_leaderId))
			{
				return;
			}
			CharacterSet group = DomainManager.Character.GetGroup(_leaderId);
			HashSet<int> obj = context.AdvanceMonthRelatedData.RelatedCharIds.Occupy();
			obj.UnionWith(group.GetCollection());
			obj.Remove(_id);
			foreach (int item in obj)
			{
				Character element_Objects2 = DomainManager.Character.GetElement_Objects(item);
				Tester.Assert(element_Objects2.GetAgeGroup() == 0);
				DomainManager.Character.LeaveGroup(context, element_Objects2);
				DomainManager.Character.JoinGroup(context, element_Objects2, element_Objects);
			}
			context.AdvanceMonthRelatedData.RelatedCharIds.Release(ref obj);
		}
		DomainManager.Character.JoinGroup(context, this, element_Objects);
	}

	public bool CanLearnLifeSkillFrom(Character character, sbyte lifeSkillType = -1)
	{
		foreach (LifeSkillItem learnedLifeSkill in character._learnedLifeSkills)
		{
			Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[learnedLifeSkill.SkillTemplateId];
			if (lifeSkillItem.SkillBookId >= 0 && (lifeSkillItem.Type == lifeSkillType || lifeSkillType < 0))
			{
				int num = FindLearnedLifeSkillIndex(learnedLifeSkill.SkillTemplateId);
				if (num < 0 && learnedLifeSkill.ReadingState != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public (short skillId, byte pageId) CalcLifeSkillToLearnFromCharacter(DataContext context, Character character, sbyte lifeSkillType = -1)
	{
		List<(short, short)> obj = context.AdvanceMonthRelatedData.WeightTable.Occupy();
		for (short num = 0; num < character._learnedLifeSkills.Count; num++)
		{
			LifeSkillItem lifeSkillItem = character._learnedLifeSkills[num];
			Config.LifeSkillItem lifeSkillItem2 = LifeSkill.Instance[lifeSkillItem.SkillTemplateId];
			if (lifeSkillItem2.SkillBookId >= 0 && (lifeSkillItem2.Type == lifeSkillType || lifeSkillType < 0) && FindLearnedLifeSkillIndex(lifeSkillItem.SkillTemplateId) < 0 && lifeSkillItem.ReadingState != 0)
			{
				obj.Add((num, (short)(3 << 8 - lifeSkillItem2.Grade)));
			}
		}
		if (obj.Count == 0)
		{
			context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
			return (-1, 0);
		}
		short randomResult = RandomUtils.GetRandomResult(obj, context.Random);
		context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
		LifeSkillItem lifeSkillItem3 = character._learnedLifeSkills[randomResult];
		short skillTemplateId = lifeSkillItem3.SkillTemplateId;
		byte b = 0;
		while (b < 5 && !lifeSkillItem3.IsPageRead(b))
		{
			b++;
		}
		return (skillTemplateId, b);
	}

	public bool CanLearnCombatSkillFrom(Character character, sbyte combatSkillType = -1)
	{
		int id = character.GetId();
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(id);
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills2 = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (KeyValuePair<short, GameData.Domains.CombatSkill.CombatSkill> item in charCombatSkills)
		{
			item.Deconstruct(out var key, out var value);
			short num = key;
			GameData.Domains.CombatSkill.CombatSkill combatSkill = value;
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[num];
			if (combatSkillItem.BookId < 0 || (combatSkillItem.Type != combatSkillType && combatSkillType >= 0) || charCombatSkills2.ContainsKey(num) || combatSkill.GetReadingState() == 0)
			{
				continue;
			}
			return true;
		}
		return false;
	}

	public (short skillId, byte internalIndex, byte pageTypes) CalcCombatSkillToLearnFromCharacter(DataContext context, Character character, sbyte combatSkillType = -1)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(character.GetId());
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills2 = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		List<(short, short)> obj = context.AdvanceMonthRelatedData.WeightTable.Occupy();
		foreach (KeyValuePair<short, GameData.Domains.CombatSkill.CombatSkill> item2 in charCombatSkills)
		{
			item2.Deconstruct(out var key, out var value);
			short num = key;
			GameData.Domains.CombatSkill.CombatSkill combatSkill = value;
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[num];
			if (combatSkillItem.BookId >= 0 && (combatSkillItem.Type == combatSkillType || combatSkillType < 0) && !charCombatSkills2.ContainsKey(num) && combatSkill.GetReadingState() != 0)
			{
				int num2 = 3 << 8 - combatSkillItem.Grade;
				if (combatSkillItem.IsNonPublic)
				{
					num2 /= 3;
				}
				obj.Add((num, (short)num2));
			}
		}
		if (obj.Count == 0)
		{
			context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
			return (-1, 0, 0);
		}
		short randomResult = RandomUtils.GetRandomResult(obj, context.Random);
		context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
		GameData.Domains.CombatSkill.CombatSkill combatSkill2 = charCombatSkills[randomResult];
		ushort readingState = combatSkill2.GetReadingState();
		byte b = 0;
		while (b < 15 && !CombatSkillStateHelper.IsPageRead(readingState, b))
		{
			b++;
		}
		byte item = CombatSkillStateHelper.GeneratePageTypesFromReadingState(context.Random, readingState);
		return (randomResult, b, item);
	}

	private bool CanInteractTreasury()
	{
		if (_organizationInfo.SettlementId < 0)
		{
			return false;
		}
		Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
		if (!settlement.HasTreasury() && _organizationInfo.OrgTemplateId != 16)
		{
			return false;
		}
		Location location = settlement.GetLocation();
		if (location.AreaId != _location.AreaId)
		{
			return false;
		}
		MapBlockData block = DomainManager.Map.GetBlock(_location);
		if (block.GetRootBlock().GetLocation() != location)
		{
			return false;
		}
		return true;
	}

	public bool CanTeachCombatSkill(Character targetChar)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (var (num2, combatSkill2) in charCombatSkills)
		{
			if (combatSkill2.GetReadingState() != 0 && Config.CombatSkill.Instance[num2].BookId >= 0 && !targetChar._learnedCombatSkills.Contains(num2))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanTeachLifeSkill(Character targetChar)
	{
		foreach (LifeSkillItem learnedLifeSkill in _learnedLifeSkills)
		{
			if (learnedLifeSkill.ReadingState != 0 && LifeSkill.Instance[learnedLifeSkill.SkillTemplateId].SkillBookId >= 0 && targetChar.FindLearnedLifeSkillIndex(learnedLifeSkill.SkillTemplateId) < 0)
			{
				return true;
			}
		}
		return false;
	}

	public void GetTeachableCombatSkillBookIds(Character targetChar, List<(short, short)> weightTable)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		foreach (short learnedCombatSkill in _learnedCombatSkills)
		{
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[learnedCombatSkill];
			if (combatSkillItem.BookId >= 0 && charCombatSkills[learnedCombatSkill].GetReadingState() != 0 && !targetChar._learnedCombatSkills.Contains(learnedCombatSkill))
			{
				int num = 3 << 8 - combatSkillItem.Grade;
				if (combatSkillItem.IsNonPublic)
				{
					num /= 3;
				}
				weightTable.Add((combatSkillItem.BookId, (short)num));
			}
		}
	}

	public void GetTeachableLifeSkillBookIds(Character targetChar, List<(short, short)> weightTable)
	{
		foreach (LifeSkillItem learnedLifeSkill in _learnedLifeSkills)
		{
			Config.LifeSkillItem lifeSkillItem = LifeSkill.Instance[learnedLifeSkill.SkillTemplateId];
			byte readingState = learnedLifeSkill.ReadingState;
			if (lifeSkillItem.SkillBookId >= 0 && readingState != 0 && targetChar.FindLearnedLifeSkillIndex(learnedLifeSkill.SkillTemplateId) < 0)
			{
				int num = 3 << 8 - lifeSkillItem.Grade;
				weightTable.Add((lifeSkillItem.SkillBookId, (short)num));
			}
		}
	}

	private unsafe void AddTeachSkillAction(DataContext context, PeriAdvanceMonthGeneralActionModification mod, Character targetChar, short skillBookTemplateId = -1)
	{
		if (skillBookTemplateId < 0)
		{
			List<(short, short)> obj = context.AdvanceMonthRelatedData.WeightTable.Occupy();
			GetTeachableCombatSkillBookIds(targetChar, obj);
			GetTeachableLifeSkillBookIds(targetChar, obj);
			skillBookTemplateId = RandomUtils.GetRandomResult(obj, context.Random);
			context.AdvanceMonthRelatedData.WeightTable.Release(ref obj);
			if (skillBookTemplateId < 0)
			{
				return;
			}
		}
		SkillBookItem skillBookItem = Config.SkillBook.Instance[skillBookTemplateId];
		if (skillBookItem.CombatSkillType >= 0)
		{
			Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
			ushort readingState = charCombatSkills[skillBookItem.CombatSkillTemplateId].GetReadingState();
			byte b = 0;
			while (b < 15 && !CombatSkillStateHelper.IsPageRead(readingState, b))
			{
				b++;
			}
			byte generatedPageTypes = CombatSkillStateHelper.GeneratePageTypesFromReadingState(context.Random, readingState);
			CombatSkillShorts combatSkillAttainments = targetChar.GetCombatSkillAttainments();
			CombatSkillShorts combatSkillQualifications = targetChar.GetCombatSkillQualifications();
			Personalities personalities = targetChar.GetPersonalities();
			int taughtNewSkillSuccessRate = GetTaughtNewSkillSuccessRate(skillBookItem.Grade, combatSkillQualifications.Items[skillBookItem.CombatSkillType], combatSkillAttainments.Items[skillBookItem.CombatSkillType], personalities.Items[1]);
			mod.PerformedActions.Add((targetChar, new TeachCombatSkillAction
			{
				SkillTemplateId = skillBookItem.CombatSkillTemplateId,
				InternalIndex = b,
				GeneratedPageTypes = generatedPageTypes,
				Succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate)
			}));
		}
		else
		{
			int index = FindLearnedLifeSkillIndex(skillBookItem.LifeSkillTemplateId);
			LifeSkillItem lifeSkillItem = _learnedLifeSkills[index];
			byte b2 = 0;
			while (b2 < 5 && !lifeSkillItem.IsPageRead(b2))
			{
				b2++;
			}
			LifeSkillShorts lifeSkillAttainments = targetChar.GetLifeSkillAttainments();
			LifeSkillShorts lifeSkillQualifications = targetChar.GetLifeSkillQualifications();
			Personalities personalities2 = targetChar.GetPersonalities();
			int taughtNewSkillSuccessRate2 = GetTaughtNewSkillSuccessRate(skillBookItem.Grade, lifeSkillQualifications.Items[skillBookItem.LifeSkillType], lifeSkillAttainments.Items[skillBookItem.LifeSkillType], personalities2.Items[1]);
			mod.PerformedActions.Add((targetChar, new TeachLifeSkillAction
			{
				SkillTemplateId = skillBookItem.LifeSkillTemplateId,
				PageId = b2,
				Succeed = context.Random.CheckPercentProb(taughtNewSkillSuccessRate2)
			}));
		}
	}

	private unsafe bool IsValidForLifeSkillAwakening(Character targetChar)
	{
		LifeSkillShorts baseLifeSkillQualifications = GetBaseLifeSkillQualifications();
		LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
		LifeSkillShorts baseLifeSkillQualifications2 = targetChar.GetBaseLifeSkillQualifications();
		bool flag = false;
		for (sbyte b = 0; b < 16; b++)
		{
			if (baseLifeSkillQualifications2.Items[b] < 90)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (baseLifeSkillQualifications.Items[13] > baseLifeSkillQualifications2.Items[13] && lifeSkillAttainments.Items[13] >= 200)
		{
			return true;
		}
		if (baseLifeSkillQualifications.Items[12] > baseLifeSkillQualifications2.Items[12] && lifeSkillAttainments.Items[12] >= 200)
		{
			return true;
		}
		return false;
	}

	public void ClassifyPrioritizedActionTargets(List<int>[] prioritizedActionTargets, HashSet<int> charSet, IRandomSource random)
	{
		foreach (List<int> list in prioritizedActionTargets)
		{
			list.Clear();
		}
		foreach (int item in charSet)
		{
			if (DomainManager.Character.TryGetRelation(_id, item, out var relation))
			{
				sbyte actionTargetType = AiHelper.ActionTargetType.GetActionTargetType(relation.RelationType);
				if (actionTargetType != -1)
				{
					prioritizedActionTargets[actionTargetType].Add(item);
				}
			}
		}
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(34) && charSet.Contains(taiwuCharId) && DomainManager.Character.TryGetRelation(_id, taiwuCharId, out var relation2))
		{
			sbyte actionTargetType2 = AiHelper.ActionTargetType.GetActionTargetType(relation2.RelationType);
			if (actionTargetType2 != -1)
			{
				ProfessionSkillHandle.AristocratSkill_BoostTaiwuAsTargetInCollection(prioritizedActionTargets[actionTargetType2]);
				CollectionUtils.Shuffle(random, prioritizedActionTargets[actionTargetType2]);
			}
		}
	}

	public int SelectMaxPriorityActionTarget(List<int>[] prioritizedActionTargets, Predicate<int> condition)
	{
		sbyte behaviorType = GetBehaviorType();
		sbyte[] array = AiHelper.ActionTargetType.Priorities[behaviorType];
		sbyte[] array2 = array;
		foreach (sbyte b in array2)
		{
			List<int> list = prioritizedActionTargets[b];
			foreach (int item in list)
			{
				if (condition(item))
				{
					return item;
				}
			}
		}
		return -1;
	}

	public Character SelectRandomActionTarget(DataContext context, HashSet<int> currBlockChars, Predicate<Character> condition, bool includeBabies = false)
	{
		if (currBlockChars == null)
		{
			return null;
		}
		List<int> obj = context.AdvanceMonthRelatedData.CharIdList.Occupy();
		List<int> obj2 = context.AdvanceMonthRelatedData.TargetCharIdList.Occupy();
		obj2.Clear();
		obj.Clear();
		foreach (int currBlockChar in currBlockChars)
		{
			Character element_Objects = DomainManager.Character.GetElement_Objects(currBlockChar);
			if ((includeBabies || element_Objects.GetAgeGroup() != 0) && DomainManager.Character.TryGetRelation(_id, currBlockChar, out var _) && (condition == null || condition(element_Objects)))
			{
				obj.Add(currBlockChar);
				obj2.Add(currBlockChar);
			}
		}
		if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(34) && obj2.Contains(DomainManager.Taiwu.GetTaiwuCharId()))
		{
			ProfessionSkillHandle.AristocratSkill_BoostTaiwuAsTargetInCollection(obj2);
			int random = obj2.GetRandom(context.Random);
			context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
			context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
			return DomainManager.Character.GetElement_Objects(random);
		}
		Character result = ((obj.Count == 0) ? null : DomainManager.Character.GetElement_Objects(obj.GetRandom(context.Random)));
		context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
		context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
		return result;
	}

	public Character SelectMaxPriorityActionTarget(DataContext context, HashSet<int> currBlockChars, Predicate<Character> condition, CharacterMatcherItem matcher = null)
	{
		if (currBlockChars == null)
		{
			return null;
		}
		sbyte b = -1;
		int num = 0;
		List<int> obj = context.AdvanceMonthRelatedData.CharIdList.Occupy();
		List<int> obj2 = context.AdvanceMonthRelatedData.TargetCharIdList.Occupy();
		sbyte behaviorType = GetBehaviorType();
		foreach (int currBlockChar in currBlockChars)
		{
			Character element_Objects = DomainManager.Character.GetElement_Objects(currBlockChar);
			if (element_Objects.GetAgeGroup() == 0 || (matcher != null && !matcher.Match(element_Objects)) || !DomainManager.Character.TryGetRelation(_id, currBlockChar, out var relation) || (condition != null && !condition(element_Objects)))
			{
				continue;
			}
			sbyte actionTargetType = AiHelper.ActionTargetType.GetActionTargetType(relation.RelationType);
			if (actionTargetType != -1)
			{
				sbyte b2 = AiHelper.ActionTargetType.PriorityScores[behaviorType][actionTargetType];
				if (actionTargetType == b)
				{
					obj.Add(currBlockChar);
					obj2.Add(currBlockChar);
				}
				else if (num < b2)
				{
					b = actionTargetType;
					num = b2;
					obj.Clear();
					obj.Add(currBlockChar);
					obj2.Clear();
					obj2.Add(currBlockChar);
				}
			}
		}
		if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(34) && obj2.Contains(DomainManager.Taiwu.GetTaiwuCharId()))
		{
			ProfessionSkillHandle.AristocratSkill_BoostTaiwuAsTargetInCollection(obj2);
			int random = obj2.GetRandom(context.Random);
			context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
			context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
			return DomainManager.Character.GetElement_Objects(random);
		}
		Character result = ((obj.Count == 0) ? null : DomainManager.Character.GetElement_Objects(obj.GetRandom(context.Random)));
		context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
		context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
		return result;
	}

	private unsafe (int charId, sbyte actionType) SelectDemandActionTarget(DataContext context, HashSet<int> currBlockChars, HashSet<int> currBlockGraves, Predicate<Character> characterFilter, Predicate<Grave> graveFilter, sbyte restrictActionType)
	{
		IRandomSource random = context.Random;
		sbyte behaviorType = GetBehaviorType();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		bool flag = DomainManager.Taiwu.CanTaiwuBeSneakyHarmfulActionTarget();
		List<int>[] obj = context.AdvanceMonthRelatedData.DemandActionTargets.Occupy();
		sbyte b = -1;
		int num = 0;
		short aiActionRateAdjust = DomainManager.Character.GetAiActionRateAdjust(_id, restrictActionType, 2);
		short aiActionRateAdjust2 = DomainManager.Character.GetAiActionRateAdjust(_id, restrictActionType, 1);
		short aiActionRateAdjust3 = DomainManager.Character.GetAiActionRateAdjust(_id, restrictActionType, 3);
		if (currBlockChars != null)
		{
			foreach (int currBlockChar in currBlockChars)
			{
				Character element_Objects = DomainManager.Character.GetElement_Objects(currBlockChar);
				if (element_Objects.GetAgeGroup() == 0 || !DomainManager.Character.TryGetRelation(_id, element_Objects._id, out var relation) || !characterFilter(element_Objects))
				{
					continue;
				}
				sbyte targetRelationCategory = AiHelper.ActionTargetRelationCategory.GetTargetRelationCategory(relation.RelationType);
				if (graveFilter != null && random.CheckPercentProb(AiHelper.GeneralActionConstants.StartRobbingChance[behaviorType][targetRelationCategory] + aiActionRateAdjust3))
				{
					obj[3].Add(currBlockChar);
				}
				if (currBlockChar != taiwuCharId || flag)
				{
					if (random.CheckPercentProb(AiHelper.GeneralActionConstants.StartScammingChance[behaviorType][targetRelationCategory] + aiActionRateAdjust))
					{
						obj[2].Add(currBlockChar);
					}
					if (random.CheckPercentProb(AiHelper.GeneralActionConstants.StartStealingChance[behaviorType][targetRelationCategory] + aiActionRateAdjust2))
					{
						obj[1].Add(currBlockChar);
					}
				}
				sbyte actionTargetType = AiHelper.ActionTargetType.GetActionTargetType(relation.RelationType);
				if (actionTargetType != -1)
				{
					sbyte b2 = AiHelper.ActionTargetType.PriorityScores[behaviorType][actionTargetType];
					if (actionTargetType == b)
					{
						obj[0].Add(currBlockChar);
					}
					else if (num < b2)
					{
						b = actionTargetType;
						num = b2;
						obj[0].Clear();
						obj[0].Add(currBlockChar);
					}
				}
			}
		}
		if (graveFilter != null && currBlockGraves != null)
		{
			short aiActionRateAdjust4 = DomainManager.Character.GetAiActionRateAdjust(_id, restrictActionType, 4);
			foreach (int currBlockGrafe in currBlockGraves)
			{
				Grave element_Graves = DomainManager.Character.GetElement_Graves(currBlockGrafe);
				if (DomainManager.Character.TryGetRelation(_id, currBlockGrafe, out var relation2) && graveFilter(element_Graves) && !DomainManager.Character.IsGraveProtected(element_Graves))
				{
					sbyte targetRelationCategory2 = AiHelper.ActionTargetRelationCategory.GetTargetRelationCategory(relation2.RelationType);
					if (random.CheckPercentProb(AiHelper.GeneralActionConstants.StartRobbingFromGraveChance[behaviorType][targetRelationCategory2] + aiActionRateAdjust4))
					{
						obj[4].Add(currBlockGrafe);
					}
				}
			}
		}
		sbyte* ptr = stackalloc sbyte[5];
		int num2 = 0;
		for (sbyte b3 = 0; b3 < 5; b3++)
		{
			if (obj[b3].Count > 0)
			{
				ptr[num2] = b3;
				num2++;
			}
		}
		if (num2 <= 0)
		{
			context.AdvanceMonthRelatedData.DemandActionTargets.Release(ref obj);
			return (-1, -1);
		}
		sbyte b4 = ptr[random.Next(num2)];
		if (DomainManager.Extra.IsProfessionalSkillUnlockedAndEquipped(34) && obj[b4].Contains(DomainManager.Taiwu.GetTaiwuCharId()))
		{
			List<int> obj2 = context.AdvanceMonthRelatedData.TargetCharIdList.Occupy();
			foreach (int item in obj[b4])
			{
				obj2.Add(item);
			}
			ProfessionSkillHandle.AristocratSkill_BoostTaiwuAsTargetInCollection(obj2);
			int random2 = obj2.GetRandom(random);
			context.AdvanceMonthRelatedData.TargetCharIdList.Release(ref obj2);
			context.AdvanceMonthRelatedData.DemandActionTargets.Release(ref obj);
			return (random2, b4);
		}
		int random3 = obj[b4].GetRandom(random);
		context.AdvanceMonthRelatedData.DemandActionTargets.Release(ref obj);
		return (random3, b4);
	}

	public ItemBase SelectSpareableItem(DataContext context, sbyte targetGrade, bool allowUsed)
	{
		int num = 9;
		List<(ItemBase, int)> obj = context.AdvanceMonthRelatedData.ItemsWithAmount.Occupy();
		IReadOnlyDictionary<ItemKey, int> taiwuGiftItems = DomainManager.Extra.GetTaiwuGiftItems(_id);
		int villagerIdealClothing = ((_organizationInfo.OrgTemplateId == 16) ? GetIdealClothingTemplateId() : (-1));
		int num2 = ((villagerIdealClothing >= 0 && _equipment.Exist((ItemKey e) => e.IsValid() && e.ItemType == 3 && e.TemplateId == villagerIdealClothing)) ? 1 : 0);
		foreach (var (itemKey2, num4) in _inventory.Items)
		{
			if (!ItemTemplateHelper.IsTransferable(itemKey2.ItemType, itemKey2.TemplateId) || ItemTemplateHelper.GetBaseValue(itemKey2.ItemType, itemKey2.TemplateId) <= 0 || (taiwuGiftItems.TryGetValue(itemKey2, out var value) && value >= num4))
			{
				continue;
			}
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey2);
			if ((!allowUsed && baseItem.GetCurrDurability() < baseItem.GetMaxDurability()) || TryDetectAttachedPoisons(itemKey2))
			{
				continue;
			}
			if (itemKey2.ItemType == 10)
			{
				if (baseItem.GetItemSubType() == 1001)
				{
					(int, byte) combatSkillBookCurrReadingInfo = GetCombatSkillBookCurrReadingInfo((GameData.Domains.Item.SkillBook)baseItem);
					if (combatSkillBookCurrReadingInfo.Item1 < 0 || combatSkillBookCurrReadingInfo.Item2 < 6)
					{
						continue;
					}
				}
				else
				{
					(int, byte) lifeSkillBookCurrReadingInfo = GetLifeSkillBookCurrReadingInfo((GameData.Domains.Item.SkillBook)baseItem);
					if (lifeSkillBookCurrReadingInfo.Item1 < 0 || lifeSkillBookCurrReadingInfo.Item2 < 5)
					{
						continue;
					}
				}
			}
			else if (itemKey2.ItemType == 3 && num2 > 0)
			{
				num2--;
				continue;
			}
			if (itemKey2.ItemType == 12 && itemKey2.TemplateId == 267)
			{
				continue;
			}
			sbyte grade = baseItem.GetGrade();
			if (grade == num)
			{
				obj.Add((baseItem, num4));
			}
			else if (num < targetGrade)
			{
				if (grade >= num && grade <= targetGrade)
				{
					num = grade;
					obj.Clear();
					obj.Add((baseItem, num4));
				}
			}
			else if (num > targetGrade && grade < num)
			{
				num = grade;
				obj.Clear();
				obj.Add((baseItem, num4));
			}
		}
		ItemBase result = ((obj.Count == 0) ? null : obj.GetRandom(context.Random).Item1);
		context.AdvanceMonthRelatedData.ItemsWithAmount.Release(ref obj);
		return result;
	}

	private bool HasBookToReadForExp()
	{
		foreach (ItemKey key in _inventory.Items.Keys)
		{
			if (key.ItemType == 10)
			{
				GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(key.Id);
				if (element_SkillBooks.GetCurrDurability() < element_SkillBooks.GetMaxDurability())
				{
					return true;
				}
			}
		}
		return false;
	}

	private ItemKey SelectBookToReadForExp(DataContext context)
	{
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(_id);
		List<ItemKey> obj = context.AdvanceMonthRelatedData.ItemKeys.Occupy();
		foreach (ItemKey key in _inventory.Items.Keys)
		{
			if (key.ItemType != 10)
			{
				continue;
			}
			GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(key.Id);
			if (element_SkillBooks.GetCurrDurability() >= element_SkillBooks.GetMaxDurability())
			{
				continue;
			}
			if (element_SkillBooks.IsCombatSkillBook())
			{
				if (charCombatSkills.TryGetValue(element_SkillBooks.GetCombatSkillTemplateId(), out var value) && CombatSkillStateHelper.IsReadNormalPagesMeetConditionOfBreakout(value.GetReadingState()))
				{
					obj.Add(key);
				}
				continue;
			}
			int num = FindLearnedLifeSkillIndex(element_SkillBooks.GetLifeSkillTemplateId());
			if (num >= 0 && _learnedLifeSkills[num].IsAllPagesRead())
			{
				obj.Add(key);
			}
		}
		ItemKey randomOrDefault = obj.GetRandomOrDefault(context.Random, ItemKey.Invalid);
		context.AdvanceMonthRelatedData.ItemKeys.Release(ref obj);
		return randomOrDefault;
	}

	[Obsolete("Use SelectSpareableItem instead.")]
	public ItemKey SelectItemToGive(DataContext context, sbyte targetGrade)
	{
		return SelectSpareableItem(context, targetGrade, allowUsed: true)?.GetItemKey() ?? ItemKey.Invalid;
	}

	public unsafe sbyte GetStealActionPhase(IRandomSource random, Character targetChar, int alertFactor, bool showCheckAnim = false)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		HitOrAvoidInts hitValues = GetHitValues();
		HitOrAvoidInts avoidValues = GetAvoidValues();
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		short moveSpeed = GetMoveSpeed();
		HitOrAvoidInts hitValues2 = targetChar.GetHitValues();
		HitOrAvoidInts avoidValues2 = targetChar.GetAvoidValues();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		short moveSpeed2 = targetChar.GetMoveSpeed();
		bool flag = false;
		Character taiwu = DomainManager.Taiwu.GetTaiwu();
		if (_id == taiwu.GetId())
		{
			DataContext currentThreadDataContext = DataContextManager.GetCurrentThreadDataContext();
			ItemKey[] equipment = taiwu.GetEquipment();
			for (int i = 8; i <= 10; i++)
			{
				ItemKey itemKey = equipment[i];
				if (itemKey.IsValid() && itemKey.TemplateId == 298)
				{
					flag = true;
					DomainManager.Item.ReduceAccessoryDurability(currentThreadDataContext, taiwu.GetId(), itemKey, 1, 1);
					break;
				}
			}
		}
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(1)
			{
				SelfMainAttributes = maxMainAttributes,
				SelfHitValues = hitValues,
				SelfAvoidValues = avoidValues,
				SelfCombatSkillAttainments = combatSkillAttainments,
				SelfMoveSpeed = moveSpeed,
				TargetHitValues = hitValues2,
				TargetAvoidValues = avoidValues2,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				TargetMoveSpeed = moveSpeed2,
				TargetAlertFactor = alertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int num = 0;
		num = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], alertFactor);
		num = GetAdjustedSuccessRate(num, 4, _id, targetChar.GetId());
		if (flag)
		{
			num = ThiefRingEffect(num);
		}
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		num = GetPhaseBaseSuccessRate(hitValues.Items[2], avoidValues2.Items[2], alertFactor);
		num = GetAdjustedSuccessRate(num, 0, _id, targetChar.GetId());
		if (flag)
		{
			num = ThiefRingEffect(num);
		}
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		num = GetPhaseBaseSuccessRate(moveSpeed, moveSpeed2, alertFactor) / 3;
		num = GetAdjustedSuccessRate(num, 2, _id, targetChar.GetId());
		if (flag)
		{
			num = ThiefRingEffect(num);
		}
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
		static int ThiefRingEffect(int rate)
		{
			return rate + rate / 4;
		}
	}

	public unsafe sbyte GetScamActionPhase(IRandomSource random, Character targetChar, int alertFactor, bool showCheckAnim = false)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		HitOrAvoidInts hitValues = GetHitValues();
		HitOrAvoidInts avoidValues = GetAvoidValues();
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		short maxLifeSkillValue = GetLifeSkillAttainments().GetMaxLifeSkillValue();
		HitOrAvoidInts hitValues2 = targetChar.GetHitValues();
		HitOrAvoidInts avoidValues2 = targetChar.GetAvoidValues();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		short maxLifeSkillValue2 = targetChar.GetLifeSkillAttainments().GetMaxLifeSkillValue();
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(0)
			{
				SelfMainAttributes = maxMainAttributes,
				SelfHitValues = hitValues,
				SelfAvoidValues = avoidValues,
				SelfCombatSkillAttainments = combatSkillAttainments,
				TargetHitValues = hitValues2,
				TargetAvoidValues = avoidValues2,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				TargetAlertFactor = alertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int num = 0;
		num = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], alertFactor);
		num = GetAdjustedSuccessRate(num, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		num = GetPhaseBaseSuccessRate(hitValues.Items[3], avoidValues2.Items[3], alertFactor);
		num = GetAdjustedSuccessRate(num, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		num = GetPhaseBaseSuccessRate(maxLifeSkillValue, maxLifeSkillValue2, alertFactor, 50) / 3;
		num = GetAdjustedSuccessRate(num, 3, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	public unsafe sbyte GetRobActionPhase(IRandomSource random, Character targetChar, int alertFactor, bool showCheckAnim = false)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		HitOrAvoidInts hitValues = GetHitValues();
		HitOrAvoidInts avoidValues = GetAvoidValues();
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		int combatPower = GetCombatPower();
		HitOrAvoidInts hitValues2 = targetChar.GetHitValues();
		HitOrAvoidInts avoidValues2 = targetChar.GetAvoidValues();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		int combatPower2 = targetChar.GetCombatPower();
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(2)
			{
				SelfMainAttributes = maxMainAttributes,
				SelfHitValues = hitValues,
				SelfAvoidValues = avoidValues,
				SelfCombatSkillAttainments = combatSkillAttainments,
				TargetHitValues = hitValues2,
				TargetAvoidValues = avoidValues2,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				CombatPowerHigher = (combatPower > combatPower2),
				TargetAlertFactor = alertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int num = 0;
		num = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], alertFactor);
		num = GetAdjustedSuccessRate(num, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		num = GetPhaseBaseSuccessRate(hitValues.Items[0], avoidValues2.Items[0], alertFactor);
		num = GetAdjustedSuccessRate(num, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		num = GetPhaseBaseSuccessRate(combatPower, combatPower2, alertFactor, 50) / 3;
		num = GetAdjustedSuccessRate(num, 3, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(num);
		}
		if (!random.CheckPercentProb(num))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	public unsafe sbyte GetStealLifeSkillActionPhase(IRandomSource random, Character targetChar, sbyte lifeSkillType, sbyte grade, bool showCheckAnim = false)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		HitOrAvoidInts hitValues = GetHitValues();
		HitOrAvoidInts avoidValues = GetAvoidValues();
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		LifeSkillShorts lifeSkillQualifications = GetLifeSkillQualifications();
		HitOrAvoidInts hitValues2 = targetChar.GetHitValues();
		HitOrAvoidInts avoidValues2 = targetChar.GetAvoidValues();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		short practiceQualificationRequirement = SkillGradeData.Instance[grade].PracticeQualificationRequirement;
		int gradeAlertFactor = targetChar.GetGradeAlertFactor(grade, 1);
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(6)
			{
				SelfMainAttributes = maxMainAttributes,
				SelfHitValues = hitValues,
				SelfAvoidValues = avoidValues,
				SelfCombatSkillAttainments = combatSkillAttainments,
				SelfLifeSkillQualities = lifeSkillQualifications,
				TargetHitValues = hitValues2,
				TargetAvoidValues = avoidValues2,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				StealSkillGrade = grade,
				StealLifeSkillType = lifeSkillType,
				TargetAlertFactor = gradeAlertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int phaseBaseSuccessRate = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], gradeAlertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(hitValues.Items[1], avoidValues2.Items[1], gradeAlertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(lifeSkillQualifications.Items[lifeSkillType], practiceQualificationRequirement, gradeAlertFactor) / 3;
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 2, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	public unsafe sbyte GetStealCombatSkillActionPhase(IRandomSource random, Character targetChar, sbyte combatSkillType, sbyte grade, bool showCheckAnim = false)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		HitOrAvoidInts hitValues = GetHitValues();
		HitOrAvoidInts avoidValues = GetAvoidValues();
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		CombatSkillShorts combatSkillQualifications = GetCombatSkillQualifications();
		HitOrAvoidInts hitValues2 = targetChar.GetHitValues();
		HitOrAvoidInts avoidValues2 = targetChar.GetAvoidValues();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		short practiceQualificationRequirement = SkillGradeData.Instance[grade].PracticeQualificationRequirement;
		int gradeAlertFactor = targetChar.GetGradeAlertFactor(grade, 1);
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(7)
			{
				SelfMainAttributes = maxMainAttributes,
				SelfHitValues = hitValues,
				SelfAvoidValues = avoidValues,
				SelfCombatSkillAttainments = combatSkillAttainments,
				SelfCombatSkillQualities = combatSkillQualifications,
				TargetHitValues = hitValues2,
				TargetAvoidValues = avoidValues2,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				StealSkillGrade = grade,
				StealCombatSkillType = combatSkillType,
				TargetAlertFactor = gradeAlertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int phaseBaseSuccessRate = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], gradeAlertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(hitValues.Items[1], avoidValues2.Items[1], gradeAlertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(combatSkillQualifications.Items[combatSkillType], practiceQualificationRequirement, gradeAlertFactor) / 3;
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 2, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	public unsafe sbyte GetPoisonActionPhase(IRandomSource random, Character targetChar, int alertFactor = 100, bool showCheckAnim = false)
	{
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
		OuterAndInnerInts penetrations = GetPenetrations();
		OuterAndInnerInts penetrationResists = GetPenetrationResists();
		short castSpeed = GetCastSpeed();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		LifeSkillShorts lifeSkillAttainments2 = targetChar.GetLifeSkillAttainments();
		OuterAndInnerInts penetrations2 = targetChar.GetPenetrations();
		OuterAndInnerInts penetrationResists2 = targetChar.GetPenetrationResists();
		short castSpeed2 = targetChar.GetCastSpeed();
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(3)
			{
				SelfCombatSkillAttainments = combatSkillAttainments,
				SelfLifeSkillAttainments = lifeSkillAttainments,
				SelfPenetrations = penetrations,
				SelfPenetrationResists = penetrationResists,
				SelfCastSpeed = castSpeed,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				TargetLifeSkillAttainments = lifeSkillAttainments2,
				TargetPenetrations = penetrations2,
				TargetPenetrationResists = penetrationResists2,
				TargetCastSpeed = castSpeed2,
				TargetAlertFactor = alertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int phaseBaseSuccessRate = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], alertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(castSpeed, castSpeed2, alertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(lifeSkillAttainments.Items[9], lifeSkillAttainments2.Items[9], alertFactor) / 3;
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 2, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	public unsafe sbyte GetPlotHarmActionPhase(IRandomSource random, Character targetChar, int alertFactor = 100, bool showCheckAnim = false)
	{
		CombatSkillShorts combatSkillAttainments = GetCombatSkillAttainments();
		LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
		OuterAndInnerInts penetrations = GetPenetrations();
		OuterAndInnerInts penetrationResists = GetPenetrationResists();
		short attackSpeed = GetAttackSpeed();
		CombatSkillShorts combatSkillAttainments2 = targetChar.GetCombatSkillAttainments();
		LifeSkillShorts lifeSkillAttainments2 = targetChar.GetLifeSkillAttainments();
		OuterAndInnerInts penetrations2 = targetChar.GetPenetrations();
		OuterAndInnerInts penetrationResists2 = targetChar.GetPenetrationResists();
		short attackSpeed2 = targetChar.GetAttackSpeed();
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData = new EventInteractCheckData(4)
			{
				SelfCombatSkillAttainments = combatSkillAttainments,
				SelfLifeSkillAttainments = lifeSkillAttainments,
				SelfPenetrations = penetrations,
				SelfPenetrationResists = penetrationResists,
				SelfAttackSpeed = attackSpeed,
				TargetCombatSkillAttainments = combatSkillAttainments2,
				TargetLifeSkillAttainments = lifeSkillAttainments2,
				TargetPenetrations = penetrations2,
				TargetPenetrationResists = penetrationResists2,
				TargetAttackSpeed = attackSpeed2,
				TargetAlertFactor = alertFactor,
				SelfCharacterId = _id,
				TargetCharacterId = targetChar.GetId(),
				SelfNameRelatedData = DomainManager.Character.GetNameRelatedData(_id),
				TargetNameRelatedData = DomainManager.Character.GetNameRelatedData(targetChar.GetId())
			};
			DomainManager.TaiwuEvent.ShowInteractCheckAnimation = true;
		}
		int phaseBaseSuccessRate = GetPhaseBaseSuccessRate(combatSkillAttainments.Items[1], combatSkillAttainments2.Items[1], alertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 4, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 1;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 0;
			}
			return 1;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(attackSpeed, attackSpeed2, alertFactor);
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 0, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 2;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 1;
			}
			return 2;
		}
		phaseBaseSuccessRate = GetPhaseBaseSuccessRate(lifeSkillAttainments.Items[8], lifeSkillAttainments2.Items[8], alertFactor) / 3;
		phaseBaseSuccessRate = GetAdjustedSuccessRate(phaseBaseSuccessRate, 2, _id, targetChar.GetId());
		if (showCheckAnim)
		{
			DomainManager.TaiwuEvent.InteractCheckData.PhaseProbList.Add(phaseBaseSuccessRate);
		}
		if (!random.CheckPercentProb(phaseBaseSuccessRate))
		{
			if (showCheckAnim)
			{
				DomainManager.TaiwuEvent.InteractCheckData.FailPhase = 3;
				DomainManager.TaiwuEvent.InteractCheckData.FailPhaseIndex = 2;
			}
			return 3;
		}
		return 5;
	}

	private static int GetPhaseBaseSuccessRate(int selfVal, int targetVal, int targetAlertFactor)
	{
		return GetPhaseBaseSuccessRate(selfVal, targetVal, targetAlertFactor, GlobalConfig.Instance.HarmfulActionPhaseBaseSuccessRate);
	}

	private static int GetPhaseBaseSuccessRate(int selfVal, int targetVal, int targetAlertFactor, int baseRate)
	{
		if (targetVal <= 0)
		{
			targetVal = 1;
		}
		if (targetAlertFactor < 25)
		{
			targetAlertFactor = 25;
		}
		return selfVal * baseRate / targetVal * 100 / targetAlertFactor;
	}

	private unsafe int GetAdjustedSuccessRate(int baseSuccessRate, sbyte personalityType, int charId, int targetCharId)
	{
		Personalities personalities = GetPersonalities();
		int num = personalities.Items[personalityType] + 100;
		int num2 = baseSuccessRate * num / 100;
		if (charId != DomainManager.Taiwu.GetTaiwuCharId())
		{
			return num2;
		}
		int alertnessValue = DomainManager.Character.GetAlertnessValue(targetCharId);
		sbyte level = CharacterAlertnessData.GetLevel(alertnessValue);
		int effectInteract = CharacterAlertnessData.GetEffectInteract(level);
		return num2 * effectInteract / 100;
	}

	public Character GetGuardForCalculation(IRandomSource random)
	{
		if (_organizationInfo.SettlementId >= 0 && Config.Organization.Instance[_organizationInfo.OrgTemplateId].IsCivilian && DomainManager.Character.HasGuard(_id, this))
		{
			sbyte fameType = GetFameType();
			bool isHeretic = ((fameType == -2) ? random.NextBool() : (fameType < 3));
			Location location = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId).GetLocation();
			sbyte stateTemplateIdByAreaId = DomainManager.Map.GetStateTemplateIdByAreaId(location.AreaId);
			return DomainManager.Character.GetPregeneratedCityTownGuard(stateTemplateIdByAreaId, isHeretic, _organizationInfo.Grade);
		}
		return this;
	}

	public int GetItemAlertFactor(ItemKey itemKey, int amount)
	{
		if (itemKey.ItemType == 12)
		{
			if (itemKey.TemplateId == 475)
			{
				int id = itemKey.Id;
				Character element_Objects = DomainManager.Character.GetElement_Objects(id);
				return (int)Math.Clamp(Wager.CharacterValue(element_Objects.GetFame(), element_Objects.GetAttraction(), element_Objects.GetOrganizationInfo().Grade, element_Objects.GetDisplayingGender(), element_Objects.GetPhysiologicalAge()), 0L, 2147483647L);
			}
			if (itemKey.TemplateId != 388 && itemKey.TemplateId != 389)
			{
			}
		}
		if (itemKey.ItemType == 10)
		{
			return 80 + Config.SkillBook.Instance[itemKey.TemplateId].BaseValue / 75;
		}
		int baseValue = ItemTemplateHelper.GetBaseValue(itemKey.ItemType, itemKey.TemplateId);
		return GetValueAlertFactor(baseValue, amount);
	}

	public int GetResourceAlertFactor(sbyte resourceType)
	{
		int num = ResourceTypeHelper.ResourceAmountToWorth(resourceType, _resources[resourceType]);
		return num / 75;
	}

	public int GetCaptiveAlertFactor(int charId)
	{
		Character element_Objects = DomainManager.Character.GetElement_Objects(charId);
		Wager.CharacterValue(element_Objects.GetFame(), element_Objects.GetAttraction(), element_Objects.GetOrganizationInfo().Grade, element_Objects.GetDisplayingGender(), element_Objects.GetPhysiologicalAge());
		return 0;
	}

	public int GetGradeAlertFactor(sbyte grade, int amount)
	{
		sbyte b = GlobalConfig.Instance.CharacterGradeAlertness[_organizationInfo.Grade];
		return Math.Clamp(100 + (grade - b) * amount * 100, 100, 300);
	}

	public int GetValueAlertFactor(int value, int amount)
	{
		long value2 = (long)(80 + value / 75) * (long)(50 + 50 * amount) / 100;
		return (int)Math.Clamp(value2, 0L, 2147483647L);
	}

	private void OfflineCalcGeneralAction_RedEyeWugKing(DataContext context, PeriAdvanceMonthGeneralActionModification mod, HashSet<int> currBlockChars)
	{
		if (!TryGetWugKingDriveData(0, out var driveData) || driveData.DriveType == 0 || !IsWugKingDriveActive(0, DomainManager.World.GetCurrDate(), 3) || GetWugKingSlotIndex(0) < 0 || currBlockChars.Count <= 1)
		{
			return;
		}
		int num = SelectRandomCharacterFromBlock(currBlockChars, context.Random);
		if (num >= 0 && DomainManager.Character.TryGetElement_Objects(num, out var element))
		{
			if (driveData.DriveType == 1)
			{
				OfflineCalcRedEyeWugKing_FriendlyAction(context, mod, element);
			}
			else
			{
				OfflineCalcRedEyeWugKing_HostileAction(context, mod, element);
			}
		}
	}

	private unsafe void OfflineCalcRedEyeWugKing_FriendlyAction(DataContext context, PeriAdvanceMonthGeneralActionModification mod, Character targetChar)
	{
		IRandomSource random = context.Random;
		CombatResources usableCombatResources = DomainManager.Character.GetUsableCombatResources(_id);
		List<int> list = new List<int>();
		AdoreAction adoreAction = new AdoreAction();
		if (adoreAction.CheckValid(this, targetChar))
		{
			list.Add(0);
		}
		BecomeFriendAction becomeFriendAction = new BecomeFriendAction();
		if (becomeFriendAction.CheckValid(this, targetChar))
		{
			list.Add(1);
		}
		BecomeSwornAction becomeSwornAction = new BecomeSwornAction();
		if (becomeSwornAction.CheckValid(this, targetChar))
		{
			list.Add(2);
		}
		foreach (EHealActionType allHealAction in AllHealActions)
		{
			if (CalcHealAttainment(allHealAction) >= 200 && usableCombatResources.Get(allHealAction) > 0 && targetChar.NeedHealAction(allHealAction) && targetChar.CalcHealCostHerb(allHealAction) <= _resources.Items[5])
			{
				list.Add(3);
				break;
			}
		}
		for (sbyte b = 0; b < 8; b++)
		{
			if (GetResource(b) >= 100)
			{
				list.Add(4);
				break;
			}
		}
		if (_inventory.Items.Count > 0)
		{
			list.Add(5);
		}
		if (CanTeachLifeSkill(targetChar) || CanTeachCombatSkill(targetChar))
		{
			list.Add(6);
		}
		short currAge = GetCurrAge();
		short currAge2 = targetChar.GetCurrAge();
		if (currAge2 - currAge >= 10)
		{
			AdoptAsChildAction adoptAsChildAction = new AdoptAsChildAction();
			if (adoptAsChildAction.CheckValid(this, targetChar))
			{
				list.Add(8);
			}
		}
		else if (currAge - currAge2 >= 10)
		{
			AdoptChildAction adoptChildAction = new AdoptChildAction();
			if (adoptChildAction.CheckValid(this, targetChar))
			{
				list.Add(8);
			}
		}
		if (IsValidForLifeSkillAwakening(targetChar))
		{
			list.Add(9);
		}
		if (list.Count == 0)
		{
			return;
		}
		switch (list[random.Next(0, list.Count)])
		{
		case 0:
			mod.PerformedActions.Add((targetChar, new AdoreAction()));
			break;
		case 1:
			mod.PerformedActions.Add((targetChar, new BecomeFriendAction()));
			break;
		case 2:
			mod.PerformedActions.Add((targetChar, new BecomeSwornAction()));
			break;
		case 3:
		{
			foreach (EHealActionType allHealAction2 in AllHealActions)
			{
				if (CalcHealAttainment(allHealAction2) >= 200 && usableCombatResources.Get(allHealAction2) > 0 && targetChar.NeedHealAction(allHealAction2) && targetChar.CalcHealCostHerb(allHealAction2) <= _resources[5])
				{
					mod.PerformedActions.Add((targetChar, new SocialStatusHealAction
					{
						Type = allHealAction2,
						HerbAmount = targetChar.CalcHealCostHerb(allHealAction2)
					}));
					break;
				}
			}
			break;
		}
		case 4:
		{
			for (sbyte b4 = 0; b4 < 8; b4++)
			{
				int num3 = random.Next(100, 500);
				if (GetResource(b4) >= num3)
				{
					mod.PerformedActions.Add((targetChar, new GiveResourceAction
					{
						ResourceType = b4,
						Amount = num3
					}));
					break;
				}
			}
			break;
		}
		case 5:
		{
			List<ItemKey> list2 = new List<ItemKey>(_inventory.Items.Keys);
			if (list2.Count > 0)
			{
				ItemKey itemKey = list2[random.Next(list2.Count)];
				int amount = Math.Min(1, _inventory.Items[itemKey]);
				mod.PerformedActions.Add((targetChar, new GiveItemAction
				{
					TargetItem = itemKey,
					Amount = amount,
					RefusePoisonousItem = false
				}));
			}
			break;
		}
		case 6:
			AddTeachSkillAction(context, mod, targetChar, -1);
			break;
		case 8:
			if (currAge2 - currAge >= 10)
			{
				mod.PerformedActions.Add((targetChar, new AdoptAsChildAction()));
			}
			else
			{
				mod.PerformedActions.Add((targetChar, new AdoptChildAction()));
			}
			break;
		case 9:
		{
			LifeSkillShorts baseLifeSkillQualifications = GetBaseLifeSkillQualifications();
			LifeSkillShorts lifeSkillAttainments = GetLifeSkillAttainments();
			LifeSkillShorts baseLifeSkillQualifications2 = targetChar.GetBaseLifeSkillQualifications();
			Span<sbyte> span = stackalloc sbyte[16];
			int num = 0;
			for (sbyte b2 = 0; b2 < 16; b2++)
			{
				if (baseLifeSkillQualifications2.Items[b2] < 90)
				{
					span[num] = b2;
					num++;
				}
			}
			if (num <= 0)
			{
				break;
			}
			sbyte increasedLifeSkillType = span[random.Next(num)];
			Span<sbyte> span2 = stackalloc sbyte[LifeSkillType.ReligiousTypes.Length];
			int num2 = 0;
			sbyte[] religiousTypes = LifeSkillType.ReligiousTypes;
			foreach (sbyte b3 in religiousTypes)
			{
				if (baseLifeSkillQualifications.Items[b3] > baseLifeSkillQualifications2.Items[b3] && lifeSkillAttainments.Items[b3] >= 200)
				{
					span2[num2] = b3;
					num2++;
				}
			}
			if (num2 > 0)
			{
				sbyte awakeningLifeSkillType = span2[random.Next(num2)];
				mod.PerformedActions.Add((targetChar, new LifeSkillAwakeningAction
				{
					AwakeningLifeSkillType = awakeningLifeSkillType,
					IncreasedLifeSkillType = increasedLifeSkillType
				}));
			}
			break;
		}
		case 7:
			break;
		}
	}

	private void OfflineCalcRedEyeWugKing_HostileAction(DataContext context, PeriAdvanceMonthGeneralActionModification mod, Character targetChar)
	{
		IRandomSource random = context.Random;
		List<int> list = new List<int>();
		MakeEnemyAction makeEnemyAction = new MakeEnemyAction();
		if (makeEnemyAction.CheckValid(this, targetChar))
		{
			list.Add(0);
		}
		SeverAdoptiveParentAction severAdoptiveParentAction = new SeverAdoptiveParentAction();
		if (severAdoptiveParentAction.CheckValid(this, targetChar))
		{
			list.Add(1);
		}
		SeverAdoptiveChildAction severAdoptiveChildAction = new SeverAdoptiveChildAction();
		if (severAdoptiveChildAction.CheckValid(this, targetChar))
		{
			list.Add(2);
		}
		SeverFriendshipAction severFriendshipAction = new SeverFriendshipAction();
		if (severFriendshipAction.CheckValid(this, targetChar))
		{
			list.Add(3);
		}
		BreakupMutuallyAction breakupMutuallyAction = new BreakupMutuallyAction();
		if (breakupMutuallyAction.CheckValid(this, targetChar))
		{
			list.Add(4);
		}
		DivorceAction divorceAction = new DivorceAction();
		if (divorceAction.CheckValid(this, targetChar))
		{
			list.Add(5);
		}
		list.Add(6);
		list.Add(7);
		for (sbyte b = 0; b < 8; b++)
		{
			if (targetChar.GetResource(b) >= 100)
			{
				list.Add(8);
				break;
			}
		}
		if (targetChar.GetInventory().Items.Count > 0)
		{
			list.Add(9);
		}
		if (list.Count == 0)
		{
			return;
		}
		switch (list[random.Next(0, list.Count)])
		{
		case 0:
			mod.PerformedActions.Add((targetChar, new MakeEnemyAction()));
			break;
		case 1:
			mod.PerformedActions.Add((targetChar, new SeverAdoptiveParentAction()));
			break;
		case 2:
			mod.PerformedActions.Add((targetChar, new SeverAdoptiveChildAction()));
			break;
		case 3:
			mod.PerformedActions.Add((targetChar, new SeverFriendshipAction()));
			break;
		case 4:
			mod.PerformedActions.Add((targetChar, new BreakupMutuallyAction()));
			break;
		case 5:
			mod.PerformedActions.Add((targetChar, new DivorceAction()));
			break;
		case 6:
		{
			sbyte poisonActionPhase = GetPoisonActionPhase(random, targetChar);
			mod.PerformedActions.Add((targetChar, new PoisonAction
			{
				PoisonItem = ItemKey.Invalid,
				ActionPhase = poisonActionPhase
			}));
			break;
		}
		case 7:
		{
			sbyte plotHarmActionPhase3 = GetPlotHarmActionPhase(random, targetChar);
			mod.PerformedActions.Add((targetChar, new PlotHarmAction
			{
				HarmItem = ItemKey.Invalid,
				ActionPhase = plotHarmActionPhase3
			}));
			break;
		}
		case 8:
		{
			for (sbyte b2 = 0; b2 < 8; b2++)
			{
				int resource = targetChar.GetResource(b2);
				if (resource >= 100)
				{
					int amount = random.Next(100, Math.Min(500, resource));
					sbyte plotHarmActionPhase2 = GetPlotHarmActionPhase(random, targetChar);
					mod.PerformedActions.Add((targetChar, new RobResourceAction
					{
						ResourceType = b2,
						Amount = amount,
						Phase = plotHarmActionPhase2
					}));
					break;
				}
			}
			break;
		}
		case 9:
		{
			List<ItemKey> list2 = new List<ItemKey>(targetChar.GetInventory().Items.Keys);
			if (list2.Count > 0)
			{
				ItemKey targetItem = list2[random.Next(0, list2.Count)];
				sbyte plotHarmActionPhase = GetPlotHarmActionPhase(random, targetChar);
				mod.PerformedActions.Add((targetChar, new RobItemAction
				{
					TargetItem = targetItem,
					Amount = 1,
					Phase = plotHarmActionPhase
				}));
			}
			break;
		}
		}
	}

	private int SelectRandomCharacterFromBlock(HashSet<int> currBlockChars, IRandomSource random)
	{
		List<int> list = new List<int>();
		foreach (int currBlockChar in currBlockChars)
		{
			if (currBlockChar != _id)
			{
				list.Add(currBlockChar);
			}
		}
		if (list.Count == 0)
		{
			return -1;
		}
		return list.GetRandom(random);
	}

	public void PeriAdvanceMonth_MixedPoisonEffect(DataContext context)
	{
		List<(sbyte, int)> list = null;
		foreach (MixPoisonEffectItem item in (IEnumerable<MixPoisonEffectItem>)MixPoisonEffect.Instance)
		{
			sbyte b = MixedPoisonType.FromMedicineTemplateId(item.MedicineId);
			int mixedPoisonTypeRelatedMarkCount = GetMixedPoisonTypeRelatedMarkCount(b);
			if (mixedPoisonTypeRelatedMarkCount > 0 && (b != 22 || (_location.IsValid() && _kidnapperId < 0)))
			{
				if (list == null)
				{
					list = new List<(sbyte, int)>();
				}
				list.Add((b, mixedPoisonTypeRelatedMarkCount));
			}
		}
		if (list != null)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthMixedPoisonEffect);
			parallelModificationsRecorder.RecordParameterClass(this);
			parallelModificationsRecorder.RecordParameterClass(list);
		}
	}

	public static void ComplementPeriAdvanceMonth_MixedPoisonEffect(DataContext context, Character character, List<(sbyte mixedPoisonType, int markCount)> mixedPoisonInfoList)
	{
		if (!DomainManager.Character.IsCharacterAlive(character._id))
		{
			return;
		}
		Character taiwu = DomainManager.Taiwu.GetTaiwu();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		int currDate = DomainManager.World.GetCurrDate();
		foreach (var (b, num) in mixedPoisonInfoList)
		{
			switch (b)
			{
			case 15:
				character.ChangeHealth(context, -num * 12);
				lifeRecordCollection.AddMixPoisonHotRedRotten(character._id, currDate, character._location);
				break;
			case 24:
				character.MakeExistingInjuriesWorse(context, isInnerInjury: false, (sbyte)(num / 3));
				lifeRecordCollection.AddMixPoisonHotRedCold(character._id, currDate, character._location);
				break;
			case 33:
			{
				int delta = -character._currNeili * num * 5 / 100;
				character.ChangeCurrNeili(context, delta);
				lifeRecordCollection.AddMixPoisonHotGloomyIllusory(character._id, currDate, character._location);
				break;
			}
			case 26:
			{
				List<short> list = ObjectPool<List<short>>.Instance.Get();
				CombatSkillEquipment combatSkillEquipment = character.GetCombatSkillEquipment();
				combatSkillEquipment.GetValidSkills(list);
				if (list.Count > 0)
				{
					for (int j = 0; j < num; j++)
					{
						short random = list.GetRandom(context.Random);
						DomainManager.Combat.AddGoneMadInjuryOutOfCombat(context, character, random);
					}
				}
				ObjectPool<List<short>>.Instance.Return(list);
				lifeRecordCollection.AddMixPoisonRottenGloomyCold(character._id, currDate, character._location);
				break;
			}
			case 27:
				character.ChangeDisorderOfQiRandomRecovery(context, (short)Math.Clamp(num * 500, DisorderLevelOfQi.MinValue, DisorderLevelOfQi.MaxValue));
				lifeRecordCollection.AddMixPoisonHotGloomyCold(character._id, currDate, character._location);
				break;
			case 28:
				character.MakeExistingInjuriesWorse(context, isInnerInjury: true, (sbyte)(num / 3));
				lifeRecordCollection.AddMixPoisonRedGloomyCold(character._id, currDate, character._location);
				break;
			case 17:
			{
				List<(ItemBase, int)> obj2 = context.AdvanceMonthRelatedData.ItemsWithAmount.Occupy();
				CharacterDomain.GetLostItemsByAmount(context, num, character._inventory.Items, obj2, character._id == taiwu._id);
				Location validLocation = character.GetValidLocation();
				List<MapBlockData> list2 = ObjectPool<List<MapBlockData>>.Instance.Get();
				DomainManager.Map.GetRealNeighborBlocks(validLocation.AreaId, validLocation.BlockId, list2, 2, includeCenter: true);
				if (character._id == taiwu._id)
				{
					foreach (var item4 in obj2)
					{
						ItemBase item = item4.Item1;
						monthlyNotificationCollection.AddPoisonMakeLoss(taiwu._id, validLocation, item.GetItemType(), item.GetTemplateId());
					}
				}
				int num2 = 0;
				foreach (var item5 in obj2)
				{
					ItemBase item2 = item5.Item1;
					int item3 = item5.Item2;
					ItemKey itemKey = item2.GetItemKey();
					character.RemoveInventoryItem(context, itemKey, item3, deleteItem: false);
					lifeRecordCollection.AddMixPoisonHotRottenGloomy(character._id, currDate, validLocation, itemKey.ItemType, itemKey.TemplateId);
					MapBlockData random2 = list2.GetRandom(context.Random);
					DomainManager.Map.AddBlockItem(context, random2, itemKey, item3);
					num2 -= item2.GetHappinessChange() * item3;
				}
				context.AdvanceMonthRelatedData.ItemsWithAmount.Release(ref obj2);
				ObjectPool<List<MapBlockData>>.Instance.Return(list2);
				character.ChangeHappiness(context, num2);
				break;
			}
			case 21:
			{
				Location location2 = character._location;
				if (!location2.IsValid())
				{
					location2 = character.GetValidLocation();
				}
				MapBlockData block2 = DomainManager.Map.GetBlock(location2);
				if (block2.CharacterSet != null)
				{
					foreach (int item6 in block2.CharacterSet)
					{
						if (item6 != character._id)
						{
							Character element_Objects3 = DomainManager.Character.GetElement_Objects(item6);
							element_Objects3.ChangePoisoned(context, 4, 3, 100 + num * 20);
						}
					}
				}
				if (location2.Equals(taiwu._location))
				{
					HashSet<int> collection2 = DomainManager.Taiwu.GetGroupCharIds().GetCollection();
					foreach (int item7 in collection2)
					{
						if (item7 != character._id)
						{
							Character element_Objects4 = DomainManager.Character.GetElement_Objects(item7);
							element_Objects4.ChangePoisoned(context, 4, 3, 100 + num * 20);
						}
					}
				}
				if (character._id == taiwu._id)
				{
					monthlyNotificationCollection.AddRottenPoisonDiffuse(character._id, location2);
				}
				lifeRecordCollection.AddMixPoisonRedRottenCold(character._id, currDate, location2);
				break;
			}
			case 22:
			{
				if (character.GetAgeGroup() == 0)
				{
					break;
				}
				List<int> obj = context.AdvanceMonthRelatedData.CharIdList.Occupy();
				character.GetPotentialHarmfulActionTargets(obj);
				lifeRecordCollection.AddMixPoisonHotRedIllusory(character._id, currDate, character._location);
				character.ActivateAdvanceMonthStatus(7);
				for (int i = 0; i < num; i++)
				{
					Character element;
					while (true)
					{
						if (obj.Count == 0)
						{
							context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
							return;
						}
						int index = context.Random.Next(obj.Count);
						int objectId = obj[index];
						if (DomainManager.Character.TryGetElement_Objects(objectId, out element) && element._location.IsValid())
						{
							break;
						}
						CollectionUtils.SwapAndRemove(obj, index);
						bool flag = true;
					}
					character.PerformHarmfulActionToTarget(context, element);
					if (!DomainManager.Character.IsCharacterAlive(character._id) || !character._location.IsValid())
					{
						break;
					}
				}
				context.AdvanceMonthRelatedData.CharIdList.Release(ref obj);
				break;
			}
			case 23:
				if (character.GetAgeGroup() != 0)
				{
					DomainManager.Character.TryAddCharacterAvatarSnapshot(context, character);
					character._avatar.AdjustToBaseCharm(context.Random, (short)Math.Max(0, character._avatar.BaseCharm - num * 50));
					character.SetAvatar(character._avatar, context);
					if (character._id == taiwu._id)
					{
						monthlyNotificationCollection.AddPoisonDestroyFace(character._id);
					}
					lifeRecordCollection.AddMixPoisonHotRedGloomy(character._id, currDate, character._location);
				}
				break;
			case 31:
			{
				Location location = character._location;
				if (!location.IsValid())
				{
					location = character.GetValidLocation();
				}
				MapBlockData block = DomainManager.Map.GetBlock(location);
				if (block.CharacterSet != null)
				{
					foreach (int item8 in block.CharacterSet)
					{
						if (item8 != character._id)
						{
							Character element_Objects = DomainManager.Character.GetElement_Objects(item8);
							element_Objects.ChangePoisoned(context, 5, 3, 100 + num * 20);
						}
					}
				}
				if (location.Equals(taiwu._location))
				{
					HashSet<int> collection = DomainManager.Taiwu.GetGroupCharIds().GetCollection();
					foreach (int item9 in collection)
					{
						if (item9 != character._id)
						{
							Character element_Objects2 = DomainManager.Character.GetElement_Objects(item9);
							element_Objects2.ChangePoisoned(context, 5, 3, 100 + num * 20);
						}
					}
				}
				if (character._id == taiwu._id)
				{
					monthlyNotificationCollection.AddIllusoryPoisonDiffuse(character._id, location);
				}
				lifeRecordCollection.AddMixPoisonRedColdIllusory(character._id, currDate, location);
				break;
			}
			}
		}
		if (character.IsTaiwu())
		{
			DomainManager.Global.InvokeGuidingTrigger(context, 237);
		}
	}

	public void GetPotentialHarmfulActionTargets(List<int> charIdList)
	{
		charIdList.Clear();
		if (_location.IsValid())
		{
			MapBlockData block = DomainManager.Map.GetBlock(_location);
			if (block.CharacterSet != null)
			{
				GetPotentialHarmfulActionTargetsInSet(block.CharacterSet, charIdList);
			}
			if (_location.Equals(DomainManager.Taiwu.GetTaiwu()._location))
			{
				HashSet<int> collection = DomainManager.Taiwu.GetGroupCharIds().GetCollection();
				GetPotentialHarmfulActionTargetsInSet(collection, charIdList);
			}
		}
	}

	private void GetPotentialHarmfulActionTargetsInSet(HashSet<int> allCharSet, List<int> charIdList)
	{
		foreach (int item in allCharSet)
		{
			if (item != _id && DomainManager.Character.TryGetElement_Objects(item, out var element) && element.GetAgeGroup() != 0)
			{
				charIdList.Add(item);
			}
		}
	}

	private unsafe void PerformHarmfulActionToTarget(DataContext context, Character targetChar)
	{
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		IRandomSource random = context.Random;
		sbyte* ptr = stackalloc sbyte[4];
		for (sbyte b = 0; b < 4; b++)
		{
			ptr[b] = b;
		}
		CollectionUtils.Shuffle(context.Random, ptr, 4);
		for (int i = 0; i < 4; i++)
		{
			switch (ptr[i])
			{
			case 0:
			{
				bool flag2 = DomainManager.Character.HandleAttackAction(context, this, targetChar);
				if (_id == taiwuCharId)
				{
					if (flag2)
					{
						monthlyNotificationCollection.AddPoisonDisturbMindAttckSuccess(_id, _location, targetChar._id);
					}
					else
					{
						monthlyNotificationCollection.AddPoisonDisturbMindAttckFalse(_id, _location, targetChar._id);
					}
				}
				return;
			}
			case 1:
			{
				bool flag3 = DomainManager.Character.HandlePoisonAction(context, this, targetChar, ItemKey.Invalid, -1);
				if (_id == taiwuCharId)
				{
					if (flag3)
					{
						monthlyNotificationCollection.AddPoisonDisturbMindEmpoisonSuccess(_id, _location, targetChar._id);
					}
					else
					{
						monthlyNotificationCollection.AddPoisonDisturbMindEmpoisonFalse(_id, _location, targetChar._id);
					}
				}
				return;
			}
			case 2:
			{
				bool flag4 = DomainManager.Character.HandlePlotHarmAction(context, this, targetChar, ItemKey.Invalid, -1);
				if (_id == taiwuCharId)
				{
					if (flag4)
					{
						monthlyNotificationCollection.AddPoisonDisturbMindSneakAttckSuccess(_id, _location, targetChar._id);
					}
					else
					{
						monthlyNotificationCollection.AddPoisonDisturbMindSneakAttckFalse(_id, _location, targetChar._id);
					}
				}
				return;
			}
			case 3:
			{
				if (GetAgeGroup() != 2 || targetChar.GetAgeGroup() != 2)
				{
					break;
				}
				bool flag = DomainManager.Character.HandleRapeAction(context, this, targetChar);
				if (_id == taiwuCharId)
				{
					if (flag)
					{
						monthlyNotificationCollection.AddPoisonDisturbMindRapeSuccess(_id, _location, targetChar._id);
					}
					else
					{
						monthlyNotificationCollection.AddPoisonDisturbMindRapeFalse(_id, _location, targetChar._id);
					}
				}
				return;
			}
			}
		}
	}

	public bool IsOnRegularSettlement()
	{
		Location location = _location;
		if (!location.IsValid())
		{
			location = GetValidLocation();
		}
		if (location.AreaId >= 45)
		{
			return false;
		}
		MapBlockData blockData = DomainManager.Map.GetBlockData(location.AreaId, location.BlockId);
		return blockData.IsCityTown();
	}

	public bool IsInRegularSettlementRange()
	{
		Location location = _location;
		if (!location.IsValid())
		{
			location = GetValidLocation();
		}
		if (location.AreaId >= 45)
		{
			return false;
		}
		return DomainManager.Map.GetBelongSettlementBlock(location) != null;
	}

	public void AddTravelTarget(DataContext context, NpcTravelTarget target)
	{
		_npcTravelTargets.Add(target);
		SetNpcTravelTargets(_npcTravelTargets, context);
	}

	public void UpdateTravelTargetRemainingMonths(DataContext context)
	{
		for (int num = _npcTravelTargets.Count - 1; num >= 0; num--)
		{
			NpcTravelTarget npcTravelTarget = _npcTravelTargets[num];
			npcTravelTarget.RemainingMonth--;
			if (npcTravelTarget.RemainingMonth <= 0)
			{
				_npcTravelTargets.RemoveAt(num);
			}
		}
		SetNpcTravelTargets(_npcTravelTargets, context);
	}

	public void UpdateIntelligentCharacterMovement(DataContext context)
	{
		if (IsActiveExternalRelationState(188uL) || GetAgeGroup() == 0 || _kidnapperId >= 0 || (_leaderId >= 0 && _leaderId != _id) || (IsCompletelyInfected() && _location.IsValid()) || GetLegendaryBookOwnerState() >= 2)
		{
			return;
		}
		if (_location.IsValid())
		{
			HashSet<int> characterSet = DomainManager.Map.GetBlock(_location).CharacterSet;
			if (characterSet == null || !characterSet.Contains(_id))
			{
				return;
			}
		}
		if ((!IsActiveExternalRelationState(1uL) || !DomainManager.Taiwu.TryGetElement_VillagerWork(_id, out var value) || value.WorkType == 2) && !ContinueCurrCrossAreaTravel(context) && !TravelToActionTargetLocation(context) && !TravelToTargets(context))
		{
			TravelToRandomTarget(context);
		}
	}

	public void CompletelyInfectedCharacterMovement(DataContext context)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		Location location = DomainManager.Taiwu.GetTaiwu().GetLocation();
		if (InfectedMoveCloserToLocationInSameArea(context, location))
		{
			return;
		}
		switch (GetBehaviorType())
		{
		case 0:
		case 1:
		{
			HashSet<int> obj3 = context.AdvanceMonthRelatedData.RelatedCharIds.Occupy();
			DomainManager.Character.GetRelatedCharacters(_id)?.GetAllPrioritizedCharIds(obj3);
			List<int>[] obj4 = context.AdvanceMonthRelatedData.PrioritizedTargets.Occupy();
			ClassifyPrioritizedActionTargets(obj4, obj3, context.Random);
			context.AdvanceMonthRelatedData.RelatedCharIds.Release(ref obj3);
			int num2 = SelectMaxPriorityActionTarget(obj4, delegate(int charId)
			{
				if (!DomainManager.Character.TryGetElement_Objects(charId, out var element))
				{
					return false;
				}
				if (element._location.IsValid())
				{
					return element._location.AreaId == _location.AreaId;
				}
				return element._leaderId == taiwuCharId && element.GetValidLocation().AreaId == _location.AreaId;
			});
			context.AdvanceMonthRelatedData.PrioritizedTargets.Release(ref obj4);
			if (num2 < 0)
			{
				InfectedMoveToRandomLocationInThreeBlocks(context, _location);
				break;
			}
			Character element_Objects2 = DomainManager.Character.GetElement_Objects(num2);
			Location moveAwayFrom = element_Objects2._location;
			if (!moveAwayFrom.IsValid())
			{
				moveAwayFrom = element_Objects2.GetValidLocation();
			}
			InfectedMoveAwayFromLocationInSameArea(context, moveAwayFrom);
			break;
		}
		case 2:
			InfectedMoveToRandomLocationInThreeBlocks(context, _location);
			break;
		case 3:
		case 4:
		{
			HashSet<int> obj = context.AdvanceMonthRelatedData.RelatedCharIds.Occupy();
			DomainManager.Character.GetRelatedCharacters(_id)?.GetAllPrioritizedCharIds(obj);
			List<int>[] obj2 = context.AdvanceMonthRelatedData.PrioritizedTargets.Occupy();
			ClassifyPrioritizedActionTargets(obj2, obj, context.Random);
			context.AdvanceMonthRelatedData.RelatedCharIds.Release(ref obj);
			int num = SelectMaxPriorityActionTarget(obj2, delegate(int charId)
			{
				if (!DomainManager.Character.TryGetElement_Objects(charId, out var element2))
				{
					return false;
				}
				if (element2._location.IsValid())
				{
					return element2._location.AreaId == _location.AreaId;
				}
				return element2._leaderId == taiwuCharId && element2.GetValidLocation().AreaId == _location.AreaId;
			});
			context.AdvanceMonthRelatedData.PrioritizedTargets.Release(ref obj2);
			if (num < 0)
			{
				InfectedMoveToRandomLocationInThreeBlocks(context, _location);
				break;
			}
			Character element_Objects = DomainManager.Character.GetElement_Objects(num);
			Location destLocation = element_Objects._location;
			if (!destLocation.IsValid())
			{
				destLocation = element_Objects.GetValidLocation();
			}
			InfectedMoveCloserToLocationInSameArea(context, destLocation);
			break;
		}
		}
	}

	private bool InfectedMoveCloserToLocationInSameArea(DataContext context, Location destLocation)
	{
		if (_location.AreaId != destLocation.AreaId)
		{
			return false;
		}
		if (_location.BlockId == destLocation.BlockId)
		{
			return true;
		}
		byte areaSize = DomainManager.Map.GetAreaSize(_location.AreaId);
		ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize);
		ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(destLocation.BlockId, areaSize);
		if (byteCoordinate.GetManhattanDistance(byteCoordinate2) > 3)
		{
			InfectedMoveToRandomLocationInThreeBlocks(context, destLocation);
		}
		else
		{
			DomainManager.Character.GroupMove(context, this, destLocation);
		}
		return true;
	}

	private bool InfectedMoveAwayFromLocationInSameArea(DataContext context, Location moveAwayFrom)
	{
		if (_location.AreaId != moveAwayFrom.AreaId)
		{
			return false;
		}
		if (_location.BlockId == moveAwayFrom.BlockId && InfectedMoveToRandomLocationInThreeBlocks(context, moveAwayFrom))
		{
			return true;
		}
		byte areaSize = DomainManager.Map.GetAreaSize(_location.AreaId);
		ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize);
		ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(moveAwayFrom.BlockId, areaSize);
		if (byteCoordinate.GetManhattanDistance(byteCoordinate2) > 3)
		{
			InfectedMoveToRandomLocationInThreeBlocks(context, _location);
			return true;
		}
		Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(_location.AreaId);
		int num = 0;
		Location targetLocation = Location.Invalid;
		for (int i = 0; i < 10; i++)
		{
			int index = context.Random.Next(areaBlocks.Length);
			MapBlockData mapBlockData = areaBlocks[index];
			Location location = new Location(mapBlockData.AreaId, mapBlockData.BlockId);
			MapBlockData block = DomainManager.Map.GetBlock(location);
			if (block.IsPassable())
			{
				ByteCoordinate byteCoordinate3 = ByteCoordinate.IndexToCoordinate(location.BlockId, areaSize);
				int manhattanDistance = byteCoordinate.GetManhattanDistance(byteCoordinate3);
				if (manhattanDistance > 3)
				{
					targetLocation = location;
					break;
				}
				if (manhattanDistance >= num)
				{
					num = manhattanDistance;
					targetLocation = location;
				}
			}
		}
		DomainManager.Character.GroupMove(context, this, targetLocation);
		return true;
	}

	private bool InfectedMoveToRandomLocationInThreeBlocks(DataContext context, Location srcLocation, bool includeCenter = false)
	{
		List<MapBlockData> obj = context.AdvanceMonthRelatedData.Blocks.Occupy();
		DomainManager.Map.GetValidBlocksForRandomEnemy(srcLocation.AreaId, srcLocation.BlockId, 3, onSettlement: false, nearTaiwu: true, obj);
		MapBlockData randomOrDefault = obj.GetRandomOrDefault(context.Random, null);
		context.AdvanceMonthRelatedData.Blocks.Release(ref obj);
		if (randomOrDefault == null)
		{
			return false;
		}
		Location targetLocation = new Location(randomOrDefault.AreaId, randomOrDefault.BlockId);
		DomainManager.Character.GroupMove(context, this, targetLocation);
		return true;
	}

	private bool ContinueCurrCrossAreaTravel(DataContext context)
	{
		if (!DomainManager.Character.TryGetElement_CrossAreaMoveInfos(_id, out var value))
		{
			return false;
		}
		_actionPlanningData?.OnTraveling(context, this);
		if (_location.IsValid())
		{
			AdaptableLog.TagWarning($"Character {_id}", $"character is currently in valid location {_location} while cross area traveling.");
			return true;
		}
		if (ActionPlanningData.PrimaryGoalAction != null)
		{
			Location actualTargetLocation = ActionPlanningData.PrimaryGoalAction.GetActualTargetLocation();
			List<short> areaList = value.Route.AreaList;
			if (areaList[areaList.Count - 1] != actualTargetLocation.AreaId)
			{
				Location validLocation = GetValidLocation();
				Location validAndNotForbiddenByBeggarSkillLocation = GetValidAndNotForbiddenByBeggarSkillLocation(validLocation);
				if (!validAndNotForbiddenByBeggarSkillLocation.IsValid())
				{
					throw new Exception($"Character {this} cannot find a valid location near {validLocation}.");
				}
				DomainManager.Character.RemoveCrossAreaTravelInfo(context, _id);
				DomainManager.Character.GroupMove(context, this, validAndNotForbiddenByBeggarSkillLocation);
				return false;
			}
		}
		NpcCrossAreaTravel(context, value);
		return true;
	}

	public bool IsCrossAreaTraveling()
	{
		CrossAreaMoveInfo value;
		if (_leaderId >= 0)
		{
			return DomainManager.Character.TryGetElement_CrossAreaMoveInfos(_leaderId, out value);
		}
		return DomainManager.Character.TryGetElement_CrossAreaMoveInfos(_id, out value);
	}

	private bool TravelToActionTargetLocation(DataContext context)
	{
		CharacterActionData primaryGoalAction = ActionPlanningData.PrimaryGoalAction;
		if (primaryGoalAction == null)
		{
			return false;
		}
		Location actualTargetLocation = primaryGoalAction.GetActualTargetLocation();
		actualTargetLocation = GetValidAndNotForbiddenByBeggarSkillLocation(actualTargetLocation);
		if (!actualTargetLocation.IsValid())
		{
			return false;
		}
		if (actualTargetLocation.Equals(_location))
		{
			return true;
		}
		if (actualTargetLocation.AreaId != _location.AreaId)
		{
			if (!DomainManager.Map.AllowCrossAreaTravel(_location.AreaId, actualTargetLocation.AreaId))
			{
				return false;
			}
			CrossAreaMoveInfo crossAreaMoveInfo = DomainManager.Map.CalcAreaTravelRoute(this, _location.AreaId, _location.BlockId, actualTargetLocation.AreaId);
			for (int i = 0; i < _npcTravelTargets.Count; i++)
			{
				NpcTravelTarget target = _npcTravelTargets[i];
				Location realTargetLocation = target.GetRealTargetLocation();
				realTargetLocation = GetValidAndNotForbiddenByBeggarSkillLocation(realTargetLocation);
				if (!realTargetLocation.IsValid() || !crossAreaMoveInfo.Route.AreaList.Contains(realTargetLocation.AreaId))
				{
					continue;
				}
				if (realTargetLocation.AreaId != _location.AreaId)
				{
					crossAreaMoveInfo.ToAreaId = realTargetLocation.AreaId;
					if (!NpcCrossAreaTravel(context, crossAreaMoveInfo))
					{
						return true;
					}
				}
				Tester.Assert(realTargetLocation.AreaId == _location.AreaId);
				DomainManager.Character.GroupMove(context, this, realTargetLocation);
				_npcTravelTargets.RemoveAt(i);
				SetNpcTravelTargets(_npcTravelTargets, context);
				return true;
			}
			if (!NpcCrossAreaTravel(context, crossAreaMoveInfo))
			{
				return true;
			}
		}
		Tester.Assert(actualTargetLocation.AreaId == _location.AreaId);
		DomainManager.Character.GroupMove(context, this, actualTargetLocation);
		return true;
	}

	private bool TravelToTargets(DataContext context)
	{
		for (int i = 0; i < _npcTravelTargets.Count; i++)
		{
			NpcTravelTarget target = _npcTravelTargets[i];
			Location realTargetLocation = target.GetRealTargetLocation();
			realTargetLocation = GetValidAndNotForbiddenByBeggarSkillLocation(realTargetLocation);
			if (!realTargetLocation.IsValid())
			{
				continue;
			}
			if (realTargetLocation.AreaId != _location.AreaId)
			{
				if (!DomainManager.Map.AllowCrossAreaTravel(_location.AreaId, realTargetLocation.AreaId))
				{
					return false;
				}
				CrossAreaMoveInfo travelInfo = DomainManager.Map.CalcAreaTravelRoute(this, _location.AreaId, _location.BlockId, realTargetLocation.AreaId);
				if (!NpcCrossAreaTravel(context, travelInfo))
				{
					return true;
				}
			}
			Tester.Assert(realTargetLocation.AreaId == _location.AreaId);
			DomainManager.Character.GroupMove(context, this, realTargetLocation);
			_npcTravelTargets.RemoveAt(i);
			SetNpcTravelTargets(_npcTravelTargets, context);
			return true;
		}
		return false;
	}

	private void TravelToRandomTarget(DataContext context)
	{
		if (!context.Random.CheckPercentProb(30))
		{
			return;
		}
		Location location = OfflineCalcRandomMovementTarget(context);
		location = GetValidAndNotForbiddenByBeggarSkillLocation(location);
		if (!location.IsValid())
		{
			return;
		}
		if (location.AreaId != _location.AreaId)
		{
			if (!DomainManager.Map.AllowCrossAreaTravel(_location.AreaId, location.AreaId))
			{
				return;
			}
			CrossAreaMoveInfo travelInfo = DomainManager.Map.CalcAreaTravelRoute(this, _location.AreaId, _location.BlockId, location.AreaId);
			if (!NpcCrossAreaTravel(context, travelInfo))
			{
				return;
			}
		}
		Tester.Assert(location.AreaId == _location.AreaId);
		DomainManager.Character.GroupMove(context, this, location);
	}

	public bool NpcCrossAreaTravel(DataContext context, CrossAreaMoveInfo travelInfo)
	{
		travelInfo.CostedDays += 30;
		int num = 0;
		int num2 = 0;
		while (num2 < travelInfo.Route.CostList.Count)
		{
			short num3 = travelInfo.Route.AreaList[num2];
			num += travelInfo.Route.CostList[num2];
			if (num3 != travelInfo.ToAreaId)
			{
				List<short> areaList = travelInfo.Route.AreaList;
				if (num3 != areaList[areaList.Count - 1])
				{
					if (num >= travelInfo.CostedDays)
					{
						break;
					}
					num2++;
					continue;
				}
			}
			short stationBlockId = DomainManager.Map.GetElement_Areas(num3).StationBlockId;
			Location location = new Location(num3, stationBlockId);
			Location validAndNotForbiddenByBeggarSkillLocation = GetValidAndNotForbiddenByBeggarSkillLocation(location);
			if (!validAndNotForbiddenByBeggarSkillLocation.IsValid())
			{
				throw new Exception($"Character {this} cannot find a valid location near {location}.");
			}
			DomainManager.Character.RemoveCrossAreaTravelInfo(context, _id);
			DomainManager.Character.GroupMove(context, this, validAndNotForbiddenByBeggarSkillLocation);
			return true;
		}
		if (_location.IsValid())
		{
			DomainManager.Character.GroupMove(context, this, Location.Invalid);
		}
		DomainManager.Character.SetCrossAreaTravelInfo(context, _id, travelInfo);
		return false;
	}

	public unsafe Location OfflineCalcRandomMovementTarget(DataContext context)
	{
		Location location = _location;
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(_organizationInfo);
		if (orgMemberConfig.CanStroll)
		{
			foreach (CharacterGoalData goal in GetGoals())
			{
				if (goal.GoalTemplateId != 236 || goal.Args.ResourceType >= 6)
				{
					continue;
				}
				sbyte resourceType = goal.Args.ResourceType;
				MapBlockData block = DomainManager.Map.GetBlock(location);
				short num = block.CurrResources.Items[resourceType];
				if (num >= block.MaxResources.Items[resourceType] / 2)
				{
					continue;
				}
				List<MapBlockData> list = ObjectPool<List<MapBlockData>>.Instance.Get();
				DomainManager.Map.GetRealNeighborBlocks(location.AreaId, location.BlockId, list, 3);
				Location result = location;
				foreach (MapBlockData item in list)
				{
					if (item.CurrResources.Items[resourceType] < item.MaxResources.Items[resourceType] / 2)
					{
						continue;
					}
					result = new Location(item.AreaId, item.BlockId);
					break;
				}
				ObjectPool<List<MapBlockData>>.Instance.Return(list);
				return result;
			}
		}
		if (_organizationInfo.SettlementId >= 0)
		{
			Settlement settlement = DomainManager.Organization.GetSettlement(_organizationInfo.SettlementId);
			Location location2 = settlement.GetLocation();
			List<short> obj = context.AdvanceMonthRelatedData.BlockIds.Occupy();
			DomainManager.Map.GetSettlementBlocksAndAffiliatedBlocks(location2.AreaId, location2.BlockId, obj);
			if (location.AreaId != location2.AreaId || !obj.Contains(location.BlockId))
			{
				context.AdvanceMonthRelatedData.BlockIds.Release(ref obj);
				return location2;
			}
			if (orgMemberConfig.CanStroll)
			{
				short random = obj.GetRandom(context.Random);
				context.AdvanceMonthRelatedData.BlockIds.Release(ref obj);
				return new Location(location2.AreaId, random);
			}
			obj.Clear();
			DomainManager.Map.GetSettlementBlocks(location2.AreaId, location2.BlockId, obj);
			short random2 = obj.GetRandom(context.Random);
			context.AdvanceMonthRelatedData.BlockIds.Release(ref obj);
			return new Location(location2.AreaId, random2);
		}
		return location;
	}

	private void OfflineAddNpcTravelTarget(NpcTravelTarget target)
	{
		for (int i = 0; i < _npcTravelTargets.Count; i++)
		{
			if (target.IsSameTargetWith(_npcTravelTargets[i]))
			{
				_npcTravelTargets[i] = target;
				return;
			}
		}
		_npcTravelTargets.Add(target);
	}

	private Location GetValidAndNotForbiddenByBeggarSkillLocation(Location location)
	{
		if (!location.IsValid())
		{
			return location;
		}
		if (!ProfessionSkillHandle.IsLocationForbiddenByBeggarSkill(location))
		{
			return location;
		}
		int maxSteps = 2;
		List<MapBlockData> list = ObjectPool<List<MapBlockData>>.Instance.Get();
		DomainManager.Map.GetRealNeighborBlocks(location.AreaId, location.BlockId, list, maxSteps);
		byte areaSize = DomainManager.Map.GetAreaSize(location.AreaId);
		ByteCoordinate centerCoordinate = ByteCoordinate.IndexToCoordinate(location.BlockId, areaSize);
		list.Sort(delegate(MapBlockData a, MapBlockData b)
		{
			byte areaSize2 = DomainManager.Map.GetAreaSize(a.AreaId);
			ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(a.BlockId, areaSize2);
			byte areaSize3 = DomainManager.Map.GetAreaSize(b.AreaId);
			ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(b.BlockId, areaSize3);
			int manhattanDistance = centerCoordinate.GetManhattanDistance(byteCoordinate);
			int manhattanDistance2 = centerCoordinate.GetManhattanDistance(byteCoordinate2);
			return manhattanDistance.CompareTo(manhattanDistance2);
		});
		Location result = Location.Invalid;
		foreach (MapBlockData item in list)
		{
			Location location2 = item.GetLocation();
			if (!location2.IsValid() || ProfessionSkillHandle.IsLocationForbiddenByBeggarSkill(location2))
			{
				continue;
			}
			result = location2;
			break;
		}
		ObjectPool<List<MapBlockData>>.Instance.Return(list);
		return result;
	}

	private unsafe void OfflineUseResourcesForHealingAndDetox(PeriAdvanceMonthUpdateStatusModification mod)
	{
		CombatResources usableCombatResources = DomainManager.Character.GetUsableCombatResources(_id);
		if (usableCombatResources.HealingCount > 0)
		{
			for (int i = 0; i < usableCombatResources.HealingCount; i++)
			{
				if (!_injuries.HasAnyInjury())
				{
					break;
				}
				int healInjuryCostHerb = CombatDomain.GetHealInjuryCostHerb(_injuries);
				if (OfflineCheckHerbLackAndAddPersonalNeed(mod, healInjuryCostHerb))
				{
					break;
				}
				_injuries = DomainManager.Combat.HealInjury(_id, this);
				ref int reference = ref _resources.Items[5];
				reference -= healInjuryCostHerb;
				mod.InjuriesChanged = true;
				mod.ResourcesChanged = true;
				mod.UsedHealingCount++;
			}
		}
		if (usableCombatResources.DetoxCount > 0)
		{
			for (int j = 0; j < usableCombatResources.DetoxCount; j++)
			{
				if (!_poisoned.IsNonZero())
				{
					break;
				}
				int healPoisonCostHerb = CombatDomain.GetHealPoisonCostHerb(_poisoned);
				if (OfflineCheckHerbLackAndAddPersonalNeed(mod, healPoisonCostHerb))
				{
					break;
				}
				_poisoned = DomainManager.Combat.HealPoison(_id, this);
				ref int reference2 = ref _resources.Items[5];
				reference2 -= healPoisonCostHerb;
				mod.PoisonedChanged = true;
				mod.ResourcesChanged = true;
				mod.UsedDetoxCount++;
			}
		}
		if (usableCombatResources.BreathingCount <= 0)
		{
			return;
		}
		for (int k = 0; k < usableCombatResources.BreathingCount; k++)
		{
			if (_disorderOfQi <= 0)
			{
				break;
			}
			int healQiDisorderCostHerb = CombatDomain.GetHealQiDisorderCostHerb(_disorderOfQi);
			if (OfflineCheckHerbLackAndAddPersonalNeed(mod, healQiDisorderCostHerb))
			{
				break;
			}
			_disorderOfQi = DomainManager.Combat.HealQiDisorder(_id, this);
			ref int reference3 = ref _resources.Items[5];
			reference3 -= healQiDisorderCostHerb;
			mod.QiDisorderChanged = true;
			mod.ResourcesChanged = true;
			mod.UsedBreathingCount++;
		}
	}

	private unsafe void OfflineUseResourcesForHealth(PeriAdvanceMonthUpdateStatusModification mod)
	{
		CombatResources usableCombatResources = DomainManager.Character.GetUsableCombatResources(_id);
		if (usableCombatResources.RecoverCount <= 0)
		{
			return;
		}
		short leftMaxHealth = GetLeftMaxHealth();
		for (int i = 0; i < usableCombatResources.RecoverCount; i++)
		{
			if (_health == leftMaxHealth)
			{
				break;
			}
			EHealthType healthType = HealthTypeHelper.CalcType(_featureIds, _health, leftMaxHealth);
			int healHealthCostHerb = CombatDomain.GetHealHealthCostHerb(healthType);
			if (OfflineCheckHerbLackAndAddPersonalNeed(mod, healHealthCostHerb))
			{
				break;
			}
			_health = DomainManager.Combat.HealHealth(_id, this);
			ref int reference = ref _resources.Items[5];
			reference -= healHealthCostHerb;
			mod.ResourcesChanged = true;
			mod.UsedRecoverCount++;
		}
	}

	private unsafe bool OfflineCheckHerbLackAndAddPersonalNeed(PeriAdvanceMonthUpdateStatusModification mod, int costHerb)
	{
		if (_resources.Items[5] >= costHerb)
		{
			return false;
		}
		OfflineAddGoal(236, (sbyte)5, costHerb);
		mod.PersonalNeedsChanged = true;
		return true;
	}

	private unsafe void OfflineUseMedicineForHealingAndDetox(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		int num = _eatingItems.GetAvailableEatingSlotsCount(currMaxEatingSlotsCount);
		PoisonInts poisonResists = GetPoisonResists();
		List<(GameData.Domains.Item.Medicine, int)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		List<(GameData.Domains.Item.Medicine, int)> list = array[0];
		List<(GameData.Domains.Item.Medicine, int)> list2 = array[1];
		list.Sort(EatingItemComparer.MedicineInjury);
		list2.Sort(EatingItemComparer.MedicineInjury);
		for (sbyte b = 0; b < 7; b++)
		{
			var (b2, b3) = _injuries.Get(b);
			if (b2 > 2 && list.Count > 0)
			{
				int num2 = SelectTopicalMedicineIndex(list, b2, ref _currMainAttributes);
				if (num2 >= 0)
				{
					(GameData.Domains.Item.Medicine, int) tuple2 = list[num2];
					GameData.Domains.Item.Medicine item = tuple2.Item1;
					int item2 = tuple2.Item2;
					MedicineItem config = Config.Medicine.Instance[item.GetTemplateId()];
					OfflineApplyTopicalMedicineInternal(context.Random, config, reduceMainAttribute: true, item.GetId());
					mod.InjuriesChanged = true;
					mod.CurrMainAttributesChanged = true;
					OfflineRemoveUsedMedicine(list, num2, -1, mod);
				}
			}
			if (b3 > 2 && list2.Count > 0)
			{
				int num3 = SelectTopicalMedicineIndex(list2, b3, ref _currMainAttributes);
				if (num3 >= 0)
				{
					(GameData.Domains.Item.Medicine, int) tuple3 = list2[num3];
					GameData.Domains.Item.Medicine item3 = tuple3.Item1;
					int item4 = tuple3.Item2;
					MedicineItem config2 = Config.Medicine.Instance[item3.GetTemplateId()];
					OfflineApplyTopicalMedicineInternal(context.Random, config2, reduceMainAttribute: true, item3.GetId());
					mod.InjuriesChanged = true;
					mod.CurrMainAttributesChanged = true;
					OfflineRemoveUsedMedicine(list2, num3, -1, mod);
				}
			}
		}
		array[3].Sort(EatingItemComparer.MedicineQiDisorder);
		int* ptr = stackalloc int[3];
		while (num > 1)
		{
			*ptr = GetHealthChangeDueToInjuries(ref _injuries) << 8;
			ptr[1] = (GetHealthChangeDueToPoisons(ref _poisoned, ref poisonResists) << 8) + 1;
			ptr[2] = (GetHealthChangeDueToDisorderOfQi(_disorderOfQi) << 8) + 2;
			CollectionUtils.Sort(ptr, 3);
			if (*ptr >> 8 >= 0 || !OfflineUseMedicineForHealingAndDetoxHelper(context, ptr, ref poisonResists, mod))
			{
				break;
			}
			num--;
		}
		OfflineCheckPersonalNeedForHealingAndDetox(mod);
	}

	private unsafe bool OfflineUseMedicineForHealingAndDetoxHelper(DataContext context, int* healthChanges, ref PoisonInts poisonResists, PeriAdvanceMonthUpdateStatusModification mod)
	{
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		List<(GameData.Domains.Item.Medicine, int)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		int* ptr = stackalloc int[6];
		for (int i = 0; i < 3; i++)
		{
			int num = healthChanges[i] & 0xFF;
			int num2 = healthChanges[i] >> 8;
			if (num2 >= 0)
			{
				break;
			}
			switch (num)
			{
			case 0:
			{
				List<(GameData.Domains.Item.Medicine, int)> list2 = array[0];
				List<(GameData.Domains.Item.Medicine, int)> list3 = array[1];
				sbyte b = sbyte.MaxValue;
				sbyte b2 = sbyte.MaxValue;
				sbyte b3 = 0;
				sbyte b4 = 0;
				for (sbyte b5 = 0; b5 < 7; b5++)
				{
					(sbyte outer, sbyte inner) tuple2 = _injuries.Get(b5);
					sbyte item3 = tuple2.outer;
					sbyte item4 = tuple2.inner;
					b3 += item3;
					b4 += item4;
					if (item3 > 0 && item3 < b2)
					{
						b2 = item3;
					}
					if (item4 > 0 && item4 < b)
					{
						b = item4;
					}
				}
				int num4 = -1;
				if (list2.Count > 0 && b2 > b && b2 <= 6)
				{
					num4 = SelectMedicineIndexForInjury(list2, b2, b3);
					if (num4 >= 0)
					{
						(GameData.Domains.Item.Medicine, int) tuple3 = list2[num4];
						GameData.Domains.Item.Medicine item5 = tuple3.Item1;
						int item6 = tuple3.Item2;
						MedicineItem cfg = Config.Medicine.Instance[item5.GetTemplateId()];
						MedicineEatingInstantEffect config = new MedicineEatingInstantEffect(cfg);
						CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: false, ref config, item5.GetId());
						sbyte availableEatingSlot2 = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
						OfflineRemoveUsedMedicine(list2, num4, availableEatingSlot2, mod);
						mod.InjuriesChanged = true;
						return true;
					}
				}
				if (list3.Count > 0 && b <= 6)
				{
					num4 = SelectMedicineIndexForInjury(list3, b, b4);
					if (num4 >= 0)
					{
						(GameData.Domains.Item.Medicine, int) tuple4 = list3[num4];
						GameData.Domains.Item.Medicine item7 = tuple4.Item1;
						int item8 = tuple4.Item2;
						MedicineItem cfg2 = Config.Medicine.Instance[item7.GetTemplateId()];
						MedicineEatingInstantEffect config2 = new MedicineEatingInstantEffect(cfg2);
						CalcMedicineEffect_RecoverInjury(ref _injuries, context.Random, inner: true, ref config2, item7.GetId());
						sbyte availableEatingSlot3 = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
						OfflineRemoveUsedMedicine(list3, num4, availableEatingSlot3, mod);
						mod.InjuriesChanged = true;
						return true;
					}
				}
				break;
			}
			case 1:
			{
				List<(GameData.Domains.Item.Medicine, int)> list4 = array[4];
				if (list4.Count <= 0)
				{
					break;
				}
				list4.Sort(CompareDetoxPoisonMedicines);
				for (sbyte b6 = 0; b6 < 6; b6++)
				{
					int num5 = ((poisonResists.Items[b6] < 1000) ? PoisonsAndLevels.CalcPoisonedLevel(_poisoned.Items[b6]) : 0);
					ptr[b6] = (num5 << 8) + b6;
				}
				CollectionUtils.Sort(ptr, 6);
				for (sbyte b7 = 5; b7 >= 0; b7--)
				{
					sbyte b8 = (sbyte)(ptr[b7] & 0xFF);
					sbyte b9 = (sbyte)(ptr[b7] >> 8);
					if (b9 <= 0)
					{
						break;
					}
					int num6 = SelectMedicineIndexForDetoxPoison(list4, b8, b9, _poisoned.Items[b8]);
					if (num6 >= 0)
					{
						(GameData.Domains.Item.Medicine, int) tuple5 = list4[num6];
						MedicineItem medicineItem = Config.Medicine.Instance[tuple5.Item1.GetTemplateId()];
						int num7 = -CalcMedicineEffectDelta(_poisoned.Items[b8], medicineItem.EffectValue, medicineItem.EffectIsPercentage, tuple5.Item1.GetId());
						_poisoned.Items[b8] = Math.Max(_poisoned.Items[b8] + num7, 0);
						sbyte availableEatingSlot4 = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
						OfflineRemoveUsedMedicine(list4, num6, availableEatingSlot4, mod);
						mod.PoisonedChanged = true;
						return true;
					}
				}
				break;
			}
			case 2:
			{
				List<(GameData.Domains.Item.Medicine, int)> list = array[3];
				int num3 = SelectMedicineIndexForQiDisorder(list, _disorderOfQi);
				if (num3 >= 0)
				{
					(GameData.Domains.Item.Medicine, int) tuple = list[num3];
					GameData.Domains.Item.Medicine item = tuple.Item1;
					int item2 = tuple.Item2;
					short effectValue = item.GetEffectValue();
					_disorderOfQi = (short)Math.Clamp(_disorderOfQi + effectValue, DisorderLevelOfQi.MinValue, DisorderLevelOfQi.MaxValue);
					sbyte availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
					OfflineRemoveUsedMedicine(list, num3, availableEatingSlot, mod);
					mod.QiDisorderChanged = true;
					return true;
				}
				break;
			}
			}
		}
		return false;
	}

	public unsafe int CompareDetoxPoisonMedicines((GameData.Domains.Item.Medicine item, int amount) a, (GameData.Domains.Item.Medicine item, int amount) b)
	{
		short effectValue = a.item.GetEffectValue();
		short effectValue2 = b.item.GetEffectValue();
		sbyte b2 = a.item.GetEffectSubType().PoisonType();
		sbyte b3 = b.item.GetEffectSubType().PoisonType();
		int fullRangeValue = ((b2 >= 0) ? _poisoned.Items[b2] : 0);
		int value = ((b2 < 0) ? int.MinValue : CalcMedicineEffectDelta(fullRangeValue, effectValue, a.item.GetEffectSubType().IsPercentage(), a.item.GetId()));
		int fullRangeValue2 = ((b3 < 0) ? (-1) : _poisoned.Items[b3]);
		return ((b2 < 0) ? int.MinValue : CalcMedicineEffectDelta(fullRangeValue2, effectValue2, b.item.GetEffectSubType().IsPercentage(), b.item.GetId())).CompareTo(value);
	}

	private unsafe void OfflineCheckPersonalNeedForHealingAndDetox(PeriAdvanceMonthUpdateStatusModification mod)
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		for (sbyte b = 0; b < 7; b++)
		{
			(sbyte outer, sbyte inner) tuple = _injuries.Get(b);
			sbyte item = tuple.outer;
			sbyte item2 = tuple.inner;
			num += item;
			num2 += item2;
			if (item > 2)
			{
				flag = true;
			}
			if (item2 > 2)
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			OfflineAddGoal(228, (sbyte)0, num);
			mod.PersonalNeedsChanged = true;
		}
		if (flag2)
		{
			OfflineAddGoal(228, (sbyte)1, num2);
			mod.PersonalNeedsChanged = true;
		}
		for (sbyte b2 = 0; b2 < 6; b2++)
		{
			int num3 = _poisoned.Items[b2];
			sbyte b3 = PoisonsAndLevels.CalcPoisonedLevel(num3);
			if (b3 > 0)
			{
				OfflineAddGoal(229, b2, num3);
				mod.PersonalNeedsChanged = true;
			}
		}
		if (GetHealthChangeDueToDisorderOfQi(_disorderOfQi) < 0)
		{
			OfflineAddGoal(230, (int)_disorderOfQi);
			mod.PersonalNeedsChanged = true;
		}
	}

	private void OfflineUseMedicineForHealth(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		short leftMaxHealth = GetLeftMaxHealth();
		if (_health >= leftMaxHealth / 2)
		{
			return;
		}
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		sbyte availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
		List<(GameData.Domains.Item.Medicine, int)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		List<(GameData.Domains.Item.Medicine, int)> list = array[2];
		if (availableEatingSlot >= 0 && list.Count > 0)
		{
			list.Sort(EatingItemComparer.MedicineEffect);
			while (availableEatingSlot >= 0 && _health < leftMaxHealth)
			{
				int num = SelectMedicineIndexForHealth(list, _health, leftMaxHealth);
				if (num < 0)
				{
					break;
				}
				short effectValue = list[num].Item1.GetEffectValue();
				_health = (short)Math.Min(_health + effectValue, leftMaxHealth);
				OfflineRemoveUsedMedicine(list, num, availableEatingSlot, mod);
				availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
			}
		}
		if (_health < leftMaxHealth)
		{
			OfflineAddGoal(227, leftMaxHealth - _health);
			mod.PersonalNeedsChanged = true;
		}
	}

	private unsafe void OfflineUseMedicineForWug(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		sbyte availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
		List<(GameData.Domains.Item.Medicine, int)>[] array = context.AdvanceMonthRelatedData.CategorizedMedicines.Get();
		List<(GameData.Domains.Item.Medicine, int)> list = array[5];
		List<(GameData.Domains.Item.Medicine, int)> list2 = array[6];
		if (availableEatingSlot >= 0 && (list.Count > 0 || list2.Count > 0))
		{
			list.Sort(EatingItemComparer.MedicineGrade);
			list2.Sort(EatingItemComparer.MedicineGrade);
			for (sbyte b = 0; b < 9; b++)
			{
				ItemKey itemKey = (ItemKey)_eatingItems.ItemKeys[b];
				if (EatingItems.IsWug(itemKey) && !itemKey.IsValid())
				{
					MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
					bool flag = EatingItems.IsWug(_eatingItems.Get(b)) && !_eatingItems.Get(b).IsValid();
					while (availableEatingSlot >= 0 && flag)
					{
						int num = SelectMedicineIndexForWug(list, medicineItem.WugType, _eatingItems.Durations[b]);
						if (num >= 0)
						{
							short deltaWugDuration = GameData.Domains.Item.Medicine.GetDeltaWugDuration(list[num].Item1.GetGrade());
							_eatingItems.ChangeDuration(context, b, deltaWugDuration, ref mod.RemovedWugs);
							OfflineRemoveUsedMedicine(list, num, availableEatingSlot, mod);
							availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
							continue;
						}
						num = SelectPoisonIndexForWug(list2, medicineItem.WugType, _eatingItems.Durations[b]);
						if (num >= 0)
						{
							MedicineItem medicineItem2 = Config.Medicine.Instance[list2[num].Item1.GetTemplateId()];
							short deltaWugDuration2 = GameData.Domains.Item.Medicine.GetDeltaWugDuration(medicineItem2.Grade);
							_eatingItems.ChangeDuration(context, b, deltaWugDuration2, ref mod.RemovedWugs);
							sbyte poisonType = medicineItem2.PoisonType;
							sbyte b2 = (sbyte)medicineItem2.EffectThresholdValue;
							if (!HasPoisonImmunity(poisonType))
							{
								int max = 25000;
								int num2 = _poisoned.Items[poisonType];
								_poisoned.Items[poisonType] = Math.Clamp(num2 + medicineItem2.EffectValue, 0, max);
								mod.PoisonedChanged = true;
							}
							OfflineRemoveUsedMedicine(list2, num, availableEatingSlot, mod);
							availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
							continue;
						}
						break;
					}
				}
			}
		}
		for (sbyte b3 = 0; b3 < 9; b3++)
		{
			ItemKey itemKey2 = (ItemKey)_eatingItems.ItemKeys[b3];
			if (EatingItems.IsWug(itemKey2) && !itemKey2.IsValid())
			{
				MedicineItem medicineItem3 = Config.Medicine.Instance[itemKey2.TemplateId];
				if (EatingItems.IsWug(_eatingItems.Get(b3)) && !_eatingItems.Get(b3).IsValid())
				{
					OfflineAddGoal(231, medicineItem3.WugType);
					mod.PersonalNeedsChanged = true;
				}
			}
		}
	}

	private void OfflineUseItemForNeili(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		int maxNeili = GetMaxNeili();
		if (_currNeili >= maxNeili)
		{
			return;
		}
		List<(GameData.Domains.Item.Misc, int)> list = context.AdvanceMonthRelatedData.ItemsForNeili.Get();
		if (list.Count > 0)
		{
			list.Sort(EatingItemComparer.MiscNeili);
			while (_currNeili < maxNeili)
			{
				int num = SelectItemIndexForNeili(list, _currNeili, maxNeili);
				if (num < 0)
				{
					break;
				}
				(GameData.Domains.Item.Misc, int) tuple = list[num];
				GameData.Domains.Item.Misc item = tuple.Item1;
				int item2 = tuple.Item2;
				short neili = item.GetNeili();
				_currNeili = (short)Math.Min(_currNeili + neili, maxNeili);
				mod.CurrNeiliChanged = true;
				if (item2 > 1)
				{
					list[num] = (item, item2 - 1);
				}
				else
				{
					list.RemoveAt(num);
				}
				ItemKey itemKey = item.GetItemKey();
				_inventory.OfflineRemove(itemKey, 1);
				mod.InventoryChanged = true;
			}
		}
		if (_currNeili < maxNeili)
		{
			OfflineAddGoal(233, maxNeili - _currNeili);
			mod.PersonalNeedsChanged = true;
		}
	}

	private unsafe void OfflineUseFoodForMainAttributes(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		MainAttributes maxMainAttributes = GetMaxMainAttributes();
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		sbyte availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
		List<(GameData.Domains.Item.Food, int)>[] array = context.AdvanceMonthRelatedData.FoodsForMainAttributes.Get();
		for (sbyte b = 0; b < 6; b++)
		{
			short num = maxMainAttributes.Items[b];
			if (_currMainAttributes.Items[b] * 2 < num)
			{
				List<(GameData.Domains.Item.Food, int)> list = array[b];
				if (availableEatingSlot >= 0 && list.Count > 0)
				{
					sbyte behaviorType = GetBehaviorType();
					sbyte b2 = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
					bool flag = IsForbiddenToEatMeat();
					short aiActionRateAdjust = DomainManager.Character.GetAiActionRateAdjust(_id, 6, -1);
					bool allowMeat = !flag || context.Random.CheckPercentProb(b2 + aiActionRateAdjust);
					list.Sort(EatingItemComparer.FoodMainAttributes[b]);
					while (availableEatingSlot >= 0 && _currMainAttributes.Items[b] < num)
					{
						int num2 = SelectFoodIndexForMainAttributes(list, b, _currMainAttributes.Items[b], num, allowMeat);
						if (num2 < 0)
						{
							break;
						}
						FoodItem foodItem = Config.Food.Instance[list[num2].Item1.GetTemplateId()];
						short num3 = foodItem.MainAttributesRegen.Items[b];
						_currMainAttributes.Items[b] = (short)Math.Min(_currMainAttributes.Items[b] + num3, num);
						mod.CurrMainAttributesChanged = true;
						if (flag && foodItem.ItemSubType == 701)
						{
							ItemKey itemKey = list[num2].Item1.GetItemKey();
							if (mod.ConsumedForbiddenFoodsOrWines == null)
							{
								mod.ConsumedForbiddenFoodsOrWines = new List<ItemKey>();
							}
							if (!mod.ConsumedForbiddenFoodsOrWines.Contains(itemKey))
							{
								mod.ConsumedForbiddenFoodsOrWines.Add(itemKey);
							}
							sbyte b3 = AiHelper.UpdateStatusConstants.EatForbiddenFoodHappinessChange[behaviorType];
							_happiness = (sbyte)Math.Clamp(_happiness + b3, -119, 119);
							mod.HappinessChanged = true;
						}
						OfflineRemoveUsedFood(list, num2, availableEatingSlot, mod);
						availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
					}
				}
				if (_currMainAttributes.Items[b] < maxMainAttributes.Items[b])
				{
					OfflineAddGoal(234, b, maxMainAttributes.Items[b] - _currMainAttributes.Items[b]);
					mod.PersonalNeedsChanged = true;
				}
			}
		}
	}

	private void OfflineUpdateHappiness(PeriAdvanceMonthUpdateStatusModification mod)
	{
		int num = DomainManager.SpecialEffect.ModifyValue(_id, 269, 0);
		if (num != 0)
		{
			sbyte happiness = _happiness;
			_happiness = (sbyte)Math.Clamp(_happiness + num, -119, 119);
			if (happiness != _happiness)
			{
				mod.HappinessChanged = true;
			}
		}
	}

	private void OfflineUseTeaWineForHappiness(DataContext context, PeriAdvanceMonthUpdateStatusModification mod)
	{
		sbyte item = HappinessType.Ranges[3].min;
		if (_happiness >= item)
		{
			return;
		}
		sbyte currMaxEatingSlotsCount = GetCurrMaxEatingSlotsCount();
		sbyte availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
		List<(GameData.Domains.Item.TeaWine, int)> list = context.AdvanceMonthRelatedData.TeaWinesForHappiness.Get();
		if (availableEatingSlot >= 0 && list.Count > 0)
		{
			sbyte behaviorType = GetBehaviorType();
			short aiActionRateAdjust = DomainManager.Character.GetAiActionRateAdjust(_id, 6, -1);
			sbyte b = AiHelper.UpdateStatusConstants.EatForbiddenFoodChance[behaviorType];
			bool flag = IsForbiddenToDrinkingWines();
			bool allowWines = !flag || context.Random.CheckPercentProb(b + aiActionRateAdjust);
			list.Sort(EatingItemComparer.TeaWineHappiness);
			while (availableEatingSlot >= 0 && _happiness < item)
			{
				int num = SelectTeaWineForHappiness(list, _happiness, item, allowWines);
				if (num < 0)
				{
					break;
				}
				TeaWineItem teaWineItem = Config.TeaWine.Instance[list[num].Item1.GetTemplateId()];
				_happiness = (sbyte)Math.Clamp(_happiness + teaWineItem.EatHappinessChange, -119, 119);
				mod.HappinessChanged = true;
				if (flag && teaWineItem.ItemSubType == 901)
				{
					ItemKey itemKey = list[num].Item1.GetItemKey();
					if (mod.ConsumedForbiddenFoodsOrWines == null)
					{
						mod.ConsumedForbiddenFoodsOrWines = new List<ItemKey>();
					}
					if (!mod.ConsumedForbiddenFoodsOrWines.Contains(itemKey))
					{
						mod.ConsumedForbiddenFoodsOrWines.Add(itemKey);
					}
					sbyte b2 = AiHelper.UpdateStatusConstants.EatForbiddenFoodHappinessChange[behaviorType];
					_happiness = (sbyte)Math.Clamp(_happiness + b2, -119, 119);
				}
				OfflineRemoveUsedTeaWine(list, num, availableEatingSlot, mod);
				availableEatingSlot = _eatingItems.GetAvailableEatingSlot(currMaxEatingSlotsCount);
			}
		}
		if (_happiness < item)
		{
			OfflineAddGoal(232, item - _happiness);
			mod.PersonalNeedsChanged = true;
		}
	}

	private void OfflineRemoveUsedMedicine(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, int selectedIndex, sbyte eatingSlot, PeriAdvanceMonthUpdateStatusModification mod)
	{
		var (medicine, num) = medicines[selectedIndex];
		if (num > 1)
		{
			medicines[selectedIndex] = (medicine, num - 1);
		}
		else
		{
			medicines.RemoveAt(selectedIndex);
		}
		ItemKey itemKey = medicine.GetItemKey();
		_inventory.OfflineRemove(itemKey, 1);
		mod.InventoryChanged = true;
		if (eatingSlot >= 0)
		{
			_eatingItems.Set(eatingSlot, itemKey, medicine.GetDuration());
			mod.EatingItemsChanged = true;
		}
	}

	private void OfflineRemoveUsedTeaWine(List<(GameData.Domains.Item.TeaWine item, int amount)> items, int selectedIndex, sbyte eatingSlot, PeriAdvanceMonthUpdateStatusModification mod)
	{
		var (teaWine, num) = items[selectedIndex];
		if (num > 1)
		{
			items[selectedIndex] = (teaWine, num - 1);
		}
		else
		{
			items.RemoveAt(selectedIndex);
		}
		ItemKey itemKey = teaWine.GetItemKey();
		_inventory.OfflineRemove(itemKey, 1);
		mod.InventoryChanged = true;
		short duration = Config.TeaWine.Instance[itemKey.TemplateId].Duration;
		_eatingItems.Set(eatingSlot, itemKey, duration);
		mod.EatingItemsChanged = true;
	}

	private void OfflineRemoveUsedFood(List<(GameData.Domains.Item.Food item, int amount)> items, int selectedIndex, sbyte eatingSlot, PeriAdvanceMonthUpdateStatusModification mod)
	{
		var (food, num) = items[selectedIndex];
		if (num > 1)
		{
			items[selectedIndex] = (food, num - 1);
		}
		else
		{
			items.RemoveAt(selectedIndex);
		}
		ItemKey itemKey = food.GetItemKey();
		_inventory.OfflineRemove(itemKey, 1);
		mod.InventoryChanged = true;
		short duration = Config.Food.Instance[itemKey.TemplateId].Duration;
		_eatingItems.Set(eatingSlot, itemKey, duration);
		mod.EatingItemsChanged = true;
	}

	public unsafe int SelectTopicalMedicineIndex(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, sbyte level, ref MainAttributes mainAttributes, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				continue;
			}
			sbyte requiredMainAttributeType = tuple.Item1.GetRequiredMainAttributeType();
			sbyte requiredMainAttributeValue = tuple.Item1.GetRequiredMainAttributeValue();
			if (mainAttributes.Items[requiredMainAttributeType] >= requiredMainAttributeValue)
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				int num = tuple.Item1.GetEffectValue() * tuple.Item1.GetInjuryRecoveryTimes() * tuple.Item1.GetDuration();
				if (num >= level)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectMedicineIndexForInjury(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, sbyte minLevel, sbyte injuryTotalLevel, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (!TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				int num = tuple.Item1.GetEffectValue() * tuple.Item1.GetInjuryRecoveryTimes() * tuple.Item1.GetDuration();
				if (num >= injuryTotalLevel)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectMedicineIndexForDetoxPoison(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, sbyte poisonType, sbyte level, int poisonedVal, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (tuple.Item1.GetEffectSubType().DetoxPoisonType() != poisonType)
			{
				continue;
			}
			MedicineItem medicineItem = Config.Medicine.Instance[tuple.Item1.GetTemplateId()];
			sbyte b = (sbyte)medicineItem.EffectThresholdValue;
			if (level <= b && !TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				int num = CalcMedicineEffectDelta(poisonedVal, medicineItem.EffectValue, medicineItem.EffectIsPercentage, tuple.Item1.GetId());
				if (num + poisonedVal <= 0)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectMedicineIndexForWug(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, sbyte wugType, short remainingDuration, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (EMedicineEffectSubTypeExtension.DetoxWugType(tuple.Item1.GetEffectType(), tuple.Item1.GetSideEffectValue()) == wugType && !TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				short deltaWugDuration = GameData.Domains.Item.Medicine.GetDeltaWugDuration(tuple.Item1.GetGrade());
				if (remainingDuration + deltaWugDuration <= 0)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public static int SelectPoisonIndexForWug(List<(GameData.Domains.Item.Medicine item, int amount)> poisons, sbyte wugType, short remainingDuration, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < poisons.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = poisons[i];
			if (EMedicineEffectSubTypeExtension.DetoxWugType(tuple.Item1.GetEffectType(), tuple.Item1.GetSideEffectValue()) == wugType)
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				short deltaWugDuration = GameData.Domains.Item.Medicine.GetDeltaWugDuration(tuple.Item1.GetGrade());
				if (remainingDuration + deltaWugDuration <= 0)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectMedicineIndexForQiDisorder(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, short disorderOfQi, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (!TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				int num = CalcMedicineEffectDelta(disorderOfQi, tuple.Item1.GetEffectValue(), tuple.Item1.GetEffectSubType().IsPercentage(), tuple.Item1.GetId());
				if (disorderOfQi + num <= DisorderLevelOfQi.MinValue)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectMedicineIndexForHealth(List<(GameData.Domains.Item.Medicine item, int amount)> medicines, short health, short leftMaxHealth, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < medicines.Count; i++)
		{
			(GameData.Domains.Item.Medicine, int) tuple = medicines[i];
			if (!TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				int num = CalcMedicineEffectDelta(leftMaxHealth - health, tuple.Item1.GetEffectValue(), tuple.Item1.GetEffectSubType().IsPercentage(), tuple.Item1.GetId());
				if (health + num >= leftMaxHealth)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectItemIndexForNeili(List<(GameData.Domains.Item.Misc item, int amount)> items, int currNeili, int maxNeili, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < items.Count; i++)
		{
			(GameData.Domains.Item.Misc, int) tuple = items[i];
			if (!TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				if (currNeili + tuple.Item1.GetNeili() >= maxNeili)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public unsafe int SelectFoodIndexForMainAttributes(List<(GameData.Domains.Item.Food item, int amount)> foods, sbyte attrType, short currAttr, short maxAttr, bool allowMeat, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < foods.Count; i++)
		{
			(GameData.Domains.Item.Food, int) tuple = foods[i];
			FoodItem foodItem = Config.Food.Instance[tuple.Item1.GetTemplateId()];
			if ((allowMeat || foodItem.ItemSubType != 701) && !TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				if (currAttr + foodItem.MainAttributesRegen.Items[attrType] >= maxAttr)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	public int SelectTeaWineForHappiness(List<(GameData.Domains.Item.TeaWine item, int amount)> teaWines, int currHappiness, int targetHappiness, bool allowWines, List<ItemKey> selections = null)
	{
		bool flag = selections != null;
		if (flag)
		{
			selections.Clear();
		}
		int result = -1;
		for (int i = 0; i < teaWines.Count; i++)
		{
			(GameData.Domains.Item.TeaWine, int) tuple = teaWines[i];
			TeaWineItem teaWineItem = Config.TeaWine.Instance[tuple.Item1.GetTemplateId()];
			if ((allowWines || teaWineItem.ItemSubType != 901) && !TryDetectAttachedPoisons(tuple.Item1.GetItemKey()))
			{
				if (flag)
				{
					selections.Add(tuple.Item1.GetItemKey());
				}
				if (currHappiness + tuple.Item1.GetHappinessChange() >= targetHappiness)
				{
					return i;
				}
				result = i;
			}
		}
		return result;
	}

	private bool TripleStartRelationChance(short aiRelationsTemplateId)
	{
		Location tripleAdoreLocation = DomainManager.Character.TripleAdoreLocation;
		Location tripleHateLocation = DomainManager.Character.TripleHateLocation;
		if (aiRelationsTemplateId == 2 && tripleAdoreLocation.IsValid() && tripleAdoreLocation.AreaId == _location.AreaId)
		{
			byte areaSize = DomainManager.Map.GetAreaSize(_location.AreaId);
			ByteCoordinate byteCoordinate = ByteCoordinate.IndexToCoordinate(tripleAdoreLocation.BlockId, areaSize);
			ByteCoordinate byteCoordinate2 = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize);
			return byteCoordinate.GetManhattanDistance(byteCoordinate2) <= 2;
		}
		if (aiRelationsTemplateId == 0 && tripleHateLocation.IsValid() && tripleHateLocation.AreaId == _location.AreaId)
		{
			byte areaSize2 = DomainManager.Map.GetAreaSize(_location.AreaId);
			ByteCoordinate byteCoordinate3 = ByteCoordinate.IndexToCoordinate(tripleHateLocation.BlockId, areaSize2);
			ByteCoordinate byteCoordinate4 = ByteCoordinate.IndexToCoordinate(_location.BlockId, areaSize2);
			return byteCoordinate3.GetManhattanDistance(byteCoordinate4) <= 2;
		}
		return false;
	}

	private Character GetStartOrEndRelationTarget(IRandomSource random, short aiRelationsTemplateId, List<int> selectableChars, ref Personalities selfPersonalities)
	{
		if (selectableChars.Count == 0)
		{
			return null;
		}
		int multiplier = ((!TripleStartRelationChance(aiRelationsTemplateId)) ? 1 : 3);
		AiRelationsItem aiRelationConfig = AiHelper.Relation.GetAiRelationConfig(aiRelationsTemplateId);
		if (!AiHelper.Relation.CheckChangeRelationTypeChance(random, ref selfPersonalities, aiRelationConfig.PersonalityType, multiplier))
		{
			return null;
		}
		int random2 = selectableChars.GetRandom(random);
		Character element_Objects = DomainManager.Character.GetElement_Objects(random2);
		RelatedCharacter relation = DomainManager.Character.GetRelation(_id, random2);
		sbyte sectFavorability = DomainManager.Organization.GetSectFavorability(_organizationInfo.OrgTemplateId, element_Objects.GetOrganizationInfo().OrgTemplateId);
		int startOrEndRelationChance = AiHelper.Relation.GetStartOrEndRelationChance(aiRelationConfig, this, element_Objects, relation.RelationType, sectFavorability, multiplier);
		return random.CheckProb(startOrEndRelationChance, 10000) ? element_Objects : null;
	}

	private Character GetStartAdoptiveParentRelationTarget(IRandomSource random, short aiRelationsTemplateId, List<int> selectableChars, ref Personalities selfPersonalities)
	{
		if (selectableChars.Count == 0)
		{
			return null;
		}
		AiRelationsItem aiRelationConfig = AiHelper.Relation.GetAiRelationConfig(aiRelationsTemplateId);
		if (!AiHelper.Relation.CheckChangeRelationTypeChance(random, ref selfPersonalities, aiRelationConfig.PersonalityType))
		{
			return null;
		}
		int random2 = selectableChars.GetRandom(random);
		Character element_Objects = DomainManager.Character.GetElement_Objects(random2);
		RelatedCharacter relation = DomainManager.Character.GetRelation(random2, _id);
		int num = element_Objects.GetCurrAge() - _currAge;
		num += (element_Objects.GetInteractionGrade(this) - GetInteractionGrade(element_Objects)) * 3;
		num += (FavorabilityType.GetFavorabilityType(relation.Favorability) - 4) * 5;
		return random.CheckPercentProb(num) ? element_Objects : null;
	}

	private Character GetStartAdoptiveChildRelationTarget(IRandomSource random, short aiRelationsTemplateId, List<int> selectableChars, ref Personalities selfPersonalities)
	{
		if (selectableChars.Count == 0)
		{
			return null;
		}
		AiRelationsItem aiRelationConfig = AiHelper.Relation.GetAiRelationConfig(aiRelationsTemplateId);
		if (!AiHelper.Relation.CheckChangeRelationTypeChance(random, ref selfPersonalities, aiRelationConfig.PersonalityType))
		{
			return null;
		}
		int random2 = selectableChars.GetRandom(random);
		Character element_Objects = DomainManager.Character.GetElement_Objects(random2);
		RelatedCharacter relation = DomainManager.Character.GetRelation(random2, _id);
		int num = _currAge - element_Objects.GetCurrAge();
		num += (GetInteractionGrade(element_Objects) - element_Objects.GetInteractionGrade(this)) * 3;
		num += (FavorabilityType.GetFavorabilityType(relation.Favorability) - 4) * 5;
		return random.CheckPercentProb(num) ? element_Objects : null;
	}

	public void PeriAdvanceMonth_RelationsUpdate(DataContext context, HashSet<int> charSet)
	{
		if (GetAgeGroup() == 0 || DomainManager.LegendaryBook.IsCharacterActingCrazy(this))
		{
			return;
		}
		PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification = new PeriAdvanceMonthRelationsUpdateModification(this);
		bool flag = false;
		List<Character> list = new List<Character>();
		PotentialRelatedCharacters obj = context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Occupy();
		PotentialRelatedCharacters obj2 = context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Occupy();
		DomainManager.Character.GetPotentialRelatedCharactersInSet(obj, obj2, list, this, charSet);
		if (list.Count != 0)
		{
			periAdvanceMonthRelationsUpdateModification.NewlyMetCharacters = list;
			flag = true;
		}
		Personalities selfPersonalities = GetPersonalities();
		IRandomSource random = context.Random;
		Character startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 0, obj.Enemies, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			sbyte behaviorType = startOrEndRelationTarget.GetBehaviorType();
			bool item = random.CheckPercentProb(AiHelper.RelationsRelatedConstants.SeverEnemyNotMutuallyChance[behaviorType]);
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 32768, item));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 1, obj2.Enemies, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			sbyte behaviorType2 = startOrEndRelationTarget.GetBehaviorType();
			bool item2 = random.CheckPercentProb(AiHelper.RelationsRelatedConstants.SeverEnemyNotMutuallyChance[behaviorType2]);
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.RemovedRegularRelations.Add((startOrEndRelationTarget, 32768, item2));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 2, obj.Adored, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			RelatedCharacter relation = DomainManager.Character.GetRelation(_id, startOrEndRelationTarget.GetId());
			RelatedCharacter relation2 = DomainManager.Character.GetRelation(startOrEndRelationTarget.GetId(), _id);
			int startRelationSuccessRate_Adored = AiHelper.Relation.GetStartRelationSuccessRate_Adored(this, startOrEndRelationTarget, relation, relation2);
			if (random.CheckProb(startRelationSuccessRate_Adored, 100))
			{
				flag = true;
				int startRelationSuccessRate_Adored2 = AiHelper.Relation.GetStartRelationSuccessRate_Adored(startOrEndRelationTarget, this, relation, relation2);
				PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
				if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
				{
					periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
				}
				periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 16384, random.CheckPercentProb(startRelationSuccessRate_Adored2)));
			}
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 3, obj.BoyAndGirlFriends, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			RelatedCharacter relation3 = DomainManager.Character.GetRelation(_id, startOrEndRelationTarget.GetId());
			RelatedCharacter relation4 = DomainManager.Character.GetRelation(startOrEndRelationTarget.GetId(), _id);
			int startRelationSuccessRate_BoyOrGirlFriend = AiHelper.Relation.GetStartRelationSuccessRate_BoyOrGirlFriend(this, startOrEndRelationTarget, relation3, relation4);
			periAdvanceMonthRelationsUpdateModification.NewBoyOrGirlFriend = (startOrEndRelationTarget, random.CheckPercentProb(startRelationSuccessRate_BoyOrGirlFriend));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 4, obj2.BoyAndGirlFriends, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			sbyte behaviorType3 = startOrEndRelationTarget.GetBehaviorType();
			bool item3 = !random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BreakupMutuallyChance[behaviorType3]);
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.RemovedRegularRelations.Add((startOrEndRelationTarget, 16384, item3));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 5, obj.HusbandsAndWives, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			RelatedCharacter relation5 = DomainManager.Character.GetRelation(_id, startOrEndRelationTarget.GetId());
			RelatedCharacter relation6 = DomainManager.Character.GetRelation(startOrEndRelationTarget.GetId(), _id);
			int startRelationSuccessRate_HusbandOrWife = AiHelper.Relation.GetStartRelationSuccessRate_HusbandOrWife(this, startOrEndRelationTarget, relation5, relation6);
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 1024, random.CheckProb(startRelationSuccessRate_HusbandOrWife, 100)));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 12, obj2.HusbandsAndWives, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.RemovedRegularRelations.Add((startOrEndRelationTarget, 1024, false));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 6, obj.Friends, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 8192, true));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 7, obj2.Friends, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.RemovedRegularRelations.Add((startOrEndRelationTarget, 8192, false));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 8, obj.SwornBrothersAndSisters, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 512, true));
		}
		startOrEndRelationTarget = GetStartOrEndRelationTarget(random, 9, obj2.SwornBrothersAndSisters, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.RemovedRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.RemovedRegularRelations.Add((startOrEndRelationTarget, 512, false));
		}
		startOrEndRelationTarget = GetStartAdoptiveParentRelationTarget(random, 10, obj.AdoptiveParents, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 64, true));
		}
		startOrEndRelationTarget = GetStartAdoptiveChildRelationTarget(random, 11, obj.AdoptiveChildren, ref selfPersonalities);
		if (startOrEndRelationTarget != null)
		{
			flag = true;
			PeriAdvanceMonthRelationsUpdateModification periAdvanceMonthRelationsUpdateModification2 = periAdvanceMonthRelationsUpdateModification;
			if (periAdvanceMonthRelationsUpdateModification2.NewRegularRelations == null)
			{
				periAdvanceMonthRelationsUpdateModification2.NewRegularRelations = new List<(Character, ushort, bool)>();
			}
			periAdvanceMonthRelationsUpdateModification.NewRegularRelations.Add((startOrEndRelationTarget, 128, true));
		}
		if (flag)
		{
			ParallelModificationsRecorder parallelModificationsRecorder = context.ParallelModificationsRecorder;
			parallelModificationsRecorder.RecordType(ParallelModificationType.PeriAdvanceMonthRelationsUpdate);
			parallelModificationsRecorder.RecordParameterClass(periAdvanceMonthRelationsUpdateModification);
		}
		context.AdvanceMonthRelatedData.CurrBlockCanStartRelationChars.Release(ref obj);
		context.AdvanceMonthRelatedData.CurrBlockCanEndRelationChars.Release(ref obj2);
	}

	public static void ComplementPeriAdvanceMonth_RelationsUpdate(DataContext context, PeriAdvanceMonthRelationsUpdateModification mod)
	{
		Character character = mod.Character;
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		int id = character.GetId();
		sbyte behaviorType = character.GetBehaviorType();
		bool selfIsTaiwuPeople = DomainManager.Character.IsTaiwuPeople(id);
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		Location location = DomainManager.Taiwu.GetTaiwu().GetLocation();
		sbyte gender = DomainManager.Taiwu.GetTaiwu().GetGender();
		if (mod.NewlyMetCharacters != null)
		{
			foreach (Character newlyMetCharacter in mod.NewlyMetCharacters)
			{
				DomainManager.Character.TryCreateGeneralRelation(context, character, newlyMetCharacter);
			}
		}
		if (mod.NewRegularRelations != null)
		{
			foreach (var newRegularRelation in mod.NewRegularRelations)
			{
				Character item = newRegularRelation.targetChar;
				ushort item2 = newRegularRelation.relationType;
				bool item3 = newRegularRelation.succeed;
				bool flag = DomainManager.Character.IsTaiwuPeople(item._id);
				switch (item2)
				{
				case 64:
					if (item._id == taiwuCharId)
					{
						if (gender == 0)
						{
							monthlyEventCollection.AddGetAdoptedByMother(id, location, taiwuCharId);
						}
						else
						{
							monthlyEventCollection.AddGetAdoptedByFather(id, location, taiwuCharId);
						}
					}
					else
					{
						ApplyAddRelation_AdoptiveParent(context, character, item, behaviorType, selfIsTaiwuPeople, flag);
					}
					break;
				case 128:
					if (item._id == taiwuCharId)
					{
						if (gender == 0)
						{
							monthlyEventCollection.AddAdoptDaughter(id, location, taiwuCharId);
						}
						else
						{
							monthlyEventCollection.AddAdoptSon(id, location, taiwuCharId);
						}
					}
					else
					{
						ApplyAddRelation_AdoptiveChild(context, character, item, behaviorType, selfIsTaiwuPeople, flag);
					}
					break;
				case 512:
					if (item._id == taiwuCharId)
					{
						monthlyEventCollection.AddBecomeSwornBrotherOrSister(id, location, taiwuCharId);
					}
					else
					{
						ApplyBecomeSwornBrotherOrSister(context, character, item, behaviorType, selfIsTaiwuPeople, flag);
					}
					break;
				case 1024:
					if (item._id == taiwuCharId)
					{
						monthlyEventCollection.AddProposeMarriage(id, location, taiwuCharId);
					}
					else
					{
						ApplyBecomeHusbandOrWife(context, character, item, behaviorType, item3, selfIsTaiwuPeople, flag);
					}
					break;
				case 8192:
					if (item._id == taiwuCharId)
					{
						monthlyEventCollection.AddBecomeFriend(id, location, taiwuCharId);
					}
					else
					{
						ApplyBecomeFriend(context, character, item, behaviorType, selfIsTaiwuPeople, flag);
					}
					break;
				case 16384:
					if (item._id == taiwuCharId)
					{
						monthlyEventCollection.AddAdore(id, location, taiwuCharId);
					}
					else
					{
						ApplyAddRelation_Adore(context, character, item, behaviorType, item3, selfIsTaiwuPeople, flag);
					}
					break;
				case 32768:
					if (item._id == taiwuCharId)
					{
						monthlyEventCollection.AddMakeEnemy(id, location, taiwuCharId);
						break;
					}
					ApplyAddRelation_Enemy(context, character, item, selfIsTaiwuPeople, 0);
					if (item3)
					{
						ApplyAddRelation_Enemy(context, item, character, flag, 0);
					}
					break;
				default:
					throw new Exception($"Given relation type cannot be handled as a regular relation type {item2}");
				}
			}
		}
		if (mod.RemovedRegularRelations != null)
		{
			foreach (var removedRegularRelation in mod.RemovedRegularRelations)
			{
				Character item4 = removedRegularRelation.targetChar;
				ushort item5 = removedRegularRelation.relationType;
				bool item6 = removedRegularRelation.targetStillHasRelation;
				bool flag2 = DomainManager.Character.IsTaiwuPeople(item4._id);
				switch (item5)
				{
				case 512:
					if (item4._id == taiwuCharId)
					{
						monthlyEventCollection.AddSeverSwornBrotherhood(id, location, taiwuCharId);
					}
					else
					{
						ApplySeverSwornBrotherOrSister(context, character, item4, behaviorType, selfIsTaiwuPeople, flag2);
					}
					break;
				case 1024:
					if (item4._id != taiwuCharId)
					{
						ApplySeverHusbandOrWife(context, character, item4, behaviorType, selfIsTaiwuPeople, flag2);
					}
					break;
				case 8192:
					if (item4._id == taiwuCharId)
					{
						monthlyEventCollection.AddSeverFriendship(id, location, taiwuCharId);
					}
					else
					{
						ApplySeverFriend(context, character, item4, behaviorType, selfIsTaiwuPeople, flag2);
					}
					break;
				case 16384:
					if (item4._id == taiwuCharId)
					{
						monthlyEventCollection.AddBreakup(id, location, taiwuCharId);
					}
					else
					{
						ApplyBreakupWithBoyOrGirlFriend(context, character, item4, behaviorType, item6, selfIsTaiwuPeople, flag2);
					}
					break;
				case 32768:
					if (item4._id == taiwuCharId)
					{
						monthlyEventCollection.AddSeverEnemy(id, location, taiwuCharId);
						break;
					}
					ApplySeverEnemy(context, character, item4, behaviorType, selfIsTaiwuPeople);
					if (!item6)
					{
						ApplySeverEnemy(context, item4, character, item4.GetBehaviorType(), flag2);
					}
					break;
				default:
					throw new Exception($"Given relation type cannot be handled as a regular relation type {item5}");
				}
			}
		}
		if (mod.NewBoyOrGirlFriend.targetChar != null)
		{
			var (character2, succeed) = mod.NewBoyOrGirlFriend;
			if (character2._id == taiwuCharId)
			{
				monthlyEventCollection.AddConfess(id, location, taiwuCharId);
				return;
			}
			bool targetIsTaiwuPeople = DomainManager.Character.IsTaiwuPeople(character2._id);
			ApplyBecomeBoyOrGirlFriend(context, character, character2, behaviorType, succeed, selfIsTaiwuPeople, targetIsTaiwuPeople);
		}
	}

	public static void ApplyAddRelation_Enemy(DataContext context, Character selfChar, Character targetChar, bool selfIsTaiwuPeople, short becomeEnemyType)
	{
		CharacterBecomeEnemyInfo becomeEnemyInfo = new CharacterBecomeEnemyInfo(selfChar);
		ApplyAddRelation_Enemy(context, selfChar, targetChar, selfIsTaiwuPeople, becomeEnemyType, becomeEnemyInfo);
	}

	public static void ApplyAddRelation_Enemy(DataContext context, Character selfChar, Character targetChar, bool selfIsTaiwuPeople, short becomeEnemyType, CharacterBecomeEnemyInfo becomeEnemyInfo)
	{
		if (RelationTypeHelper.AllowAddingEnemyRelation(selfChar._id, targetChar._id))
		{
			int currDate = DomainManager.World.GetCurrDate();
			Location location = selfChar._location;
			if (!location.IsValid())
			{
				location = targetChar._location;
			}
			DomainManager.Character.AddRelation(context, selfChar._id, targetChar._id, 32768, currDate);
			sbyte behaviorType = selfChar.GetBehaviorType();
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeEnemyHappinessChange[behaviorType]);
			BecomeEnemyTypeItem becomeEnemyType2 = BecomeEnemyType.Instance[becomeEnemyType];
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			lifeRecordCollection.AddBecomeEnemyRecord(selfChar, targetChar, becomeEnemyType2, ref becomeEnemyInfo);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeEnemy(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople)
			{
				DomainManager.World.GetMonthlyNotificationCollection().AddCreateHatred(selfChar._id, location, targetChar._id);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfChar._id);
			}
		}
	}

	public static void ApplySeverEnemy(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople)
	{
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (DomainManager.Character.HasRelation(id, id2, 32768))
		{
			Location location = selfChar._location;
			DomainManager.Character.ChangeRelationType(context, id, id2, 32768, 0);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverEnemyHappinessChange[charBehaviorType]);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 3000);
			DomainManager.LifeRecord.GetLifeRecordCollection().AddSeverEnemy(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddSeverEnemy(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople)
			{
				DomainManager.World.GetMonthlyNotificationCollection().AddDecreaseHatred(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfChar._id);
			}
		}
	}

	public static void ApplyBecomeFriend(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (RelationTypeHelper.AllowAddingFriendRelation(id2, id))
		{
			sbyte behaviorType = targetChar.GetBehaviorType();
			Location location = selfChar._location;
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			DomainManager.Character.AddRelation(context, id, id2, 8192, currDate);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeFriendHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeFriendHappinessChange[behaviorType]);
			lifeRecordCollection.AddBecomeFriend(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeFriend(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				monthlyNotificationCollection.AddBecomeFriend(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
			}
			DomainManager.Character.AddFavorabilityChangeInstantNotification(targetChar, selfChar, isIncrease: true);
		}
	}

	public static void ApplySeverFriend(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!DomainManager.Character.HasRelation(id2, id, 8192))
		{
			return;
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		DomainManager.Character.ChangeRelationType(context, id, id2, 8192, 0);
		DomainManager.Character.ChangeRelationType(context, id2, id, 8192, 0);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -8000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -8000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverFriendHappinessChange[charBehaviorType]);
		targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverFriendHappinessChange[behaviorType]);
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id2, 8000);
		}
		if (id2 == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id, 8000);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		sbyte percentProb = AiHelper.RelationsRelatedConstants.FriendshipBreakBecomeEnemy[behaviorType];
		if (context.Random.CheckPercentProb(percentProb))
		{
			DomainManager.Character.AddRelation(context, id2, id, 32768, DomainManager.World.GetCurrDate());
			int dataOffset = secretInformationCollection.AddBecomeEnemy(targetChar._id, selfChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				DomainManager.Information.ReceiveSecretInformation(context, secretId, taiwuCharId);
			}
		}
		lifeRecordCollection.AddSeverFriendship(id, currDate, id2, location);
		int dataOffset2 = secretInformationCollection.AddSeverFriend(selfChar._id, targetChar._id);
		SecretInformationId secretId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
		if (selfIsTaiwuPeople || targetIsTaiwuPeople)
		{
			monthlyNotificationCollection.AddDecreaseFriendship(id, location, id2);
			DomainManager.Information.ReceiveSecretInformation(context, secretId2, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
		}
	}

	public static void ApplyBecomeSwornBrotherOrSister(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (RelationTypeHelper.AllowAddingSwornBrotherOrSisterRelation(id2, id))
		{
			sbyte behaviorType = targetChar.GetBehaviorType();
			Location location = selfChar._location;
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			DomainManager.Character.AddRelation(context, id, id2, 512, currDate);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 12000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 12000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[behaviorType]);
			lifeRecordCollection.AddBecomeSwornBrotherOrSister(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeSwornBrothersAndSisters(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				monthlyNotificationCollection.AddBecomeSwornBrotherOrSister(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
			}
		}
	}

	public static void ApplySeverSwornBrotherOrSister(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!DomainManager.Character.HasRelation(id2, id, 512))
		{
			return;
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		DomainManager.Character.ChangeRelationType(context, id, id2, 512, 0);
		DomainManager.Character.ChangeRelationType(context, id2, id, 512, 0);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -16000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -16000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverSwornOrAdoptedFamilyHappinessChange[charBehaviorType]);
		targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverSwornOrAdoptedFamilyHappinessChange[behaviorType]);
		lifeRecordCollection.AddSeverSwornBrotherhood(id, currDate, id2, location);
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id2, 20000);
		}
		if (id2 == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id, 20000);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		sbyte percentProb = AiHelper.RelationsRelatedConstants.AdoptedBecomeEnemy[behaviorType];
		if (context.Random.CheckPercentProb(percentProb))
		{
			DomainManager.Character.AddRelation(context, id2, id, 32768, DomainManager.World.GetCurrDate());
			int dataOffset = secretInformationCollection.AddBecomeEnemy(targetChar._id, selfChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				DomainManager.Information.ReceiveSecretInformation(context, secretId, taiwuCharId);
			}
		}
		int dataOffset2 = secretInformationCollection.AddSeverSwornBrothersAndSisters(selfChar._id, targetChar._id);
		SecretInformationId secretId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
		if (selfIsTaiwuPeople || targetIsTaiwuPeople)
		{
			monthlyNotificationCollection.AddSeverFriendship(id, location, id2);
			DomainManager.Information.ReceiveSecretInformation(context, secretId2, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
		}
	}

	public static void ApplySeverHusbandOrWife(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (DomainManager.Character.HasRelation(id2, id, 1024))
		{
			sbyte behaviorType = targetChar.GetBehaviorType();
			Location validLocation = selfChar.GetValidLocation();
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			DomainManager.Character.ChangeRelationType(context, id, id2, 1024, 0);
			DomainManager.Character.ChangeRelationType(context, id2, id, 1024, 0);
			if (selfChar._organizationInfo.Principal)
			{
				DomainManager.Organization.TryDowngradeDeputySpouse(context, id, selfChar._organizationInfo, id2);
			}
			else
			{
				DomainManager.Organization.TryDowngradeDeputySpouse(context, id2, targetChar._organizationInfo, id);
			}
			DomainManager.Character.ChangeRelationType(context, id, id2, 16384, 0);
			DomainManager.Character.ChangeRelationType(context, id2, id, 16384, 0);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -20000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -20000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverHusbandOrWifeHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverHusbandOrWifeHappinessChange[behaviorType]);
			lifeRecordCollection.AddDivorce(id, currDate, id2, validLocation);
			int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
			if (id == taiwuCharId)
			{
				DomainManager.Character.ChangeAlertness(context, id2, 30000);
			}
			if (id2 == taiwuCharId)
			{
				DomainManager.Character.ChangeAlertness(context, id, 30000);
			}
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddDivorce(id, id2);
			DomainManager.Information.AddSecretInformation(context, dataOffset);
		}
	}

	public static void ApplyAddRelation_Adore(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool targetLovesBack, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!RelationTypeHelper.AllowAddingAdoredRelation(id, id2))
		{
			return;
		}
		if (targetChar.GetFeatureIds().Contains(685) && selfChar.GetId() != DomainManager.Taiwu.GetTaiwuCharIdForCloseFriend() && targetLovesBack)
		{
			targetLovesBack = false;
		}
		Location location = selfChar._location;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		int currDate = DomainManager.World.GetCurrDate();
		DomainManager.Character.AddRelation(context, id, id2, 16384, currDate);
		lifeRecordCollection.AddAdore(id, currDate, id2, location);
		if (targetLovesBack && !DomainManager.Character.HasRelation(id2, id, 16384))
		{
			DomainManager.Character.AddRelation(context, id2, id, 16384);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveSucceedHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveSucceedHappinessChange[targetChar.GetBehaviorType()]);
			lifeRecordCollection.AddAdore(id2, currDate, id, location);
			lifeRecordCollection.AddLoveAtFirstSight(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeLover(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				monthlyNotificationCollection.AddConfessLoveAndSucceed(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
			}
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.ConfessLoveSucceedNeedForSexChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 272, id2);
			}
		}
	}

	public static void ApplySeverAdore(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople)
	{
		int currDate = DomainManager.World.GetCurrDate();
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (DomainManager.Character.HasRelation(id, id2, 16384))
		{
			Location location = selfChar._location;
			DomainManager.Character.ChangeRelationType(context, id, id2, 16384, 0);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveFailedHappinessChange[charBehaviorType]);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -3000);
			DomainManager.LifeRecord.GetLifeRecordCollection().AddEndAdored(id, currDate, id2, location);
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BecomeSingleNeedNewLoveChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 249, (ushort)16384);
			}
		}
	}

	public static void ApplyBecomeBoyOrGirlFriend(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool succeed, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!RelationTypeHelper.AllowAddingAdoredRelation(id2, id))
		{
			return;
		}
		Location location = selfChar._location;
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		int currDate = DomainManager.World.GetCurrDate();
		if (succeed)
		{
			DomainManager.Character.AddRelation(context, id2, id, 16384);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveSucceedHappinessChange[charBehaviorType]);
			lifeRecordCollection.AddConfessLoveSucceed(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeLover(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				monthlyNotificationCollection.AddConfessLoveAndSucceed(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
			}
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.ConfessLoveSucceedNeedForSexChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 272, id2);
			}
		}
		else
		{
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveFailedHappinessChange[charBehaviorType]);
			lifeRecordCollection.AddConfessLoveFail(id, currDate, id2, location);
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BecomeSingleNeedNewLoveChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 249, (ushort)16384);
			}
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.ConfessLoveFailedNeedForRapeChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 272, id2);
			}
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.ConfessLoveOrProposeFailedBecomeEnemyChance[charBehaviorType]))
			{
				ApplyAddRelation_Enemy(context, selfChar, targetChar, selfIsTaiwuPeople, 9);
			}
		}
	}

	public static void ApplyBreakupWithBoyOrGirlFriend(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool targetStillLoveSelf, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!DomainManager.Character.HasRelation(id2, id, 16384))
		{
			return;
		}
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		sbyte behaviorType = targetChar.GetBehaviorType();
		DomainManager.Character.ChangeRelationType(context, id, id2, 16384, 0);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -12000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -12000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveFailedHappinessChange[charBehaviorType]);
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int dataOffset = secretInformationCollection.AddBreakupWithLover(selfChar._id, targetChar._id);
		SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		if (selfIsTaiwuPeople || targetIsTaiwuPeople)
		{
			DomainManager.World.GetMonthlyNotificationCollection().AddSeverLove(id, location, id2);
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
		}
		if (targetStillLoveSelf)
		{
			DomainManager.LifeRecord.GetLifeRecordCollection().AddDumpLover(id, currDate, id2, location);
		}
		else
		{
			DomainManager.LifeRecord.GetLifeRecordCollection().AddBreakupMutually(id, currDate, id2, location);
			DomainManager.Character.ChangeRelationType(context, id2, id, 16384, 0);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ConfessLoveFailedHappinessChange[behaviorType]);
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BreakupBecomeEnemyChance[behaviorType]))
			{
				ApplyAddRelation_Enemy(context, targetChar, selfChar, targetIsTaiwuPeople, 3);
			}
		}
		if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BecomeSingleNeedNewLoveChance[charBehaviorType]))
		{
			selfChar.AddGoal(context, 249, (ushort)16384);
		}
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (id == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id2, 10000);
		}
		if (id2 == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id, 10000);
		}
	}

	public static void ApplyBecomeHusbandOrWife(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool succeed, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!RelationTypeHelper.AllowAddingHusbandOrWifeRelation(id2, id))
		{
			return;
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		if (succeed)
		{
			DomainManager.Character.AddHusbandOrWifeRelations(context, id, id2, currDate);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 12000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 12000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ProposeMarriageSucceedHappinessChange[charBehaviorType]);
			lifeRecordCollection.AddProposeMarriageSucceed(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeHusbandAndWife(selfChar._id, targetChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				monthlyNotificationCollection.AddMarriage(id, location, id2);
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfIsTaiwuPeople ? selfChar._id : targetChar._id);
			}
			DomainManager.Organization.UpdateOrganizationAfterMarriage(context, selfChar, targetChar);
			selfChar.AddGoal(context, 272, id2);
		}
		else
		{
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.ProposeMarriageFailHappinessChange[charBehaviorType]);
			lifeRecordCollection.AddProposeMarriageFail(id, currDate, id2, location);
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.BecomeSingleNeedNewLoveChance[charBehaviorType]))
			{
				selfChar.AddGoal(context, 249, (ushort)16384);
			}
			if (context.Random.CheckPercentProb(AiHelper.RelationsRelatedConstants.ConfessLoveOrProposeFailedBecomeEnemyChance[charBehaviorType]))
			{
				ApplyAddRelation_Enemy(context, selfChar, targetChar, selfIsTaiwuPeople, 4);
			}
		}
	}

	public static void ApplyEndRelation_AdoptiveParent(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!DomainManager.Character.HasRelation(id, id2, 64))
		{
			return;
		}
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		DomainManager.Character.ChangeRelationType(context, id, id2, 64, 0);
		DomainManager.Character.ChangeRelationType(context, id2, id, 128, 0);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -16000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -16000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverSwornOrAdoptedFamilyHappinessChange[charBehaviorType]);
		targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.SeverSwornOrAdoptedFamilyHappinessChange[behaviorType]);
		if (id == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id2, 20000);
		}
		if (id2 == taiwuCharId)
		{
			DomainManager.Character.ChangeAlertness(context, id, 20000);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		sbyte percentProb = AiHelper.RelationsRelatedConstants.AdoptedBecomeEnemy[behaviorType];
		if (context.Random.CheckPercentProb(percentProb))
		{
			DomainManager.Character.AddRelation(context, id2, id, 32768, DomainManager.World.GetCurrDate());
			int dataOffset = secretInformationCollection.AddBecomeEnemy(targetChar._id, selfChar._id);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				DomainManager.Information.ReceiveSecretInformation(context, secretId, taiwuCharId);
			}
		}
		lifeRecordCollection.AddSeverAdoptiveParent(id, currDate, id2, location);
		int dataOffset2 = secretInformationCollection.AddSeverGetAdopted(selfChar._id, targetChar._id);
		SecretInformationId secretId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
		if (selfIsTaiwuPeople)
		{
			DomainManager.Information.ReceiveSecretInformation(context, secretId2, taiwuCharId, selfChar._id);
		}
		dataOffset2 = secretInformationCollection.AddSeverAdoptChild(targetChar._id, selfChar._id);
		secretId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
		if (targetIsTaiwuPeople)
		{
			DomainManager.Information.ReceiveSecretInformation(context, secretId2, taiwuCharId, targetChar._id);
		}
	}

	public static void ApplyEndRelation_AdoptiveChild(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		ApplyEndRelation_AdoptiveParent(context, targetChar, selfChar, targetChar.GetBehaviorType(), targetIsTaiwuPeople, selfIsTaiwuPeople);
	}

	public static void ApplyAddRelation_AdoptiveParent(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!RelationTypeHelper.AllowAddingAdoptiveParentRelation(id, id2))
		{
			return;
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		DomainManager.Character.AddAdoptiveParentRelations(context, id, id2, currDate);
		int aliveSpouse = DomainManager.Character.GetAliveSpouse(id2);
		if (aliveSpouse >= 0)
		{
			DomainManager.Character.AddAdoptiveParentRelations(context, id, aliveSpouse, currDate);
		}
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 12000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 12000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[charBehaviorType]);
		targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[behaviorType]);
		short relatedRecordId = (short)((targetChar.GetGender() == 1) ? 46 : 47);
		if (selfChar.GetGender() == 1)
		{
			lifeRecordCollection.AddAdoptSon(id2, currDate, id, location, relatedRecordId);
		}
		else
		{
			lifeRecordCollection.AddAdoptDaughter(id2, currDate, id, location, relatedRecordId);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int dataOffset = secretInformationCollection.AddGetAdopted(selfChar._id, targetChar._id);
		SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		if (selfIsTaiwuPeople)
		{
			if (targetChar.GetGender() == 1)
			{
				monthlyNotificationCollection.AddRecognizeFather(id, location, id2);
			}
			else
			{
				monthlyNotificationCollection.AddRecognizeMother(id, location, id2);
			}
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfChar._id);
		}
		dataOffset = secretInformationCollection.AddAdoptChild(targetChar._id, selfChar._id);
		secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		if (targetIsTaiwuPeople)
		{
			if (selfChar.GetGender() == 1)
			{
				monthlyNotificationCollection.AddAdoptBoy(id2, location, id);
			}
			else
			{
				monthlyNotificationCollection.AddAdoptGirl(id2, location, id);
			}
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), targetChar._id);
		}
	}

	public static void ApplyAddRelation_AdoptiveChild(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (!RelationTypeHelper.AllowAddingAdoptiveChildRelation(id, id2))
		{
			return;
		}
		sbyte behaviorType = targetChar.GetBehaviorType();
		Location location = selfChar._location;
		int currDate = DomainManager.World.GetCurrDate();
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
		DomainManager.Character.AddAdoptiveParentRelations(context, id2, id, currDate);
		int aliveSpouse = DomainManager.Character.GetAliveSpouse(id);
		if (aliveSpouse >= 0)
		{
			DomainManager.Character.AddAdoptiveParentRelations(context, id2, aliveSpouse, currDate);
		}
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 12000);
		DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 12000);
		selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[charBehaviorType]);
		targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeSwornOrAdoptedFamilyHappinessChange[behaviorType]);
		short relatedRecordId = (short)((selfChar.GetGender() == 1) ? 46 : 47);
		if (targetChar.GetGender() == 1)
		{
			lifeRecordCollection.AddAdoptSon(id, currDate, id2, location, relatedRecordId);
		}
		else
		{
			lifeRecordCollection.AddAdoptDaughter(id, currDate, id2, location, relatedRecordId);
		}
		SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
		int dataOffset = secretInformationCollection.AddAdoptChild(selfChar._id, targetChar._id);
		SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		if (selfIsTaiwuPeople)
		{
			if (targetChar.GetGender() == 1)
			{
				monthlyNotificationCollection.AddAdoptBoy(id, location, id2);
			}
			else
			{
				monthlyNotificationCollection.AddAdoptGirl(id, location, id2);
			}
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), selfChar._id);
		}
		dataOffset = secretInformationCollection.AddGetAdopted(targetChar._id, selfChar._id);
		secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
		if (targetIsTaiwuPeople)
		{
			if (selfChar.GetGender() == 1)
			{
				monthlyNotificationCollection.AddRecognizeFather(id2, location, id);
			}
			else
			{
				monthlyNotificationCollection.AddRecognizeMother(id2, location, id);
			}
			DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId(), targetChar._id);
		}
	}

	public static void ApplyAddRelation_Mentor(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (RelationTypeHelper.AllowAddingMentorRelation(id, id2))
		{
			sbyte behaviorType = targetChar.GetBehaviorType();
			Location location = selfChar._location;
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			DomainManager.Character.AddRelation(context, id, id2, 2048);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, 3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, 3000);
			selfChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeMentorHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, AiHelper.RelationsRelatedConstants.BecomeMentorHappinessChange[behaviorType]);
			lifeRecordCollection.AddGetMentor(id, currDate, id2, location);
			SecretInformationCollection secretInformationCollection = DomainManager.Information.GetSecretInformationCollection();
			int dataOffset = secretInformationCollection.AddBecomeMaster(id, id2);
			SecretInformationId secretId = DomainManager.Information.AddSecretInformation(context, dataOffset);
			int dataOffset2 = secretInformationCollection.AddBecomeApprentice(id2, id);
			SecretInformationId secretId2 = DomainManager.Information.AddSecretInformation(context, dataOffset2);
			if (selfIsTaiwuPeople || targetIsTaiwuPeople)
			{
				DomainManager.Information.ReceiveSecretInformation(context, secretId, DomainManager.Taiwu.GetTaiwuCharId());
				DomainManager.Information.ReceiveSecretInformation(context, secretId2, DomainManager.Taiwu.GetTaiwuCharId());
			}
		}
	}

	public static void ApplyEndRelation_Mentor(DataContext context, Character selfChar, Character targetChar, sbyte charBehaviorType, bool selfIsTaiwuPeople, bool targetIsTaiwuPeople)
	{
		int id = selfChar._id;
		int id2 = targetChar._id;
		if (DomainManager.Character.HasRelation(id, id2, 2048))
		{
			sbyte behaviorType = targetChar.GetBehaviorType();
			Location location = selfChar._location;
			int currDate = DomainManager.World.GetCurrDate();
			LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
			MonthlyNotificationCollection monthlyNotificationCollection = DomainManager.World.GetMonthlyNotificationCollection();
			DomainManager.Character.ChangeRelationType(context, id, id2, 2048, 0);
			DomainManager.Character.ChangeRelationType(context, id2, id, 4096, 0);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, selfChar, targetChar, -3000);
			DomainManager.Character.ChangeFavorabilityOptionalRepeatedEvent(context, targetChar, selfChar, -3000);
			selfChar.ChangeHappiness(context, -AiHelper.RelationsRelatedConstants.BecomeMentorHappinessChange[charBehaviorType]);
			targetChar.ChangeHappiness(context, -AiHelper.RelationsRelatedConstants.BecomeMentorHappinessChange[behaviorType]);
			lifeRecordCollection.AddSeverMentor(id, currDate, id2, location);
			if (!(selfIsTaiwuPeople || targetIsTaiwuPeople))
			{
			}
		}
	}

	public int GetId()
	{
		return _id;
	}

	public short GetTemplateId()
	{
		return _templateId;
	}

	public byte GetCreatingType()
	{
		return _creatingType;
	}

	public sbyte GetGender()
	{
		return _gender;
	}

	public short GetActualAge()
	{
		return _actualAge;
	}

	public void SetActualAge(short actualAge, DataContext context)
	{
		_actualAge = actualAge;
		SetModifiedAndInvalidateInfluencedCache(4, context);
	}

	public sbyte GetBirthMonth()
	{
		return _birthMonth;
	}

	public sbyte GetHappiness()
	{
		return _happiness;
	}

	public void SetHappiness(sbyte happiness, DataContext context)
	{
		_happiness = happiness;
		SetModifiedAndInvalidateInfluencedCache(6, context);
	}

	public short GetBaseMorality()
	{
		return _baseMorality;
	}

	public void SetBaseMorality(short baseMorality, DataContext context)
	{
		_baseMorality = baseMorality;
		SetModifiedAndInvalidateInfluencedCache(7, context);
	}

	public OrganizationInfo GetOrganizationInfo()
	{
		return _organizationInfo;
	}

	public void SetOrganizationInfo(OrganizationInfo organizationInfo, DataContext context)
	{
		_organizationInfo = organizationInfo;
		SetModifiedAndInvalidateInfluencedCache(8, context);
	}

	public sbyte GetIdealSect()
	{
		return _idealSect;
	}

	public void SetIdealSect(sbyte idealSect, DataContext context)
	{
		_idealSect = idealSect;
		SetModifiedAndInvalidateInfluencedCache(9, context);
	}

	public sbyte GetLifeSkillTypeInterest()
	{
		return _lifeSkillTypeInterest;
	}

	public void SetLifeSkillTypeInterest(sbyte lifeSkillTypeInterest, DataContext context)
	{
		_lifeSkillTypeInterest = lifeSkillTypeInterest;
		SetModifiedAndInvalidateInfluencedCache(10, context);
	}

	public sbyte GetCombatSkillTypeInterest()
	{
		return _combatSkillTypeInterest;
	}

	public void SetCombatSkillTypeInterest(sbyte combatSkillTypeInterest, DataContext context)
	{
		_combatSkillTypeInterest = combatSkillTypeInterest;
		SetModifiedAndInvalidateInfluencedCache(11, context);
	}

	public sbyte GetMainAttributeInterest()
	{
		return _mainAttributeInterest;
	}

	public void SetMainAttributeInterest(sbyte mainAttributeInterest, DataContext context)
	{
		_mainAttributeInterest = mainAttributeInterest;
		SetModifiedAndInvalidateInfluencedCache(12, context);
	}

	public bool GetTransgender()
	{
		return _transgender;
	}

	public bool GetBisexual()
	{
		return _bisexual;
	}

	public sbyte GetXiangshuType()
	{
		return _xiangshuType;
	}

	public byte GetMonkType()
	{
		return _monkType;
	}

	public void SetMonkType(byte monkType, DataContext context)
	{
		_monkType = monkType;
		SetModifiedAndInvalidateInfluencedCache(16, context);
	}

	public List<short> GetFeatureIds()
	{
		return _featureIds;
	}

	public void SetFeatureIds(List<short> featureIds, DataContext context)
	{
		_featureIds = featureIds;
		SetModifiedAndInvalidateInfluencedCache(17, context);
	}

	public MainAttributes GetBaseMainAttributes()
	{
		return _baseMainAttributes;
	}

	public void SetBaseMainAttributes(MainAttributes baseMainAttributes, DataContext context)
	{
		_baseMainAttributes = baseMainAttributes;
		SetModifiedAndInvalidateInfluencedCache(18, context);
	}

	public short GetHealth()
	{
		return _health;
	}

	public void SetHealth(short health, DataContext context)
	{
		_health = health;
		SetModifiedAndInvalidateInfluencedCache(19, context);
	}

	public short GetBaseMaxHealth()
	{
		return _baseMaxHealth;
	}

	public void SetBaseMaxHealth(short baseMaxHealth, DataContext context)
	{
		_baseMaxHealth = baseMaxHealth;
		SetModifiedAndInvalidateInfluencedCache(20, context);
	}

	public short GetDisorderOfQi()
	{
		return _disorderOfQi;
	}

	public void SetDisorderOfQi(short disorderOfQi, DataContext context)
	{
		_disorderOfQi = disorderOfQi;
		SetModifiedAndInvalidateInfluencedCache(21, context);
	}

	public bool GetHaveLeftArm()
	{
		return _haveLeftArm;
	}

	public void SetHaveLeftArm(bool haveLeftArm, DataContext context)
	{
		_haveLeftArm = haveLeftArm;
		SetModifiedAndInvalidateInfluencedCache(22, context);
	}

	public bool GetHaveRightArm()
	{
		return _haveRightArm;
	}

	public void SetHaveRightArm(bool haveRightArm, DataContext context)
	{
		_haveRightArm = haveRightArm;
		SetModifiedAndInvalidateInfluencedCache(23, context);
	}

	public bool GetHaveLeftLeg()
	{
		return _haveLeftLeg;
	}

	public void SetHaveLeftLeg(bool haveLeftLeg, DataContext context)
	{
		_haveLeftLeg = haveLeftLeg;
		SetModifiedAndInvalidateInfluencedCache(24, context);
	}

	public bool GetHaveRightLeg()
	{
		return _haveRightLeg;
	}

	public void SetHaveRightLeg(bool haveRightLeg, DataContext context)
	{
		_haveRightLeg = haveRightLeg;
		SetModifiedAndInvalidateInfluencedCache(25, context);
	}

	public Injuries GetInjuries()
	{
		return _injuries;
	}

	public void SetInjuries(Injuries injuries, DataContext context)
	{
		_injuries = injuries;
		SetModifiedAndInvalidateInfluencedCache(26, context);
	}

	public int GetExtraNeili()
	{
		return _extraNeili;
	}

	public void SetExtraNeili(int extraNeili, DataContext context)
	{
		_extraNeili = extraNeili;
		SetModifiedAndInvalidateInfluencedCache(27, context);
	}

	public sbyte GetConsummateLevel()
	{
		return _consummateLevel;
	}

	public void SetConsummateLevel(sbyte consummateLevel, DataContext context)
	{
		_consummateLevel = consummateLevel;
		SetModifiedAndInvalidateInfluencedCache(28, context);
	}

	public List<LifeSkillItem> GetLearnedLifeSkills()
	{
		return _learnedLifeSkills;
	}

	public void SetLearnedLifeSkills(List<LifeSkillItem> learnedLifeSkills, DataContext context)
	{
		_learnedLifeSkills = learnedLifeSkills;
		SetModifiedAndInvalidateInfluencedCache(29, context);
	}

	public ref LifeSkillShorts GetBaseLifeSkillQualifications()
	{
		return ref _baseLifeSkillQualifications;
	}

	public void SetBaseLifeSkillQualifications(ref LifeSkillShorts baseLifeSkillQualifications, DataContext context)
	{
		_baseLifeSkillQualifications = baseLifeSkillQualifications;
		SetModifiedAndInvalidateInfluencedCache(30, context);
	}

	public sbyte GetLifeSkillQualificationGrowthType()
	{
		return _lifeSkillQualificationGrowthType;
	}

	public void SetLifeSkillQualificationGrowthType(sbyte lifeSkillQualificationGrowthType, DataContext context)
	{
		_lifeSkillQualificationGrowthType = lifeSkillQualificationGrowthType;
		SetModifiedAndInvalidateInfluencedCache(31, context);
	}

	public ref CombatSkillShorts GetBaseCombatSkillQualifications()
	{
		return ref _baseCombatSkillQualifications;
	}

	public void SetBaseCombatSkillQualifications(ref CombatSkillShorts baseCombatSkillQualifications, DataContext context)
	{
		_baseCombatSkillQualifications = baseCombatSkillQualifications;
		SetModifiedAndInvalidateInfluencedCache(32, context);
	}

	public sbyte GetCombatSkillQualificationGrowthType()
	{
		return _combatSkillQualificationGrowthType;
	}

	public void SetCombatSkillQualificationGrowthType(sbyte combatSkillQualificationGrowthType, DataContext context)
	{
		_combatSkillQualificationGrowthType = combatSkillQualificationGrowthType;
		SetModifiedAndInvalidateInfluencedCache(33, context);
	}

	public ref ResourceInts GetResources()
	{
		return ref _resources;
	}

	public void SetResources(ref ResourceInts resources, DataContext context)
	{
		_resources = resources;
		SetModifiedAndInvalidateInfluencedCache(34, context);
	}

	public short GetLovingItemSubType()
	{
		return _lovingItemSubType;
	}

	public void SetLovingItemSubType(short lovingItemSubType, DataContext context)
	{
		_lovingItemSubType = lovingItemSubType;
		SetModifiedAndInvalidateInfluencedCache(35, context);
	}

	public short GetHatingItemSubType()
	{
		return _hatingItemSubType;
	}

	public void SetHatingItemSubType(short hatingItemSubType, DataContext context)
	{
		_hatingItemSubType = hatingItemSubType;
		SetModifiedAndInvalidateInfluencedCache(36, context);
	}

	public FullName GetFullName()
	{
		return _fullName;
	}

	public void SetFullName(FullName fullName, DataContext context)
	{
		_fullName = fullName;
		SetModifiedAndInvalidateInfluencedCache(37, context);
	}

	public MonasticTitle GetMonasticTitle()
	{
		return _monasticTitle;
	}

	public void SetMonasticTitle(MonasticTitle monasticTitle, DataContext context)
	{
		_monasticTitle = monasticTitle;
		SetModifiedAndInvalidateInfluencedCache(38, context);
	}

	public AvatarData GetAvatar()
	{
		return _avatar;
	}

	public void SetAvatar(AvatarData avatar, DataContext context)
	{
		_avatar = avatar;
		SetModifiedAndInvalidateInfluencedCache(39, context);
	}

	public List<short> GetPotentialFeatureIds()
	{
		return _potentialFeatureIds;
	}

	public void SetPotentialFeatureIds(List<short> potentialFeatureIds, DataContext context)
	{
		_potentialFeatureIds = potentialFeatureIds;
		SetModifiedAndInvalidateInfluencedCache(40, context);
	}

	public List<FameActionRecord> GetFameActionRecords()
	{
		return _fameActionRecords;
	}

	public void SetFameActionRecords(List<FameActionRecord> fameActionRecords, DataContext context)
	{
		_fameActionRecords = fameActionRecords;
		SetModifiedAndInvalidateInfluencedCache(41, context);
	}

	public ref Genome GetGenome()
	{
		return ref _genome;
	}

	public MainAttributes GetCurrMainAttributes()
	{
		return _currMainAttributes;
	}

	public void SetCurrMainAttributes(MainAttributes currMainAttributes, DataContext context)
	{
		_currMainAttributes = currMainAttributes;
		SetModifiedAndInvalidateInfluencedCache(43, context);
	}

	public ref PoisonInts GetPoisoned()
	{
		return ref _poisoned;
	}

	public void SetPoisoned(ref PoisonInts poisoned, DataContext context)
	{
		_poisoned = poisoned;
		SetModifiedAndInvalidateInfluencedCache(44, context);
	}

	public int GetCurrNeili()
	{
		return _currNeili;
	}

	public void SetCurrNeili(int currNeili, DataContext context)
	{
		_currNeili = currNeili;
		SetModifiedAndInvalidateInfluencedCache(45, context);
	}

	public short GetLoopingNeigong()
	{
		return _loopingNeigong;
	}

	public void SetLoopingNeigong(short loopingNeigong, DataContext context)
	{
		_loopingNeigong = loopingNeigong;
		SetModifiedAndInvalidateInfluencedCache(46, context);
	}

	public NeiliAllocation GetBaseNeiliAllocation()
	{
		return _baseNeiliAllocation;
	}

	public void SetBaseNeiliAllocation(NeiliAllocation baseNeiliAllocation, DataContext context)
	{
		_baseNeiliAllocation = baseNeiliAllocation;
		SetModifiedAndInvalidateInfluencedCache(47, context);
	}

	public NeiliAllocation GetExtraNeiliAllocation()
	{
		return _extraNeiliAllocation;
	}

	public void SetExtraNeiliAllocation(NeiliAllocation extraNeiliAllocation, DataContext context)
	{
		_extraNeiliAllocation = extraNeiliAllocation;
		SetModifiedAndInvalidateInfluencedCache(48, context);
	}

	public NeiliProportionOfFiveElements GetBaseNeiliProportionOfFiveElements()
	{
		return _baseNeiliProportionOfFiveElements;
	}

	public void SetBaseNeiliProportionOfFiveElements(NeiliProportionOfFiveElements baseNeiliProportionOfFiveElements, DataContext context)
	{
		_baseNeiliProportionOfFiveElements = baseNeiliProportionOfFiveElements;
		SetModifiedAndInvalidateInfluencedCache(49, context);
	}

	public int GetHobbyExpirationDate()
	{
		return _hobbyExpirationDate;
	}

	public void SetHobbyExpirationDate(int hobbyExpirationDate, DataContext context)
	{
		_hobbyExpirationDate = hobbyExpirationDate;
		SetModifiedAndInvalidateInfluencedCache(50, context);
	}

	public bool GetLovingItemRevealed()
	{
		return _lovingItemRevealed;
	}

	public void SetLovingItemRevealed(bool lovingItemRevealed, DataContext context)
	{
		_lovingItemRevealed = lovingItemRevealed;
		SetModifiedAndInvalidateInfluencedCache(51, context);
	}

	public bool GetHatingItemRevealed()
	{
		return _hatingItemRevealed;
	}

	public void SetHatingItemRevealed(bool hatingItemRevealed, DataContext context)
	{
		_hatingItemRevealed = hatingItemRevealed;
		SetModifiedAndInvalidateInfluencedCache(52, context);
	}

	public sbyte GetLegitimateBoysCount()
	{
		return _legitimateBoysCount;
	}

	public void SetLegitimateBoysCount(sbyte legitimateBoysCount, DataContext context)
	{
		_legitimateBoysCount = legitimateBoysCount;
		SetModifiedAndInvalidateInfluencedCache(53, context);
	}

	public Location GetBirthLocation()
	{
		return _birthLocation;
	}

	public Location GetLocation()
	{
		return _location;
	}

	public void SetLocation(Location location, DataContext context)
	{
		_location = location;
		SetModifiedAndInvalidateInfluencedCache(55, context);
	}

	public ItemKey[] GetEquipment()
	{
		return _equipment;
	}

	public void SetEquipment(ItemKey[] equipment, DataContext context)
	{
		_equipment = equipment;
		SetModifiedAndInvalidateInfluencedCache(56, context);
	}

	public Inventory GetInventory()
	{
		return _inventory;
	}

	public void SetInventory(Inventory inventory, DataContext context)
	{
		_inventory = inventory;
		SetModifiedAndInvalidateInfluencedCache(57, context);
	}

	public ref EatingItems GetEatingItems()
	{
		return ref _eatingItems;
	}

	public void SetEatingItems(ref EatingItems eatingItems, DataContext context)
	{
		_eatingItems = eatingItems;
		SetModifiedAndInvalidateInfluencedCache(58, context);
	}

	public List<short> GetLearnedCombatSkills()
	{
		return _learnedCombatSkills;
	}

	public void SetLearnedCombatSkills(List<short> learnedCombatSkills, DataContext context)
	{
		_learnedCombatSkills = learnedCombatSkills;
		SetModifiedAndInvalidateInfluencedCache(59, context);
	}

	public short[] GetEquippedCombatSkills()
	{
		return _equippedCombatSkills;
	}

	public void SetEquippedCombatSkills(short[] equippedCombatSkills, DataContext context)
	{
		_equippedCombatSkills = equippedCombatSkills;
		SetModifiedAndInvalidateInfluencedCache(60, context);
	}

	public short[] GetCombatSkillAttainmentPanels()
	{
		return _combatSkillAttainmentPanels;
	}

	public void SetCombatSkillAttainmentPanels(short[] combatSkillAttainmentPanels, DataContext context)
	{
		_combatSkillAttainmentPanels = combatSkillAttainmentPanels;
		SetModifiedAndInvalidateInfluencedCache(61, context);
	}

	public List<SkillQualificationBonus> GetSkillQualificationBonuses()
	{
		return _skillQualificationBonuses;
	}

	public void SetSkillQualificationBonuses(List<SkillQualificationBonus> skillQualificationBonuses, DataContext context)
	{
		_skillQualificationBonuses = skillQualificationBonuses;
		SetModifiedAndInvalidateInfluencedCache(62, context);
	}

	public ref PreexistenceCharIds GetPreexistenceCharIds()
	{
		return ref _preexistenceCharIds;
	}

	public byte GetXiangshuInfection()
	{
		return _xiangshuInfection;
	}

	public void SetXiangshuInfection(byte xiangshuInfection, DataContext context)
	{
		_xiangshuInfection = xiangshuInfection;
		SetModifiedAndInvalidateInfluencedCache(64, context);
	}

	public short GetCurrAge()
	{
		return _currAge;
	}

	public void SetCurrAge(short currAge, DataContext context)
	{
		_currAge = currAge;
		SetModifiedAndInvalidateInfluencedCache(65, context);
	}

	public int GetExp()
	{
		return _exp;
	}

	public void SetExp(int exp, DataContext context)
	{
		_exp = exp;
		SetModifiedAndInvalidateInfluencedCache(66, context);
	}

	public ulong GetExternalRelationState()
	{
		return _externalRelationState;
	}

	public void SetExternalRelationState(ulong externalRelationState, DataContext context)
	{
		_externalRelationState = externalRelationState;
		SetModifiedAndInvalidateInfluencedCache(67, context);
	}

	public int GetKidnapperId()
	{
		return _kidnapperId;
	}

	public void SetKidnapperId(int kidnapperId, DataContext context)
	{
		_kidnapperId = kidnapperId;
		SetModifiedAndInvalidateInfluencedCache(68, context);
	}

	public int GetLeaderId()
	{
		return _leaderId;
	}

	public void SetLeaderId(int leaderId, DataContext context)
	{
		_leaderId = leaderId;
		SetModifiedAndInvalidateInfluencedCache(69, context);
	}

	public int GetFactionId()
	{
		return _factionId;
	}

	public void SetFactionId(int factionId, DataContext context)
	{
		_factionId = factionId;
		SetModifiedAndInvalidateInfluencedCache(70, context);
	}

	public List<NpcTravelTarget> GetNpcTravelTargets()
	{
		return _npcTravelTargets;
	}

	public void SetNpcTravelTargets(List<NpcTravelTarget> npcTravelTargets, DataContext context)
	{
		_npcTravelTargets = npcTravelTargets;
		SetModifiedAndInvalidateInfluencedCache(71, context);
	}

	public int[] GetExtraNeiliAllocationProgress()
	{
		return _extraNeiliAllocationProgress;
	}

	public void SetExtraNeiliAllocationProgress(int[] extraNeiliAllocationProgress, DataContext context)
	{
		_extraNeiliAllocationProgress = extraNeiliAllocationProgress;
		SetModifiedAndInvalidateInfluencedCache(72, context);
	}

	public short GetUsedQualificationPotential()
	{
		return _usedQualificationPotential;
	}

	public void SetUsedQualificationPotential(short usedQualificationPotential, DataContext context)
	{
		_usedQualificationPotential = usedQualificationPotential;
		SetModifiedAndInvalidateInfluencedCache(73, context);
	}

	public WugKingDriveDataEx[] GetWugKingDriveDataEx()
	{
		return _wugKingDriveDataEx;
	}

	public void SetWugKingDriveDataEx(WugKingDriveDataEx[] wugKingDriveDataEx, DataContext context)
	{
		_wugKingDriveDataEx = wugKingDriveDataEx;
		SetModifiedAndInvalidateInfluencedCache(74, context);
	}

	public short GetPhysiologicalAge()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 75))
		{
			return _physiologicalAge;
		}
		short physiologicalAge = CalcPhysiologicalAge();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_physiologicalAge = physiologicalAge;
			dataStates.SetCached(DataStatesOffset, 75);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _physiologicalAge;
	}

	public sbyte GetFame()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 76))
		{
			return _fame;
		}
		sbyte fame = CalcFame();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_fame = fame;
			dataStates.SetCached(DataStatesOffset, 76);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _fame;
	}

	public short GetMorality()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 77))
		{
			return _morality;
		}
		short morality = CalcMorality();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_morality = morality;
			dataStates.SetCached(DataStatesOffset, 77);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _morality;
	}

	public short GetAttraction()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 78))
		{
			return _attraction;
		}
		short attraction = CalcAttraction();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_attraction = attraction;
			dataStates.SetCached(DataStatesOffset, 78);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _attraction;
	}

	public MainAttributes GetMaxMainAttributes()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 79))
		{
			return _maxMainAttributes;
		}
		MainAttributes maxMainAttributes = CalcMaxMainAttributes();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxMainAttributes = maxMainAttributes;
			dataStates.SetCached(DataStatesOffset, 79);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxMainAttributes;
	}

	public HitOrAvoidInts GetHitValues()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 80))
		{
			return _hitValues;
		}
		HitOrAvoidInts hitValues = CalcHitValues();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_hitValues = hitValues;
			dataStates.SetCached(DataStatesOffset, 80);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _hitValues;
	}

	public OuterAndInnerInts GetPenetrations()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 81))
		{
			return _penetrations;
		}
		OuterAndInnerInts penetrations = CalcPenetrations();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_penetrations = penetrations;
			dataStates.SetCached(DataStatesOffset, 81);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _penetrations;
	}

	public HitOrAvoidInts GetAvoidValues()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 82))
		{
			return _avoidValues;
		}
		HitOrAvoidInts avoidValues = CalcAvoidValues();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_avoidValues = avoidValues;
			dataStates.SetCached(DataStatesOffset, 82);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _avoidValues;
	}

	public OuterAndInnerInts GetPenetrationResists()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 83))
		{
			return _penetrationResists;
		}
		OuterAndInnerInts penetrationResists = CalcPenetrationResists();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_penetrationResists = penetrationResists;
			dataStates.SetCached(DataStatesOffset, 83);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _penetrationResists;
	}

	public OuterAndInnerShorts GetRecoveryOfStanceAndBreath()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 84))
		{
			return _recoveryOfStanceAndBreath;
		}
		OuterAndInnerShorts recoveryOfStanceAndBreath = CalcRecoveryOfStanceAndBreath();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_recoveryOfStanceAndBreath = recoveryOfStanceAndBreath;
			dataStates.SetCached(DataStatesOffset, 84);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _recoveryOfStanceAndBreath;
	}

	public short GetMoveSpeed()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 85))
		{
			return _moveSpeed;
		}
		short moveSpeed = CalcMoveSpeed();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_moveSpeed = moveSpeed;
			dataStates.SetCached(DataStatesOffset, 85);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _moveSpeed;
	}

	public short GetRecoveryOfFlaw()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 86))
		{
			return _recoveryOfFlaw;
		}
		short recoveryOfFlaw = CalcRecoveryOfFlaw();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_recoveryOfFlaw = recoveryOfFlaw;
			dataStates.SetCached(DataStatesOffset, 86);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _recoveryOfFlaw;
	}

	public short GetCastSpeed()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 87))
		{
			return _castSpeed;
		}
		short castSpeed = CalcCastSpeed();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_castSpeed = castSpeed;
			dataStates.SetCached(DataStatesOffset, 87);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _castSpeed;
	}

	public short GetRecoveryOfBlockedAcupoint()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 88))
		{
			return _recoveryOfBlockedAcupoint;
		}
		short recoveryOfBlockedAcupoint = CalcRecoveryOfBlockedAcupoint();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_recoveryOfBlockedAcupoint = recoveryOfBlockedAcupoint;
			dataStates.SetCached(DataStatesOffset, 88);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _recoveryOfBlockedAcupoint;
	}

	public short GetWeaponSwitchSpeed()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 89))
		{
			return _weaponSwitchSpeed;
		}
		short weaponSwitchSpeed = CalcWeaponSwitchSpeed();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_weaponSwitchSpeed = weaponSwitchSpeed;
			dataStates.SetCached(DataStatesOffset, 89);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _weaponSwitchSpeed;
	}

	public short GetAttackSpeed()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 90))
		{
			return _attackSpeed;
		}
		short attackSpeed = CalcAttackSpeed();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_attackSpeed = attackSpeed;
			dataStates.SetCached(DataStatesOffset, 90);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _attackSpeed;
	}

	public short GetInnerRatio()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 91))
		{
			return _innerRatio;
		}
		short innerRatio = CalcInnerRatio();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_innerRatio = innerRatio;
			dataStates.SetCached(DataStatesOffset, 91);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _innerRatio;
	}

	public short GetRecoveryOfQiDisorder()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 92))
		{
			return _recoveryOfQiDisorder;
		}
		short recoveryOfQiDisorder = CalcRecoveryOfQiDisorder();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_recoveryOfQiDisorder = recoveryOfQiDisorder;
			dataStates.SetCached(DataStatesOffset, 92);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _recoveryOfQiDisorder;
	}

	public ref PoisonInts GetPoisonResists()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 93))
		{
			return ref _poisonResists;
		}
		PoisonInts poisonResists = CalcPoisonResists();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_poisonResists = poisonResists;
			dataStates.SetCached(DataStatesOffset, 93);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _poisonResists;
	}

	public short GetMaxHealth()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 94))
		{
			return _maxHealth;
		}
		short maxHealth = CalcMaxHealth();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxHealth = maxHealth;
			dataStates.SetCached(DataStatesOffset, 94);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxHealth;
	}

	public short GetFertility()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 95))
		{
			return _fertility;
		}
		short fertility = CalcFertility();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_fertility = fertility;
			dataStates.SetCached(DataStatesOffset, 95);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _fertility;
	}

	public ref LifeSkillShorts GetLifeSkillQualifications()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 96))
		{
			return ref _lifeSkillQualifications;
		}
		LifeSkillShorts lifeSkillQualifications = CalcLifeSkillQualifications();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_lifeSkillQualifications = lifeSkillQualifications;
			dataStates.SetCached(DataStatesOffset, 96);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _lifeSkillQualifications;
	}

	public ref LifeSkillShorts GetLifeSkillAttainments()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 97))
		{
			return ref _lifeSkillAttainments;
		}
		LifeSkillShorts lifeSkillAttainments = CalcLifeSkillAttainments();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_lifeSkillAttainments = lifeSkillAttainments;
			dataStates.SetCached(DataStatesOffset, 97);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _lifeSkillAttainments;
	}

	public ref CombatSkillShorts GetCombatSkillQualifications()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 98))
		{
			return ref _combatSkillQualifications;
		}
		CombatSkillShorts combatSkillQualifications = CalcCombatSkillQualifications();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_combatSkillQualifications = combatSkillQualifications;
			dataStates.SetCached(DataStatesOffset, 98);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _combatSkillQualifications;
	}

	public ref CombatSkillShorts GetCombatSkillAttainments()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 99))
		{
			return ref _combatSkillAttainments;
		}
		CombatSkillShorts combatSkillAttainments = CalcCombatSkillAttainments();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_combatSkillAttainments = combatSkillAttainments;
			dataStates.SetCached(DataStatesOffset, 99);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _combatSkillAttainments;
	}

	public Personalities GetPersonalities()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 100))
		{
			return _personalities;
		}
		Personalities personalities = CalcPersonalities();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_personalities = personalities;
			dataStates.SetCached(DataStatesOffset, 100);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _personalities;
	}

	public sbyte GetHobbyChangingPeriod()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 101))
		{
			return _hobbyChangingPeriod;
		}
		sbyte hobbyChangingPeriod = CalcHobbyChangingPeriod();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_hobbyChangingPeriod = hobbyChangingPeriod;
			dataStates.SetCached(DataStatesOffset, 101);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _hobbyChangingPeriod;
	}

	public OuterAndInnerShorts GetFavorabilityChangingFactor()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 102))
		{
			return _favorabilityChangingFactor;
		}
		OuterAndInnerShorts favorabilityChangingFactor = CalcFavorabilityChangingFactor();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_favorabilityChangingFactor = favorabilityChangingFactor;
			dataStates.SetCached(DataStatesOffset, 102);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _favorabilityChangingFactor;
	}

	public int GetMaxInventoryLoad()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 103))
		{
			return _maxInventoryLoad;
		}
		int maxInventoryLoad = CalcMaxInventoryLoad();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxInventoryLoad = maxInventoryLoad;
			dataStates.SetCached(DataStatesOffset, 103);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxInventoryLoad;
	}

	public int GetCurrInventoryLoad()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 104))
		{
			return _currInventoryLoad;
		}
		int currInventoryLoad = CalcCurrInventoryLoad();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_currInventoryLoad = currInventoryLoad;
			dataStates.SetCached(DataStatesOffset, 104);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _currInventoryLoad;
	}

	public int GetMaxEquipmentLoad()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 105))
		{
			return _maxEquipmentLoad;
		}
		int maxEquipmentLoad = CalcMaxEquipmentLoad();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxEquipmentLoad = maxEquipmentLoad;
			dataStates.SetCached(DataStatesOffset, 105);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxEquipmentLoad;
	}

	public int GetCurrEquipmentLoad()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 106))
		{
			return _currEquipmentLoad;
		}
		int currEquipmentLoad = CalcCurrEquipmentLoad();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_currEquipmentLoad = currEquipmentLoad;
			dataStates.SetCached(DataStatesOffset, 106);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _currEquipmentLoad;
	}

	public int GetInventoryTotalValue()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 107))
		{
			return _inventoryTotalValue;
		}
		int inventoryTotalValue = CalcInventoryTotalValue();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_inventoryTotalValue = inventoryTotalValue;
			dataStates.SetCached(DataStatesOffset, 107);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _inventoryTotalValue;
	}

	public int GetMaxNeili()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 108))
		{
			return _maxNeili;
		}
		int maxNeili = CalcMaxNeili();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxNeili = maxNeili;
			dataStates.SetCached(DataStatesOffset, 108);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxNeili;
	}

	public NeiliAllocation GetNeiliAllocation()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 109))
		{
			return _neiliAllocation;
		}
		NeiliAllocation neiliAllocation = CalcNeiliAllocation();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_neiliAllocation = neiliAllocation;
			dataStates.SetCached(DataStatesOffset, 109);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _neiliAllocation;
	}

	public NeiliProportionOfFiveElements GetNeiliProportionOfFiveElements()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 110))
		{
			return _neiliProportionOfFiveElements;
		}
		NeiliProportionOfFiveElements neiliProportionOfFiveElements = CalcNeiliProportionOfFiveElements();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_neiliProportionOfFiveElements = neiliProportionOfFiveElements;
			dataStates.SetCached(DataStatesOffset, 110);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _neiliProportionOfFiveElements;
	}

	public sbyte GetNeiliType()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 111))
		{
			return _neiliType;
		}
		sbyte neiliType = CalcNeiliType();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_neiliType = neiliType;
			dataStates.SetCached(DataStatesOffset, 111);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _neiliType;
	}

	public int GetCombatPower()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 112))
		{
			return _combatPower;
		}
		int combatPower = CalcCombatPower();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_combatPower = combatPower;
			dataStates.SetCached(DataStatesOffset, 112);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _combatPower;
	}

	public sbyte GetAttackTendencyOfInnerAndOuter()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 113))
		{
			return _attackTendencyOfInnerAndOuter;
		}
		sbyte attackTendencyOfInnerAndOuter = CalcAttackTendencyOfInnerAndOuter();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_attackTendencyOfInnerAndOuter = attackTendencyOfInnerAndOuter;
			dataStates.SetCached(DataStatesOffset, 113);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _attackTendencyOfInnerAndOuter;
	}

	public NeiliAllocation GetAllocatedNeiliEffects()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 114))
		{
			return _allocatedNeiliEffects;
		}
		NeiliAllocation allocatedNeiliEffects = CalcAllocatedNeiliEffects();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_allocatedNeiliEffects = allocatedNeiliEffects;
			dataStates.SetCached(DataStatesOffset, 114);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _allocatedNeiliEffects;
	}

	public sbyte GetMaxConsummateLevel()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 115))
		{
			return _maxConsummateLevel;
		}
		sbyte maxConsummateLevel = CalcMaxConsummateLevel();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_maxConsummateLevel = maxConsummateLevel;
			dataStates.SetCached(DataStatesOffset, 115);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _maxConsummateLevel;
	}

	public CombatSkillEquipment GetCombatSkillEquipment()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 116))
		{
			return _combatSkillEquipment;
		}
		CombatSkillEquipment combatSkillEquipment = new CombatSkillEquipment();
		CalcCombatSkillEquipment(combatSkillEquipment);
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_combatSkillEquipment.Assign(combatSkillEquipment);
			dataStates.SetCached(DataStatesOffset, 116);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _combatSkillEquipment;
	}

	public uint GetDarkAshProtector()
	{
		ObjectCollectionDataStates dataStates = CollectionHelperData.DataStates;
		Thread.MemoryBarrier();
		if (dataStates.IsCached(DataStatesOffset, 117))
		{
			return _darkAshProtector;
		}
		uint darkAshProtector = CalcDarkAshProtector();
		bool lockTaken = false;
		try
		{
			_spinLock.Enter(ref lockTaken);
			_darkAshProtector = darkAshProtector;
			dataStates.SetCached(DataStatesOffset, 117);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLock.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _darkAshProtector;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetSurname()
	{
		return Config.Character.Instance[_templateId].Surname;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetGivenName()
	{
		return Config.Character.Instance[_templateId].GivenName;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetAnonymousTitle()
	{
		return Config.Character.Instance[_templateId].AnonymousTitle;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetRandomFeaturesAtCreating()
	{
		return Config.Character.Instance[_templateId].RandomFeaturesAtCreating;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAllowUseFreeWeapon()
	{
		return Config.Character.Instance[_templateId].AllowUseFreeWeapon;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAllowEscape()
	{
		return Config.Character.Instance[_templateId].AllowEscape;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAllowHeal()
	{
		return Config.Character.Instance[_templateId].AllowHeal;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanDefeat()
	{
		return Config.Character.Instance[_templateId].CanDefeat;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetRandomEnemyId()
	{
		return Config.Character.Instance[_templateId].RandomEnemyId;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetLeadingEnemyNestId()
	{
		return Config.Character.Instance[_templateId].LeadingEnemyNestId;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetFixedAvatarName()
	{
		return Config.Character.Instance[_templateId].FixedAvatarName;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public sbyte GetPresetBodyType()
	{
		return Config.Character.Instance[_templateId].PresetBodyType;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetHideAge()
	{
		return Config.Character.Instance[_templateId].HideAge;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public sbyte GetRace()
	{
		return Config.Character.Instance[_templateId].Race;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public sbyte GetPresetFame()
	{
		return Config.Character.Instance[_templateId].PresetFame;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseAttraction()
	{
		return Config.Character.Instance[_templateId].BaseAttraction;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanBeKidnapped()
	{
		return Config.Character.Instance[_templateId].CanBeKidnapped;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetFixWeaponPower()
	{
		return Config.Character.Instance[_templateId].FixWeaponPower;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetFixArmorPower()
	{
		return Config.Character.Instance[_templateId].FixArmorPower;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetFixCombatSkillPower()
	{
		return Config.Character.Instance[_templateId].FixCombatSkillPower;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public HitOrAvoidInts GetBaseHitValues()
	{
		return Config.Character.Instance[_templateId].BaseHitValues;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public OuterAndInnerInts GetBasePenetrations()
	{
		return Config.Character.Instance[_templateId].BasePenetrations;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public HitOrAvoidInts GetBaseAvoidValues()
	{
		return Config.Character.Instance[_templateId].BaseAvoidValues;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public OuterAndInnerInts GetBasePenetrationResists()
	{
		return Config.Character.Instance[_templateId].BasePenetrationResists;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public OuterAndInnerShorts GetBaseRecoveryOfStanceAndBreath()
	{
		return Config.Character.Instance[_templateId].BaseRecoveryOfStanceAndBreath;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseMoveSpeed()
	{
		return Config.Character.Instance[_templateId].BaseMoveSpeed;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseRecoveryOfFlaw()
	{
		return Config.Character.Instance[_templateId].BaseRecoveryOfFlaw;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseCastSpeed()
	{
		return Config.Character.Instance[_templateId].BaseCastSpeed;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseRecoveryOfBlockedAcupoint()
	{
		return Config.Character.Instance[_templateId].BaseRecoveryOfBlockedAcupoint;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseWeaponSwitchSpeed()
	{
		return Config.Character.Instance[_templateId].BaseWeaponSwitchSpeed;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseAttackSpeed()
	{
		return Config.Character.Instance[_templateId].BaseAttackSpeed;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseInnerRatio()
	{
		return Config.Character.Instance[_templateId].BaseInnerRatio;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetBaseRecoveryOfQiDisorder()
	{
		return Config.Character.Instance[_templateId].BaseRecoveryOfQiDisorder;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public ref readonly PoisonInts GetBasePoisonResists()
	{
		return ref Config.Character.Instance[_templateId].BasePoisonResists;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetInnerInjuryImmunity()
	{
		return Config.Character.Instance[_templateId].InnerInjuryImmunity;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetOuterInjuryImmunity()
	{
		return Config.Character.Instance[_templateId].OuterInjuryImmunity;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetMindImmunity()
	{
		return Config.Character.Instance[_templateId].MindImmunity;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetFlawImmunity()
	{
		return Config.Character.Instance[_templateId].FlawImmunity;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAcupointImmunity()
	{
		return Config.Character.Instance[_templateId].AcupointImmunity;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 6)]
	public bool[] GetPoisonImmunities()
	{
		return Config.Character.Instance[_templateId].PoisonImmunities;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 17)]
	public PresetEquipmentItem[] GetPresetEquipment()
	{
		return Config.Character.Instance[_templateId].PresetEquipment;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public List<PresetInventoryItem> GetPresetInventory()
	{
		return Config.Character.Instance[_templateId].PresetInventory;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public List<PresetCombatSkill> GetPresetCombatSkills()
	{
		return Config.Character.Instance[_templateId].PresetCombatSkills;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public NeiliProportionOfFiveElements GetPresetNeiliProportionOfFiveElements()
	{
		return Config.Character.Instance[_templateId].PresetNeiliProportionOfFiveElements;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetMinionGroupId()
	{
		return Config.Character.Instance[_templateId].MinionGroupId;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public DamageStepCollection GetDamageSteps()
	{
		return Config.Character.Instance[_templateId].DamageSteps;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 4)]
	public sbyte[] GetIdeaAllocationProportion()
	{
		return Config.Character.Instance[_templateId].IdeaAllocationProportion;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public int GetExtraEquipmentLoad()
	{
		return Config.Character.Instance[_templateId].ExtraEquipmentLoad;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetInitCurrAge()
	{
		return Config.Character.Instance[_templateId].InitCurrAge;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public List<sbyte> GetPresetTeammateCommands()
	{
		return Config.Character.Instance[_templateId].PresetTeammateCommands;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetIsFavorabilityDisplay()
	{
		return Config.Character.Instance[_templateId].IsFavorabilityDisplay;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetFixedCharacterShowNameOnMap()
	{
		return Config.Character.Instance[_templateId].FixedCharacterShowNameOnMap;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public sbyte GetSpecialCombatSkeleton()
	{
		return Config.Character.Instance[_templateId].SpecialCombatSkeleton;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetDieImmunity()
	{
		return Config.Character.Instance[_templateId].DieImmunity;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetFatalImmunity()
	{
		return Config.Character.Instance[_templateId].FatalImmunity;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 16)]
	public sbyte[] GetLearnedLifeSkillGrades()
	{
		return Config.Character.Instance[_templateId].LearnedLifeSkillGrades;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public int GetCombatAi()
	{
		return Config.Character.Instance[_templateId].CombatAi;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanMove()
	{
		return Config.Character.Instance[_templateId].CanMove;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanOpenCharacterMenu()
	{
		return Config.Character.Instance[_templateId].CanOpenCharacterMenu;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetRandomAnimalAttack()
	{
		return Config.Character.Instance[_templateId].RandomAnimalAttack;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public ref readonly ResourceInts GetDropResources()
	{
		return ref Config.Character.Instance[_templateId].DropResources;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetSpecialGradeName()
	{
		return Config.Character.Instance[_templateId].SpecialGradeName;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public List<PresetItemTemplateId> GetPresetEatingItems()
	{
		return Config.Character.Instance[_templateId].PresetEatingItems;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanSpeak()
	{
		return Config.Character.Instance[_templateId].CanSpeak;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 4)]
	public sbyte[] GetRandomEnemyFavorability()
	{
		return Config.Character.Instance[_templateId].RandomEnemyFavorability;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public short GetGroupId()
	{
		return Config.Character.Instance[_templateId].GroupId;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 5)]
	public sbyte[] GetExtraCombatSkillGrids()
	{
		return Config.Character.Instance[_templateId].ExtraCombatSkillGrids;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public ECharacterSpecialTemmateType GetSpecialTemmateType()
	{
		return Config.Character.Instance[_templateId].SpecialTemmateType;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public List<sbyte> GetRandomIdealSects()
	{
		return Config.Character.Instance[_templateId].RandomIdealSects;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAllowDropWugKing()
	{
		return Config.Character.Instance[_templateId].AllowDropWugKing;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetAllowFavorabilitySkipCd()
	{
		return Config.Character.Instance[_templateId].AllowFavorabilitySkipCd;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetSpecialMuteBubbleEnemy()
	{
		return Config.Character.Instance[_templateId].SpecialMuteBubbleEnemy;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetSpecialMuteBubbleSelf()
	{
		return Config.Character.Instance[_templateId].SpecialMuteBubbleSelf;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public int GetDropRatePercentAsTeammate()
	{
		return Config.Character.Instance[_templateId].DropRatePercentAsTeammate;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public int GetDropRatePercentAsMainChar()
	{
		return Config.Character.Instance[_templateId].DropRatePercentAsMainChar;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetFixedAvatarSpineSkin()
	{
		return Config.Character.Instance[_templateId].FixedAvatarSpineSkin;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public string GetFixedAvatarSpineName()
	{
		return Config.Character.Instance[_templateId].FixedAvatarSpineName;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanBeTaiwu()
	{
		return Config.Character.Instance[_templateId].CanBeTaiwu;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanBePossessionBody()
	{
		return Config.Character.Instance[_templateId].CanBePossessionBody;
	}

	[CollectionObjectField(true, false, false, false, false, ArrayElementsCount = 17)]
	public bool[] GetEquipmentLock()
	{
		return Config.Character.Instance[_templateId].EquipmentLock;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetCanBePossessionSoul()
	{
		return Config.Character.Instance[_templateId].CanBePossessionSoul;
	}

	[CollectionObjectField(true, false, false, false, false)]
	public bool GetXiangshuInfectedDemonBonus()
	{
		return Config.Character.Instance[_templateId].XiangshuInfectedDemonBonus;
	}

	public Character()
	{
		_featureIds = new List<short>();
		_learnedLifeSkills = new List<LifeSkillItem>();
		_avatar = new AvatarData();
		_potentialFeatureIds = new List<short>();
		_fameActionRecords = new List<FameActionRecord>();
		_equipment = new ItemKey[17];
		_inventory = new Inventory();
		_learnedCombatSkills = new List<short>();
		_equippedCombatSkills = new short[48];
		_combatSkillAttainmentPanels = new short[126];
		_skillQualificationBonuses = new List<SkillQualificationBonus>();
		_npcTravelTargets = new List<NpcTravelTarget>();
		_extraNeiliAllocationProgress = new int[4];
		_wugKingDriveDataEx = new WugKingDriveDataEx[8];
		_combatSkillEquipment = new CombatSkillEquipment();
	}

	public Character(short templateId)
	{
		CharacterItem characterItem = Config.Character.Instance[templateId];
		_templateId = characterItem.TemplateId;
		_creatingType = characterItem.CreatingType;
		_gender = characterItem.Gender;
		_actualAge = characterItem.ActualAge;
		_birthMonth = characterItem.BirthMonth;
		_happiness = characterItem.Happiness;
		_baseMorality = characterItem.BaseMorality;
		_organizationInfo = characterItem.OrganizationInfo;
		_idealSect = characterItem.IdealSect;
		_lifeSkillTypeInterest = characterItem.LifeSkillTypeInterest;
		_combatSkillTypeInterest = characterItem.CombatSkillTypeInterest;
		_mainAttributeInterest = characterItem.MainAttributeInterest;
		_transgender = characterItem.Transgender;
		_bisexual = characterItem.Bisexual;
		_xiangshuType = characterItem.XiangshuType;
		_monkType = characterItem.MonkType;
		_featureIds = new List<short>(characterItem.FeatureIds);
		_baseMainAttributes = characterItem.BaseMainAttributes;
		_health = characterItem.Health;
		_baseMaxHealth = characterItem.BaseMaxHealth;
		_disorderOfQi = characterItem.DisorderOfQi;
		_haveLeftArm = characterItem.HaveLeftArm;
		_haveRightArm = characterItem.HaveRightArm;
		_haveLeftLeg = characterItem.HaveLeftLeg;
		_haveRightLeg = characterItem.HaveRightLeg;
		_injuries = characterItem.Injuries;
		_extraNeili = characterItem.ExtraNeili;
		_consummateLevel = characterItem.ConsummateLevel;
		_learnedLifeSkills = new List<LifeSkillItem>(characterItem.LearnedLifeSkills);
		_baseLifeSkillQualifications = characterItem.BaseLifeSkillQualifications;
		_lifeSkillQualificationGrowthType = characterItem.LifeSkillQualificationGrowthType;
		_baseCombatSkillQualifications = characterItem.BaseCombatSkillQualifications;
		_combatSkillQualificationGrowthType = characterItem.CombatSkillQualificationGrowthType;
		_resources = characterItem.Resources;
		_lovingItemSubType = characterItem.LovingItemSubType;
		_hatingItemSubType = characterItem.HatingItemSubType;
		_extraNeiliAllocation = characterItem.ExtraNeiliAllocation;
		_avatar = new AvatarData();
		_potentialFeatureIds = new List<short>();
		_fameActionRecords = new List<FameActionRecord>();
		_equipment = new ItemKey[17];
		_inventory = new Inventory();
		_learnedCombatSkills = new List<short>();
		_equippedCombatSkills = new short[48];
		_combatSkillAttainmentPanels = new short[126];
		_skillQualificationBonuses = new List<SkillQualificationBonus>();
		_npcTravelTargets = new List<NpcTravelTarget>();
		_extraNeiliAllocationProgress = new int[4];
		_wugKingDriveDataEx = new WugKingDriveDataEx[8];
		_combatSkillEquipment = new CombatSkillEquipment();
	}

	public bool IsSerializedSizeFixed()
	{
		return false;
	}

	public int GetSerializedSize()
	{
		return 4 + ArchiveFieldIds.Length * 2 + 4 + FixedArchiveFieldSizes.Length * 4 + GetSerializedSizeWithoutHeader();
	}

	public unsafe int Serialize(byte* pData)
	{
		byte* ptr = pData;
		int num = (*(int*)ptr = ArchiveFieldIds.Length);
		ptr += 4;
		int num2 = num * 2;
		fixed (ushort* ptr2 = ArchiveFieldIds)
		{
			void* source = ptr2;
			Buffer.MemoryCopy(source, ptr, num2, num2);
		}
		ptr += num2;
		int num3 = (*(int*)ptr = FixedArchiveFieldSizes.Length);
		ptr += 4;
		int num4 = num3 * 4;
		fixed (int* ptr3 = FixedArchiveFieldSizes)
		{
			void* source2 = ptr3;
			Buffer.MemoryCopy(source2, ptr, num4, num4);
		}
		ptr += num4;
		ptr += SerializeWithoutHeader(ptr);
		return (int)(ptr - pData);
	}

	public unsafe int Deserialize(byte* pData)
	{
		byte* ptr = pData;
		int num = *(int*)ptr;
		ptr += 4;
		int num2 = num * 2;
		ushort[] array = new ushort[num];
		fixed (ushort* ptr2 = array)
		{
			void* destination = ptr2;
			Buffer.MemoryCopy(ptr, destination, num2, num2);
		}
		ptr += num2;
		int num3 = *(int*)ptr;
		ptr += 4;
		int num4 = num3 * 4;
		int[] array2 = new int[num3];
		fixed (int* ptr3 = array2)
		{
			void* destination2 = ptr3;
			Buffer.MemoryCopy(ptr, destination2, num4, num4);
		}
		ptr += num4;
		ptr += DeserializeWithFieldIds(ptr, array, array2);
		return (int)(ptr - pData);
	}

	public override int GetSerializedSizeWithoutHeader()
	{
		int num = 1029;
		int count = _featureIds.Count;
		int num2 = 2 * count;
		int num3 = 2 + num2;
		num += num3;
		int count2 = _learnedLifeSkills.Count;
		int num4 = 4 * count2;
		int num5 = 2 + num4;
		num += num5;
		int serializedSize = _avatar.GetSerializedSize();
		num += serializedSize;
		int count3 = _potentialFeatureIds.Count;
		int num6 = 2 * count3;
		int num7 = 2 + num6;
		num += num7;
		int count4 = _fameActionRecords.Count;
		int num8 = 8 * count4;
		int num9 = 2 + num8;
		num += num9;
		int serializedSize2 = _inventory.GetSerializedSize();
		num += serializedSize2;
		int count5 = _learnedCombatSkills.Count;
		int num10 = 2 * count5;
		int num11 = 2 + num10;
		num += num11;
		int count6 = _skillQualificationBonuses.Count;
		int num12 = 4 * count6;
		int num13 = 2 + num12;
		num += num13;
		int count7 = _npcTravelTargets.Count;
		int num14 = 16 * count7;
		int num15 = 2 + num14;
		num += num15;
		int num16 = 0;
		for (int i = 0; i < 8; i++)
		{
			WugKingDriveDataEx wugKingDriveDataEx = _wugKingDriveDataEx[i];
			num16 = ((wugKingDriveDataEx == null) ? (num16 + 2) : (num16 + (2 + wugKingDriveDataEx.GetSerializedSize())));
		}
		return num + num16;
	}

	public unsafe override int SerializeWithoutHeader(byte* pData)
	{
		byte* ptr = pData;
		*(int*)ptr = _id;
		ptr += 4;
		*(short*)ptr = _templateId;
		ptr += 2;
		*ptr = _creatingType;
		ptr++;
		*ptr = (byte)_gender;
		ptr++;
		*(short*)ptr = _actualAge;
		ptr += 2;
		*ptr = (byte)_birthMonth;
		ptr++;
		*ptr = (byte)_happiness;
		ptr++;
		*(short*)ptr = _baseMorality;
		ptr += 2;
		ptr += _organizationInfo.Serialize(ptr);
		*ptr = (byte)_idealSect;
		ptr++;
		*ptr = (byte)_lifeSkillTypeInterest;
		ptr++;
		*ptr = (byte)_combatSkillTypeInterest;
		ptr++;
		*ptr = (byte)_mainAttributeInterest;
		ptr++;
		*ptr = (_transgender ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (_bisexual ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (byte)_xiangshuType;
		ptr++;
		*ptr = _monkType;
		ptr++;
		ptr += _baseMainAttributes.Serialize(ptr);
		*(short*)ptr = _health;
		ptr += 2;
		*(short*)ptr = _baseMaxHealth;
		ptr += 2;
		*(short*)ptr = _disorderOfQi;
		ptr += 2;
		*ptr = (_haveLeftArm ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (_haveRightArm ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (_haveLeftLeg ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (_haveRightLeg ? ((byte)1) : ((byte)0));
		ptr++;
		ptr += _injuries.Serialize(ptr);
		*(int*)ptr = _extraNeili;
		ptr += 4;
		*ptr = (byte)_consummateLevel;
		ptr++;
		ptr += _baseLifeSkillQualifications.Serialize(ptr);
		*ptr = (byte)_lifeSkillQualificationGrowthType;
		ptr++;
		ptr += _baseCombatSkillQualifications.Serialize(ptr);
		*ptr = (byte)_combatSkillQualificationGrowthType;
		ptr++;
		ptr += _resources.Serialize(ptr);
		*(short*)ptr = _lovingItemSubType;
		ptr += 2;
		*(short*)ptr = _hatingItemSubType;
		ptr += 2;
		ptr += _fullName.Serialize(ptr);
		ptr += _monasticTitle.Serialize(ptr);
		ptr += _genome.Serialize(ptr);
		ptr += _currMainAttributes.Serialize(ptr);
		ptr += _poisoned.Serialize(ptr);
		*(int*)ptr = _currNeili;
		ptr += 4;
		*(short*)ptr = _loopingNeigong;
		ptr += 2;
		ptr += _baseNeiliAllocation.Serialize(ptr);
		ptr += _extraNeiliAllocation.Serialize(ptr);
		ptr += _baseNeiliProportionOfFiveElements.Serialize(ptr);
		*(int*)ptr = _hobbyExpirationDate;
		ptr += 4;
		*ptr = (_lovingItemRevealed ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (_hatingItemRevealed ? ((byte)1) : ((byte)0));
		ptr++;
		*ptr = (byte)_legitimateBoysCount;
		ptr++;
		ptr += _birthLocation.Serialize(ptr);
		ptr += _location.Serialize(ptr);
		if (_equipment.Length != 17)
		{
			throw new Exception("Elements count of field _equipment is not equal to declaration");
		}
		for (int i = 0; i < 17; i++)
		{
			ptr += _equipment[i].Serialize(ptr);
		}
		ptr += _eatingItems.Serialize(ptr);
		if (_equippedCombatSkills.Length != 48)
		{
			throw new Exception("Elements count of field _equippedCombatSkills is not equal to declaration");
		}
		for (int j = 0; j < 48; j++)
		{
			*(short*)(ptr + (nint)j * (nint)2) = _equippedCombatSkills[j];
		}
		ptr += 96;
		if (_combatSkillAttainmentPanels.Length != 126)
		{
			throw new Exception("Elements count of field _combatSkillAttainmentPanels is not equal to declaration");
		}
		for (int k = 0; k < 126; k++)
		{
			*(short*)(ptr + (nint)k * (nint)2) = _combatSkillAttainmentPanels[k];
		}
		ptr += 252;
		ptr += _preexistenceCharIds.Serialize(ptr);
		*ptr = _xiangshuInfection;
		ptr++;
		*(short*)ptr = _currAge;
		ptr += 2;
		*(int*)ptr = _exp;
		ptr += 4;
		*(ulong*)ptr = _externalRelationState;
		ptr += 8;
		*(int*)ptr = _kidnapperId;
		ptr += 4;
		*(int*)ptr = _leaderId;
		ptr += 4;
		*(int*)ptr = _factionId;
		ptr += 4;
		if (_extraNeiliAllocationProgress.Length != 4)
		{
			throw new Exception("Elements count of field _extraNeiliAllocationProgress is not equal to declaration");
		}
		for (int l = 0; l < 4; l++)
		{
			*(int*)(ptr + (nint)l * (nint)4) = _extraNeiliAllocationProgress[l];
		}
		ptr += 16;
		*(short*)ptr = _usedQualificationPotential;
		ptr += 2;
		int count = _featureIds.Count;
		int num = 2 * count;
		if (num > 4194300)
		{
			throw new Exception($"Size of field {"_featureIds"} must be less than {4096}KB");
		}
		*(int*)ptr = num + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count;
		ptr += 2;
		for (int m = 0; m < count; m++)
		{
			*(short*)(ptr + (nint)m * (nint)2) = _featureIds[m];
		}
		ptr += num;
		int count2 = _learnedLifeSkills.Count;
		int num2 = 4 * count2;
		if (num2 > 4194300)
		{
			throw new Exception($"Size of field {"_learnedLifeSkills"} must be less than {4096}KB");
		}
		*(int*)ptr = num2 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count2;
		ptr += 2;
		for (int n = 0; n < count2; n++)
		{
			ptr += _learnedLifeSkills[n].Serialize(ptr);
		}
		byte* ptr2 = ptr;
		ptr += 4;
		ptr += _avatar.Serialize(ptr);
		int num3 = (int)(ptr - ptr2 - 4);
		if (num3 > 4194304)
		{
			throw new Exception($"Size of field {"_avatar"} must be less than {4096}KB");
		}
		*(int*)ptr2 = num3;
		int count3 = _potentialFeatureIds.Count;
		int num4 = 2 * count3;
		if (num4 > 4194300)
		{
			throw new Exception($"Size of field {"_potentialFeatureIds"} must be less than {4096}KB");
		}
		*(int*)ptr = num4 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count3;
		ptr += 2;
		for (int num5 = 0; num5 < count3; num5++)
		{
			*(short*)(ptr + (nint)num5 * (nint)2) = _potentialFeatureIds[num5];
		}
		ptr += num4;
		int count4 = _fameActionRecords.Count;
		int num6 = 8 * count4;
		if (num6 > 4194300)
		{
			throw new Exception($"Size of field {"_fameActionRecords"} must be less than {4096}KB");
		}
		*(int*)ptr = num6 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count4;
		ptr += 2;
		for (int num7 = 0; num7 < count4; num7++)
		{
			ptr += _fameActionRecords[num7].Serialize(ptr);
		}
		byte* ptr3 = ptr;
		ptr += 4;
		ptr += _inventory.Serialize(ptr);
		int num8 = (int)(ptr - ptr3 - 4);
		if (num8 > 4194304)
		{
			throw new Exception($"Size of field {"_inventory"} must be less than {4096}KB");
		}
		*(int*)ptr3 = num8;
		int count5 = _learnedCombatSkills.Count;
		int num9 = 2 * count5;
		if (num9 > 4194300)
		{
			throw new Exception($"Size of field {"_learnedCombatSkills"} must be less than {4096}KB");
		}
		*(int*)ptr = num9 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count5;
		ptr += 2;
		for (int num10 = 0; num10 < count5; num10++)
		{
			*(short*)(ptr + (nint)num10 * (nint)2) = _learnedCombatSkills[num10];
		}
		ptr += num9;
		int count6 = _skillQualificationBonuses.Count;
		int num11 = 4 * count6;
		if (num11 > 4194300)
		{
			throw new Exception($"Size of field {"_skillQualificationBonuses"} must be less than {4096}KB");
		}
		*(int*)ptr = num11 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count6;
		ptr += 2;
		for (int num12 = 0; num12 < count6; num12++)
		{
			ptr += _skillQualificationBonuses[num12].Serialize(ptr);
		}
		int count7 = _npcTravelTargets.Count;
		int num13 = 16 * count7;
		if (num13 > 4194300)
		{
			throw new Exception($"Size of field {"_npcTravelTargets"} must be less than {4096}KB");
		}
		*(int*)ptr = num13 + 2;
		ptr += 4;
		*(ushort*)ptr = (ushort)count7;
		ptr += 2;
		for (int num14 = 0; num14 < count7; num14++)
		{
			ptr += _npcTravelTargets[num14].Serialize(ptr);
		}
		if (_wugKingDriveDataEx.Length != 8)
		{
			throw new Exception("Elements count of field _wugKingDriveDataEx is not equal to declaration");
		}
		byte* ptr4 = ptr;
		ptr += 4;
		for (int num15 = 0; num15 < 8; num15++)
		{
			WugKingDriveDataEx wugKingDriveDataEx = _wugKingDriveDataEx[num15];
			if (wugKingDriveDataEx != null)
			{
				byte* ptr5 = ptr;
				ptr += 2;
				int num16 = wugKingDriveDataEx.Serialize(ptr);
				ptr += num16;
				*(ushort*)ptr5 = (ushort)num16;
			}
			else
			{
				*(short*)ptr = 0;
				ptr += 2;
			}
		}
		int num17 = (int)(ptr - ptr4 - 4);
		if (num17 > 4194304)
		{
			throw new Exception($"Size of field {"_wugKingDriveDataEx"} must be less than {4096}KB");
		}
		*(int*)ptr4 = num17;
		return (int)(ptr - pData);
	}

	public unsafe override int DeserializeWithFieldIds(byte* pData, ushort[] fieldIds, int[] fixedFieldSizes)
	{
		byte* ptr = pData;
		for (int i = 0; i < fieldIds.Length; i++)
		{
			switch (fieldIds[i])
			{
			case 0:
				_id = *(int*)ptr;
				ptr += 4;
				break;
			case 1:
				_templateId = *(short*)ptr;
				ptr += 2;
				break;
			case 2:
				_creatingType = *ptr;
				ptr++;
				break;
			case 3:
				_gender = (sbyte)(*ptr);
				ptr++;
				break;
			case 4:
				_actualAge = *(short*)ptr;
				ptr += 2;
				break;
			case 5:
				_birthMonth = (sbyte)(*ptr);
				ptr++;
				break;
			case 6:
				_happiness = (sbyte)(*ptr);
				ptr++;
				break;
			case 7:
				_baseMorality = *(short*)ptr;
				ptr += 2;
				break;
			case 8:
				ptr += _organizationInfo.Deserialize(ptr);
				break;
			case 9:
				_idealSect = (sbyte)(*ptr);
				ptr++;
				break;
			case 10:
				_lifeSkillTypeInterest = (sbyte)(*ptr);
				ptr++;
				break;
			case 11:
				_combatSkillTypeInterest = (sbyte)(*ptr);
				ptr++;
				break;
			case 12:
				_mainAttributeInterest = (sbyte)(*ptr);
				ptr++;
				break;
			case 13:
				_transgender = *ptr != 0;
				ptr++;
				break;
			case 14:
				_bisexual = *ptr != 0;
				ptr++;
				break;
			case 15:
				_xiangshuType = (sbyte)(*ptr);
				ptr++;
				break;
			case 16:
				_monkType = *ptr;
				ptr++;
				break;
			case 18:
				ptr += _baseMainAttributes.Deserialize(ptr);
				break;
			case 19:
				_health = *(short*)ptr;
				ptr += 2;
				break;
			case 20:
				_baseMaxHealth = *(short*)ptr;
				ptr += 2;
				break;
			case 21:
				_disorderOfQi = *(short*)ptr;
				ptr += 2;
				break;
			case 22:
				_haveLeftArm = *ptr != 0;
				ptr++;
				break;
			case 23:
				_haveRightArm = *ptr != 0;
				ptr++;
				break;
			case 24:
				_haveLeftLeg = *ptr != 0;
				ptr++;
				break;
			case 25:
				_haveRightLeg = *ptr != 0;
				ptr++;
				break;
			case 26:
				ptr += _injuries.Deserialize(ptr);
				break;
			case 27:
				_extraNeili = *(int*)ptr;
				ptr += 4;
				break;
			case 28:
				_consummateLevel = (sbyte)(*ptr);
				ptr++;
				break;
			case 30:
				ptr += _baseLifeSkillQualifications.Deserialize(ptr);
				break;
			case 31:
				_lifeSkillQualificationGrowthType = (sbyte)(*ptr);
				ptr++;
				break;
			case 32:
				ptr += _baseCombatSkillQualifications.Deserialize(ptr);
				break;
			case 33:
				_combatSkillQualificationGrowthType = (sbyte)(*ptr);
				ptr++;
				break;
			case 34:
				ptr += _resources.Deserialize(ptr);
				break;
			case 35:
				_lovingItemSubType = *(short*)ptr;
				ptr += 2;
				break;
			case 36:
				_hatingItemSubType = *(short*)ptr;
				ptr += 2;
				break;
			case 37:
				ptr += _fullName.Deserialize(ptr);
				break;
			case 38:
				ptr += _monasticTitle.Deserialize(ptr);
				break;
			case 42:
				ptr += _genome.Deserialize(ptr);
				break;
			case 43:
				ptr += _currMainAttributes.Deserialize(ptr);
				break;
			case 44:
				ptr += _poisoned.Deserialize(ptr);
				break;
			case 45:
				_currNeili = *(int*)ptr;
				ptr += 4;
				break;
			case 46:
				_loopingNeigong = *(short*)ptr;
				ptr += 2;
				break;
			case 47:
				ptr += _baseNeiliAllocation.Deserialize(ptr);
				break;
			case 48:
				ptr += _extraNeiliAllocation.Deserialize(ptr);
				break;
			case 49:
				ptr += _baseNeiliProportionOfFiveElements.Deserialize(ptr);
				break;
			case 50:
				_hobbyExpirationDate = *(int*)ptr;
				ptr += 4;
				break;
			case 51:
				_lovingItemRevealed = *ptr != 0;
				ptr++;
				break;
			case 52:
				_hatingItemRevealed = *ptr != 0;
				ptr++;
				break;
			case 53:
				_legitimateBoysCount = (sbyte)(*ptr);
				ptr++;
				break;
			case 54:
				ptr += _birthLocation.Deserialize(ptr);
				break;
			case 55:
				ptr += _location.Deserialize(ptr);
				break;
			case 56:
			{
				if (_equipment.Length != 17)
				{
					throw new Exception("Elements count of field _equipment is not equal to declaration");
				}
				for (int num17 = 0; num17 < 17; num17++)
				{
					ItemKey itemKey = default(ItemKey);
					ptr += itemKey.Deserialize(ptr);
					_equipment[num17] = itemKey;
				}
				break;
			}
			case 58:
				ptr += _eatingItems.Deserialize(ptr);
				break;
			case 60:
			{
				if (_equippedCombatSkills.Length != 48)
				{
					throw new Exception("Elements count of field _equippedCombatSkills is not equal to declaration");
				}
				for (int num16 = 0; num16 < 48; num16++)
				{
					_equippedCombatSkills[num16] = *(short*)(ptr + (nint)num16 * (nint)2);
				}
				ptr += 96;
				break;
			}
			case 61:
			{
				if (_combatSkillAttainmentPanels.Length != 126)
				{
					throw new Exception("Elements count of field _combatSkillAttainmentPanels is not equal to declaration");
				}
				for (int num15 = 0; num15 < 126; num15++)
				{
					_combatSkillAttainmentPanels[num15] = *(short*)(ptr + (nint)num15 * (nint)2);
				}
				ptr += 252;
				break;
			}
			case 63:
				ptr += _preexistenceCharIds.Deserialize(ptr);
				break;
			case 64:
				_xiangshuInfection = *ptr;
				ptr++;
				break;
			case 65:
				_currAge = *(short*)ptr;
				ptr += 2;
				break;
			case 66:
				_exp = *(int*)ptr;
				ptr += 4;
				break;
			case 67:
				_externalRelationState = *(ulong*)ptr;
				ptr += 8;
				break;
			case 68:
				_kidnapperId = *(int*)ptr;
				ptr += 4;
				break;
			case 69:
				_leaderId = *(int*)ptr;
				ptr += 4;
				break;
			case 70:
				_factionId = *(int*)ptr;
				ptr += 4;
				break;
			case 72:
			{
				if (_extraNeiliAllocationProgress.Length != 4)
				{
					throw new Exception("Elements count of field _extraNeiliAllocationProgress is not equal to declaration");
				}
				for (int num14 = 0; num14 < 4; num14++)
				{
					_extraNeiliAllocationProgress[num14] = *(int*)(ptr + (nint)num14 * (nint)4);
				}
				ptr += 16;
				break;
			}
			case 73:
				_usedQualificationPotential = *(short*)ptr;
				ptr += 2;
				break;
			case 17:
			{
				ptr += 4;
				ushort num12 = *(ushort*)ptr;
				ptr += 2;
				_featureIds.Clear();
				for (int num13 = 0; num13 < num12; num13++)
				{
					_featureIds.Add(*(short*)(ptr + (nint)num13 * (nint)2));
				}
				ptr += 2 * num12;
				break;
			}
			case 29:
			{
				ptr += 4;
				ushort num10 = *(ushort*)ptr;
				ptr += 2;
				_learnedLifeSkills.Clear();
				for (int num11 = 0; num11 < num10; num11++)
				{
					LifeSkillItem item4 = default(LifeSkillItem);
					ptr += item4.Deserialize(ptr);
					_learnedLifeSkills.Add(item4);
				}
				break;
			}
			case 39:
				ptr += 4;
				ptr += _avatar.Deserialize(ptr);
				break;
			case 40:
			{
				ptr += 4;
				ushort num8 = *(ushort*)ptr;
				ptr += 2;
				_potentialFeatureIds.Clear();
				for (int num9 = 0; num9 < num8; num9++)
				{
					_potentialFeatureIds.Add(*(short*)(ptr + (nint)num9 * (nint)2));
				}
				ptr += 2 * num8;
				break;
			}
			case 41:
			{
				ptr += 4;
				ushort num7 = *(ushort*)ptr;
				ptr += 2;
				_fameActionRecords.Clear();
				for (int n = 0; n < num7; n++)
				{
					FameActionRecord item3 = default(FameActionRecord);
					ptr += item3.Deserialize(ptr);
					_fameActionRecords.Add(item3);
				}
				break;
			}
			case 57:
				ptr += 4;
				ptr += _inventory.Deserialize(ptr);
				break;
			case 59:
			{
				ptr += 4;
				ushort num6 = *(ushort*)ptr;
				ptr += 2;
				_learnedCombatSkills.Clear();
				for (int m = 0; m < num6; m++)
				{
					_learnedCombatSkills.Add(*(short*)(ptr + (nint)m * (nint)2));
				}
				ptr += 2 * num6;
				break;
			}
			case 62:
			{
				ptr += 4;
				ushort num5 = *(ushort*)ptr;
				ptr += 2;
				_skillQualificationBonuses.Clear();
				for (int l = 0; l < num5; l++)
				{
					SkillQualificationBonus item2 = default(SkillQualificationBonus);
					ptr += item2.Deserialize(ptr);
					_skillQualificationBonuses.Add(item2);
				}
				break;
			}
			case 71:
			{
				ptr += 4;
				ushort num4 = *(ushort*)ptr;
				ptr += 2;
				_npcTravelTargets.Clear();
				for (int k = 0; k < num4; k++)
				{
					NpcTravelTarget item = default(NpcTravelTarget);
					ptr += item.Deserialize(ptr);
					_npcTravelTargets.Add(item);
				}
				break;
			}
			case 74:
			{
				if (_wugKingDriveDataEx.Length != 8)
				{
					throw new Exception("Elements count of field _wugKingDriveDataEx is not equal to declaration");
				}
				ptr += 4;
				for (int j = 0; j < 8; j++)
				{
					ushort num3 = *(ushort*)ptr;
					ptr += 2;
					if (num3 > 0)
					{
						WugKingDriveDataEx wugKingDriveDataEx = _wugKingDriveDataEx[j];
						if (wugKingDriveDataEx != null)
						{
							ptr += wugKingDriveDataEx.Deserialize(ptr);
							continue;
						}
						wugKingDriveDataEx = new WugKingDriveDataEx();
						ptr += wugKingDriveDataEx.Deserialize(ptr);
						_wugKingDriveDataEx[j] = wugKingDriveDataEx;
					}
					else
					{
						_wugKingDriveDataEx[j] = null;
					}
				}
				break;
			}
			default:
				if (i < fixedFieldSizes.Length)
				{
					int num = fixedFieldSizes[i];
					ptr += num;
				}
				else
				{
					int num2 = *(int*)ptr;
					ptr += 4;
					ptr += num2;
				}
				break;
			}
		}
		return (int)(ptr - pData);
	}

	public bool TryGetWugKingDriveData(sbyte wugType, out WugKingDriveDataEx driveData)
	{
		if (_wugKingDriveDataEx == null)
		{
			driveData = null;
			return false;
		}
		driveData = _wugKingDriveDataEx[wugType];
		if (driveData == null)
		{
			return false;
		}
		return true;
	}

	public void SetWugKingDriveData(DataContext context, sbyte wugType, sbyte driveType, int startDate)
	{
		if (_wugKingDriveDataEx == null)
		{
			_wugKingDriveDataEx = new WugKingDriveDataEx[8];
		}
		_wugKingDriveDataEx[wugType] = new WugKingDriveDataEx(driveType, startDate);
		SetWugKingDriveDataEx(_wugKingDriveDataEx, context);
	}

	public void ClearWugKingDriveData(sbyte wugType)
	{
		if (_wugKingDriveDataEx == null)
		{
			_wugKingDriveDataEx = new WugKingDriveDataEx[8];
		}
		_wugKingDriveDataEx[wugType] = new WugKingDriveDataEx(0, -1);
	}

	public sbyte GetWugKingSlotIndex(sbyte wugType)
	{
		for (sbyte b = 0; b < 9; b++)
		{
			ItemKey itemKey = _eatingItems.Get(b);
			if (EatingItems.IsWugKing(itemKey))
			{
				MedicineItem medicineItem = Config.Medicine.Instance[itemKey.TemplateId];
				if (medicineItem.WugType == wugType)
				{
					return b;
				}
			}
		}
		return -1;
	}

	public bool IsWugKingDriveActive(sbyte wugType, int currentDate, int durationMonths)
	{
		if (!TryGetWugKingDriveData(wugType, out var driveData))
		{
			return false;
		}
		if (driveData.DriveType == 0)
		{
			return false;
		}
		if (GetWugKingSlotIndex(wugType) < 0)
		{
			return false;
		}
		int num = currentDate - driveData.StartDate;
		return num < durationMonths;
	}

	public bool CanDriveWugKing(sbyte wugType, int currentDate, int cooldownMonths = 6)
	{
		if (GetWugKingSlotIndex(wugType) < 0)
		{
			return false;
		}
		if (!TryGetWugKingDriveData(wugType, out var driveData))
		{
			return true;
		}
		int num = currentDate - driveData.StartDate;
		return num >= cooldownMonths;
	}

	public int GetIceSilkwormWugKingFlawModify()
	{
		if (!IsWugKingDriveActive(5, DomainManager.World.GetCurrDate(), 3))
		{
			return 0;
		}
		if (!TryGetWugKingDriveData(5, out var driveData))
		{
			return 0;
		}
		return (driveData.DriveType == 1) ? (-2) : 2;
	}

	public int GetIceSilkwormWugKingAcupointModify()
	{
		if (!IsWugKingDriveActive(5, DomainManager.World.GetCurrDate(), 3))
		{
			return 0;
		}
		if (!TryGetWugKingDriveData(5, out var driveData))
		{
			return 0;
		}
		return (driveData.DriveType == 1) ? (-2) : 2;
	}

	public unsafe ProtagonistFeatureRelatedStatus OfflineCreateProtagonist(short templateId, short orgMemberId, ProtagonistCreationInfo info, DataContext context)
	{
		IRandomSource random = context.Random;
		CharacterItem characterItem = Config.Character.Instance[templateId];
		if ((string.IsNullOrEmpty(info.Surname) || string.IsNullOrEmpty(info.GivenName)) && info.InscribedChar == null)
		{
			throw new Exception("Surname and given name can neither be null nor empty");
		}
		int num = ((info.Surname != null) ? DomainManager.World.RegisterCustomText(context, info.Surname) : (-1));
		int num2 = ((info.GivenName != null) ? DomainManager.World.RegisterCustomText(context, info.GivenName) : (-1));
		bool flag = num >= 0 && num2 >= 0;
		_fullName = (flag ? new FullName(num, num2, -1, -1, -1, -1) : new FullName((num2 >= 0) ? num2 : num, -1, -1));
		_monasticTitle = new MonasticTitle(-1, -1);
		_actualAge = info.Age;
		_currAge = _actualAge;
		_birthMonth = info.InscribedChar?.BirthMonth ?? info.BirthMonth;
		_health = short.MaxValue;
		_baseMaxHealth = info.InscribedChar?.BaseMaxHealth ?? GenerateProtagonistMaxHealth(context.Random);
		_happiness = 0;
		_baseMorality = info.InscribedChar?.Morality ?? info.Morality;
		_location = Location.Invalid;
		sbyte orgTemplateId = _organizationInfo.OrgTemplateId;
		short settlementIdByOrgTemplateId = DomainManager.Organization.GetSettlementIdByOrgTemplateId(orgTemplateId);
		_organizationInfo = new OrganizationInfo(orgTemplateId, _organizationInfo.Grade, principal: true, settlementIdByOrgTemplateId);
		_avatar = info.InscribedChar?.Avatar ?? info.Avatar;
		if (_gender != _avatar.GetGender())
		{
			_transgender = true;
		}
		if (random.CheckPercentProb(20))
		{
			_bisexual = true;
		}
		_loopingNeigong = -1;
		if (info.CustomPreset == null || !info.CustomPreset.NeiliProportion.CheckValid())
		{
			OfflineInitializeBaseNeiliProportionOfFiveElements();
		}
		else
		{
			_baseNeiliProportionOfFiveElements = info.CustomPreset.NeiliProportion;
		}
		_resources.Initialize();
		_resources.Items[0] = 50;
		_resources.Items[6] = 990;
		OfflineCreateEquipmentAndInventoryItems(context, characterItem, AgeGroup.GetAgeGroup(_actualAge));
		OfflineReplaceProtagonistClothing(context, info.ClothingTemplateId);
		(TemplateKey, int)[] protagonistInitialItems = ProtagonistInitialItems;
		for (int i = 0; i < protagonistInitialItems.Length; i++)
		{
			(TemplateKey, int) tuple = protagonistInitialItems[i];
			OfflineCreateInventoryOnCharacterCreation(context, tuple.Item1.ItemType, tuple.Item1.TemplateId, tuple.Item2);
		}
		_eatingItems.Initialize();
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		List<GameData.Domains.CombatSkill.CombatSkill> combatSkills = OfflineCreateCombatSkills(random, characterItem.PresetCombatSkills);
		if (info.CustomPreset != null)
		{
			_baseMainAttributes = info.CustomPreset.MainAttributes;
			_baseLifeSkillQualifications = info.CustomPreset.LifeSkillQualifications;
			_baseCombatSkillQualifications = info.CustomPreset.CombatSkillQualifications;
			_lifeSkillQualificationGrowthType = info.CustomPreset.LifeSkillQualificationGrowthType;
			_combatSkillQualificationGrowthType = info.CustomPreset.CombatSkillQualificationGrowthType;
		}
		else if (info.InscribedChar != null)
		{
			_baseMainAttributes = info.InscribedChar.BaseMainAttributes;
			_baseLifeSkillQualifications = info.InscribedChar.BaseLifeSkillQualifications;
			_baseCombatSkillQualifications = info.InscribedChar.BaseCombatSkillQualifications;
			_lifeSkillQualificationGrowthType = info.InscribedChar.LifeSkillQualificationGrowthType;
			_combatSkillQualificationGrowthType = info.InscribedChar.CombatSkillQualificationGrowthType;
		}
		else
		{
			OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[orgMemberId];
			_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, organizationMemberItem.Grade, organizationMemberItem.MainAttributesAdjust);
			_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, organizationMemberItem.Grade, organizationMemberItem.LifeSkillsAdjust);
			_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, organizationMemberItem.Grade, organizationMemberItem.CombatSkillsAdjust);
			_lifeSkillQualificationGrowthType = (sbyte)random.Next(3);
			_combatSkillQualificationGrowthType = (sbyte)random.Next(3);
		}
		if (info.InscribedChar != null)
		{
			_skillQualificationBonuses.Add(info.InscribedChar.InnateSkillQualificationBonuses[0]);
			_skillQualificationBonuses.Add(info.InscribedChar.InnateSkillQualificationBonuses[1]);
		}
		else
		{
			_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
			_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		}
		short num3 = (short)(40 + random.Next(21));
		if (_baseLifeSkillQualifications.Items[7] < num3)
		{
			_baseLifeSkillQualifications.Items[7] = num3;
		}
		(_lovingItemSubType, _hatingItemSubType) = GenerateRandomHobby(random);
		OfflineGenerateRandomIdealSect(random);
		ProtagonistFeatureRelatedStatus result = OfflineApplyProtagonistFeaturesAndGenome(context, info, combatSkills);
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = -1;
		return result;
	}

	public void OfflineCreateCharacterFromInscription(DataContext context, CreateIntelligentCharacterModification mod, InscribedCharacter inscribedChar, OrganizationInfo targetOrgInfo)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(targetOrgInfo);
		OrganizationItem orgConfig = Config.Organization.Instance[targetOrgInfo.OrgTemplateId];
		CharacterItem template = Template;
		int num = ((inscribedChar.Surname != null) ? DomainManager.World.RegisterCustomText(context, inscribedChar.Surname) : (-1));
		int num2 = ((inscribedChar.GivenName != null) ? DomainManager.World.RegisterCustomText(context, inscribedChar.GivenName) : (-1));
		_fullName = ((num >= 0 && num2 >= 0) ? new FullName(num, num2, -1, -1, -1, -1) : new FullName((num2 >= 0) ? num2 : num, -1, -1));
		_monasticTitle = new MonasticTitle(-1, -1);
		_organizationInfo = targetOrgInfo;
		_avatar = new AvatarData(inscribedChar.Avatar);
		_currAge = inscribedChar.CurrAge;
		_actualAge = inscribedChar.ActualAge;
		_birthMonth = inscribedChar.BirthMonth;
		_gender = inscribedChar.Gender;
		_baseMorality = inscribedChar.Morality;
		_baseMaxHealth = inscribedChar.BaseMaxHealth;
		_health = short.MaxValue;
		_baseMainAttributes = inscribedChar.BaseMainAttributes;
		_baseCombatSkillQualifications = inscribedChar.BaseCombatSkillQualifications;
		_baseLifeSkillQualifications = inscribedChar.BaseLifeSkillQualifications;
		_combatSkillQualificationGrowthType = inscribedChar.CombatSkillQualificationGrowthType;
		_lifeSkillQualificationGrowthType = inscribedChar.LifeSkillQualificationGrowthType;
		_skillQualificationBonuses.AddRange(inscribedChar.InnateSkillQualificationBonuses);
		_featureIds.Add(CharacterDomain.GetBirthdayFeatureId(_birthMonth));
		_featureIds.Add(209);
		_featureIds.Add(196);
		if (inscribedChar.FeatureIds != null)
		{
			_featureIds.AddRange(inscribedChar.FeatureIds);
		}
		_featureIds.Sort(CharacterFeatureHelper.FeatureComparer);
		IRandomSource random = context.Random;
		OfflineCreateGenome(random, null, null, null);
		(_lovingItemSubType, _hatingItemSubType) = GenerateRandomHobby(random);
		OfflineGenerateRandomIdealSect(random);
		_loopingNeigong = -1;
		OfflineInitializeBaseNeiliProportionOfFiveElements();
		int num3 = CalcAgeInfluence(random, this, orgMemberConfig);
		_extraNeili = orgMemberConfig.Neili * num3 / 100;
		_consummateLevel = (sbyte)(orgMemberConfig.ConsummateLevel * num3 / 100);
		sbyte ageGroup = AgeGroup.GetAgeGroup(_actualAge);
		OfflineCreateEquipmentAndInventoryItems(mod, Template, ageGroup);
		OfflineAddPresetOrgMemberEquipmentAndInventoryItems(context, mod, orgMemberConfig, ageGroup);
		OfflineCreateResources(random, orgMemberConfig.TemplateId, 20);
		_eatingItems.Initialize();
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		OfflineCreateCombatSkills(random, template.PresetCombatSkills, mod);
		OfflineAddPresetOrgMemberCombatSkills(context, mod, orgConfig, orgMemberConfig, num3);
		OfflineCreateInitialLifeSkills(random, orgMemberConfig);
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = -1;
	}

	public List<GameData.Domains.CombatSkill.CombatSkill> OfflineCreatePresetCharacter(short templateId, DataContext context)
	{
		IRandomSource random = context.Random;
		CharacterItem characterItem = Config.Character.Instance[templateId];
		if (characterItem.CreatingType != 0 && characterItem.CreatingType != 3)
		{
			throw new Exception($"Not allow to create preset character by templateId: {templateId}");
		}
		_monasticTitle = new MonasticTitle(-1, -1);
		_actualAge = characterItem.ActualAge;
		_currAge = ((characterItem.InitCurrAge >= 0) ? characterItem.InitCurrAge : _actualAge);
		_birthMonth = ((characterItem.BirthMonth >= 0) ? characterItem.BirthMonth : ((sbyte)random.Next(12)));
		if (_gender == -1)
		{
			_gender = Gender.GetRandom(random);
		}
		sbyte orgTemplateId = _organizationInfo.OrgTemplateId;
		short settlementIdByOrgTemplateId = DomainManager.Organization.GetSettlementIdByOrgTemplateId(orgTemplateId);
		_organizationInfo = new OrganizationInfo(orgTemplateId, _organizationInfo.Grade, principal: true, settlementIdByOrgTemplateId);
		_avatar = AvatarManager.Instance.GetRandomAvatar(random, _gender, _transgender, characterItem.PresetBodyType, characterItem.BaseAttraction);
		if (!string.IsNullOrEmpty(characterItem.AvatarDataPath))
		{
			AvatarData avatarData = AvatarDataLoader.Load(characterItem.AvatarDataPath);
			if (avatarData != null)
			{
				_avatar = avatarData;
			}
		}
		CharacterCreation.CreateFeatures(context.Random, this);
		OfflineCreateGenome(context.Random, null, null, null);
		_loopingNeigong = -1;
		NeiliProportionOfFiveElements presetNeiliProportionOfFiveElements = characterItem.PresetNeiliProportionOfFiveElements;
		if (presetNeiliProportionOfFiveElements.SumCheck() > 0)
		{
			_baseNeiliProportionOfFiveElements = presetNeiliProportionOfFiveElements;
		}
		else
		{
			OfflineInitializeBaseNeiliProportionOfFiveElements();
		}
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		OfflineCreateEquipmentAndInventoryItems(context, characterItem, AgeGroup.GetAgeGroup(_actualAge));
		List<GameData.Domains.CombatSkill.CombatSkill> result = OfflineCreateCombatSkills(random, characterItem.PresetCombatSkills);
		OfflineCreatePresetLifeSkillsByGradeConfig();
		_eatingItems.Initialize();
		if (_idealSect <= 0)
		{
			OfflineGenerateRandomIdealSect(random);
		}
		if (_lifeSkillTypeInterest < 0)
		{
			_lifeSkillTypeInterest = (sbyte)random.Next(16);
		}
		if (_combatSkillTypeInterest < 0)
		{
			_combatSkillTypeInterest = (sbyte)random.Next(14);
		}
		if (_mainAttributeInterest < 0)
		{
			_mainAttributeInterest = (sbyte)random.Next(6);
		}
		_birthLocation = Location.Invalid;
		_location = Location.Invalid;
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = -1;
		return result;
	}

	public void OfflineSetSrcCharId(int charId)
	{
		Tester.Assert(DomainManager.Character.IsTemporaryIntelligentCharacter(_id));
		_srcCharId = charId;
	}

	public void OfflineSetCopySource(int charId)
	{
		_eatingItems.Initialize();
		_injuries.Initialize();
		_poisoned.Initialize();
		_inventory.Items.Clear();
		_equipment = new ItemKey[17];
		for (int i = 0; i < 17; i++)
		{
			_equipment[i] = ItemKey.Invalid;
		}
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = charId;
	}

	public void OfflineCreateIntelligentCharacter(DataContext context, CreateIntelligentCharacterModification mod, ref IntelligentCharacterCreationInfo info)
	{
		IRandomSource random = context.Random;
		CharacterItem characterItem = Config.Character.Instance[info.CharTemplateId];
		if (characterItem.CreatingType != 1)
		{
			throw new Exception($"Not allow to create intelligent character by templateId: {info.CharTemplateId}");
		}
		sbyte b = info.OrgInfo.OrgTemplateId;
		bool flag = info.Location.AreaId == 138 && b == 38;
		if (flag)
		{
			sbyte taiwuVillageStateTemplateId = DomainManager.World.GetTaiwuVillageStateTemplateId();
			b = MapState.Instance[taiwuVillageStateTemplateId].SectID;
		}
		short memberId = OrganizationDomain.GetMemberId(b, info.OrgInfo.Grade);
		OrganizationItem organizationItem = Config.Organization.Instance[b];
		OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[memberId];
		_organizationInfo = info.OrgInfo;
		_monasticTitle = new MonasticTitle(-1, -1);
		OfflineCreateRandomName(context, ref info, mod, (info.Race >= 0) ? info.Race : characterItem.Race);
		_actualAge = ((info.Age >= 0) ? info.Age : GenerateRandomAge(random));
		_currAge = _actualAge;
		_birthMonth = ((info.BirthMonth >= 0) ? info.BirthMonth : ((characterItem.BirthMonth >= 0) ? characterItem.BirthMonth : ((sbyte)random.Next(12))));
		_health = short.MaxValue;
		_baseMaxHealth = GenerateRandomMaxHealth(random);
		int num = CalcAgeInfluence(random, this, organizationMemberItem);
		_happiness = (sbyte)random.Next(-59, 60);
		_birthLocation = info.Location;
		_location = info.Location;
		if (info.DestinyType >= 0)
		{
			DestinyTypeItem destinyTypeItem = DestinyType.Instance[info.DestinyType];
			_baseMorality = (short)random.Next(destinyTypeItem.MoralityRange[0], destinyTypeItem.MoralityRange[1]);
			info.GrowingSectGrade = (sbyte)random.Next(destinyTypeItem.OrganizationGradeRange[0], destinyTypeItem.OrganizationGradeRange[1]);
		}
		else if (organizationItem.MainMorality != short.MinValue && random.CheckPercentProb(60))
		{
			int value = organizationItem.MainMorality + random.Next(301) - 150;
			_baseMorality = (short)Math.Clamp(value, -500, 500);
		}
		else
		{
			_baseMorality = (short)(random.Next(1001) - 500);
		}
		if (info.Gender != -1)
		{
			_gender = info.Gender;
			_transgender = info.Transgender;
		}
		else if (random.CheckPercentProb(3))
		{
			_transgender = true;
		}
		if (random.CheckPercentProb(10))
		{
			_bisexual = true;
		}
		if (ProfessionSkillHandle.BuddhistMonkSkill_IsDirectedSamsaraCharacter(mod.ReincarnationCharId))
		{
			if (DomainManager.Character.TryGetDeadCharacter(mod.ReincarnationCharId, out var character))
			{
				_gender = character.Gender;
				_transgender = _gender != character.Avatar.Gender;
			}
			else
			{
				AdaptableLog.Warning($"[Debug] Creation Intelligent Character {mod.ReincarnationCharId}. Cannot find dead character.");
			}
		}
		OfflineCreateAttractionAndAvatar(context, characterItem.PresetBodyType, ref info, -1);
		CharacterCreation.CreateFeatures(random, this, ref info);
		if (info.SpecifyGenome)
		{
			_genome = info.Genome;
		}
		else
		{
			OfflineCreateGenome(random, info.Mother, info.PregnantState, info.ActualFather);
		}
		if (_lifeSkillTypeInterest < 0)
		{
			_lifeSkillTypeInterest = (sbyte)random.Next(16);
		}
		if (_combatSkillTypeInterest < 0)
		{
			_combatSkillTypeInterest = (sbyte)random.Next(14);
		}
		if (_mainAttributeInterest < 0)
		{
			_mainAttributeInterest = (sbyte)random.Next(6);
		}
		if (_idealSect <= 0)
		{
			OfflineGenerateRandomIdealSect(random);
		}
		(short, short) tuple = GenerateRandomHobby(random);
		_lovingItemSubType = tuple.Item1;
		_hatingItemSubType = tuple.Item2;
		sbyte growingSectGrade = CharacterCreation.CalcGrowingSectGradeAndAssignWeights(context.Random, ref info, _idealSect);
		if (info.GrowingSectGrade < 0)
		{
			info.GrowingSectGrade = growingSectGrade;
		}
		mod.GrowingSectGrade = info.GrowingSectGrade;
		_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, ref info);
		_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, ref info);
		_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, ref info);
		_lifeSkillQualificationGrowthType = ((info.LifeSkillQualificationGrowthType < 0) ? ((sbyte)random.Next(3)) : info.LifeSkillQualificationGrowthType);
		_combatSkillQualificationGrowthType = ((info.CombatSkillQualificationGrowthType < 0) ? ((sbyte)random.Next(3)) : info.CombatSkillQualificationGrowthType);
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_loopingNeigong = -1;
		OfflineInitializeBaseNeiliProportionOfFiveElements();
		_extraNeili = organizationMemberItem.Neili * num / 100;
		_consummateLevel = (sbyte)(organizationMemberItem.ConsummateLevel * num / 100);
		sbyte ageGroup = AgeGroup.GetAgeGroup(_actualAge);
		OfflineCreateEquipmentAndInventoryItems(mod, characterItem, ageGroup);
		if (flag)
		{
			OfflineAddPresetOrgMemberEquipmentAndInventoryItems(context, mod, OrganizationDomain.GetOrgMemberConfig(b, (sbyte)(_organizationInfo.Grade / 2)), ageGroup);
		}
		else
		{
			OfflineAddPresetOrgMemberEquipmentAndInventoryItems(context, mod, organizationMemberItem, ageGroup);
		}
		OfflineCreateResources(random, memberId, 20);
		_eatingItems.Initialize();
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		OfflineCreateCombatSkills(random, characterItem.PresetCombatSkills, mod);
		if (info.InitializeSectSkills)
		{
			OfflineAddPresetOrgMemberCombatSkills(context, mod, organizationItem, organizationMemberItem, num);
		}
		if (ageGroup != 0 && info.InitializeSectSkills)
		{
			OfflineCreateInitialLifeSkills(random, organizationMemberItem);
		}
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = -1;
	}

	public void OfflineCreateTemporaryIntelligentCharacter(DataContext context, CreateIntelligentCharacterModification mod, ref IntelligentCharacterCreationInfo info, ref TemporaryIntelligentCharacterCreationInfo tmpInfo)
	{
		IRandomSource random = context.Random;
		CharacterItem characterItem = Config.Character.Instance[info.CharTemplateId];
		if (characterItem.CreatingType != 1)
		{
			throw new Exception($"Not allow to create intelligent character by templateId: {info.CharTemplateId}");
		}
		sbyte orgTemplateId = info.OrgInfo.OrgTemplateId;
		short memberId = OrganizationDomain.GetMemberId(orgTemplateId, info.OrgInfo.Grade);
		OrganizationItem organizationItem = Config.Organization.Instance[orgTemplateId];
		OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[memberId];
		_organizationInfo = info.OrgInfo;
		_monasticTitle = new MonasticTitle(-1, -1);
		OfflineCreateRandomName(context, ref info, mod, characterItem.Race);
		_actualAge = ((info.Age >= 0) ? info.Age : GenerateRandomAge(random));
		_currAge = _actualAge;
		_birthMonth = ((characterItem.BirthMonth >= 0) ? characterItem.BirthMonth : ((sbyte)random.Next(12)));
		_happiness = tmpInfo.Happiness ?? ((sbyte)random.Next(-59, 60));
		_health = short.MaxValue;
		_baseMaxHealth = GenerateRandomMaxHealth(random);
		_location = info.Location;
		if (tmpInfo.Morality.HasValue)
		{
			_baseMorality = tmpInfo.Morality.Value;
		}
		else if (organizationItem.MainMorality != short.MinValue && random.CheckPercentProb(60))
		{
			int value = organizationItem.MainMorality + random.Next(301) - 150;
			_baseMorality = (short)Math.Clamp(value, -500, 500);
		}
		else
		{
			_baseMorality = (short)(random.Next(1001) - 500);
		}
		if (random.CheckPercentProb(3))
		{
			_transgender = true;
		}
		if (random.CheckPercentProb(20))
		{
			_bisexual = true;
		}
		OfflineCreateAttractionAndAvatar(context, characterItem.PresetBodyType, ref info, tmpInfo.HaveHair);
		CharacterCreation.CreateFeatures(random, this, ref info);
		if (info.SpecifyGenome)
		{
			_genome = info.Genome;
		}
		else
		{
			OfflineCreateGenome(random, info.Mother, info.PregnantState, info.ActualFather);
		}
		int num = Math.Clamp(CalcAgeInfluence(random, this, organizationMemberItem), 75, 100);
		if (_lifeSkillTypeInterest < 0)
		{
			_lifeSkillTypeInterest = (sbyte)random.Next(16);
		}
		if (_combatSkillTypeInterest < 0)
		{
			_combatSkillTypeInterest = (sbyte)random.Next(14);
		}
		if (_mainAttributeInterest < 0)
		{
			_mainAttributeInterest = (sbyte)random.Next(6);
		}
		if (_idealSect <= 0)
		{
			OfflineGenerateRandomIdealSect(random);
		}
		(_lovingItemSubType, _hatingItemSubType) = GenerateRandomHobby(random);
		if (tmpInfo.LovingItemSubType.HasValue)
		{
			_lovingItemSubType = tmpInfo.LovingItemSubType.Value;
		}
		if (tmpInfo.HatingItemSubType.HasValue)
		{
			_hatingItemSubType = tmpInfo.HatingItemSubType.Value;
		}
		if (_lovingItemSubType == _hatingItemSubType)
		{
			if (tmpInfo.LovingItemSubType.HasValue)
			{
				_hatingItemSubType = -1;
			}
			else if (tmpInfo.HatingItemSubType.HasValue)
			{
				_lovingItemSubType = -1;
			}
		}
		sbyte growingSectGrade = CharacterCreation.CalcGrowingSectGradeAndAssignWeights(context.Random, ref info, _idealSect);
		if (info.GrowingSectGrade < 0)
		{
			info.GrowingSectGrade = growingSectGrade;
		}
		mod.GrowingSectGrade = info.GrowingSectGrade;
		_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, ref info);
		_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, ref info);
		_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, ref info);
		_lifeSkillQualificationGrowthType = ((info.LifeSkillQualificationGrowthType < 0) ? ((sbyte)random.Next(3)) : info.LifeSkillQualificationGrowthType);
		_combatSkillQualificationGrowthType = ((info.CombatSkillQualificationGrowthType < 0) ? ((sbyte)random.Next(3)) : info.CombatSkillQualificationGrowthType);
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		if (tmpInfo.CombatSkillQualifications != null)
		{
			for (sbyte b = 0; b < 14; b++)
			{
				if (tmpInfo.CombatSkillQualifications[b] > 0)
				{
					_baseCombatSkillQualifications[b] = tmpInfo.CombatSkillQualifications[b];
				}
			}
		}
		_loopingNeigong = -1;
		OfflineInitializeBaseNeiliProportionOfFiveElements();
		_extraNeili = organizationMemberItem.Neili * num / 100;
		_consummateLevel = tmpInfo.ConsummateLevel ?? ((sbyte)(organizationMemberItem.ConsummateLevel * num / 100));
		sbyte ageGroup = AgeGroup.GetAgeGroup(_actualAge);
		OfflineCreateEquipmentAndInventoryItems(mod, characterItem, ageGroup);
		OfflineAddPresetOrgMemberEquipmentAndInventoryItems(context, mod, organizationMemberItem, ageGroup);
		OfflineCreateResources(random, memberId, 20);
		_eatingItems.Initialize();
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		OfflineCreateCombatSkills(random, characterItem.PresetCombatSkills, mod);
		if (info.InitializeSectSkills)
		{
			OfflineAddPresetOrgMemberCombatSkills(context, mod, organizationItem, organizationMemberItem, num);
		}
		if (ageGroup != 0 && info.InitializeSectSkills)
		{
			OfflineCreateInitialLifeSkills(random, organizationMemberItem);
		}
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		_srcCharId = -1;
	}

	public List<GameData.Domains.CombatSkill.CombatSkill> OfflineCreateRandomEnemy(DataContext context, short templateId, short randomEnemyTemplateId = -1)
	{
		IRandomSource random = context.Random;
		CharacterItem characterItem = Config.Character.Instance[templateId];
		if (characterItem.CreatingType != 2)
		{
			throw new Exception($"Not allow to create random enemy by templateId: {templateId}");
		}
		if (_gender == -1)
		{
			_gender = Gender.GetRandom(random);
		}
		_monasticTitle = new MonasticTitle(-1, -1);
		_actualAge = GenerateRandomAge(random, characterItem.ActualAge);
		_currAge = ((characterItem.InitCurrAge >= 0) ? characterItem.InitCurrAge : _actualAge);
		_birthMonth = ((characterItem.BirthMonth >= 0) ? characterItem.BirthMonth : ((sbyte)random.Next(12)));
		_health = short.MaxValue;
		_baseMaxHealth = GenerateRandomMaxHealth(random);
		sbyte orgTemplateId = _organizationInfo.OrgTemplateId;
		short settlementIdByOrgTemplateId = DomainManager.Organization.GetSettlementIdByOrgTemplateId(orgTemplateId);
		_organizationInfo = new OrganizationInfo(orgTemplateId, _organizationInfo.Grade, principal: true, settlementIdByOrgTemplateId);
		sbyte b = characterItem.PresetBodyType;
		if (b < 0)
		{
			b = BodyType.GetRandom(random);
		}
		short num = characterItem.BaseAttraction;
		if (num < 0)
		{
			num = GenerateRandomAttraction(random, -1);
		}
		_avatar = AvatarManager.Instance.GetRandomAvatar(random, _gender, _transgender, b, num);
		CharacterCreation.CreateFeatures(random, this);
		OfflineCreateGenome(context.Random, null, null, null);
		RandomEnemyItem randomEnemyItem = RandomEnemy.Instance[(randomEnemyTemplateId >= 0) ? randomEnemyTemplateId : characterItem.RandomEnemyId];
		List<(OrganizationItem, OrganizationMemberItem)> relatedSectAndMembers = GetRelatedSectAndMembers(random, randomEnemyItem, _organizationInfo.Grade);
		short[] randomEnemyMainAttributesAdjust = CharacterCreation.GetRandomEnemyMainAttributesAdjust(random, relatedSectAndMembers);
		short[] randomEnemyLifeSkillsAdjust = CharacterCreation.GetRandomEnemyLifeSkillsAdjust(random, relatedSectAndMembers);
		short[] randomEnemyCombatSkillsAdjust = CharacterCreation.GetRandomEnemyCombatSkillsAdjust(random, relatedSectAndMembers);
		_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, _organizationInfo.Grade, randomEnemyMainAttributesAdjust);
		_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, _organizationInfo.Grade, randomEnemyLifeSkillsAdjust);
		_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, _organizationInfo.Grade, randomEnemyCombatSkillsAdjust);
		_lifeSkillQualificationGrowthType = (sbyte)random.Next(3);
		_combatSkillQualificationGrowthType = (sbyte)random.Next(3);
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_skillQualificationBonuses.Add(GenerateRandomInnateSkillQualificationBonus(context));
		_loopingNeigong = -1;
		OfflineInitializeBaseNeiliProportionOfFiveElements();
		sbyte ageGroup = AgeGroup.GetAgeGroup(_actualAge);
		OfflineCreateEquipmentAndInventoryItems(context, characterItem, ageGroup);
		OfflineAddRandomEnemyPresetOrgMemberEquipmentAndInventoryItems(context, randomEnemyItem, relatedSectAndMembers);
		_eatingItems.Initialize();
		CombatSkillHelper.InitializeEquippedSkills(_equippedCombatSkills);
		CombatSkillAttainmentPanelsHelper.Initialize(_combatSkillAttainmentPanels);
		List<GameData.Domains.CombatSkill.CombatSkill> list = OfflineCreateRandomEnemyCombatSkills(random, randomEnemyItem, characterItem.PresetCombatSkills);
		OfflineAddRandomEnemyOrgMemberCombatSkills(context, randomEnemyItem, relatedSectAndMembers, list);
		if (relatedSectAndMembers.Count > 0)
		{
			int num2 = 0;
			for (int i = 0; i < relatedSectAndMembers.Count; i++)
			{
				num2 += relatedSectAndMembers[i].Item2.LifeSkillGradeLimit;
			}
			sbyte skillGradeLimit = (sbyte)(num2 / relatedSectAndMembers.Count);
			OfflineCreateInitialLifeSkills(random, randomEnemyLifeSkillsAdjust, skillGradeLimit);
		}
		_location = Location.Invalid;
		if (_idealSect <= 0)
		{
			OfflineGenerateRandomIdealSect(random);
		}
		if (_lifeSkillTypeInterest < 0)
		{
			_lifeSkillTypeInterest = (sbyte)random.Next(16);
		}
		if (_combatSkillTypeInterest < 0)
		{
			_combatSkillTypeInterest = (sbyte)random.Next(14);
		}
		if (_mainAttributeInterest < 0)
		{
			_mainAttributeInterest = (sbyte)random.Next(6);
		}
		_kidnapperId = -1;
		_leaderId = -1;
		_factionId = -1;
		return list;
	}

	public void OfflineSetCloseFriendFields(DataContext context, short morality)
	{
		_organizationInfo.Grade = 0;
		_featureIds.Clear();
		_potentialFeatureIds.Clear();
		_featureIds.Add(164);
		_featureIds.Add(685);
		_bisexual = false;
		Genome.EraseAffectedRecessiveTraits(ref _genome);
		_baseMorality = morality;
	}

	public void RemoveUnequippedCombatSkills(DataContext context, sbyte retainingProb = 25)
	{
		HashSet<short> hashSet = new HashSet<short>();
		CombatSkillEquipment combatSkillEquipment = GetCombatSkillEquipment();
		combatSkillEquipment.GetValidSkills(hashSet);
		List<short> list = new List<short>(_learnedCombatSkills.Count);
		int i = 0;
		for (int count = _learnedCombatSkills.Count; i < count; i++)
		{
			short num = _learnedCombatSkills[i];
			if (hashSet.Contains(num))
			{
				list.Add(num);
				continue;
			}
			if (CollectionUtils.Contains(_combatSkillAttainmentPanels, num))
			{
				list.Add(num);
				continue;
			}
			CombatSkillKey objectId = new CombatSkillKey(_id, num);
			GameData.Domains.CombatSkill.CombatSkill element_CombatSkills = DomainManager.CombatSkill.GetElement_CombatSkills(objectId);
			if (element_CombatSkills.GetObtainedNeili() > 0 || context.Random.CheckPercentProb(retainingProb))
			{
				list.Add(num);
			}
			else
			{
				DomainManager.CombatSkill.RemoveCombatSkill(_id, num);
			}
		}
		_learnedCombatSkills.Clear();
		_learnedCombatSkills.AddRange(list);
		SetLearnedCombatSkills(_learnedCombatSkills, context);
	}

	public void AddEquipmentAndInventoryItems(DataContext context, PresetEquipmentItem[] equipment, List<PresetInventoryItem> inventory)
	{
		OfflineAddEquipmentAndInventoryItems(context, equipment, inventory);
		SetEquipment(_equipment, context);
		SetInventory(_inventory, context);
	}

	public void AddSkillBooksAndWeapons(DataContext context, List<InventoryCombatSkillBookParams> skillBooks, HashSet<short> skillWeaponIds)
	{
		OfflineAddSkillBooksAndWeapons(context, skillBooks, skillWeaponIds);
		SetInventory(_inventory, context);
	}

	public void RemoveUnequippedEquipment(DataContext context)
	{
		_itemsToBeDeleted.Clear();
		foreach (KeyValuePair<ItemKey, int> item in _inventory.Items)
		{
			item.Deconstruct(out var key, out var _);
			ItemKey itemKey = key;
			EquipmentBase equipmentBase = DomainManager.Item.TryGetBaseEquipment(itemKey);
			if (equipmentBase != null)
			{
				_itemsToBeDeleted.Add(itemKey);
			}
		}
		int i = 0;
		for (int count = _itemsToBeDeleted.Count; i < count; i++)
		{
			ItemKey itemKey2 = _itemsToBeDeleted[i];
			_inventory.OfflineRemove(itemKey2);
			DomainManager.Item.RemoveItem(context, itemKey2);
		}
		SetInventory(_inventory, context);
	}

	public void OfflineSetId(int id)
	{
		_id = id;
	}

	public void OfflineSetGenderInfo(sbyte gender, bool transgender)
	{
		_gender = gender;
		_transgender = transgender;
	}

	public void OfflineSetAvatar(AvatarData avatar)
	{
		_avatar = avatar;
	}

	public void OfflineSetTemplateId(short templateId)
	{
		_templateId = templateId;
	}

	public void OfflineSetCreatingType(byte creatingType)
	{
		_creatingType = creatingType;
	}

	public void OfflineSetXiangshuType(sbyte xiangshuType)
	{
		_xiangshuType = xiangshuType;
	}

	public void OfflineSetBirthLocation(Location location)
	{
		_birthLocation = location;
	}

	public unsafe void OfflineSetPreexistenceCharId(DataContext context, int reincarnationCharId, bool ignoreBonusFeature = false)
	{
		DeadCharacter deadCharacter = DomainManager.Character.GetDeadCharacter(reincarnationCharId);
		ref PreexistenceCharIds preexistenceCharIds = ref deadCharacter.PreexistenceCharIds;
		int num = deadCharacter.FeatureIds.FindIndex(IsReincarnationBonusFeature);
		if (num >= 0)
		{
			OfflineAddFeature(deadCharacter.FeatureIds[num], removeMutexFeature: true);
		}
		OfflineInheritPreexistenceCharFeatures(context.Random, deadCharacter.FeatureIds);
		if (preexistenceCharIds.Count < 9)
		{
			PreexistenceCharIds preexistenceCharIds2 = preexistenceCharIds;
			preexistenceCharIds2.Add(context.Random, reincarnationCharId);
			_preexistenceCharIds = preexistenceCharIds2;
			if (_preexistenceCharIds.Count != 9 || ignoreBonusFeature)
			{
				return;
			}
			int num2 = 0;
			for (int i = 0; i < preexistenceCharIds.Count; i++)
			{
				int num3 = preexistenceCharIds.CharIds[i];
				if (num3 >= 0)
				{
					DeadCharacter deadCharacter2 = DomainManager.Character.TryGetDeadCharacter(num3);
					if (deadCharacter2 != null)
					{
						num2 = ((deadCharacter2.FameType != 3 && deadCharacter2.FameType != -2) ? (num2 + ((deadCharacter2.FameType > 3) ? 1 : (-1))) : (num2 + (context.Random.NextBool() ? 1 : (-1))));
					}
				}
			}
			short num4 = ((num2 >= 0) ? ((short)context.Random.Next(232, 237)) : ((short)context.Random.Next(237, 242)));
			AdaptableLog.Info($"Reincarnation bonus feature {CharacterFeature.Instance[num4].Name} is added to character {this} with diff {num2}");
			OfflineAddFeature(num4, removeMutexFeature: true);
		}
		else
		{
			DomainManager.Character.RenewPreexistence(context, reincarnationCharId, ref preexistenceCharIds);
			_preexistenceCharIds = preexistenceCharIds;
		}
	}

	public void OfflineInheritPreexistenceCharFeatures(IRandomSource randomSource, List<short> featureIds)
	{
		Span<short> span = stackalloc short[featureIds.Count];
		SpanList<short> spanList = span;
		foreach (short featureId2 in featureIds)
		{
			if (CharacterFeature.Instance[featureId2].InheritableThroughSamsara)
			{
				spanList.Add(featureId2);
			}
		}
		if (spanList.Count <= 0)
		{
			return;
		}
		int num = randomSource.Next(3) + 1;
		for (int i = 0; i < num; i++)
		{
			if (spanList.Count <= 0)
			{
				break;
			}
			int index = randomSource.Next(spanList.Count);
			short featureId = spanList[index];
			spanList.SwapRemove(index);
			OfflineAddFeature(featureId, removeMutexFeature: true, removeLowerOnly: true);
		}
	}

	internal void ClearPreexistenceCharIds(DataContext context)
	{
		_preexistenceCharIds.Reset();
		SetModifiedAndInvalidateInfluencedCache(63, context);
	}

	public void OfflineCreateRandomName(IRandomSource random, int customSurnameId = -1, int customGivenNameId = -1)
	{
		if (Config.Character.Instance[_templateId].Race == 0)
		{
			if (_gender == 0)
			{
				_fullName = CharacterDomain.GenerateRandomHanName(random, customSurnameId, -1, _gender, -1);
			}
			else
			{
				_fullName = CharacterDomain.GenerateRandomHanName(random, customSurnameId, -1, _gender, 0);
			}
		}
		else
		{
			_fullName = CharacterDomain.GenerateRandomZangName(random, _gender);
		}
	}

	internal void SetCharacterUnamedStatus(DataContext context, bool unamed)
	{
		if (unamed)
		{
			_fullName.Type |= 16;
		}
		else
		{
			_fullName.Type &= -17;
		}
		SetFullName(_fullName, context);
	}

	public void OfflineRecreateByGrowingSect(IRandomSource random, sbyte growingOrgTemplateId, sbyte growingGrade)
	{
		OrganizationMemberItem orgMemberConfig = OrganizationDomain.GetOrgMemberConfig(growingOrgTemplateId, growingGrade);
		_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, growingGrade, orgMemberConfig.MainAttributesAdjust);
		_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, growingGrade, orgMemberConfig.LifeSkillsAdjust);
		_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, growingGrade, orgMemberConfig.CombatSkillsAdjust);
		_lifeSkillQualificationGrowthType = (sbyte)random.Next(3);
		_combatSkillQualificationGrowthType = (sbyte)random.Next(3);
	}

	public void RecreateMainAttributes(DataContext context, sbyte growingOrgTemplateId, sbyte growingGrade)
	{
		IRandomSource random = context.Random;
		short index = ChooseGrowingSectMember(random, growingOrgTemplateId, growingGrade);
		OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[index];
		_baseMainAttributes = CharacterCreation.CreateMainAttributes(random, growingGrade, organizationMemberItem.MainAttributesAdjust);
		SetBaseMainAttributes(_baseMainAttributes, context);
	}

	public void RecreateCombatSkillQualifications(DataContext context, sbyte growingOrgTemplateId, sbyte growingGrade)
	{
		IRandomSource random = context.Random;
		short index = ChooseGrowingSectMember(random, growingOrgTemplateId, growingGrade);
		OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[index];
		_baseCombatSkillQualifications = CharacterCreation.CreateCombatSkillQualifications(random, growingGrade, organizationMemberItem.CombatSkillsAdjust);
		SetBaseCombatSkillQualifications(ref _baseCombatSkillQualifications, context);
	}

	public void RecreateLifeSkillQualifications(DataContext context, sbyte growingOrgTemplateId, sbyte growingGrade)
	{
		IRandomSource random = context.Random;
		short index = ChooseGrowingSectMember(random, growingOrgTemplateId, growingGrade);
		OrganizationMemberItem organizationMemberItem = OrganizationMember.Instance[index];
		_baseLifeSkillQualifications = CharacterCreation.CreateLifeSkillQualifications(random, growingGrade, organizationMemberItem.LifeSkillsAdjust);
		SetBaseLifeSkillQualifications(ref _baseLifeSkillQualifications, context);
	}

	public void RecreateFeatures(DataContext context, int positiveFeatureRate, sbyte featureMedalType)
	{
		for (int num = _featureIds.Count - 1; num >= 0; num--)
		{
			short num2 = _featureIds[num];
			CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[num2];
			if (characterFeatureItem.Basic && characterFeatureItem.MutexGroupId != 168)
			{
				_featureIds.Remove(num2);
			}
		}
		_potentialFeatureIds.Clear();
		int num3 = CharacterCreation.GenerateRandomBasicFeaturesCount(context.Random);
		if (num3 <= 0)
		{
			return;
		}
		bool isProtagonist = _id == DomainManager.Taiwu.GetTaiwuCharId();
		Dictionary<short, short> dictionary = new Dictionary<short, short>(16);
		IRandomSource random = context.Random;
		int num4 = positiveFeatureRate;
		dictionary.Add(168, -1);
		for (int i = 0; i < num3; i++)
		{
			if (random.CheckPercentProb(num4))
			{
				sbyte medalType = featureMedalType;
				if (featureMedalType != 3 && !context.Random.CheckPercentProb(60))
				{
					medalType = 3;
				}
				var (key, num5) = CharacterDomain.GetRandomBasicFeature(random, isProtagonist, _gender, isPositive: true, medalType, dictionary, 3);
				if (num5 >= 0)
				{
					dictionary.Add(key, num5);
					num4 -= 20;
				}
			}
			else
			{
				var (key2, num6) = CharacterDomain.GetRandomBasicFeature(random, isProtagonist, _gender, isPositive: false, dictionary);
				if (num6 >= 0)
				{
					dictionary.Add(key2, num6);
					num4 += 20;
				}
			}
		}
		int num7 = ((GetAgeGroup() == 2) ? (-1) : _actualAge);
		foreach (KeyValuePair<short, short> item in dictionary)
		{
			short value = item.Value;
			if (value >= 0)
			{
				if (num7 >= 0 && CharacterFeature.Instance[value].Mergeable)
				{
					_potentialFeatureIds.Add(value);
				}
				else
				{
					_featureIds.Add(value);
				}
			}
		}
		if (num7 >= 0)
		{
			int num8 = _potentialFeatureIds.Count * num7 / 16;
			for (int j = 0; j < num8; j++)
			{
				_featureIds.Add(_potentialFeatureIds[j]);
			}
		}
		SetFeatureIds(_featureIds, context);
		SetPotentialFeatureIds(_potentialFeatureIds, context);
	}

	public void RecreateFeaturesByUpgradeCount(DataContext context, int upgradeCount, sbyte featureMedalType)
	{
		Dictionary<short, short> dictionary = ObjectPool<Dictionary<short, short>>.Instance.Get();
		List<short> list = ObjectPool<List<short>>.Instance.Get();
		List<short> list2 = ObjectPool<List<short>>.Instance.Get();
		bool isProtagonist = _id == DomainManager.Taiwu.GetTaiwuCharId();
		for (int i = 0; i < upgradeCount; i++)
		{
			dictionary.Clear();
			list.Clear();
			list2.Clear();
			List<short> list3;
			if (featureMedalType != 3)
			{
				foreach (short featureId in _featureIds)
				{
					CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[featureId];
					if (!characterFeatureItem.Basic || characterFeatureItem.MutexGroupId == 168)
					{
						continue;
					}
					if (CharacterFeatureHelper.CalcFeatureMedalValue(new short[1] { featureId }, featureMedalType) > 0)
					{
						if ((characterFeatureItem.IsGood() && !characterFeatureItem.IsHighest()) || characterFeatureItem.IsBad())
						{
							list.Add(featureId);
						}
					}
					else if ((characterFeatureItem.IsGood() && !characterFeatureItem.IsHighest()) || characterFeatureItem.IsBad())
					{
						list2.Add(featureId);
					}
				}
				list3 = ((list.Count == 0) ? list2 : ((list2.Count == 0) ? list : (context.Random.CheckPercentProb(60) ? list : list2)));
			}
			else
			{
				foreach (short featureId2 in _featureIds)
				{
					CharacterFeatureItem characterFeatureItem2 = CharacterFeature.Instance[featureId2];
					if (characterFeatureItem2.Basic && characterFeatureItem2.MutexGroupId != 168 && ((characterFeatureItem2.IsGood() && !characterFeatureItem2.IsHighest()) || characterFeatureItem2.IsBad()))
					{
						list.Add(featureId2);
					}
				}
				list3 = list;
			}
			if (list3.Count == 0)
			{
				sbyte medalType = featureMedalType;
				if (featureMedalType == 3)
				{
					medalType = (sbyte)context.Random.Next(0, 3);
				}
				foreach (short featureId3 in _featureIds)
				{
					CharacterFeatureItem characterFeatureItem3 = CharacterFeature.Instance[featureId3];
					short mutexGroupId = characterFeatureItem3.MutexGroupId;
					dictionary.Add(mutexGroupId, featureId3);
				}
				var (num, num2) = CharacterDomain.GetRandomBasicFeature(context.Random, isProtagonist, _gender, isPositive: true, medalType, dictionary, 1);
				if (num2 >= 0)
				{
					_featureIds.Add(num2);
				}
				continue;
			}
			short randomElement = context.Random.GetRandomElement(list3);
			CharacterFeatureItem config = CharacterFeature.Instance[randomElement];
			int index = _featureIds.IndexOf(randomElement);
			if (config.IsGood())
			{
				CharacterFeatureItem characterFeatureItem4 = config.Upgrade();
				if (characterFeatureItem4 != null)
				{
					_featureIds[index] = characterFeatureItem4.TemplateId;
				}
			}
			else
			{
				CharacterFeatureItem characterFeatureItem4 = config.Degrade();
				if (characterFeatureItem4 != null)
				{
					_featureIds[index] = characterFeatureItem4.TemplateId;
				}
				else
				{
					_featureIds.RemoveAt(index);
				}
			}
		}
		SetFeatureIds(_featureIds, context);
		ObjectPool<Dictionary<short, short>>.Instance.Return(dictionary);
		ObjectPool<List<short>>.Instance.Return(list);
		ObjectPool<List<short>>.Instance.Return(list2);
	}

	public static short GenerateRandomAge(IRandomSource random)
	{
		return (short)RedzenHelper.NormalDistribute(random, 30f, 6.667f, 10, 50);
	}

	public static short GenerateRandomAge(IRandomSource random, short baseAge)
	{
		return (short)Math.Max(16, random.Next(baseAge - 5, baseAge + 6));
	}

	public static bool IsXiangshuMinion(short templateId)
	{
		return templateId >= 366 && templateId <= 374;
	}

	public static bool IsRighteous(short templateId)
	{
		CharacterItem item = Config.Character.Instance.GetItem(templateId);
		return item != null && item.OrganizationInfo.OrgTemplateId == 18;
	}

	public static bool IsReincarnationBonusFeature(short featureId)
	{
		switch (featureId)
		{
		case 232:
		case 233:
		case 234:
		case 235:
		case 236:
		case 237:
		case 238:
		case 239:
		case 240:
		case 241:
			return true;
		default:
			return false;
		}
	}

	public static bool IsPositiveReincarnationBonusFeature(short featureId)
	{
		return featureId >= 232 && featureId <= 236;
	}

	public static bool IsNegativeReincarnationBonusFeature(short featureId)
	{
		return featureId >= 237 && featureId <= 241;
	}

	public static bool IsProfessionReincarnationBonusFeature(short featureId)
	{
		return featureId >= 242 && featureId <= 261;
	}

	public static bool IsProfessionPositiveReincarnationBonusFeature(short featureId)
	{
		switch (featureId)
		{
		case 242:
		case 243:
		case 244:
		case 245:
		case 246:
		case 252:
		case 253:
		case 254:
		case 255:
		case 256:
			return true;
		default:
			return false;
		}
	}

	public static bool IsProfessionNegativeReincarnationBonusFeature(short featureId)
	{
		switch (featureId)
		{
		case 247:
		case 248:
		case 249:
		case 250:
		case 251:
		case 257:
		case 258:
		case 259:
		case 260:
		case 261:
			return true;
		default:
			return false;
		}
	}

	private void OfflineCreateRandomName(DataContext context, ref IntelligentCharacterCreationInfo info, CreateIntelligentCharacterModification mod, sbyte race)
	{
		if (race == 0)
		{
			if (info.ReferenceFullName.Type != 0)
			{
				_fullName = CharacterDomain.GenerateRandomHanName(context.Random, info.ReferenceFullName.GetCustomSurnameId(), info.ReferenceFullName.GetSurnameId(), _gender, -1);
				return;
			}
			FullName mainParentFullName = GetMainParentFullName(ref info, mod.CreateMotherRelation, mod.CreateFatherRelation);
			int customSurnameId = mainParentFullName.GetCustomSurnameId();
			short surnameId = mainParentFullName.GetSurnameId();
			if (_gender == 0)
			{
				_fullName = CharacterDomain.GenerateRandomHanName(context.Random, customSurnameId, surnameId, _gender, -1);
				return;
			}
			int elderBrothersCount = GetElderBrothersCount(ref info, mod);
			_fullName = CharacterDomain.GenerateRandomHanName(context.Random, customSurnameId, surnameId, _gender, elderBrothersCount);
			if (elderBrothersCount < 0)
			{
				return;
			}
			if (elderBrothersCount == 0)
			{
				if (_fullName.GivenNameGroupId == 0)
				{
					mod.Father = info.Father;
					mod.FathersLegitimateBoysCount = 1;
				}
				else
				{
					mod.Father = info.Father;
					mod.FathersLegitimateBoysCount = -1;
				}
			}
			else
			{
				mod.Father = info.Father;
				mod.FathersLegitimateBoysCount = (sbyte)(elderBrothersCount + 1);
			}
		}
		else
		{
			_fullName = CharacterDomain.GenerateRandomZangName(context.Random, _gender);
		}
	}

	private static FullName GetMainParentFullName(ref IntelligentCharacterCreationInfo info, bool createMotherRelation, bool createFatherRelation)
	{
		if (createMotherRelation && !createFatherRelation)
		{
			return info.Mother.GetFullName();
		}
		if (info.Father != null)
		{
			return info.Father.GetFullName();
		}
		if (info.DeadFather != null)
		{
			return info.DeadFather.FullName;
		}
		return default(FullName);
	}

	private static int GetElderBrothersCount(ref IntelligentCharacterCreationInfo info, CreateIntelligentCharacterModification mod)
	{
		if (info.Father == null || info.Mother == null)
		{
			return -1;
		}
		HashSet<int> relatedCharIds = DomainManager.Character.GetRelatedCharIds(info.FatherCharId, 1024);
		if (!relatedCharIds.Contains(info.MotherCharId))
		{
			return -1;
		}
		if (info.MultipleBirthCount > 1)
		{
			mod.Father = info.Father;
			mod.FathersLegitimateBoysCount = -1;
			return -1;
		}
		sbyte legitimateBoysCount = info.Father.GetLegitimateBoysCount();
		if (legitimateBoysCount >= 5)
		{
			mod.Father = info.Father;
			mod.FathersLegitimateBoysCount = -1;
			return -1;
		}
		return legitimateBoysCount;
	}

	private void OfflineCreateAttractionAndAvatar(DataContext context, sbyte bodyType, ref IntelligentCharacterCreationInfo info, sbyte haveHair = -1)
	{
		if (bodyType < 0)
		{
			bodyType = BodyType.GetRandom(context.Random);
		}
		if (info.BaseAttraction >= 0)
		{
			if (info.Avatar != null)
			{
				_avatar = info.Avatar;
				if (_transgender)
				{
					_avatar.ChangeGender(Gender.Flip(_gender));
				}
			}
			else
			{
				_avatar = AvatarManager.Instance.GetRandomAvatar(context.Random, _gender, _transgender, bodyType, info.BaseAttraction);
			}
			if (haveHair > 0)
			{
				AvatarGroup avatarGroup = AvatarManager.Instance.GetAvatarGroup(_avatar.AvatarId);
				short frontHairId;
				short backHairId;
				if (haveHair == 1)
				{
					(frontHairId, backHairId) = avatarGroup.GetRandomHairsNoSkinHead(context.Random);
				}
				else
				{
					(frontHairId, backHairId) = avatarGroup.GetHairsSkinHead(context.Random);
				}
				_avatar.FrontHairId = frontHairId;
				_avatar.BackHairId = backHairId;
			}
		}
		else if (info.MotherCharId >= 0 || info.ActualFatherCharId >= 0)
		{
			AvatarData mother = info.Mother?.GetAvatar();
			AvatarData father = info.ActualFather?.GetAvatar() ?? info.ActualDeadFather?.Avatar;
			_avatar = AvatarManager.Instance.GetRandomAvatar(context.Random, _gender, _transgender, bodyType, father, mother);
		}
		else
		{
			sbyte attractionType = (sbyte)((_organizationInfo.OrgTemplateId != 16 && context.Random.CheckPercentProb(20)) ? _organizationInfo.Grade : (-1));
			short baseAttraction = GenerateRandomAttraction(context.Random, attractionType);
			_avatar = AvatarManager.Instance.GetRandomAvatar(context.Random, _gender, _transgender, bodyType, baseAttraction);
		}
	}

	private void OfflineCreateInitialLifeSkills(IRandomSource random, OrganizationMemberItem orgMemberCfg)
	{
		OfflineCreateInitialLifeSkills(random, orgMemberCfg.LifeSkillsAdjust, orgMemberCfg.LifeSkillGradeLimit);
	}

	private unsafe void OfflineCreateInitialLifeSkills(IRandomSource random, short[] lifeSkillsAdjust, sbyte skillGradeLimit)
	{
		for (sbyte b = 0; b < lifeSkillsAdjust.Length; b++)
		{
			short num = lifeSkillsAdjust[b];
			if (num > 0)
			{
				int num2 = 0;
				short num3 = _baseLifeSkillQualifications.Items[b];
				int num4 = num + 100;
				for (int i = 0; i < skillGradeLimit; i++)
				{
					short skillTemplateId = Config.LifeSkillType.Instance[b].SkillList[i];
					short readingAttainmentRequirement = SkillGradeData.Instance[i].ReadingAttainmentRequirement;
					num2 += 5 * (i + 1);
					int num5 = ((i > 8) ? (num2 * 2) : ((i > 5) ? (num2 / 2) : ((i > 2) ? (num2 / 4) : 0)));
					int num6 = num3 * (100 + num5) / 100;
					if (!random.CheckPercentProb(num6 * num4 / readingAttainmentRequirement))
					{
						break;
					}
					LifeSkillItem item = new LifeSkillItem(skillTemplateId);
					item.SetRandomPagesRead(random, 5);
					_learnedLifeSkills.Add(item);
				}
			}
		}
	}

	private void OfflineCreatePresetLifeSkillsByGradeConfig()
	{
		sbyte[] learnedLifeSkillGrades = Config.Character.Instance[_templateId].LearnedLifeSkillGrades;
		List<LifeSkillItem> list = ((_learnedLifeSkills.Count > 0) ? _learnedLifeSkills : null);
		if (list != null)
		{
			_learnedLifeSkills = new List<LifeSkillItem>();
		}
		for (sbyte b = 0; b < 16; b++)
		{
			sbyte b2 = learnedLifeSkillGrades[b];
			if (b2 >= 0)
			{
				for (sbyte b3 = 0; b3 <= b2; b3++)
				{
					short skillTemplateId = Config.LifeSkillType.Instance[b].SkillList[b3];
					_learnedLifeSkills.Add(new LifeSkillItem(skillTemplateId)
					{
						ReadingState = 31
					});
				}
			}
		}
		if (list == null)
		{
			return;
		}
		if (_learnedLifeSkills.Count != 0)
		{
			foreach (LifeSkillItem item in list)
			{
				if (FindLearnedLifeSkillIndex(item.SkillTemplateId) < 0)
				{
					_learnedLifeSkills.Add(item);
				}
			}
			return;
		}
		_learnedLifeSkills.AddRange(list);
	}

	private static int GetCurrAdjust(IRandomSource random, short[] adjusts, sbyte index, sbyte abnormalProb)
	{
		if (adjusts == null)
		{
			return 0;
		}
		if (abnormalProb > 0 && random.CheckPercentProb(abnormalProb))
		{
			return 0;
		}
		return adjusts[index];
	}

	private unsafe void OfflineCreateResources(IRandomSource random, short orgMemberId, sbyte abnormalOrgAttributesProb)
	{
		short[] adjusts = ((orgMemberId >= 0) ? OrganizationDomain.GetMemberResourcesAdjust(orgMemberId) : null);
		sbyte abnormalProb = (sbyte)(random.CheckPercentProb(abnormalOrgAttributesProb) ? random.Next(101) : 0);
		int gainResourcePercent = DomainManager.World.GetGainResourcePercent(12);
		int characterResourcesCreateRate = DomainManager.World.GetChallengeModeData().GetCharacterResourcesCreateRate();
		for (sbyte b = 0; b < 8; b++)
		{
			int num = ((b == 7) ? 100 : 200);
			int normalDistributedRangedValue = RedzenHelper.GetNormalDistributedRangedValue(random, num, num * 2);
			int currAdjust = GetCurrAdjust(random, adjusts, b, abnormalProb);
			normalDistributedRangedValue = normalDistributedRangedValue * (100 + currAdjust) / 100;
			normalDistributedRangedValue = normalDistributedRangedValue * gainResourcePercent / 100;
			normalDistributedRangedValue = normalDistributedRangedValue * characterResourcesCreateRate / 100;
			_resources.Items[b] = ((normalDistributedRangedValue > 0) ? normalDistributedRangedValue : 0);
		}
	}

	private static SkillQualificationBonus GenerateRandomInnateSkillQualificationBonus(DataContext context)
	{
		IRandomSource random = context.Random;
		int num = random.Next(2);
		int num2 = ((num == 0) ? random.Next(16) : random.Next(14));
		int num3 = RedzenHelper.SkewDistribute(context.Random, 7f, 1.5f, 2f, 3, 15);
		return new SkillQualificationBonus((sbyte)num, (sbyte)num2, (sbyte)num3, -1);
	}

	private static short GenerateRandomMaxHealth(IRandomSource random)
	{
		int characterLifeSpanFactor = DomainManager.World.GetCharacterLifeSpanFactor();
		int num = characterLifeSpanFactor / 2 * 12;
		int num2 = characterLifeSpanFactor * 12;
		float mean = (float)(num + num2) / 2f;
		float stdDev = (float)(num2 - num) / 6f;
		return (short)RedzenHelper.NormalDistribute(random, mean, stdDev, num, num2);
	}

	private static short GenerateProtagonistMaxHealth(IRandomSource random)
	{
		int characterLifeSpanFactor = DomainManager.World.GetCharacterLifeSpanFactor();
		int num = characterLifeSpanFactor * 3 / 4;
		int num2 = num + random.Next(5, 15) * characterLifeSpanFactor / 100;
		return (short)(num2 * 12 + random.Next(12));
	}

	private static short GenerateRandomAttraction(IRandomSource random, sbyte attractionType = -1)
	{
		if (attractionType >= 0)
		{
			return (short)(attractionType * 100 + random.Next(100));
		}
		return (short)RedzenHelper.SkewDistribute(random, 350f, 152.2f, 1.5714285f, 0, 900);
	}

	private static (short lovingItemSubType, short hatingItemSubType) GenerateRandomHobby(IRandomSource random)
	{
		short num = ItemSubType.GetRandom(random);
		short num2 = ItemSubType.GetRandom(random);
		if (!ItemSubType.IsHobbyType(num))
		{
			num = -1;
		}
		if (!ItemSubType.IsHobbyType(num2))
		{
			num2 = -1;
		}
		if (num == num2 && num != -1)
		{
			if (random.CheckPercentProb(50))
			{
				num = -1;
			}
			else
			{
				num2 = -1;
			}
		}
		return (num, num2);
	}

	private void OfflineGenerateRandomIdealSect(IRandomSource random)
	{
		if (Template.IdealSect == 0)
		{
			_idealSect = -1;
			return;
		}
		List<sbyte> randomIdealSects = Template.RandomIdealSects;
		_idealSect = ((randomIdealSects != null && randomIdealSects.Count > 0) ? randomIdealSects.GetRandom(random) : ((sbyte)((Template.IdealSect > 0) ? Template.IdealSect : (-1))));
	}

	private void OfflineCreateProtagonistRandomFeatures(DataContext context, List<short> inscribedFeatureIds, bool addFeatureLongevity)
	{
		if (inscribedFeatureIds != null)
		{
			int i = 0;
			for (int count = inscribedFeatureIds.Count; i < count; i++)
			{
				_featureIds.Add(inscribedFeatureIds[i]);
			}
		}
		_featureIds.Add(CharacterDomain.GetBirthdayFeatureId(_birthMonth));
		if (addFeatureLongevity)
		{
			_featureIds.Add(686);
		}
		if (inscribedFeatureIds == null)
		{
			FeatureCreationContext featureCreationContext = new FeatureCreationContext(this);
			featureCreationContext.IsProtagonist = true;
			FeatureCreationContext creationContext = featureCreationContext;
			CharacterCreation.CreateFeatures(context.Random, ref creationContext);
			return;
		}
		if (addFeatureLongevity)
		{
			CharacterDomain.GenerateLongevityFeatures(context.Random, _gender, _featureIds);
		}
		_featureIds.Add(196);
		_featureIds.Add(209);
		_featureIds.Sort(CharacterFeatureHelper.FeatureComparer);
	}

	private void OfflineCreateGenome(IRandomSource randomSource, Character mother, PregnantState pregnantState, Character father)
	{
		if (pregnantState != null)
		{
			if (pregnantState.FatherId >= 0)
			{
				Genome.Inherit(randomSource, ref mother.GetGenome(), ref pregnantState.FatherGenome, ref _genome);
				return;
			}
			Genome genome = default(Genome);
			Genome.CreateRandom(randomSource, ref genome);
			Genome.Inherit(randomSource, ref mother.GetGenome(), ref genome, ref _genome);
		}
		else
		{
			GenomeHelper.Inherit(randomSource, mother, father, ref _genome);
		}
	}

	private List<GameData.Domains.CombatSkill.CombatSkill> OfflineCreateCombatSkills(IRandomSource random, List<PresetCombatSkill> presetCombatSkills)
	{
		int count = presetCombatSkills.Count;
		List<GameData.Domains.CombatSkill.CombatSkill> list = new List<GameData.Domains.CombatSkill.CombatSkill>(count);
		for (int i = 0; i < count; i++)
		{
			PresetCombatSkill presetSkill = presetCombatSkills[i];
			list.Add(new GameData.Domains.CombatSkill.CombatSkill(random, presetSkill));
			_learnedCombatSkills.Add(presetSkill.SkillTemplateId);
		}
		return list;
	}

	private List<GameData.Domains.CombatSkill.CombatSkill> OfflineCreateRandomEnemyCombatSkills(IRandomSource random, RandomEnemyItem randomEnemyCfg, List<PresetCombatSkill> presetCombatSkills)
	{
		int count = presetCombatSkills.Count;
		List<GameData.Domains.CombatSkill.CombatSkill> list = new List<GameData.Domains.CombatSkill.CombatSkill>(count);
		WorldCreationItem enemyPracticeLevelCfg = WorldCreation.Instance[(byte)11];
		sbyte behaviorType = BehaviorType.GetBehaviorType(_baseMorality);
		for (int i = 0; i < count; i++)
		{
			PresetCombatSkill presetCombatSkill = presetCombatSkills[i];
			GameData.Domains.CombatSkill.CombatSkill item = OfflineCreateRandomEnemyCombatSkill(random, presetCombatSkill.SkillTemplateId, behaviorType, randomEnemyCfg, enemyPracticeLevelCfg);
			list.Add(item);
			_learnedCombatSkills.Add(presetCombatSkill.SkillTemplateId);
		}
		return list;
	}

	private void OfflineAddRandomEnemyOrgMemberCombatSkills(DataContext context, RandomEnemyItem randomEnemyCfg, List<(OrganizationItem Org, OrganizationMemberItem Member)> relatedSectAndMembers, List<GameData.Domains.CombatSkill.CombatSkill> charCombatSkills)
	{
		IRandomSource random = context.Random;
		sbyte behaviorType = BehaviorType.GetBehaviorType(_baseMorality);
		List<InventoryCombatSkillBookParams> list = new List<InventoryCombatSkillBookParams>();
		HashSet<short> hashSet = new HashSet<short>();
		WorldCreationItem enemyPracticeLevelCfg = WorldCreation.Instance[(byte)11];
		int i = 0;
		for (int count = relatedSectAndMembers.Count; i < count; i++)
		{
			OrganizationMemberItem item = relatedSectAndMembers[i].Member;
			foreach (PresetOrgMemberCombatSkill combatSkill2 in item.CombatSkills)
			{
				CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[combatSkill2.SkillGroupId];
				if (combatSkillItem.EquipType == 1)
				{
					List<short> requireAttackSkillType = randomEnemyCfg.RequireAttackSkillType;
					if (requireAttackSkillType != null && requireAttackSkillType.Count > 0 && !randomEnemyCfg.RequireAttackSkillType.Contains(combatSkillItem.Type))
					{
						continue;
					}
				}
				IReadOnlyList<CombatSkillItem> learnableCombatSkills = CombatSkillDomain.GetLearnableCombatSkills(combatSkillItem.SectId, combatSkillItem.Type);
				int num = Math.Min(combatSkill2.MaxGrade, learnableCombatSkills.Count - 1);
				for (int j = 0; j <= num; j++)
				{
					if (j == combatSkill2.MaxGrade || random.CheckPercentProb(50))
					{
						CombatSkillItem combatSkillItem2 = learnableCombatSkills[j];
						GameData.Domains.CombatSkill.CombatSkill combatSkill = OfflineCreateRandomEnemyCombatSkill(random, combatSkillItem2.TemplateId, behaviorType, randomEnemyCfg, enemyPracticeLevelCfg);
						byte pageTypes = CombatSkillStateHelper.GeneratePageTypesFromReadingState(random, combatSkill.GetReadingState());
						charCombatSkills.Add(combatSkill);
						_learnedCombatSkills.Add(combatSkillItem2.TemplateId);
						if (random.CheckPercentProb(11 - j * 2))
						{
							list.Add(new InventoryCombatSkillBookParams(combatSkillItem2.BookId, pageTypes));
						}
						short mostFittingWeaponID = combatSkillItem2.MostFittingWeaponID;
						sbyte b = ItemDomain.GenerateRandomItemGrade(random, _organizationInfo.Grade);
						if (mostFittingWeaponID >= 0)
						{
							hashSet.Add((short)(mostFittingWeaponID + b));
						}
					}
				}
			}
		}
		OfflineAddSkillBooksAndWeapons(context, list, hashSet);
	}

	private GameData.Domains.CombatSkill.CombatSkill OfflineCreateRandomEnemyCombatSkill(IRandomSource random, short skillTemplateId, sbyte behaviorType, RandomEnemyItem randomEnemyCfg, WorldCreationItem enemyPracticeLevelCfg)
	{
		byte enemyPracticeLevel = DomainManager.World.GetEnemyPracticeLevel();
		short num = enemyPracticeLevelCfg.InfluenceFactors[enemyPracticeLevel];
		int num2 = random.Next(0, num + 1);
		(int, int)[] pageCountRandomRange = randomEnemyCfg.PageCountRandomRange;
		sbyte directPagesReadCount = (sbyte)Math.Clamp(random.Next(pageCountRandomRange[0].Item1, pageCountRandomRange[0].Item2 + 1) + num2, 0, 5);
		sbyte reversePagesReadCount = (sbyte)Math.Clamp(random.Next(pageCountRandomRange[1].Item1, pageCountRandomRange[1].Item2 + 1) + num - num2, 0, 5);
		return new GameData.Domains.CombatSkill.CombatSkill(random, _id, skillTemplateId, behaviorType, directPagesReadCount, reversePagesReadCount);
	}

	private void OfflineCreateCombatSkills(IRandomSource random, List<PresetCombatSkill> presetCombatSkills, CreateIntelligentCharacterModification mod)
	{
		List<GameData.Domains.CombatSkill.CombatSkill> combatSkills = OfflineCreateCombatSkills(random, presetCombatSkills);
		mod.CombatSkills = combatSkills;
	}

	private void OfflineAddPresetOrgMemberCombatSkills(DataContext context, CreateIntelligentCharacterModification mod, OrganizationItem orgConfig, OrganizationMemberItem orgMemberConfig, int ageInfluence)
	{
		sbyte behaviorType = BehaviorType.GetBehaviorType(_baseMorality);
		sbyte teacherBehaviorType = (sbyte)((orgConfig.MainMorality == short.MinValue) ? (-1) : BehaviorType.GetBehaviorType(orgConfig.MainMorality));
		List<InventoryCombatSkillBookParams> inventorySkillBooks = new List<InventoryCombatSkillBookParams>();
		HashSet<short> hashSet = new HashSet<short>();
		OfflineAddPresetOrgMemberCombatSkillsInternal(context.Random, orgConfig.Goodness, teacherBehaviorType, behaviorType, ageInfluence, orgMemberConfig.CombatSkills, mod.CombatSkills, inventorySkillBooks, hashSet);
		mod.InventorySkillBooks = inventorySkillBooks;
		mod.SkillWeaponIds = hashSet;
	}

	private void OfflineAddSkillBooksAndWeapons(DataContext context, List<InventoryCombatSkillBookParams> skillBooks, HashSet<short> skillWeaponIds)
	{
		int i = 0;
		for (int count = skillBooks.Count; i < count; i++)
		{
			InventoryCombatSkillBookParams inventoryCombatSkillBookParams = skillBooks[i];
			ItemKey itemKey = DomainManager.Item.CreateSkillBook(context, inventoryCombatSkillBookParams.TemplateId, inventoryCombatSkillBookParams.PageTypes, -1, -1);
			_inventory.OfflineAdd(itemKey, 1);
		}
		foreach (short skillWeaponId in skillWeaponIds)
		{
			ItemKey itemKey2 = DomainManager.Item.CreateWeapon(context, skillWeaponId, 1);
			_inventory.OfflineAdd(itemKey2, 1);
		}
	}

	private void OfflineAddPresetOrgMemberCombatSkillsInternal(IRandomSource random, sbyte orgGoodness, sbyte teacherBehaviorType, sbyte selfBehaviorType, int ageInfluence, List<PresetOrgMemberCombatSkill> presetSkills, List<GameData.Domains.CombatSkill.CombatSkill> charCombatSkills, List<InventoryCombatSkillBookParams> inventorySkillBooks, HashSet<short> suitableWeaponIds)
	{
		sbyte itemGrade = ((_location.AreaId == 138 && _organizationInfo.OrgTemplateId == 38) ? ((sbyte)(_organizationInfo.Grade / 2)) : _organizationInfo.Grade);
		int i = 0;
		for (int count = presetSkills.Count; i < count; i++)
		{
			PresetOrgMemberCombatSkill presetOrgMemberCombatSkill = presetSkills[i];
			CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[presetOrgMemberCombatSkill.SkillGroupId];
			IReadOnlyList<CombatSkillItem> learnableCombatSkills = CombatSkillDomain.GetLearnableCombatSkills(combatSkillItem.SectId, combatSkillItem.Type);
			int num = Math.Clamp(presetOrgMemberCombatSkill.MaxGrade * ageInfluence / 100, 0, learnableCombatSkills.Count - 1);
			for (int j = 0; j <= num; j++)
			{
				CombatSkillItem combatSkillItem2 = learnableCombatSkills[j];
				int gradeDiff = _organizationInfo.Grade - j;
				var (pageTypes, readingState) = GenerateCombatSkillBookReadingInfo(random, teacherBehaviorType, selfBehaviorType, orgGoodness, gradeDiff, ageInfluence, 0);
				charCombatSkills.Add(new GameData.Domains.CombatSkill.CombatSkill(-1, combatSkillItem2.TemplateId, readingState));
				_learnedCombatSkills.Add(combatSkillItem2.TemplateId);
				if (random.CheckPercentProb(11 - j * 2))
				{
					inventorySkillBooks.Add(new InventoryCombatSkillBookParams(combatSkillItem2.BookId, pageTypes));
				}
				short mostFittingWeaponID = combatSkillItem2.MostFittingWeaponID;
				sbyte b = ItemDomain.GenerateRandomItemGrade(random, itemGrade);
				if (mostFittingWeaponID >= 0)
				{
					suitableWeaponIds.Add((short)(mostFittingWeaponID + b));
				}
			}
		}
	}

	private static (byte bookPageTypes, ushort readingState) GenerateCombatSkillBookReadingInfo(IRandomSource random, sbyte teacherBehaviorType, sbyte selfBehaviorType, sbyte orgGoodness, int gradeDiff, int ageInfluence = 100, short pageBuff = 0)
	{
		sbyte outlinePageType = ((teacherBehaviorType == -1) ? selfBehaviorType : (random.CheckPercentProb(70) ? teacherBehaviorType : selfBehaviorType));
		if (1 == 0)
		{
		}
		sbyte b = orgGoodness switch
		{
			-1 => 30, 
			0 => 50, 
			1 => 70, 
			_ => throw new Exception($"Unsupported goodness {orgGoodness}"), 
		};
		if (1 == 0)
		{
		}
		sbyte normalPagesDirectProb = b;
		int num = 3 + gradeDiff + random.Next(4) + pageBuff;
		num = Math.Clamp(num * ageInfluence / 100, 0, 6);
		byte b2 = GameData.Domains.Item.SkillBook.GenerateCombatPageTypes(random, outlinePageType, normalPagesDirectProb);
		ushort item = GameData.Domains.CombatSkill.CombatSkill.GenerateRandomReadingState(random, b2, num);
		return (b2, item);
	}

	private void OfflineCreateEquipmentAndInventoryItems(DataContext context, CharacterItem template, sbyte ageGroup)
	{
		OfflineCreateEquipmentAndInventoryItemsInternal(template, ageGroup, out var equipment, out var inventory);
		OfflineAddEquipmentAndInventoryItems(context, equipment, inventory);
	}

	private void OfflineAddEquipmentAndInventoryItems(DataContext context, PresetEquipmentItem[] equipment, List<PresetInventoryItem> inventory)
	{
		for (int i = 0; i < 17; i++)
		{
			PresetEquipmentItem presetEquipmentItem = equipment[i];
			_equipment[i] = ((presetEquipmentItem.TemplateId < 0) ? ItemKey.Invalid : ((i != 4) ? DomainManager.Item.CreateItem(context, presetEquipmentItem.Type, presetEquipmentItem.TemplateId) : DomainManager.Item.CreateClothing(context, presetEquipmentItem.TemplateId, _gender)));
			if (_equipment[i].IsValid() && ItemTemplateHelper.HasCarrierTame(presetEquipmentItem.Type, presetEquipmentItem.TemplateId))
			{
				ExtraDomain extra = DomainManager.Extra;
				int carrierMaxTamePoint = extra.GetCarrierMaxTamePoint(_equipment[i].Id);
				extra.SetCarrierTamePoint(context, _equipment[i].Id, carrierMaxTamePoint);
			}
		}
		ChallengeModeData challengeModeData = DomainManager.World.GetChallengeModeData();
		challengeModeData.ApplyCharacterItemsCreateRate(inventory, context.Random);
		int j = 0;
		for (int count = inventory.Count; j < count; j++)
		{
			PresetInventoryItem presetInventoryItem = inventory[j];
			if (presetInventoryItem.SpawnChance >= 100 || context.Random.CheckPercentProb(presetInventoryItem.SpawnChance))
			{
				OfflineCreateInventoryOnCharacterCreation(context, presetInventoryItem.Type, presetInventoryItem.TemplateId, presetInventoryItem.Amount);
			}
		}
	}

	private void OfflineCreateEquipmentAndInventoryItems(CreateIntelligentCharacterModification mod, CharacterItem template, sbyte ageGroup)
	{
		OfflineCreateEquipmentAndInventoryItemsInternal(template, ageGroup, out var equipment, out var inventory);
		mod.Equipment = equipment;
		mod.Inventory = inventory;
	}

	private static void OfflineCreateEquipmentAndInventoryItemsInternal(CharacterItem template, sbyte ageGroup, out PresetEquipmentItem[] equipment, out List<PresetInventoryItem> inventory)
	{
		equipment = new PresetEquipmentItem[17];
		for (int i = 0; i < 17; i++)
		{
			equipment[i] = template.PresetEquipment[i];
		}
		if (ageGroup != 2)
		{
			equipment[4] = new PresetEquipmentItem(3, (short)((ageGroup == 1) ? 65 : 64));
		}
		inventory = new List<PresetInventoryItem>(template.PresetInventory);
	}

	private void OfflineAddPresetOrgMemberEquipmentAndInventoryItems(DataContext context, CreateIntelligentCharacterModification mod, OrganizationMemberItem orgMemberConfig, sbyte ageGroup)
	{
		if (ageGroup == 2)
		{
			short randomOrgMemberClothing = OrganizationDomain.GetRandomOrgMemberClothing(context.Random, orgMemberConfig);
			if (mod.Self._location.AreaId == 138 && mod.Self._organizationInfo.OrgTemplateId == 38)
			{
				randomOrgMemberClothing = OrganizationDomain.GetRandomOrgMemberClothing(context.Random, OrganizationDomain.GetOrgMemberConfig(mod.Self._organizationInfo));
			}
			mod.Equipment[4] = new PresetEquipmentItem(3, randomOrgMemberClothing);
		}
		OfflineAddPresetOrgMemberEquipmentsWithProb(context, orgMemberConfig.Equipment, orgMemberConfig.Grade, mod.Inventory);
		OfflineAddPresetOrgMemberInventoryItems(context, orgMemberConfig.Inventory, orgMemberConfig.Grade, mod.Inventory);
	}

	private void OfflineAddRandomEnemyPresetOrgMemberEquipmentAndInventoryItems(DataContext context, RandomEnemyItem randomEnemyCfg, List<(OrganizationItem Sect, OrganizationMemberItem Member)> relatedSectAndMembers)
	{
		List<PresetInventoryItem> list = new List<PresetInventoryItem>();
		int i = 0;
		for (int count = relatedSectAndMembers.Count; i < count; i++)
		{
			OrganizationMemberItem item = relatedSectAndMembers[i].Member;
			OfflineAddPresetOrgMemberEquipmentsWithProb(context, item.Equipment, randomEnemyCfg.ItemGrade, list);
			OfflineAddRandomEnemyPresetOrgMemberInventoryItems(context, item.Inventory, randomEnemyCfg.ItemGrade, list);
		}
		bool loadedAllArchiveData = DomainManager.Global.GetLoadedAllArchiveData();
		int j = 0;
		for (int count2 = list.Count; j < count2; j++)
		{
			PresetInventoryItem presetInventoryItem = list[j];
			if (loadedAllArchiveData)
			{
				for (int k = 0; k < presetInventoryItem.Amount; k++)
				{
					OfflineCreateRandomEnemyInventoryItem(context, randomEnemyCfg, presetInventoryItem.Type, presetInventoryItem.TemplateId);
				}
			}
			else
			{
				OfflineCreateInventoryOnCharacterCreation(context, presetInventoryItem.Type, presetInventoryItem.TemplateId, presetInventoryItem.Amount);
			}
		}
	}

	private void OfflineCreateRandomEnemyInventoryItem(DataContext context, RandomEnemyItem randomEnemyCfg, sbyte itemType, short itemTemplateId)
	{
		ItemKey itemKey = DomainManager.Item.CreateItem(context, itemType, itemTemplateId);
		if (randomEnemyCfg.PoisonsToAdd != null && ItemTemplateHelper.IsPoisonable(itemKey.ItemType, itemKey.TemplateId) && context.Random.CheckPercentProb(randomEnemyCfg.AddPoisonRate))
		{
			Span<short> span = stackalloc short[6];
			SpanList<short> spanList = span;
			spanList.Clear();
			spanList.AddRange(randomEnemyCfg.PoisonsToAdd);
			spanList.Shuffle(context.Random);
			int num = context.Random.Next(randomEnemyCfg.MaxAddPoisonCount) + 1;
			if (num > spanList.Count)
			{
				num = spanList.Count;
			}
			if (num > 3)
			{
				num = 3;
			}
			ItemBase itemBase = DomainManager.Item.GetBaseItem(itemKey);
			for (int i = 0; i < num; i++)
			{
				short medicineTemplateId = spanList[i];
				(ItemBase item, bool keyChanged) tuple = DomainManager.Item.SetAttachedPoisons(context, itemBase, medicineTemplateId, add: true);
				ItemBase item = tuple.item;
				bool item2 = tuple.keyChanged;
				itemBase = item;
			}
			itemKey = itemBase.GetItemKey();
		}
		_inventory.OfflineAdd(itemKey, 1);
	}

	private void OfflineAddPresetOrgMemberEquipmentsWithProb(DataContext context, PresetEquipmentItemWithProb[] items, sbyte itemGrade, List<PresetInventoryItem> itemsToBeCreated)
	{
		int i = 0;
		for (int num = items.Length; i < num; i++)
		{
			PresetEquipmentItemWithProb presetEquipmentItemWithProb = items[i];
			if (presetEquipmentItemWithProb.TemplateId >= 0 && context.Random.CheckPercentProb(presetEquipmentItemWithProb.Prob))
			{
				sbyte b = ItemDomain.GenerateRandomItemGrade(context.Random, itemGrade);
				short templateId = (short)(presetEquipmentItemWithProb.TemplateId + b);
				itemsToBeCreated.Add(new PresetInventoryItem(presetEquipmentItemWithProb.Type, templateId, 1, 100));
			}
		}
	}

	private void OfflineAddPresetOrgMemberInventoryItems(DataContext context, List<PresetInventoryItem> items, sbyte itemGrade, List<PresetInventoryItem> itemsToBeCreated)
	{
		IRandomSource random = context.Random;
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			PresetInventoryItem presetInventoryItem = items[i];
			if (random.CheckPercentProb(presetInventoryItem.SpawnChance))
			{
				short templateId = ItemDomain.GenerateRandomItemTemplateId(random, presetInventoryItem.Type, presetInventoryItem.TemplateId, itemGrade);
				int amount = 1 + context.Random.Next(presetInventoryItem.Amount);
				itemsToBeCreated.Add(new PresetInventoryItem(presetInventoryItem.Type, templateId, amount, 100));
			}
		}
	}

	private void OfflineAddRandomEnemyPresetOrgMemberInventoryItems(DataContext context, List<PresetInventoryItem> items, sbyte itemGrade, List<PresetInventoryItem> itemsToBeCreated)
	{
		int i = 0;
		for (int count = items.Count; i < count; i++)
		{
			PresetInventoryItem presetInventoryItem = items[i];
			if (context.Random.CheckPercentProb(presetInventoryItem.SpawnChance))
			{
				short templateId = ItemDomain.GenerateRandomItemTemplateId(context.Random, presetInventoryItem.Type, presetInventoryItem.TemplateId, itemGrade);
				int amount = 1 + context.Random.Next(presetInventoryItem.Amount);
				itemsToBeCreated.Add(new PresetInventoryItem(presetInventoryItem.Type, templateId, amount, 100));
			}
		}
	}

	private void OfflineReplaceProtagonistClothing(DataContext context, short clothingTemplateId)
	{
		ItemKey itemKey = _equipment[4];
		if (itemKey.IsValid())
		{
			DomainManager.Item.RemoveItem(context, itemKey);
		}
		ItemKey itemKey2 = DomainManager.Item.CreateClothing(context, clothingTemplateId, _gender);
		_equipment[4] = itemKey2;
	}

	private static List<(OrganizationItem Sect, OrganizationMemberItem Member)> GetRelatedSectAndMembers(IRandomSource random, RandomEnemyItem randomEnemy, sbyte grade)
	{
		int count = randomEnemy.SectIds.Count;
		Span<short> span = stackalloc short[15];
		SpanList<short> spanList = span;
		spanList.AddRange(randomEnemy.SectIds);
		if (count > randomEnemy.SelectSectCount)
		{
			spanList.Shuffle(random);
			spanList.RemoveRange(randomEnemy.SelectSectCount, count - randomEnemy.SelectSectCount);
		}
		List<(OrganizationItem, OrganizationMemberItem)> list = new List<(OrganizationItem, OrganizationMemberItem)>();
		int i = 0;
		for (int count2 = spanList.Count; i < count2; i++)
		{
			short index = spanList[i];
			OrganizationItem organizationItem = Config.Organization.Instance[index];
			short index2 = organizationItem.Members[grade];
			OrganizationMemberItem item = OrganizationMember.Instance[index2];
			list.Add((organizationItem, item));
		}
		return list;
	}

	private short ChooseGrowingSectMember(IRandomSource random, sbyte orgTemplateId, sbyte growingSectGrade)
	{
		if (orgTemplateId < 0)
		{
			orgTemplateId = _organizationInfo.OrgTemplateId;
		}
		sbyte b = -1;
		if (OrganizationDomain.IsSect(orgTemplateId))
		{
			b = orgTemplateId;
		}
		else
		{
			sbyte idealSect = GetIdealSect();
			if (idealSect >= 0 && OrganizationDomain.MeetGenderRestriction(idealSect, _gender))
			{
				b = idealSect;
			}
		}
		if (b < 0)
		{
			b = OrganizationDomain.GetRandomSectOrgTemplateId(random, _gender);
		}
		if (growingSectGrade < 0)
		{
			growingSectGrade = _organizationInfo.Grade;
		}
		return OrganizationDomain.GetMemberId(b, growingSectGrade);
	}

	private void OfflineInitializeBaseNeiliProportionOfFiveElements()
	{
		sbyte innateFiveElementsType = GetInnateFiveElementsType();
		_baseNeiliProportionOfFiveElements = CustomProtagonistPresetItem.GenerateNeiliProportionByNeiliType(innateFiveElementsType);
	}

	private static int CalcAgeInfluence(IRandomSource random, Character character, OrganizationMemberItem orgMemberConfig)
	{
		short initialAge = OrganizationDomain.GetInitialAge(orgMemberConfig);
		return (character._actualAge < initialAge) ? Math.Clamp(character._actualAge * 100 / initialAge + RedzenHelper.NormalDistribute(random, 0f, 10f), 25, 100) : 100;
	}

	[Obsolete]
	private static int GenerateRandomAttributeValue(IRandomSource random, int adjustPercent)
	{
		float mean = 40f + 25f * ((float)adjustPercent / 100f);
		return RedzenHelper.NormalDistribute(random, mean, 10.746457f, 0, 100);
	}

	[Obsolete]
	private unsafe void OfflineGenerateRandomMainAttributes(IRandomSource random, short[] mainAttributesAdjust, bool abnormalOrgAttributes)
	{
		sbyte abnormalProb = (sbyte)(abnormalOrgAttributes ? random.Next(101) : 0);
		for (sbyte b = 0; b < 6; b++)
		{
			int currAdjust = GetCurrAdjust(random, mainAttributesAdjust, b, abnormalProb);
			int num = GenerateRandomAttributeValue(random, currAdjust);
			_baseMainAttributes.Items[b] = (short)num;
		}
	}

	[Obsolete]
	public void RecreateMainAttributesAndQualificationsByGrowingSect(DataContext context, sbyte growingOrgTemplateId, sbyte growingGrade)
	{
		OfflineRecreateByGrowingSect(context.Random, growingOrgTemplateId, growingGrade);
	}

	[Obsolete]
	private void OfflineCreateMainAttributes(IRandomSource random, ref IntelligentCharacterCreationInfo info, short orgMemberId, sbyte abnormalOrgAttributesProb)
	{
		if (info.MotherCharId >= 0 || info.ActualFatherCharId >= 0)
		{
			OfflineInheritMainAttributes(random, ref info);
		}
		else if (orgMemberId >= 0)
		{
			OfflineGenerateRandomMainAttributes(random, OrganizationDomain.GetMemberMainAttributesAdjust(orgMemberId), random.CheckPercentProb(abnormalOrgAttributesProb));
		}
		else
		{
			OfflineGenerateRandomMainAttributes(random, null, abnormalOrgAttributes: false);
		}
	}

	[Obsolete]
	private unsafe void OfflineInheritMainAttributes(IRandomSource random, ref IntelligentCharacterCreationInfo info)
	{
		if (info.MotherCharId >= 0 && info.ActualFatherCharId >= 0)
		{
			int* ptr = stackalloc int[6];
			MainAttributes baseMainAttributes = info.Mother.GetBaseMainAttributes();
			MainAttributes mainAttributes = info.ActualFather?.GetBaseMainAttributes() ?? info.ActualDeadFather.BaseMainAttributes;
			for (sbyte b = 0; b < 6; b++)
			{
				*(short*)(ptr + b) = baseMainAttributes.Items[b];
				*(short*)((byte*)(ptr + b) + 2) = mainAttributes.Items[b];
			}
			InheritAttributes_SortAttributePairs(ptr, 6);
			fixed (short* pResultAttributes = _baseMainAttributes.Items)
			{
				InheritAttributes_CalcAttributes(random, ptr, pResultAttributes, 6);
			}
			return;
		}
		MainAttributes mainAttributes2 = info.Mother?.GetBaseMainAttributes() ?? info.ActualFather?.GetBaseMainAttributes() ?? info.ActualDeadFather.BaseMainAttributes;
		for (sbyte b2 = 0; b2 < 6; b2++)
		{
			int num = mainAttributes2.Items[b2];
			num += random.Next(21) - 10;
			if (num < 0)
			{
				num = 0;
			}
			_baseMainAttributes.Items[b2] = (short)num;
		}
	}

	[Obsolete]
	private unsafe static void InheritAttributes_SortAttributePairs(int* pAttrPairs, int count)
	{
		short* ptr = (short*)pAttrPairs;
		short* ptr2 = (short*)((byte*)pAttrPairs + 2);
		for (int i = 0; i < count; i++)
		{
			if (ptr < ptr2)
			{
				short num = *ptr;
				*ptr = *ptr2;
				*ptr2 = num;
			}
			ptr += 2;
			ptr2 += 2;
		}
	}

	[Obsolete]
	private unsafe static void InheritAttributes_CalcAttributes(IRandomSource random, int* pAttrPairs, short* pResultAttributes, int count)
	{
		int num = random.Next(100);
		short* ptr = (short*)pAttrPairs;
		short* ptr2 = (short*)((byte*)pAttrPairs + 2);
		for (int i = 0; i < count; i++)
		{
			int num2 = (random.CheckPercentProb(50) ? num : random.Next(100));
			int num3 = ((num2 < 20) ? (*ptr + *ptr2 / 10) : ((num2 >= 50) ? ((*ptr + *ptr2) / 2) : (*ptr)));
			num3 += random.Next(21) - 10;
			if (num3 < 0)
			{
				num3 = 0;
			}
			pResultAttributes[i] = (short)num3;
			ptr += 2;
			ptr2 += 2;
		}
	}

	[Obsolete]
	private void OfflineCreateRandomEnemyMainAttributes(IRandomSource random, List<(OrganizationItem Sect, OrganizationMemberItem Member)> relatedSectsAndMembers, sbyte abnormalOrgAttributesProb)
	{
		short num = (short)relatedSectsAndMembers.Count;
		short[] array;
		if (num > 1)
		{
			array = new short[6];
			for (int i = 0; i < num; i++)
			{
				short[] mainAttributesAdjust = relatedSectsAndMembers[i].Member.MainAttributesAdjust;
				for (sbyte b = 0; b < 6; b++)
				{
					array[b] += mainAttributesAdjust[b];
				}
			}
			for (sbyte b2 = 0; b2 < 6; b2++)
			{
				array[b2] /= num;
			}
		}
		else
		{
			array = relatedSectsAndMembers[0].Member.MainAttributesAdjust;
		}
		OfflineGenerateRandomMainAttributes(random, array, random.CheckPercentProb(abnormalOrgAttributesProb));
	}

	[Obsolete]
	private unsafe void OfflineCreateProtagonistMainAttributes(IRandomSource random, short orgMemberId)
	{
		short[] memberMainAttributesAdjust = OrganizationDomain.GetMemberMainAttributesAdjust(orgMemberId);
		for (sbyte b = 0; b < 6; b++)
		{
			int num = memberMainAttributesAdjust[b];
			int num2 = ((num > 0) ? 50 : ((num == 0) ? 35 : 20));
			int num3 = num2 + random.Next(16);
			_baseMainAttributes.Items[b] = (short)num3;
		}
	}

	[Obsolete]
	private void OfflineCreateLifeSkillsQualifications(IRandomSource random, short orgMemberId, sbyte abnormalOrgAttributesProb, short[] lifeSkillsAdjustBonus)
	{
		if (orgMemberId >= 0)
		{
			OfflineGenerateRandomLifeSkillsQualifications(random, OrganizationDomain.GetMemberLifeSkillsAdjust(orgMemberId), lifeSkillsAdjustBonus, random.CheckPercentProb(abnormalOrgAttributesProb));
		}
		else
		{
			OfflineGenerateRandomLifeSkillsQualifications(random, null, lifeSkillsAdjustBonus, abnormalOrgAttributes: false);
		}
	}

	[Obsolete]
	private unsafe void OfflineGenerateRandomLifeSkillsQualifications(IRandomSource random, short[] lifeSkillsAdjust, short[] lifeSkillsAdjustBonus, bool abnormalOrgAttributes)
	{
		sbyte abnormalProb = (sbyte)(abnormalOrgAttributes ? random.Next(101) : 0);
		for (sbyte b = 0; b < 16; b++)
		{
			int num = GetCurrAdjust(random, lifeSkillsAdjust, b, abnormalProb);
			if (lifeSkillsAdjustBonus != null)
			{
				num += lifeSkillsAdjustBonus[b];
			}
			int num2 = GenerateRandomAttributeValue(random, num);
			_baseLifeSkillQualifications.Items[b] = (short)num2;
		}
	}

	[Obsolete]
	private void OfflineCreateLifeSkillsQualifications(IRandomSource random, ref IntelligentCharacterCreationInfo info, short orgMemberId, sbyte abnormalOrgAttributesProb)
	{
		if (info.MotherCharId >= 0 || info.ActualFatherCharId >= 0)
		{
			OfflineInheritLifeSkillsQualifications(random, ref info);
		}
		else
		{
			OfflineCreateLifeSkillsQualifications(random, orgMemberId, abnormalOrgAttributesProb, info.LifeSkillsLowerBound);
		}
	}

	[Obsolete]
	private unsafe void OfflineInheritLifeSkillsQualifications(IRandomSource random, ref IntelligentCharacterCreationInfo info)
	{
		if (info.MotherCharId >= 0 && info.ActualFatherCharId >= 0)
		{
			int* ptr = stackalloc int[16];
			ref LifeSkillShorts baseLifeSkillQualifications = ref info.Mother.GetBaseLifeSkillQualifications();
			Character actualFather = info.ActualFather;
			LifeSkillShorts lifeSkillShorts = ((actualFather != null) ? actualFather.GetBaseLifeSkillQualifications() : info.ActualDeadFather.BaseLifeSkillQualifications);
			for (sbyte b = 0; b < 16; b++)
			{
				*(short*)(ptr + b) = baseLifeSkillQualifications.Items[b];
				*(short*)((byte*)(ptr + b) + 2) = lifeSkillShorts.Items[b];
			}
			InheritAttributes_SortAttributePairs(ptr, 16);
			fixed (short* pResultAttributes = _baseLifeSkillQualifications.Items)
			{
				InheritAttributes_CalcAttributes(random, ptr, pResultAttributes, 16);
			}
			return;
		}
		Character mother = info.Mother;
		LifeSkillShorts obj;
		if (mother == null)
		{
			Character actualFather2 = info.ActualFather;
			obj = ((actualFather2 != null) ? actualFather2.GetBaseLifeSkillQualifications() : info.ActualDeadFather.BaseLifeSkillQualifications);
		}
		else
		{
			obj = mother.GetBaseLifeSkillQualifications();
		}
		LifeSkillShorts lifeSkillShorts2 = obj;
		for (sbyte b2 = 0; b2 < 16; b2++)
		{
			int num = lifeSkillShorts2.Items[b2];
			num += random.Next(21) - 10;
			if (num < 0)
			{
				num = 0;
			}
			_baseLifeSkillQualifications.Items[b2] = (short)num;
		}
	}

	[Obsolete]
	private unsafe void OfflineCreateRandomEnemyLifeSkillsQualifications(IRandomSource random, RandomEnemyItem randomEnemy, List<(OrganizationItem Sect, OrganizationMemberItem Member)> relatedSectsAndMembers, sbyte abnormalOrgAttributesProb)
	{
		short num = (short)relatedSectsAndMembers.Count;
		short[] array;
		if (num > 1)
		{
			array = new short[16];
			for (int i = 0; i < num; i++)
			{
				short[] lifeSkillsAdjust = relatedSectsAndMembers[i].Member.LifeSkillsAdjust;
				for (sbyte b = 0; b < 16; b++)
				{
					array[b] += lifeSkillsAdjust[b];
				}
			}
			for (sbyte b2 = 0; b2 < 16; b2++)
			{
				array[b2] /= num;
			}
		}
		else
		{
			array = relatedSectsAndMembers[0].Member.LifeSkillsAdjust;
		}
		OfflineGenerateRandomLifeSkillsQualifications(random, array, null, random.CheckPercentProb(abnormalOrgAttributesProb));
		for (sbyte b3 = 0; b3 < 16; b3++)
		{
			int num2 = _baseLifeSkillQualifications.Items[b3];
			num2 = num2 * (100 + randomEnemy.LifeSkillQualificationAdjust) / 100;
			if (num2 < 0)
			{
				num2 = 0;
			}
			_baseLifeSkillQualifications.Items[b3] = (short)num2;
		}
	}

	[Obsolete]
	private unsafe void OfflineGenerateRandomCombatSkillsQualifications(IRandomSource random, short[] combatSkillsAdjust, short[] combatSkillsAdjustBonus, bool abnormalOrgAttributes)
	{
		sbyte abnormalProb = (sbyte)(abnormalOrgAttributes ? random.Next(101) : 0);
		for (sbyte b = 0; b < 14; b++)
		{
			int num = GetCurrAdjust(random, combatSkillsAdjust, b, abnormalProb);
			if (combatSkillsAdjustBonus != null)
			{
				num += combatSkillsAdjustBonus[b];
			}
			int num2 = GenerateRandomAttributeValue(random, num);
			_baseCombatSkillQualifications.Items[b] = (short)num2;
		}
	}

	[Obsolete]
	private void OfflineCreateCombatSkillsQualifications(IRandomSource random, short orgMemberId, sbyte abnormalOrgAttributesProb, short[] combatSkillsAdjustBonus)
	{
		if (orgMemberId >= 0)
		{
			OfflineGenerateRandomCombatSkillsQualifications(random, OrganizationDomain.GetMemberCombatSkillsAdjust(orgMemberId), combatSkillsAdjustBonus, random.CheckPercentProb(abnormalOrgAttributesProb));
		}
		else
		{
			OfflineGenerateRandomCombatSkillsQualifications(random, null, combatSkillsAdjustBonus, abnormalOrgAttributes: false);
		}
	}

	[Obsolete]
	private void OfflineCreateCombatSkillsQualifications(IRandomSource random, ref IntelligentCharacterCreationInfo info, short orgMemberId, sbyte abnormalOrgAttributesProb)
	{
		if (info.MotherCharId >= 0 || info.ActualFatherCharId >= 0)
		{
			OfflineInheritCombatSkillsQualifications(random, ref info);
		}
		else
		{
			OfflineCreateCombatSkillsQualifications(random, orgMemberId, abnormalOrgAttributesProb, info.CombatSkillsLowerBound);
		}
	}

	[Obsolete]
	private unsafe void OfflineInheritCombatSkillsQualifications(IRandomSource random, ref IntelligentCharacterCreationInfo info)
	{
		if (info.MotherCharId >= 0 && info.ActualFatherCharId >= 0)
		{
			int* ptr = stackalloc int[14];
			ref CombatSkillShorts baseCombatSkillQualifications = ref info.Mother.GetBaseCombatSkillQualifications();
			Character actualFather = info.ActualFather;
			CombatSkillShorts combatSkillShorts = ((actualFather != null) ? actualFather.GetBaseCombatSkillQualifications() : info.ActualDeadFather.BaseCombatSkillQualifications);
			for (sbyte b = 0; b < 14; b++)
			{
				*(short*)(ptr + b) = baseCombatSkillQualifications.Items[b];
				*(short*)((byte*)(ptr + b) + 2) = combatSkillShorts.Items[b];
			}
			InheritAttributes_SortAttributePairs(ptr, 14);
			fixed (short* pResultAttributes = _baseCombatSkillQualifications.Items)
			{
				InheritAttributes_CalcAttributes(random, ptr, pResultAttributes, 14);
			}
			return;
		}
		Character mother = info.Mother;
		CombatSkillShorts obj;
		if (mother == null)
		{
			Character actualFather2 = info.ActualFather;
			obj = ((actualFather2 != null) ? actualFather2.GetBaseCombatSkillQualifications() : info.ActualDeadFather.BaseCombatSkillQualifications);
		}
		else
		{
			obj = mother.GetBaseCombatSkillQualifications();
		}
		CombatSkillShorts combatSkillShorts2 = obj;
		for (sbyte b2 = 0; b2 < 14; b2++)
		{
			int num = combatSkillShorts2.Items[b2];
			num += random.Next(21) - 10;
			if (num < 0)
			{
				num = 0;
			}
			_baseCombatSkillQualifications.Items[b2] = (short)num;
		}
	}

	[Obsolete]
	private unsafe void OfflineCreateRandomEnemyCombatSkillsQualifications(IRandomSource random, RandomEnemyItem randomEnemy, List<(OrganizationItem Sect, OrganizationMemberItem Member)> relatedSectsAndMembers, sbyte abnormalOrgAttributesProb)
	{
		short num = (short)relatedSectsAndMembers.Count;
		short[] array;
		if (num > 1)
		{
			array = new short[14];
			for (int i = 0; i < num; i++)
			{
				short[] combatSkillsAdjust = relatedSectsAndMembers[i].Member.CombatSkillsAdjust;
				for (int j = 0; j < 14; j++)
				{
					array[j] += combatSkillsAdjust[j];
				}
			}
			for (int k = 0; k < 14; k++)
			{
				array[k] /= num;
			}
		}
		else
		{
			array = relatedSectsAndMembers[0].Member.CombatSkillsAdjust;
		}
		OfflineGenerateRandomCombatSkillsQualifications(random, array, null, random.CheckPercentProb(abnormalOrgAttributesProb));
		for (sbyte b = 0; b < 14; b++)
		{
			int num2 = _baseCombatSkillQualifications.Items[b];
			num2 = num2 * (100 + randomEnemy.CombatSkillQualificationAdjust) / 100;
			if (num2 < 0)
			{
				num2 = 0;
			}
			_baseCombatSkillQualifications.Items[b] = (short)num2;
		}
	}

	[Obsolete("replaced with GameData.Domains.Character.Character.OfflineAddRandomEnemyOrgMemberCombatSkills")]
	private void OfflineAddRandomEnemyPresetOrgMemberCombatSkills(DataContext context, List<(OrganizationItem Org, OrganizationMemberItem Member)> relatedSectAndMembers, List<GameData.Domains.CombatSkill.CombatSkill> charCombatSkills)
	{
		sbyte behaviorType = BehaviorType.GetBehaviorType(_baseMorality);
		List<InventoryCombatSkillBookParams> skillBooks = new List<InventoryCombatSkillBookParams>();
		HashSet<short> hashSet = new HashSet<short>();
		int i = 0;
		for (int count = relatedSectAndMembers.Count; i < count; i++)
		{
			OrganizationItem item = relatedSectAndMembers[i].Org;
			OrganizationMemberItem item2 = relatedSectAndMembers[i].Member;
			sbyte teacherBehaviorType = (sbyte)((item.MainMorality == short.MinValue) ? (-1) : BehaviorType.GetBehaviorType(item.MainMorality));
			OfflineAddRandomEnemyPresetOrgMemberCombatSkillsInternal(context.Random, item.Goodness, teacherBehaviorType, behaviorType, item2.CombatSkills, charCombatSkills, skillBooks, hashSet);
		}
		OfflineAddSkillBooksAndWeapons(context, skillBooks, hashSet);
	}

	[Obsolete("replaced with GameData.Domains.Character.Character.OfflineAddRandomEnemyOrgMemberCombatSkills")]
	private void OfflineAddRandomEnemyPresetOrgMemberCombatSkillsInternal(IRandomSource random, sbyte orgGoodness, sbyte teacherBehaviorType, sbyte selfBehaviorType, List<PresetOrgMemberCombatSkill> presetSkills, List<GameData.Domains.CombatSkill.CombatSkill> charCombatSkills, List<InventoryCombatSkillBookParams> skillBooks, HashSet<short> suitableWeaponIds)
	{
		byte enemyPracticeLevel = DomainManager.World.GetEnemyPracticeLevel();
		short pageBuff = WorldCreation.Instance[(byte)11].InfluenceFactors[enemyPracticeLevel];
		short num = WorldCreation.Instance[(byte)11].SecondaryInfluenceFactors[enemyPracticeLevel];
		int i = 0;
		for (int count = presetSkills.Count; i < count; i++)
		{
			PresetOrgMemberCombatSkill presetOrgMemberCombatSkill = presetSkills[i];
			for (int j = 0; j <= presetOrgMemberCombatSkill.MaxGrade; j++)
			{
				if (j == presetOrgMemberCombatSkill.MaxGrade || random.CheckPercentProb(50))
				{
					short num2 = (short)(presetOrgMemberCombatSkill.SkillGroupId + j);
					int gradeDiff = _organizationInfo.Grade - j;
					var (pageTypes, readingState) = GenerateCombatSkillBookReadingInfo(random, teacherBehaviorType, selfBehaviorType, orgGoodness, gradeDiff, 100, pageBuff);
					charCombatSkills.Add(new GameData.Domains.CombatSkill.CombatSkill(-1, num2, readingState));
					_learnedCombatSkills.Add(num2);
					CombatSkillItem combatSkillItem = Config.CombatSkill.Instance[num2];
					if (random.CheckPercentProb(11 - j * 2))
					{
						skillBooks.Add(new InventoryCombatSkillBookParams(combatSkillItem.BookId, pageTypes));
					}
					short mostFittingWeaponID = combatSkillItem.MostFittingWeaponID;
					sbyte b = ItemDomain.GenerateRandomItemGrade(random, _organizationInfo.Grade);
					if (mostFittingWeaponID >= 0)
					{
						suitableWeaponIds.Add((short)(mostFittingWeaponID + b));
					}
				}
			}
		}
	}

	[Obsolete]
	private void OfflineCreateFeatures(DataContext context, Character mother, PregnantState pregnantState, Character father, DeadCharacter deadFather, bool randomFeaturesAtCreating, short potentialFeaturesAge = -1, int destinyType = -1)
	{
		IRandomSource random = context.Random;
		Dictionary<short, short> featureGroup2Id = new Dictionary<short, short>(16);
		GenerateFixedFeatures(featureGroup2Id);
		if (destinyType >= 0)
		{
			AddFeature(featureGroup2Id, DestinyType.Instance[destinyType].Feature);
		}
		if (randomFeaturesAtCreating)
		{
			GenerateGeneticFeatures(random, featureGroup2Id, mother, pregnantState, father, deadFather);
			AddFeature(featureGroup2Id, CharacterDomain.GetBirthdayFeatureId(_birthMonth));
			if (_currAge >= 1 && random.CheckPercentProb(50))
			{
				AddFeature(featureGroup2Id, CharacterDomain.GenerateOneYearOldCatchFeature(random));
			}
			GenerateRandomBasicFeatures(context, featureGroup2Id);
		}
		OfflineApplyFeatureIds(featureGroup2Id, potentialFeaturesAge);
	}

	[Obsolete]
	private void OfflineCreateCloseFriendRandomFeatures(DataContext context)
	{
		IRandomSource random = context.Random;
		Dictionary<short, short> featureGroup2Id = new Dictionary<short, short>(16);
		GenerateFixedFeatures(featureGroup2Id);
		AddFeature(featureGroup2Id, CharacterDomain.GetBirthdayFeatureId(_birthMonth));
		if (random.CheckPercentProb(50))
		{
			AddFeature(featureGroup2Id, CharacterDomain.GenerateOneYearOldCatchFeature(random));
		}
		AddFeature(featureGroup2Id, 164);
		GenerateRandomBasicFeatures(context, featureGroup2Id, isProtagonist: true, allGoodBasicFeatures: true);
		OfflineApplyFeatureIds(featureGroup2Id, -1);
	}

	[Obsolete]
	private static void AddFeature(Dictionary<short, short> featureGroup2Id, short featureId)
	{
		short mutexGroupId = CharacterFeature.Instance[featureId].MutexGroupId;
		featureGroup2Id.TryAdd(mutexGroupId, featureId);
	}

	[Obsolete]
	private static void ApplyFeatureGroup(Dictionary<short, short> featureGroup2Id, List<short> featureIds, short groupId)
	{
		if (featureGroup2Id.TryGetValue(groupId, out var value))
		{
			featureIds.Add(value);
			featureGroup2Id.Remove(groupId);
		}
	}

	[Obsolete]
	private void OfflineApplyFeatureIds(Dictionary<short, short> featureGroup2Id, short potentialFeaturesAge = -1)
	{
		_featureIds.Clear();
		_potentialFeatureIds.Clear();
		ApplyFeatureGroup(featureGroup2Id, _featureIds, 209);
		ApplyFeatureGroup(featureGroup2Id, _featureIds, 196);
		ApplyFeatureGroup(featureGroup2Id, _featureIds, 184);
		ApplyFeatureGroup(featureGroup2Id, _featureIds, 172);
		foreach (KeyValuePair<short, short> item in featureGroup2Id)
		{
			short value = item.Value;
			if (potentialFeaturesAge >= 0 && CharacterFeature.Instance[value].Mergeable)
			{
				_potentialFeatureIds.Add(value);
			}
			else
			{
				_featureIds.Add(value);
			}
		}
		if (potentialFeaturesAge >= 0)
		{
			int num = _potentialFeatureIds.Count * potentialFeaturesAge / 16;
			for (int i = 0; i < num; i++)
			{
				_featureIds.Add(_potentialFeatureIds[i]);
			}
		}
	}

	[Obsolete]
	private void GenerateFixedFeatures(Dictionary<short, short> featureGroup2Id)
	{
		short featureId = 196;
		short featureId2 = 209;
		int count = _featureIds.Count;
		for (int i = 0; i < count; i++)
		{
			short num = _featureIds[i];
			switch (CharacterFeature.Instance[num].MutexGroupId)
			{
			case 196:
				featureId = num;
				break;
			case 209:
				featureId2 = num;
				break;
			}
		}
		AddFeature(featureGroup2Id, featureId);
		AddFeature(featureGroup2Id, featureId2);
		for (int j = 0; j < count; j++)
		{
			AddFeature(featureGroup2Id, _featureIds[j]);
		}
	}

	[Obsolete]
	private void GenerateGeneticFeatures(IRandomSource random, Dictionary<short, short> featureGroup2Id, Character mother, PregnantState pregnantState, Character father, DeadCharacter deadFather)
	{
		if (mother == null && father == null && deadFather == null)
		{
			return;
		}
		List<short> list = null;
		List<short> list2 = null;
		if (pregnantState != null)
		{
			list = pregnantState.MotherFeatureIds;
			list2 = pregnantState.FatherFeatureIds;
		}
		else
		{
			if (mother != null)
			{
				list = mother.GetFeatureIds();
			}
			if (father != null)
			{
				list2 = father.GetFeatureIds();
			}
			else if (deadFather != null)
			{
				list2 = deadFather.FeatureIds;
			}
		}
		Dictionary<short, (short, short)> dictionary = new Dictionary<short, (short, short)>();
		if (list2 != null)
		{
			int count = list2.Count;
			for (int i = 0; i < count; i++)
			{
				short num = list2[i];
				CharacterFeatureItem characterFeatureItem = CharacterFeature.Instance[num];
				short mutexGroupId = characterFeatureItem.MutexGroupId;
				sbyte geneticProb = characterFeatureItem.GeneticProb;
				if (characterFeatureItem.Mergeable)
				{
					dictionary[mutexGroupId] = (-1, num);
				}
				else if (geneticProb > 0 && !featureGroup2Id.ContainsKey(mutexGroupId) && random.CheckPercentProb(geneticProb))
				{
					featureGroup2Id.Add(mutexGroupId, num);
				}
			}
		}
		if (list != null)
		{
			int count2 = list.Count;
			for (int j = 0; j < count2; j++)
			{
				short num2 = list[j];
				CharacterFeatureItem characterFeatureItem2 = CharacterFeature.Instance[num2];
				short mutexGroupId2 = characterFeatureItem2.MutexGroupId;
				sbyte geneticProb2 = characterFeatureItem2.GeneticProb;
				if (characterFeatureItem2.Mergeable)
				{
					if (dictionary.TryGetValue(mutexGroupId2, out var value))
					{
						dictionary[mutexGroupId2] = (num2, value.Item2);
					}
				}
				else if (geneticProb2 > 0 && !featureGroup2Id.ContainsKey(mutexGroupId2) && random.CheckPercentProb(geneticProb2))
				{
					featureGroup2Id.Add(mutexGroupId2, num2);
				}
			}
		}
		foreach (KeyValuePair<short, (short, short)> item in dictionary)
		{
			short key = item.Key;
			var (num3, num4) = item.Value;
			if (num3 < 0 || num4 < 0 || featureGroup2Id.ContainsKey(key))
			{
				continue;
			}
			sbyte level = CharacterFeature.Instance[num3].Level;
			sbyte level2 = CharacterFeature.Instance[num4].Level;
			sbyte b = (sbyte)((level + level2) / 2);
			if (level > 0 && level2 > 0)
			{
				int percentProb = (3 - b) * 40;
				if (random.CheckPercentProb(percentProb))
				{
					b++;
				}
			}
			else if (level < 0 && level2 < 0)
			{
				int percentProb2 = (3 + b) * 40;
				if (random.CheckPercentProb(percentProb2))
				{
					b--;
				}
			}
			if (b != 0)
			{
				short mergeableFeatureIdByLevel = CharacterDomain.GetMergeableFeatureIdByLevel(key, b);
				featureGroup2Id.Add(key, mergeableFeatureIdByLevel);
			}
		}
	}

	[Obsolete]
	private void GenerateRandomBasicFeatures(DataContext context, Dictionary<short, short> featureGroup2Id, bool isProtagonist = false, bool allGoodBasicFeatures = false)
	{
		IRandomSource random = context.Random;
		int num = (allGoodBasicFeatures ? 5 : GenerateRandomBasicFeaturesCount(context.Random));
		foreach (KeyValuePair<short, short> item in featureGroup2Id)
		{
			short value = item.Value;
			if (CharacterFeature.Instance[value].Basic)
			{
				num--;
			}
		}
		if (num <= 0)
		{
			return;
		}
		int num2 = random.Next(101);
		for (int i = 0; i < num; i++)
		{
			if (allGoodBasicFeatures || random.CheckPercentProb(num2))
			{
				var (key, num3) = CharacterDomain.GetRandomBasicFeature(random, isProtagonist, _gender, isPositive: true, featureGroup2Id);
				if (num3 >= 0)
				{
					featureGroup2Id.Add(key, num3);
					num2 -= 20;
				}
			}
			else
			{
				var (key2, num4) = CharacterDomain.GetRandomBasicFeature(random, isProtagonist, _gender, isPositive: false, featureGroup2Id);
				if (num4 >= 0)
				{
					featureGroup2Id.Add(key2, num4);
					num2 += 20;
				}
			}
		}
	}

	[Obsolete]
	private static int GenerateRandomBasicFeaturesCount(IRandomSource random)
	{
		return RedzenHelper.SkewDistribute(random, 4f, 0.333f, 3f, 3, 7);
	}

	[Obsolete("Use GameData.Domains.Organization.OrganizationDomain.GetRandomOrgMemberClothing instead.")]
	private static short GetOrgClothing(IRandomSource random, OrganizationMemberItem orgMemberConfig)
	{
		return OrganizationDomain.GetRandomOrgMemberClothing(random, orgMemberConfig);
	}

	private ProtagonistFeatureRelatedStatus OfflineApplyProtagonistFeaturesAndGenome(DataContext context, ProtagonistCreationInfo info, List<GameData.Domains.CombatSkill.CombatSkill> combatSkills)
	{
		ProtagonistFeatureRelatedStatus protagonistFeatureRelatedStatus = new ProtagonistFeatureRelatedStatus(combatSkills);
		Dictionary<short, DataList<TemplateKey>> protagonistCustomItems = info.ProtagonistCustomItems;
		if (protagonistCustomItems != null && protagonistCustomItems.Count > 0)
		{
			foreach (KeyValuePair<short, DataList<TemplateKey>> protagonistCustomItem in info.ProtagonistCustomItems)
			{
				protagonistCustomItem.Deconstruct(out var key, out var value);
				short key2 = key;
				DataList<TemplateKey> dataList = value;
				if (dataList == null || dataList.Count <= 0)
				{
					continue;
				}
				ProtagonistFeatureRelatedStatus protagonistFeatureRelatedStatus2 = protagonistFeatureRelatedStatus;
				if (protagonistFeatureRelatedStatus2.CustomItems == null)
				{
					protagonistFeatureRelatedStatus2.CustomItems = new Dictionary<short, List<ItemKey>>();
				}
				List<ItemKey> orNew = protagonistFeatureRelatedStatus.CustomItems.GetOrNew(key2);
				foreach (TemplateKey item in dataList)
				{
					item.Deconstruct(out var itemType, out key);
					sbyte itemType2 = itemType;
					short templateId = key;
					ItemKey itemKey = DomainManager.Item.CreateItem(context, itemType2, templateId);
					_inventory.OfflineAdd(itemKey, 1);
					orNew.Add(itemKey);
				}
			}
		}
		List<short> protagonistFeatureIds = info.ProtagonistFeatureIds;
		if (protagonistFeatureIds != null && protagonistFeatureIds.Count > 0)
		{
			int i = 0;
			for (int count = info.ProtagonistFeatureIds.Count; i < count; i++)
			{
				short protagonistFeatureId = info.ProtagonistFeatureIds[i];
				OfflineApplyProtagonistFeature(context, protagonistFeatureId, protagonistFeatureRelatedStatus);
			}
		}
		List<short> inscribedFeatureIds = ((info.CustomPreset != null) ? info.CustomPreset.SelectedFeatures : info.InscribedChar?.FeatureIds);
		OfflineCreateProtagonistRandomFeatures(context, inscribedFeatureIds, protagonistFeatureRelatedStatus.AddFeatureLongevity);
		Tester.Assert(!IsCompletelyInfected());
		Genome.CreateRandom(context.Random, ref _genome);
		return protagonistFeatureRelatedStatus;
	}

	private unsafe void OfflineApplyProtagonistFeature(DataContext context, short protagonistFeatureId, ProtagonistFeatureRelatedStatus status)
	{
		switch (protagonistFeatureId)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
			break;
		case 12:
			status.CreateCloseFriend = true;
			break;
		case 13:
			break;
		case 14:
			OfflineApplyProtagonistFeature_PoisonResists();
			break;
		case 15:
			status.AddFeatureLongevity = true;
			break;
		case 16:
			break;
		case 17:
		{
			ref int reference = ref _resources.Items[6];
			reference += 60000;
			break;
		}
		case 18:
			OfflineApplyProtagonistFeature_Wines(context);
			break;
		case 19:
			OfflineApplyProtagonistFeature_Teas(context);
			break;
		case 20:
			OfflineApplyProtagonistFeature_Clothing(context);
			break;
		case 21:
			OfflineApplyProtagonistFeature_Rope(context);
			break;
		case 22:
			OfflineApplyProtagonistFeature_CricketJar(context);
			break;
		case 23:
			break;
		case 24:
			OfflineApplyProtagonistFeature_Horse(context);
			break;
		case 25:
		case 26:
			break;
		case 27:
			OfflineApplyProtagonistFeature_Medicines(context);
			break;
		case 28:
			OfflineApplyProtagonistFeature_SealOfMerchant(context);
			break;
		case 29:
			OfflineApplyProtagonistFeature_Fruit(context);
			break;
		case 30:
			OfflineApplyProtagonistFeature_Accessory(context, status);
			break;
		case 31:
			OfflineApplyProtagonistFeature_Construction(context);
			break;
		case 32:
			OfflineApplyProtagonistFeature_Literature(context, status);
			break;
		case 33:
			OfflineApplyProtagonistFeature_Religion(context, status);
			break;
		case 34:
			OfflineApplyProtagonistFeature_WitchDoctor(context, status);
			break;
		case 35:
			OfflineApplyProtagonistFeature_Artisan(context, status);
			break;
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
			break;
		case 47:
			OfflineApplyProtagonistFeature_SkillBooks(context);
			break;
		default:
			throw new Exception($"Unsupported ProtagonistFeatureId: {protagonistFeatureId}");
		}
	}

	private void OfflineApplyProtagonistFeature_PoisonResists()
	{
		_currNeili += 810;
		_extraNeili += 810;
	}

	private void OfflineApplyProtagonistFeature_Clothing(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateClothing(context, 95, _gender);
		GameData.Domains.Item.Clothing element_Clothing = DomainManager.Item.GetElement_Clothing(itemKey.Id);
		element_Clothing.SetEquipmentEffectId(66, context);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateClothing(context, 96, _gender);
		element_Clothing = DomainManager.Item.GetElement_Clothing(itemKey.Id);
		element_Clothing.SetEquipmentEffectId(66, context);
		_inventory.OfflineAdd(itemKey, 1);
	}

	private void OfflineApplyProtagonistFeature_Rope(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateMisc(context, 88);
		_inventory.OfflineAdd(itemKey, 3);
	}

	private void OfflineApplyProtagonistFeature_Wines(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateItem(context, 9, 6);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 9, 5);
		_inventory.OfflineAdd(itemKey, 2);
		itemKey = DomainManager.Item.CreateItem(context, 9, 15);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 9, 14);
		_inventory.OfflineAdd(itemKey, 2);
	}

	private void OfflineApplyProtagonistFeature_Teas(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateItem(context, 9, 24);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 9, 23);
		_inventory.OfflineAdd(itemKey, 2);
		itemKey = DomainManager.Item.CreateItem(context, 9, 33);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 9, 32);
		_inventory.OfflineAdd(itemKey, 2);
	}

	private void OfflineApplyProtagonistFeature_Horse(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateCarrier(context, 24);
		_inventory.OfflineAdd(itemKey, 1);
	}

	private void OfflineApplyProtagonistFeature_CricketJar(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateMisc(context, 97);
		_inventory.OfflineAdd(itemKey, 1);
		DomainManager.Taiwu.SetCricketLuckPoint(100, context);
	}

	private void OfflineApplyProtagonistFeature_Medicines(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateItem(context, 8, 64);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 8, 63);
		_inventory.OfflineAdd(itemKey, 2);
		itemKey = DomainManager.Item.CreateItem(context, 8, 76);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 8, 75);
		_inventory.OfflineAdd(itemKey, 2);
		itemKey = DomainManager.Item.CreateItem(context, 8, 92);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 8, 91);
		_inventory.OfflineAdd(itemKey, 2);
		itemKey = DomainManager.Item.CreateItem(context, 8, 104);
		_inventory.OfflineAdd(itemKey, 1);
		itemKey = DomainManager.Item.CreateItem(context, 8, 103);
		_inventory.OfflineAdd(itemKey, 2);
	}

	private void OfflineApplyProtagonistFeature_SealOfMerchant(DataContext context)
	{
		for (int i = 0; i < 3; i++)
		{
			ItemKey itemKey = DomainManager.Item.CreateMisc(context, 380);
			_inventory.OfflineAdd(itemKey, 1);
		}
	}

	private void OfflineApplyProtagonistFeature_Fruit(DataContext context)
	{
		ItemKey itemKey = DomainManager.Item.CreateFood(context, 8);
		_inventory.OfflineAdd(itemKey, 9);
	}

	private void OfflineApplyProtagonistFeature_Accessory(DataContext context, ProtagonistFeatureRelatedStatus status)
	{
		Dictionary<short, List<ItemKey>> customItems = status.CustomItems;
		if (customItems == null || customItems.Count <= 0 || !customItems.TryGetValue(30, out var value))
		{
			return;
		}
		foreach (ItemKey item in value)
		{
			GameData.Domains.Item.Accessory element_Accessories = DomainManager.Item.GetElement_Accessories(item.Id);
			element_Accessories.SetEquipmentEffectId(67, context);
		}
	}

	private static void OfflineApplyProtagonistFeature_Construction(DataContext context)
	{
		DomainManager.Taiwu.SetProsperousConstruction(value: true, context);
		DomainManager.Building.ApplyProsperousConstruction(context);
	}

	private void OfflineApplyProtagonistFeature_Literature(DataContext context, ProtagonistFeatureRelatedStatus status)
	{
		sbyte[] lifeSkillTypes = new sbyte[4] { 0, 1, 2, 3 };
		OfflineBuffLifeSkills(context, lifeSkillTypes, status);
	}

	private void OfflineApplyProtagonistFeature_Religion(DataContext context, ProtagonistFeatureRelatedStatus status)
	{
		sbyte[] lifeSkillTypes = new sbyte[4] { 13, 12, 5, 14 };
		OfflineBuffLifeSkills(context, lifeSkillTypes, status);
	}

	private void OfflineApplyProtagonistFeature_WitchDoctor(DataContext context, ProtagonistFeatureRelatedStatus status)
	{
		sbyte[] lifeSkillTypes = new sbyte[4] { 8, 9, 4, 15 };
		OfflineBuffLifeSkills(context, lifeSkillTypes, status);
	}

	private void OfflineApplyProtagonistFeature_Artisan(DataContext context, ProtagonistFeatureRelatedStatus status)
	{
		sbyte[] lifeSkillTypes = new sbyte[4] { 6, 7, 11, 10 };
		OfflineBuffLifeSkills(context, lifeSkillTypes, status);
	}

	private void OfflineBuffLifeSkills(DataContext context, IReadOnlyList<sbyte> lifeSkillTypes, ProtagonistFeatureRelatedStatus status)
	{
		for (int i = 0; i < lifeSkillTypes.Count; i++)
		{
			sbyte b = lifeSkillTypes[i];
			for (int j = 0; j <= 2; j++)
			{
				foreach (SkillBookItem item in (IEnumerable<SkillBookItem>)Config.SkillBook.Instance)
				{
					if (item.LifeSkillType != b || item.Grade != j)
					{
						continue;
					}
					ItemKey itemKey = DomainManager.Item.CreateSkillBook(context, item.TemplateId, 5, -1, -1, 50);
					_inventory.OfflineAdd(itemKey, 1);
					GameData.Domains.Item.SkillBook element_SkillBooks = DomainManager.Item.GetElement_SkillBooks(itemKey.Id);
					if (status.LifeSkillBooks == null)
					{
						status.LifeSkillBooks = new List<GameData.Domains.Item.SkillBook>();
					}
					status.LifeSkillBooks.Add(element_SkillBooks);
					break;
				}
			}
		}
	}

	private void OfflineApplyProtagonistFeature_SkillBooks(DataContext context)
	{
		MapBlockData mapBlockData = null;
		Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(135);
		Span<MapBlockData> span = areaBlocks;
		for (int i = 0; i < span.Length; i++)
		{
			MapBlockData mapBlockData2 = span[i];
			if (mapBlockData2.GetConfig().SubType == EMapBlockSubType.Zhulu)
			{
				mapBlockData = mapBlockData2;
				break;
			}
		}
		if (mapBlockData == null)
		{
			return;
		}
		ByteCoordinate blockPos = mapBlockData.GetBlockPos();
		List<MapBlockData> list = ObjectPool<List<MapBlockData>>.Instance.Get();
		List<MapBlockData> list2 = ObjectPool<List<MapBlockData>>.Instance.Get();
		Span<MapBlockData> span2 = areaBlocks;
		for (int j = 0; j < span2.Length; j++)
		{
			MapBlockData mapBlockData3 = span2[j];
			if (mapBlockData3.GetManhattanDistanceToPos(blockPos.X, blockPos.Y) == 2 && mapBlockData3.IsPassable())
			{
				list.Add(mapBlockData3);
			}
		}
		foreach (MapBlockData item in list)
		{
			if (item.GetConfig().SubType != EMapBlockSubType.DarkPool)
			{
				list2.Add(item);
			}
		}
		if (list.Count > 0)
		{
			MapBlockData mapBlockData4 = ((list2.Count > 0) ? list2.GetRandom(context.Random) : list.GetRandom(context.Random));
			Location location = mapBlockData4.GetLocation();
			DomainManager.Adventure.GenerateAny(context, 940661293, location)?.CallCharacters(context);
			mapBlockData4.SetVisible(visible: true, context);
		}
		ObjectPool<List<MapBlockData>>.Instance.Return(list);
		ObjectPool<List<MapBlockData>>.Instance.Return(list2);
	}

	ValueInfo IValueSelector.SelectValue(Evaluator evaluator, string identifier)
	{
		if (1 == 0)
		{
		}
		ValueInfo result = ((!(identifier == "MapBlock")) ? ValueInfo.Void : evaluator.PushEvaluationResult(DomainManager.Map.GetBlock(GetValidLocation())));
		if (1 == 0)
		{
		}
		return result;
	}
}
