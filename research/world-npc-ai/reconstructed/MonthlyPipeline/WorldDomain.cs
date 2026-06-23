using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using Config;
using Config.ConfigCells;
using GameData.Achievement;
using GameData.ArchiveData;
using GameData.Combat.Math;
using GameData.Common;
using GameData.Common.Binary;
using GameData.Common.SingleValueCollection;
using GameData.Common.WorkerThread;
using GameData.Dependencies;
using GameData.DLC;
using GameData.DLC.FiveLoong;
using GameData.DomainEvents;
using GameData.Domains.Adventure;
using GameData.Domains.Building;
using GameData.Domains.Character;
using GameData.Domains.Character.Ai.ParallelAdvanceMonth;
using GameData.Domains.Character.Ai.ParallelAdvanceMonth.Definition;
using GameData.Domains.Character.Creation;
using GameData.Domains.Character.Display;
using GameData.Domains.Character.ParallelModifications;
using GameData.Domains.Character.Relation;
using GameData.Domains.Combat;
using GameData.Domains.CombatSkill;
using GameData.Domains.Global;
using GameData.Domains.Information;
using GameData.Domains.Information.Secret;
using GameData.Domains.Item;
using GameData.Domains.Item.Display;
using GameData.Domains.LifeRecord;
using GameData.Domains.LifeRecord.GeneralRecord;
using GameData.Domains.Map;
using GameData.Domains.Mod;
using GameData.Domains.Organization;
using GameData.Domains.Organization.Display;
using GameData.Domains.Taiwu;
using GameData.Domains.Taiwu.Profession;
using GameData.Domains.Taiwu.VillagerRole;
using GameData.Domains.TaiwuEvent;
using GameData.Domains.TaiwuEvent.EventHelper;
using GameData.Domains.World.Display;
using GameData.Domains.World.MonthlyEvent;
using GameData.Domains.World.Notification;
using GameData.Domains.World.Task;
using GameData.GameDataBridge;
using GameData.Serializer;
using GameData.Utilities;
using GameData.Utilities.Information;
using NLog;
using Redzen.Random;

namespace GameData.Domains.World;

[GameDataDomain(1)]
public class WorldDomain : BaseGameDataDomain
{
	public delegate void ChallengeModeInitialEffectHandler(DataContext context, ChallengeModeInfo info);

	private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private uint _worldId;

	[DomainData(DomainDataType.SingleValue, false, true, true, true)]
	private sbyte _xiangshuProgress;

	[DomainData(DomainDataType.ElementList, true, false, true, true, ArrayElementsCount = 9)]
	private readonly XiangshuAvatarTaskStatus[] _xiangshuAvatarTaskStatuses;

	[DomainData(DomainDataType.SingleValue, true, false, true, true, ArrayElementsCount = 9)]
	private sbyte[] _xiangshuAvatarTasksInOrder;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private short _mainStoryLineProgress;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private bool _beatRanChenZi;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private ulong _worldFunctionsStatuses;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, false)]
	private readonly Dictionary<int, string> _customTexts;

	[DomainData(DomainDataType.SingleValue, true, false, false, false)]
	private int _nextCustomTextId;

	[DomainData(DomainDataType.SingleValue, false, true, true, true)]
	private WorldStateData _worldStateData;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, false)]
	private Dictionary<short, GameStatRecordWrapper> _gameStatSaved = new Dictionary<short, GameStatRecordWrapper>();

	private Dictionary<short, GameStatRecordWrapper> _gameStats = new Dictionary<short, GameStatRecordWrapper>();

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, true)]
	private readonly Dictionary<short, BigEventRecord> _bigEvents;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private ChallengeModeData _challengeModeData;

	private static readonly Dictionary<EChallengeModeImplement, ChallengeModeInitialEffectHandler> ChallengeModeInitialEffect = new Dictionary<EChallengeModeImplement, ChallengeModeInitialEffectHandler>
	{
		{
			EChallengeModeImplement.WugKing,
			ApplyChallengeModeWugKing
		},
		{
			EChallengeModeImplement.Exp,
			ApplyChallengeModeExp
		},
		{
			EChallengeModeImplement.MoneyAndResources,
			ApplyChallengeModeMoneyAndResources
		},
		{
			EChallengeModeImplement.MoreActionPoint,
			ApplyChallengeModeMoreActionPointInit
		},
		{
			EChallengeModeImplement.ReincarnationBonus,
			ApplyChallengeModeReincarnationBonus
		}
	};

	private Version _currWorldGameVersion;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, true)]
	private readonly Dictionary<short, sbyte> _triggeredGuidingChapterDictionary;

	[DomainData(DomainDataType.Binary, true, false, true, true, CollectionCapacity = 1024)]
	private readonly InstantNotificationCollection _instantNotifications;

	private int _instantNotificationsCommittedOffset;

	private readonly List<short> _instantNotificationTemplateIds = new List<short>();

	private readonly Dictionary<short, string> _instantNotificationTemplateId2Name = new Dictionary<short, string>();

	private Type _instantNotificationCollectionType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private bool _exorcismEnabled;

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private bool _onHandingMonthlyEventBlock;

	[DomainData(DomainDataType.SingleValueCollection, true, false, false, false)]
	private readonly Dictionary<short, int> _monthlyEventLastTriggerDates;

	private MonthlyEventCollection _monthlyEventCollection;

	private bool _isTaiwuDying;

	private bool _isTaiwuGettingCompletelyInfected;

	private bool _isTaiwuVillageDestroyed;

	public bool IsTaiwuHunterDie;

	private bool _isTaiwuDyingOfDystocia;

	private int _toRepayKindnessCharId = -1;

	private static readonly BinaryHeap<(int offset, int score)> SpecialEvents = new BinaryHeap<(int, int)>(((int offset, int score) a, (int offset, int score) b) => a.score.CompareTo(b.score));

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private List<int> _sortedMonthlyNotificationSortingGroups;

	[Obsolete("Use ExtraDomain._previousMonthlyNotifications instead.")]
	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private MonthlyNotificationCollection _lastMonthlyNotifications;

	private MonthlyNotificationCollection _currMonthlyNotifications = new MonthlyNotificationCollection();

	private readonly List<short> _monthlyNotificationTemplateIds = new List<short>();

	private readonly Dictionary<short, string> _monthlyNotificationTemplateId2Name = new Dictionary<short, string>();

	private Type _monthlyNotificationCollectionType;

	private readonly List<GameData.Domains.Character.Character> _candidatesCharacters = new List<GameData.Domains.Character.Character>();

	private readonly List<TemplateKey> _candidateItems = new List<TemplateKey>();

	private readonly List<short> _candidateCombatSkills = new List<short>();

	private readonly List<short> _candidateSettlements = new List<short>();

	private readonly List<short> _candidateBuildings = new List<short>();

	private readonly List<short> _candidateAdventures = new List<short>();

	private readonly List<(short colorId, short partId)> _candidateCrickets = new List<(short, short)>();

	private readonly List<short> _candidateChickens = new List<short>();

	private readonly List<short> _canTestMonthlyEventTemplateIdList = new List<short>
	{
		87, 88, 89, 90, 66, 68, 70, 72, 73, 74,
		75, 76, 77, 78, 79, 80, 81, 82, 83, 84,
		85, 86, 114, 115, 116, 117, 118, 343, 344, 280,
		61
	};

	private readonly List<(short monthlyEventTemplateId, int selfCharId, int targetCharId)> _testMonthlyEventList = new List<(short, int, int)>();

	private float _probAdjustOfCreatingCharacter;

	public const sbyte ArchiveFilesBackupsCount = 3;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private byte _worldPopulationType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _characterLifespanType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _combatDifficulty;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _hereticsAmountType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _bossInvasionSpeedType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _worldResourceAmountType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _readingDifficulty;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _breakoutDifficulty;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _loopingDifficulty;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _enemyPracticeLevel;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _favorabilityChange;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private bool _canResetWorldSettings;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private byte _professionUpgrade;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private short _lootYield;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private bool _allowRandomTaiwuHeir;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private bool _restrictOptionsBehaviorType;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private sbyte _taiwuVillageStateTemplateId;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private sbyte _taiwuVillageLandFormType;

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private bool _hideTaiwuOriginalSurname;

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private bool _allowExecute;

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private sbyte _archiveFilesBackupInterval;

	[DomainData(DomainDataType.SingleValue, false, false, true, true)]
	private sbyte _archiveFilesBackupCount;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private int _worldStandardPopulation;

	[DomainData(DomainDataType.SingleValue, false, true, true, true)]
	private List<TaskData> _currTaskList;

	[DomainData(DomainDataType.SingleValue, false, true, true, true)]
	private List<TaskDisplayData> _sortedTaskList;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private List<TaskData> _extraTriggeredTasks;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private List<int> _taskSortingOrder;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private List<int> _pinnedOnTopTasks;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private List<(int, int)> _taskFinishedDateList;

	private const int MonitorIntervalOfAdvancingMonth = 100;

	private const int MinAdvanceMonthTimeMilliseconds = 2000;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private int _currDate;

	[Obsolete("Use ExtraDomain._actionPointCurrMonth instead.")]
	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private sbyte _daysInCurrMonth;

	[DomainData(DomainDataType.SingleValue, false, false, true, false)]
	private sbyte _advancingMonthState;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, false)]
	private Dictionary<sbyte, sbyte> _stateWeathers;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, true)]
	private Dictionary<short, sbyte> _areaStoryWeathers;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private List<MonthNotify> _monthNotifies;

	[DomainData(DomainDataType.SingleValueCollection, true, false, true, true)]
	[Obsolete]
	private Dictionary<int, PermanentMonthNotify> _permanentMonthNotifies;

	private HashSet<NormalInformation> _monthNotifyInformation = new HashSet<NormalInformation>();

	private Dictionary<int, SecretInformationSnapshot> _monthNotifySecretInformation = new Dictionary<int, SecretInformationSnapshot>();

	private HashSet<int> _monthNotifyInBroadcastSecretInformation = new HashSet<int>();

	private int _actionPointPrevMonth;

	[DomainData(DomainDataType.SingleValue, true, false, true, false)]
	private GameVersionInfo _worldVersionInfo;

	[DomainData(DomainDataType.SingleValue, true, false, true, true)]
	private List<int> _newfeatureTriggered;

	private List<int> cachedResult = new List<int>();

	private static readonly DataInfluence[][] CacheInfluences = new DataInfluence[58][];

	private SpinLock _spinLockXiangshuProgress = new SpinLock(enableThreadOwnerTracking: false);

	private static readonly DataInfluence[][] CacheInfluencesXiangshuAvatarTaskStatuses = new DataInfluence[9][];

	private readonly byte[] _dataStatesXiangshuAvatarTaskStatuses = new byte[3];

	private SingleValueCollectionModificationCollection<int> _modificationsCustomTexts = SingleValueCollectionModificationCollection<int>.Create();

	private BinaryModificationCollection _modificationsInstantNotifications = BinaryModificationCollection.Create();

	private SpinLock _spinLockCurrTaskList = new SpinLock(enableThreadOwnerTracking: false);

	private SpinLock _spinLockSortedTaskList = new SpinLock(enableThreadOwnerTracking: false);

	private SpinLock _spinLockWorldStateData = new SpinLock(enableThreadOwnerTracking: false);

	private SingleValueCollectionModificationCollection<short> _modificationsBigEvents = SingleValueCollectionModificationCollection<short>.Create();

	private SingleValueCollectionModificationCollection<sbyte> _modificationsStateWeathers = SingleValueCollectionModificationCollection<sbyte>.Create();

	private SingleValueCollectionModificationCollection<short> _modificationsGameStatSaved = SingleValueCollectionModificationCollection<short>.Create();

	private SingleValueCollectionModificationCollection<short> _modificationsTriggeredGuidingChapterDictionary = SingleValueCollectionModificationCollection<short>.Create();

	private SingleValueCollectionModificationCollection<int> _modificationsPermanentMonthNotifies = SingleValueCollectionModificationCollection<int>.Create();

	private SingleValueCollectionModificationCollection<short> _modificationsAreaStoryWeathers = SingleValueCollectionModificationCollection<short>.Create();

	private Queue<uint> _pendingLoadingOperationIds;

	public int ActionPointRecovery => ApplyChallengeModeMoreActionPointRecovery();

	public int ActionPointMax => ApplyChallengeModeMoreActionPointMax();

	private void OnInitializedDomainData()
	{
		_monthlyEventCollection = new MonthlyEventCollection();
	}

	private void InitializeOnInitializeGameDataModule()
	{
	}

	private void InitializeOnEnterNewWorld()
	{
		DataContext currentThreadDataContext = DataContextManager.GetCurrentThreadDataContext();
		_worldId = currentThreadDataContext.Random.NextUInt();
		_xiangshuProgress = 0;
		_mainStoryLineProgress = 0;
		_worldFunctionsStatuses = 0uL;
		_nextCustomTextId = 0;
		_canResetWorldSettings = false;
		_currDate = GlobalConfig.Instance.GameStartDate;
		_advancingMonthState = 0;
		_instantNotificationsCommittedOffset = 0;
		for (sbyte b = 0; b < _xiangshuAvatarTasksInOrder.Length; b++)
		{
			_xiangshuAvatarTasksInOrder[b] = b;
		}
		CollectionUtils.Shuffle(currentThreadDataContext.Random, _xiangshuAvatarTasksInOrder);
		RegisterTaskSortingOrderUpdate();
		SetWorldFunctionsStatus(currentThreadDataContext, 19);
		SetWorldFunctionsStatus(currentThreadDataContext, 20);
		SetWorldFunctionsStatus(currentThreadDataContext, 17);
		SetMonthNotifies(_monthNotifies, currentThreadDataContext);
		Logger.Info($"EnterNewWorld: {_worldId}");
	}

	private void OnLoadedArchiveData()
	{
		CheckWorldGameVersion();
		_instantNotificationsCommittedOffset = _instantNotifications.Size;
		RegisterTaskSortingOrderUpdate();
		InitializeStatData();
		Logger.Info($"LoadWorld: {_worldId}");
	}

	[ObjectCollectionDependency(4, 0, new ushort[] { 28 }, Condition = InfluenceCondition.CharIsTaiwu)]
	private sbyte CalcXiangshuProgress()
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		if (taiwu == null)
		{
			return 0;
		}
		int consummateLevel = taiwu.GetConsummateLevel();
		return (sbyte)Math.Clamp(consummateLevel, 0, 18);
	}

	[SingleValueDependency(1, new ushort[] { 1, 26, 6 })]
	[ElementListDependency(20, 0, 15)]
	[SingleValueDependency(5, new ushort[] { 22, 0, 7, 8, 55, 65, 31, 69, 70 })]
	[SingleValueDependency(2, new ushort[] { 56 })]
	[ObjectCollectionDependency(4, 0, new ushort[] { 21, 26, 44, 64 }, Condition = InfluenceCondition.CharIsTaiwu)]
	[ObjectCollectionDependency(4, 0, new ushort[] { 104, 103, 94, 19, 26, 17, 111 }, Condition = InfluenceCondition.CharIsInTaiwuGroup)]
	[SingleValueDependency(1, new ushort[] { 45 })]
	[SingleValueDependency(1, new ushort[] { 36 })]
	[SingleValueDependency(1, new ushort[] { 52 })]
	[SingleValueCollectionDependency(19, new ushort[] { 95, 146 })]
	[ElementListDependency(19, 41, 15)]
	[SingleValueCollectionDependency(3, new ushort[] { 14 })]
	[SingleValueDependency(3, new ushort[] { 16, 18 })]
	[SingleValueDependency(2, new ushort[] { 65 })]
	[SingleValueCollectionDependency(4, new ushort[] { 33 }, Scope = InfluenceScope.TaiwuChar)]
	[SingleValueDependency(9, new ushort[] { 11 })]
	[SingleValueDependency(12, new ushort[] { 0 })]
	[ObjectCollectionDependency(4, 0, new ushort[] { 46 }, Condition = InfluenceCondition.CharIsTaiwu)]
	[SingleValueCollectionDependency(5, new ushort[] { 43, 44 })]
	[SingleValueDependency(19, new ushort[] { 10, 122, 120 })]
	[ObjectCollectionDependency(7, 0, new ushort[] { 6 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ObjectCollectionDependency(17, 2, new ushort[] { 259 }, Scope = InfluenceScope.TaiwuChar)]
	private WorldStateData CalcWorldStateData()
	{
		WorldStateData data = default(WorldStateData);
		data.DetectWarehouseOverload();
		data.DetectResourceOverload();
		data.DetectInventoryOverload();
		data.DetectInjuries();
		data.DetectPoisons();
		data.DetectDisorderOfQi();
		data.DetectTeammateInjuries();
		data.DetectXiangshuInvasionProgress();
		data.DetectXiangshuInfection();
		data.DetectMainStory();
		data.DetectXiangshuAvatars();
		data.DetectMartialArtTournament();
		data.DetectChangeWorldCreation();
		data.DetectLoongDebuff();
		data.DetectInFulongFlameArea();
		data.DetectTribulation();
		data.DetectSectMainStory();
		data.DetectTaiwuWanted();
		data.DetectTeammateDying();
		data.DetectHomelessVillager();
		data.DetectNeiliConflicting();
		data.DetectChallengeMode();
		data.DetectLoopingStates();
		data.DetectReadingStates();
		return data;
	}

	[ElementListDependency(1, 2, 9)]
	[SingleValueDependency(1, new ushort[] { 6 })]
	[SingleValueDependency(12, new ushort[] { 0 })]
	[SingleValueDependency(5, new ushort[] { 31 })]
	[SingleValueDependency(1, new ushort[] { 45 })]
	[SingleValueDependency(19, new ushort[] { 147 })]
	[SingleValueDependency(10, new ushort[] { 3 })]
	[SingleValueDependency(10, new ushort[] { 2 })]
	[SingleValueCollectionDependency(19, new ushort[] { 146 })]
	[SingleValueCollectionDependency(9, new ushort[] { 0 })]
	[ObjectCollectionDependency(4, 0, new ushort[] { 57, 55, 17 }, Condition = InfluenceCondition.CharIsTaskRelated)]
	[ObjectCollectionDependency(7, 0, new ushort[] { 2, 4, 9 }, Scope = InfluenceScope.CombatSkillOwner)]
	[ObjectCollectionDependency(3, 0, new ushort[] { 19 })]
	private void CalcCurrTaskList(List<TaskData> value)
	{
		if (!DomainManager.Global.GetLoadedAllArchiveData())
		{
			return;
		}
		AdventureTaiwu adventureTaiwu = DomainManager.Adventure.GetAdventureTaiwu();
		AdventureRuntime adventureRuntime = (adventureTaiwu.InAdventure ? adventureTaiwu.Adventure : null);
		int num = adventureRuntime?.GetParameter("ConchShipPresetKey_Task_Count").Current ?? 0;
		Span<int> span = stackalloc int[num];
		SpanList<int> linearChains = span;
		for (int i = 0; i < num; i++)
		{
			AddExtraTask(value, ref linearChains, adventureRuntime.GetParameter(AdventureConstants.TaskKey(i)).AsTask);
		}
		List<TaskData> extraTriggeredTasks = GetExtraTriggeredTasks();
		span = stackalloc int[Math.Min(extraTriggeredTasks.Count, TaskChain.Instance.Count)];
		SpanList<int> linearChains2 = span;
		foreach (TaskData item4 in extraTriggeredTasks)
		{
			AddExtraTask(value, ref linearChains2, item4);
		}
		foreach (TaskChainItem item5 in (IEnumerable<TaskChainItem>)TaskChain.Instance)
		{
			if (item5.TaskList.Count <= 0)
			{
				continue;
			}
			List<(int, int)> taskFinishedDateList = GetTaskFinishedDateList();
			bool flag = !CheckRequiredTasksStatus(item5);
			bool flag2 = item5.StartConditions.Count > 0 && !item5.StartConditions.TrueForAll(TaskConditionChecker.CheckCondition);
			bool flag3 = item5.RemoveCondtions.Count > 0 && item5.RemoveCondtions.TrueForAll(TaskConditionChecker.CheckCondition);
			bool flag4 = !flag && !flag2 && !flag3;
			if (linearChains2.Contains(item5.TemplateId) || linearChains.Contains(item5.TemplateId))
			{
				continue;
			}
			foreach (int task in item5.TaskList)
			{
				TaskInfoItem taskInfoItem = TaskInfo.Instance[task];
				if (taskInfoItem.IsTriggeredTask)
				{
					continue;
				}
				bool flag5 = false;
				bool flag6 = false;
				int index = -1;
				for (int j = 0; j < taskFinishedDateList.Count; j++)
				{
					var (num2, num3) = taskFinishedDateList[j];
					if (num2 == task)
					{
						flag5 = true;
						index = j;
						flag6 = num3 != -1;
						break;
					}
				}
				if (!flag4 && !flag6)
				{
					continue;
				}
				if (!flag6)
				{
					if (!CheckRequiredTasksStatus(taskInfoItem))
					{
						continue;
					}
					if (taskInfoItem.RunCondition.Count > 0 && !taskInfoItem.RunCondition.TrueForAll(TaskConditionChecker.CheckCondition))
					{
						if (!flag5 || taskInfoItem.FinishCondition.Count > 0)
						{
							continue;
						}
						flag6 = true;
						taskFinishedDateList[index] = (task, DomainManager.World.GetCurrDate());
					}
					if (flag5 && taskInfoItem.FinishCondition.Count > 0 && taskInfoItem.FinishCondition.TrueForAll(TaskConditionChecker.CheckCondition))
					{
						flag6 = true;
						taskFinishedDateList[index] = (task, DomainManager.World.GetCurrDate());
					}
					if (!flag5)
					{
						taskFinishedDateList.Add((task, -1));
					}
					bool flag7 = taskInfoItem.BlockCondition.Count > 0 && taskInfoItem.BlockCondition.TrueForAll(TaskConditionChecker.CheckCondition);
					TaskData taskData = default(TaskData);
					taskData.TaskChainId = item5.TemplateId;
					taskData.TaskInfoId = task;
					taskData.TaskStatus = (byte)(flag6 ? 2 : (flag7 ? 1 : 0));
					TaskData item = taskData;
					value.Add(item);
				}
				else if (!taskInfoItem.UnableRepeat && CheckRequiredTasksStatus(taskInfoItem) && taskInfoItem.RunCondition.Count > 0 && taskInfoItem.RunCondition.TrueForAll(TaskConditionChecker.CheckCondition) && ((taskInfoItem.FinishCondition.Count > 0 && !taskInfoItem.FinishCondition.TrueForAll(TaskConditionChecker.CheckCondition)) || taskInfoItem.FinishCondition.Count <= 0))
				{
					taskFinishedDateList.RemoveAt(index);
					taskFinishedDateList.Add((task, -1));
					bool flag8 = taskInfoItem.BlockCondition.Count > 0 && taskInfoItem.BlockCondition.TrueForAll(TaskConditionChecker.CheckCondition);
					TaskData taskData = default(TaskData);
					taskData.TaskChainId = item5.TemplateId;
					taskData.TaskInfoId = task;
					taskData.TaskStatus = (byte)(flag8 ? 1 : 0);
					TaskData item2 = taskData;
					value.Add(item2);
				}
				else
				{
					TaskData taskData = default(TaskData);
					taskData.TaskChainId = item5.TemplateId;
					taskData.TaskInfoId = task;
					taskData.TaskStatus = 2;
					TaskData item3 = taskData;
					value.Add(item3);
				}
				if (item5.Type != 0 || flag6)
				{
					continue;
				}
				break;
			}
		}
	}

	private void AddExtraTask(List<TaskData> value, ref SpanList<int> linearChains, TaskData extraTask)
	{
		TaskInfoItem taskInfoItem = TaskInfo.Instance[extraTask.TaskInfoId];
		if (!CheckRequiredTasksStatus(taskInfoItem))
		{
			return;
		}
		TaskChainItem taskChainItem = TaskChain.Instance[extraTask.TaskChainId];
		if (!CheckRequiredTasksStatus(taskChainItem))
		{
			return;
		}
		List<int> removeCondtions = taskChainItem.RemoveCondtions;
		if (removeCondtions == null || removeCondtions.Count <= 0 || !taskChainItem.RemoveCondtions.TrueForAll(TaskConditionChecker.CheckCondition))
		{
			bool flag = taskInfoItem.BlockCondition.Count > 0 && taskInfoItem.BlockCondition.TrueForAll(TaskConditionChecker.CheckCondition);
			TaskData item = extraTask;
			if (item.TaskStatus != 2)
			{
				item.TaskStatus = (byte)(flag ? 1 : 0);
			}
			value.Add(item);
			if (TaskChain.Instance[item.TaskChainId].Type == ETaskChainType.Line && !linearChains.Contains(item.TaskChainId) && item.TaskStatus != 2)
			{
				linearChains.Add(extraTask.TaskChainId);
			}
		}
	}

	private bool CheckRequiredTasksStatus(TaskInfoItem taskCfg)
	{
		return CheckRequiredTasksStatus(taskCfg.RequireFinishedTask, taskCfg.RequireUntriggeredTask);
	}

	private bool CheckRequiredTasksStatus(TaskChainItem taskChainCfg)
	{
		return CheckRequiredTasksStatus(taskChainCfg.RequireFinishedTask, taskChainCfg.RequireUntriggeredTask);
	}

	private bool CheckRequiredTasksStatus(int requiredFinishedTask, int requiredUntriggeredTask)
	{
		if (requiredFinishedTask >= 0 && (!TryGetExtraTriggeredTaskStatus(requiredFinishedTask, out var taskStatus) || taskStatus != 2))
		{
			return false;
		}
		if (requiredUntriggeredTask >= 0 && TryGetExtraTriggeredTaskStatus(requiredUntriggeredTask, out var _))
		{
			return false;
		}
		return true;
	}

	[SingleValueDependency(1, new ushort[] { 29, 46 })]
	private void CalcSortedTaskList(List<TaskDisplayData> value)
	{
		List<TaskData> currTaskList = GetCurrTaskList();
		List<int> sortingOrder = GetTaskSortingOrder();
		List<(int, int)> taskFinishedDateList = GetTaskFinishedDateList();
		bool flag = DomainManager.Taiwu.AtPastTaiwuVillage();
		foreach (TaskData item2 in currTaskList)
		{
			TaskInfoItem taskInfoItem = TaskInfo.Instance[item2.TaskInfoId];
			if (taskInfoItem == null)
			{
				PredefinedLog.Show(10, item2.TaskInfoId);
				continue;
			}
			TaskChainItem taskChainItem = TaskChain.Instance[item2.TaskChainId];
			if (flag && taskChainItem.Group != 0)
			{
				continue;
			}
			TaskDisplayData item = default(TaskDisplayData);
			item.DisplayType = 0;
			item.TargetLocation = Location.Invalid;
			item.SkillIdList = GameData.Utilities.ShortList.Create();
			item.CountDown = -1;
			item.SettlementNameData = new SettlementNameRelatedData
			{
				RandomNameId = -1,
				MapBlockTemplateId = -1
			};
			item.StringArray = null;
			item.InnerTaskData = item2;
			item.FinishedDate = -1;
			foreach (var (num, finishedDate) in taskFinishedDateList)
			{
				if (item2.TaskInfoId == num)
				{
					item.FinishedDate = finishedDate;
					break;
				}
			}
			foreach (short item3 in taskInfoItem.CharacterTemplateId)
			{
				if (DomainManager.Character.TryGetFixedCharacterByTemplateId(item3, out var character) && character.GetLocation().IsValid())
				{
					item.TargetLocation = character.GetLocation();
				}
			}
			ETaskChainGroup group = taskChainItem.Group;
			if (1 == 0)
			{
			}
			EventArgBox eventArgBox = ((group != ETaskChainGroup.SectMainStory) ? DomainManager.TaiwuEvent.GetGlobalEventArgumentBox() : DomainManager.Extra.GetSectMainStoryEventArgBox(taskChainItem.Sect));
			if (1 == 0)
			{
			}
			EventArgBox eventArgBox2 = eventArgBox;
			int groupId;
			if (eventArgBox2 != null)
			{
				if (!string.IsNullOrEmpty(taskInfoItem.EventArgBoxKey))
				{
					if (taskInfoItem.EventArgBoxKey == SectMainStoryEventArgKey.DefValue.ShaolinStudyForBodhidharmaChallenge.ArgBoxKey)
					{
						item.DisplayType |= 64;
						item.CountDown = eventArgBox2.GetInt(taskInfoItem.EventArgBoxKey);
					}
					else if (taskInfoItem.EventArgBoxKey == SectMainStoryEventArgKey.DefValue.RanshanSanZongBiWuCountDown.ArgBoxKey || taskInfoItem.EventArgBoxKey == SectMainStoryEventArgKey.DefValue.FulongAdventureOneCountDown.ArgBoxKey || taskInfoItem.EventArgBoxKey == SectMainStoryEventArgKey.DefValue.FulongAdventureThreeCountDown.ArgBoxKey)
					{
						item.DisplayType |= 8;
						item.CountDown = eventArgBox2.GetInt(taskInfoItem.EventArgBoxKey);
					}
					else
					{
						if (taskInfoItem.TemplateId == 279)
						{
							item.DisplayType |= 128;
							short arg = -1;
							eventArgBox2.Get(SectMainStoryEventArgKey.DefValue.BaihuaLeukoKillsMonthEventSettlementId, ref arg);
							sbyte arg2 = -1;
							eventArgBox2.Get(SectMainStoryEventArgKey.DefValue.BaihuaLeukoKillsFiveElementsType, ref arg2);
							Settlement settlement = DomainManager.Organization.GetSettlement(arg);
							List<SettlementNameRelatedData> settlementNameRelatedData = DomainManager.Organization.GetSettlementNameRelatedData(new List<short> { settlement.GetId() });
							item.TargetLocation = DomainManager.Organization.GetSettlement(arg).GetLocation();
							item.SettlementNameData = settlementNameRelatedData[0];
							item.StringArray = new string[2];
							item.StringArray[0] = arg2.ToString();
							item.StringArray[1] = MathF.Max(0f, 1 - DomainManager.Story.BaihuaGroupMeetCount(isLeuko: true, out groupId)).ToString();
							value.Add(item);
							continue;
						}
						if (taskInfoItem.TemplateId == 281)
						{
							item.DisplayType |= 128;
							short arg3 = -1;
							eventArgBox2.Get(SectMainStoryEventArgKey.DefValue.BaihuaMelanoKillsMonthEventSettlementId, ref arg3);
							sbyte arg4 = -1;
							eventArgBox2.Get(SectMainStoryEventArgKey.DefValue.BaihuaMelanoKillsFiveElementsType, ref arg4);
							Settlement settlement2 = DomainManager.Organization.GetSettlement(arg3);
							List<SettlementNameRelatedData> settlementNameRelatedData2 = DomainManager.Organization.GetSettlementNameRelatedData(new List<short> { settlement2.GetId() });
							item.TargetLocation = DomainManager.Organization.GetSettlement(arg3).GetLocation();
							item.SettlementNameData = settlementNameRelatedData2[0];
							item.StringArray = new string[2];
							item.StringArray[0] = arg4.ToString();
							item.StringArray[1] = MathF.Max(0f, 1 - DomainManager.Story.BaihuaGroupMeetCount(isLeuko: false, out groupId)).ToString();
							value.Add(item);
							continue;
						}
						if (!item.TargetLocation.IsValid())
						{
							short arg5 = -1;
							if (eventArgBox2.Get(taskInfoItem.EventArgBoxKey, out item.TargetLocation))
							{
								MapBlockData block = DomainManager.Map.GetBlock(item.TargetLocation);
								if (block.IsCityTown())
								{
									MapBlockData rootBlock = block.GetRootBlock();
									Location location = rootBlock.GetLocation();
									Settlement settlementByLocation = DomainManager.Organization.GetSettlementByLocation(location);
									if (settlementByLocation == null)
									{
										List<SettlementNameRelatedData> settlementNameRelatedData3 = DomainManager.Organization.GetSettlementNameRelatedData(new List<short> { settlementByLocation.GetId() });
										item.SettlementNameData = settlementNameRelatedData3[0];
									}
								}
							}
							else if (eventArgBox2.Get(taskInfoItem.EventArgBoxKey, ref arg5))
							{
								item.TargetLocation = DomainManager.Organization.GetSettlement(arg5).GetLocation();
								List<SettlementNameRelatedData> settlementNameRelatedData4 = DomainManager.Organization.GetSettlementNameRelatedData(new List<short> { arg5 });
								item.SettlementNameData = settlementNameRelatedData4[0];
							}
							else
							{
								item.TargetLocation = Location.Invalid;
							}
						}
					}
				}
				string[] combatSkillIdsEventArgBoxKey = taskInfoItem.CombatSkillIdsEventArgBoxKey;
				if (combatSkillIdsEventArgBoxKey != null && combatSkillIdsEventArgBoxKey.Length > 0)
				{
					item.DisplayType |= 1;
					string[] combatSkillIdsEventArgBoxKey2 = taskInfoItem.CombatSkillIdsEventArgBoxKey;
					foreach (string key in combatSkillIdsEventArgBoxKey2)
					{
						short arg6 = -1;
						if (eventArgBox2.Get(key, ref arg6) && arg6 > -1 && DomainManager.CombatSkill.TryGetElement_CombatSkills(new CombatSkillKey(DomainManager.Taiwu.GetTaiwuCharId(), arg6), out var element) && !element.GetRevoked() && !CombatSkillStateHelper.IsBrokenOut(element.GetActivationState()))
						{
							item.SkillIdList.Items.Add(arg6);
						}
					}
				}
				combatSkillIdsEventArgBoxKey = taskInfoItem.SkillIdsEventArgBoxKey;
				if (combatSkillIdsEventArgBoxKey != null && combatSkillIdsEventArgBoxKey.Length > 0)
				{
					item.DisplayType |= 4;
					string[] skillIdsEventArgBoxKey = taskInfoItem.SkillIdsEventArgBoxKey;
					foreach (string key2 in skillIdsEventArgBoxKey)
					{
						short @short = eventArgBox2.GetShort(key2);
						if (@short > -1)
						{
							item.SkillIdList.Items.Add(@short);
						}
					}
				}
				combatSkillIdsEventArgBoxKey = taskInfoItem.StringArrayEventArgBoxKey;
				if (combatSkillIdsEventArgBoxKey != null && combatSkillIdsEventArgBoxKey.Length > 0)
				{
					item.DisplayType |= 32;
					item.StringArray = new string[taskInfoItem.StringArrayEventArgBoxKey.Length];
					int k = 0;
					for (int num2 = taskInfoItem.StringArrayEventArgBoxKey.Length; k < num2; k++)
					{
						item.StringArray[k] = eventArgBox2.GetString(taskInfoItem.StringArrayEventArgBoxKey[k]);
					}
				}
			}
			if (item.TargetLocation.IsValid())
			{
				item.DisplayType |= 2;
			}
			if (taskInfoItem.FrontEndKey != null)
			{
				item.DisplayType |= 16;
			}
			groupId = taskInfoItem.TemplateId;
			if (groupId >= 238 && groupId <= 242)
			{
				short elementId = (short)(taskInfoItem.TemplateId - 238 + 246);
				if (DomainManager.Extra.TryGetElement_FiveLoongDict(elementId, out var value2))
				{
					item.DisplayType |= 2;
					item.TargetLocation = value2.LoongCurrentLocation;
				}
			}
			if (taskInfoItem.TemplateId == 307)
			{
				item.DisplayType |= 256;
				item.TargetLocations = new List<Location>();
				if (DomainManager.Building.ChickenMapInfo.Count == 0)
				{
					DomainManager.Building.ClickChickenMap(DataContextManager.GetCurrentThreadDataContext(), ignoreTask: true);
				}
				if (DomainManager.Building.ChickenMapInfo.Count == 0)
				{
					short taiwuVillageSettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
					DomainManager.Building.ChickenMapInfo.Add(taiwuVillageSettlementId);
				}
				for (int l = 0; l < DomainManager.Building.ChickenMapInfo.Count; l++)
				{
					short settlementId = DomainManager.Building.ChickenMapInfo[l];
					Settlement settlement3 = DomainManager.Organization.GetSettlement(settlementId);
					item.TargetLocations.Add(settlement3.GetLocation());
				}
				List<SettlementNameRelatedData> settlementNameRelatedData5 = DomainManager.Organization.GetSettlementNameRelatedData(DomainManager.Building.ChickenMapInfo);
				item.SettlementNameDatas = settlementNameRelatedData5;
			}
			value.Add(item);
		}
		value.Sort(delegate(TaskDisplayData a, TaskDisplayData b)
		{
			if (a.InnerTaskData.IsBlocked != b.InnerTaskData.IsBlocked)
			{
				return a.InnerTaskData.IsBlocked.CompareTo(b.InnerTaskData.IsBlocked);
			}
			int num3 = sortingOrder.IndexOf(a.InnerTaskData.TaskInfoId);
			int num4 = sortingOrder.IndexOf(b.InnerTaskData.TaskInfoId);
			if (num3 != -1 && num4 != -1)
			{
				return num3.CompareTo(num4);
			}
			if (num3 != -1)
			{
				return -1;
			}
			if (num4 != -1)
			{
				return 1;
			}
			TaskInfoItem taskInfoItem2 = TaskInfo.Instance[a.InnerTaskData.TaskInfoId];
			TaskInfoItem taskInfoItem3 = TaskInfo.Instance[b.InnerTaskData.TaskInfoId];
			if (a.InnerTaskData.TaskChainId == b.InnerTaskData.TaskChainId)
			{
				int num5 = taskInfoItem2.IndexInChain.CompareTo(taskInfoItem3.IndexInChain);
				if (num5 != 0)
				{
					return num5;
				}
				return taskInfoItem2.TemplateId.CompareTo(taskInfoItem3.TemplateId);
			}
			return (taskInfoItem2.TaskOrder == taskInfoItem3.TaskOrder) ? taskInfoItem2.TemplateId.CompareTo(taskInfoItem3.TemplateId) : taskInfoItem2.TaskOrder.CompareTo(taskInfoItem3.TaskOrder);
		});
	}

	public void SetStat(DataContext context, short statId, GameStatRecordWrapper value)
	{
		_gameStats[statId] = value;
		StatInfoItem statInfoItem = StatInfo.Instance[statId];
		if (statInfoItem.SaveType == EStatInfoSaveType.Local)
		{
			if (!_gameStatSaved.ContainsKey(statId))
			{
				AddElement_GameStatSaved(statId, value, context);
			}
			else
			{
				SetElement_GameStatSaved(statId, value, context);
			}
		}
	}

	public int GetStat(short statId)
	{
		GameStatRecordWrapper value;
		return _gameStats.TryGetValue(statId, out value) ? value.GetStat() : 0;
	}

	public GameStatRecordWrapper GetStatWrapper(short statId)
	{
		GameStatRecordWrapper value;
		return _gameStats.TryGetValue(statId, out value) ? value : new GameStatRecordWrapper(statId);
	}

	public bool StatContains(short statId, int value)
	{
		if (_gameStats.TryGetValue(statId, out var value2) && value2.Contains(value))
		{
			return true;
		}
		return false;
	}

	public bool StatOverlaps(short statId1, short statId2)
	{
		if (StatInfo.Instance[statId1].Type == StatInfo.Instance[statId2].Type && _gameStats.TryGetValue(statId1, out var value) && _gameStats.TryGetValue(statId2, out var value2))
		{
			return value.Overlaps(value2);
		}
		return false;
	}

	[DomainMethod]
	public void RequestSetStat(DataContext context, short statId, int value)
	{
		AchievementManager.RequestSetStat(context, statId, value);
	}

	[DomainMethod]
	public void ResetStatsAndAchievements(DataContext context)
	{
		AchievementManager.ResetStatsAndAchievements(context);
	}

	public void ClearAllStat(DataContext context)
	{
		_gameStats.Clear();
		ClearGameStatSaved(context);
	}

	private void InitializeStatData()
	{
		_gameStats.Clear();
		foreach (var (key, value) in _gameStatSaved)
		{
			_gameStats[key] = value;
		}
	}

	internal void BigEventGainSwordTombRemoved(DataContext context, sbyte swordTombType)
	{
		SwordTombItem item = SwordTomb.Instance.GetItem(swordTombType);
		if (item != null)
		{
			if (!TryGetElement_BigEvents(item.BigEventWhenRemoved, out var value))
			{
				AddElement_BigEvents(item.BigEventWhenRemoved, value = new BigEventRecord(), context);
			}
			value.OccurDate = DomainManager.World.GetCurrDate();
			SetElement_BigEvents(item.BigEventWhenRemoved, value, context);
		}
	}

	public void InitializeChallengeMode(DataContext context, IReadOnlyList<int> challengeModeIds)
	{
		if (challengeModeIds == null)
		{
			challengeModeIds = Array.Empty<int>();
		}
		ChallengeModeData value = new ChallengeModeData(challengeModeIds);
		SetChallengeModeData(value, context);
	}

	public void ApplyChallengeModeInitialEffect(DataContext context, ChallengeModeInfo info)
	{
		HashSet<EChallengeModeImplement> hashSet = new HashSet<EChallengeModeImplement>();
		foreach (ChallengeModeItem item in (IEnumerable<ChallengeModeItem>)ChallengeMode.Instance)
		{
			if (IsChallengeModeEnabled(item.Implement))
			{
				hashSet.Add(item.Implement);
			}
		}
		foreach (EChallengeModeImplement item2 in hashSet)
		{
			if (ChallengeModeInitialEffect.TryGetValue(item2, out var value))
			{
				value(context, info);
			}
		}
	}

	public bool IsChallengeModeEnabled(EChallengeModeImplement implement)
	{
		return _challengeModeData.IsEnabled(implement);
	}

	public void ApplyChallengeModeDamageStep(DamageStepCollection stepCollection, bool isAlly)
	{
		if (IsChallengeModeEnabled(EChallengeModeImplement.DamageStep) && DomainManager.Combat.TaiwuInAllyMainChar)
		{
			CValuePercentBonus cValuePercentBonus = (isAlly ? (-50) : 100);
			CValuePercentBonus cValuePercentBonus2 = (isAlly ? (-25) : 50);
			stepCollection.FatalDamageStep *= cValuePercentBonus;
			stepCollection.MindDamageStep *= cValuePercentBonus2;
			for (int i = 0; i < 7; i++)
			{
				stepCollection.OuterDamageSteps[i] *= cValuePercentBonus;
				stepCollection.InnerDamageSteps[i] *= cValuePercentBonus;
			}
		}
	}

	public void ApplyChallengeModeBuildingWorkHard(ref int progress)
	{
		_challengeModeData.ApplyChallengeModeBuildingWorkHard(ref progress);
	}

	public void ApplyChallengeModeScarMark(ref bool enabled)
	{
		enabled = IsChallengeModeEnabled(EChallengeModeImplement.ScarMark);
	}

	public int ApplyChallengeModeAttainment(int qualification)
	{
		if (!IsChallengeModeEnabled(EChallengeModeImplement.Attainment) || qualification <= 90)
		{
			return qualification;
		}
		return 90 + (qualification - 90) * 600 / (qualification + 600);
	}

	public void ApplyChallengeModeQiDisorder(DataContext context, CombatCharacter combatChar, int neiliAllocationDelta)
	{
		if (IsChallengeModeEnabled(EChallengeModeImplement.QiDisorder))
		{
			CValuePercentBonus cValuePercentBonus = (combatChar.IsAlly ? 100 : (-50));
			int num = Math.Abs(neiliAllocationDelta) * 2 * cValuePercentBonus;
			if (num != 0)
			{
				DomainManager.Combat.ChangeDisorderOfQiRandomRecovery(context, combatChar, num);
			}
		}
	}

	public void ApplyChallengeModeAdvanceMonthWorsen(IRandomSource random, GameData.Domains.Character.Character character, ref Injuries injuries, ref PoisonInts poisoned, PeriAdvanceMonthUpdateStatusModification mod)
	{
		if (!IsChallengeModeEnabled(EChallengeModeImplement.AdvanceMonthWorsen))
		{
			return;
		}
		CValuePercent cValuePercent = (character.CanAffectedByCombatDifficulty ? 20 : 100);
		int num = Math.Min((int)character.GetMaxMainAttribute(4), 100);
		int num2 = Math.Min((int)character.GetMaxMainAttribute(3), 100);
		for (sbyte b = 0; b < 7; b++)
		{
			(sbyte outer, sbyte inner) tuple = injuries.Get(b);
			sbyte item = tuple.outer;
			sbyte item2 = tuple.inner;
			int num3 = item2 * 30 - num;
			if (item2 < 6 && random.CheckPercentProb(num3 * cValuePercent))
			{
				injuries.Change(b, isInnerInjury: true, 1);
				mod.ChallengeModeWorsenInjuryCount.Inner++;
			}
			int num4 = injuries.Get(b, isInnerInjury: false) * num3 - num2;
			if (item < 6 && random.CheckPercentProb(num4 * cValuePercent))
			{
				injuries.Change(b, isInnerInjury: false, 1);
				mod.ChallengeModeWorsenInjuryCount.Outer++;
			}
		}
		CValuePercentBonus cValuePercentBonus = 50;
		for (sbyte b2 = 0; b2 < 6; b2++)
		{
			int num5 = poisoned.Get(b2);
			if ((num5 > 0 && num5 < 25000) || 1 == 0)
			{
				sbyte b3 = PoisonsAndLevels.CalcPoisonedLevel(num5);
				int num6 = Math.Min(character.GetPoisonResist(b2), 1000) / 10;
				int num7 = b3 * 50 - num6;
				if (random.CheckPercentProb(num7 * cValuePercent))
				{
					int num8 = Math.Min(num5 * cValuePercentBonus, 25000);
					poisoned[b2] = num8;
					mod.ChallengeModeWorsenAnyPoison = true;
				}
			}
		}
	}

	private static void ApplyChallengeModeWugKing(DataContext context, ChallengeModeInfo info)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		for (sbyte b = 0; b < 8; b++)
		{
			short wugTemplateId = ItemDomain.GetWugTemplateId(b, 5);
			for (int i = 0; i < 3; i++)
			{
				ItemKey itemKey = DomainManager.Item.CreateMedicine(context, wugTemplateId);
				taiwu.AddInventoryItem(context, itemKey, 1, offLine: true);
			}
		}
		taiwu.SetInventory(taiwu.GetInventory(), context);
	}

	private static void ApplyChallengeModeReincarnationBonus(DataContext context, ChallengeModeInfo info)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		short featureId = ((info != null && info.ReincarnationBonusFeatureId >= 0) ? info.ReincarnationBonusFeatureId : ((short)context.Random.Next(232, 242)));
		taiwu.AddFeature(context, featureId);
		DomainManager.Character.CreatePreexistenceCharactersForChallengeMode(context, taiwu);
	}

	private static void ApplyChallengeModeExp(DataContext context, ChallengeModeInfo info)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		taiwu.ChangeExp(context, 1000000);
	}

	private static void ApplyChallengeModeMoneyAndResources(DataContext context, ChallengeModeInfo info)
	{
		ResourceInts delta = default(ResourceInts);
		delta.Initialize();
		delta[6] = 250000;
		for (int i = 0; i < 6; i++)
		{
			delta[i] = 50000;
		}
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		taiwu.ChangeResources(context, ref delta);
	}

	public void ApplyChallengeModeAutoReadBook(DataContext context, ItemKey itemKey)
	{
		if (!IsChallengeModeEnabled(EChallengeModeImplement.AutoReadBook) || !DomainManager.Item.TryGetElement_SkillBooks(itemKey.Id, out var element) || !element.AnyCompletePage())
		{
			return;
		}
		ushort pageIncompleteState = element.GetPageIncompleteState();
		int num = (element.IsCombatSkillBook() ? 6 : 5);
		for (byte b = 0; b < num; b++)
		{
			if (SkillBookStateHelper.GetPageIncompleteState(pageIncompleteState, b) == 0)
			{
				DomainManager.Taiwu.ReadSkillBookPageAndSetComplete(context, element, b);
			}
		}
	}

	public void ApplyChallengeModeAutoReadBookAtAllExistBook(DataContext context)
	{
		if (!IsChallengeModeEnabled(EChallengeModeImplement.AutoReadBook))
		{
			return;
		}
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		foreach (ItemKey key in taiwu.GetInventory().Items.Keys)
		{
			if (key.ItemType == 10)
			{
				ApplyChallengeModeAutoReadBook(context, key);
			}
		}
	}

	private int ApplyChallengeModeMoreActionPointRecovery()
	{
		return IsChallengeModeEnabled(EChallengeModeImplement.MoreActionPoint) ? GlobalConfig.Instance.MoreActionPointRecoveryPerMonth : GlobalConfig.Instance.ActionPointRecoveryPerMonth;
	}

	private int ApplyChallengeModeMoreActionPointMax()
	{
		return IsChallengeModeEnabled(EChallengeModeImplement.MoreActionPoint) ? GlobalConfig.Instance.MoreActionPointLimitPerMonth : GlobalConfig.Instance.ActionPointLimitPerMonth;
	}

	private static void ApplyChallengeModeMoreActionPointInit(DataContext context, ChallengeModeInfo info)
	{
		int delta = GlobalConfig.Instance.MoreActionPointRecoveryPerMonth - GlobalConfig.Instance.ActionPointRecoveryPerMonth;
		DomainManager.Extra.ChangeActionPoint(context, delta);
	}

	public sbyte GetXiangshuLevel()
	{
		return SharedMethods.GetXiangshuLevel(GetXiangshuProgress());
	}

	public Dictionary<short, BigEventRecord> GetBigEvents()
	{
		return _bigEvents;
	}

	public sbyte GetMaxGradeOfXiangshuInfection()
	{
		return SharedMethods.GetMaxGradeOfXiangshuInfection(GetXiangshuProgress());
	}

	public int GetDefeatSwordTombCount()
	{
		int num = 0;
		for (int i = 0; i < 9; i++)
		{
			if (GetElement_XiangshuAvatarTaskStatuses(i).SwordTombStatus == 2)
			{
				num++;
			}
		}
		return num;
	}

	public void SetSwordTombStatus(DataContext context, sbyte xiangshuAvatarId, sbyte swordTombStatus)
	{
		if (DomainManager.Combat.GetIsPuppetCombat())
		{
			return;
		}
		XiangshuAvatarTaskStatus value = _xiangshuAvatarTaskStatuses[xiangshuAvatarId];
		if (swordTombStatus <= value.SwordTombStatus)
		{
			return;
		}
		int delta = swordTombStatus - value.SwordTombStatus;
		value.SwordTombStatus = swordTombStatus;
		SetElement_XiangshuAvatarTaskStatuses(xiangshuAvatarId, value, context);
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		taiwu.ChangeConsummateLevel(context, delta);
		DomainManager.Taiwu.UpdateConsummateLevelBrokenFeature(context);
		if (swordTombStatus == 2)
		{
			sbyte worldCreationGroupLevel = TaiwuDomain.GetWorldCreationGroupLevel(0);
			short num = SwordTomb.Instance[xiangshuAvatarId].Legacies[worldCreationGroupLevel];
			if (DomainManager.Taiwu.AddAvailableLegacy(context, num))
			{
				DomainManager.Combat.AddCombatResultLegacy(num);
			}
			DomainManager.World.BigEventGainSwordTombRemoved(context, xiangshuAvatarId);
			DomainManager.Taiwu.RecordLifeSummary(context, 86 + xiangshuAvatarId);
		}
	}

	[Obsolete]
	public void ChangeMainStoryLineProgress(DataContext context, short progress)
	{
		if (!MainStoryLineProgress.CheckTransition(_mainStoryLineProgress, progress))
		{
			throw new Exception($"Invalid transition: {_mainStoryLineProgress} -> {progress}");
		}
		Logger.Info($"Main storyline progress is being changed to {progress}.");
		if (progress == 27)
		{
			DomainManager.Organization.TryRemoveTaiwuGroupBountyAndPunishment(context);
		}
		if (progress == 8)
		{
			DomainManager.Building.SetAllResidenceAutoCheckIn(context);
		}
		if (progress == 3)
		{
			GameData.Domains.Character.Character orCreateFixedCharacterByTemplateId = DomainManager.Character.GetOrCreateFixedCharacterByTemplateId(context, 892);
			orCreateFixedCharacterByTemplateId.AddDarkAsh(context, null, 0);
			orCreateFixedCharacterByTemplateId.DirectlyChangeDarkAshDuration(context, DomainManager.World.GetCurrDate(), 0, 0, 6);
		}
		if (progress == 6)
		{
			Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(138);
			for (int i = 0; i < areaBlocks.Length; i++)
			{
				MapBlockData mapBlockData = areaBlocks[i];
				if (mapBlockData.TemplateId != 36)
				{
					continue;
				}
				Settlement settlementByLocation = DomainManager.Organization.GetSettlementByLocation(new Location(138, mapBlockData.BlockId));
				int num = context.Random.Next(GlobalConfig.Instance.BrokenPerformDarkAshInfectorRangeMax) + GlobalConfig.Instance.BrokenPerformDarkAshInfectorBase;
				foreach (int member in settlementByLocation.GetMembers())
				{
					if (DomainManager.Character.TryGetElement_Objects(member, out var element) && element.GetDarkAshProtector() == 0 && element.GetActualAge() >= 16 && num-- > 0)
					{
						element.AddDarkAsh(context);
					}
				}
				break;
			}
		}
		if (progress == 16 && !DomainManager.Extra.GetIsDreamBack())
		{
			DomainManager.Character.AddFuyuFaith(context, GlobalConfig.FuyuFaithCountBySaveInfected[^1]);
			DomainManager.World.GetInstantNotificationCollection().AddGainFuyuFaith3(GlobalConfig.FuyuFaithCountBySaveInfected[^1]);
		}
		SetMainStoryLineProgress(progress, context);
	}

	public bool CheckCurrMainStoryLineProgressInRange(short min, short max)
	{
		return _mainStoryLineProgress >= min && _mainStoryLineProgress < max;
	}

	public bool GetWorldFunctionsStatus(byte worldFunctionType)
	{
		return WorldFunctionType.Get(_worldFunctionsStatuses, worldFunctionType);
	}

	public void SetWorldFunctionsStatus(DataContext context, byte worldFunctionType)
	{
		ulong num = WorldFunctionType.Set(_worldFunctionsStatuses, worldFunctionType);
		if (num != _worldFunctionsStatuses)
		{
			SetWorldFunctionsStatuses(num, context);
			Logger.Info($"Unlocking world function: {worldFunctionType}");
		}
	}

	public void ResetWorldFunctionsStatus(DataContext context, byte worldFunctionType)
	{
		ulong num = WorldFunctionType.Reset(_worldFunctionsStatuses, worldFunctionType);
		if (num != _worldFunctionsStatuses)
		{
			SetWorldFunctionsStatuses(num, context);
			Logger.Info($"Reseting world function status: {worldFunctionType}");
		}
	}

	[DomainMethod]
	public void CreateWorld(DataContext context, WorldCreationInfo info, List<int> challengeModeIds)
	{
		Stopwatch sw = GlobalDomain.StartTimer();
		SetWorldCreationInfo(context, info, inherit: false);
		InitializeChallengeMode(context, challengeModeIds);
		InitializeWorldVersionInfo(context);
		context.SwitchRandomSource(_worldId);
		DomainManager.Map.CreateAllAreas(context);
		DomainManager.Character.CreatePregeneratedCityTownGuards(context);
		DomainManager.Character.CreatePregeneratedRandomEnemies(context);
		DomainManager.Character.CreatePregeneratedFixedEnemies(context);
		Stopwatch sw2 = GlobalDomain.StartTimer();
		DomainManager.Extra.CreatePickups(context);
		GlobalDomain.StopTimer(sw2, "CreatePickups");
		GlobalDomain.StopTimer(sw, "CreateWorld");
	}

	[DomainMethod]
	public void SetWorldCreationInfo(DataContext context, WorldCreationInfo info, bool inherit)
	{
		SetWorldPopulationType(info.WorldPopulationType, context);
		SetCharacterLifespanType(info.CharacterLifespanType, context);
		SetCombatDifficulty(info.CombatDifficulty, context);
		SetHereticsAmountType(info.HereticsAmountType, context);
		byte bossInvasionSpeedType = GetBossInvasionSpeedType();
		SetBossInvasionSpeedType(info.BossInvasionSpeedType, context);
		SetWorldResourceAmountType(info.WorldResourceAmountType, context);
		SetAllowRandomTaiwuHeir(info.AllowRandomTaiwuHeir, context);
		SetRestrictOptionsBehaviorType(info.RestrictOptionsBehaviorType, context);
		SetTaiwuVillageStateTemplateId(info.TaiwuVillageStateTemplateId, context);
		SetTaiwuVillageLandFormType(info.TaiwuVillageLandFormType, context);
		SetReadingDifficulty(info.ReadingDifficulty, context);
		SetBreakoutDifficulty(info.BreakoutDifficulty, context);
		SetLoopingDifficulty(info.LoopingDifficulty, context);
		SetEnemyPracticeLevel(info.EnemyPracticeLevel, context);
		SetFavorabilityChange(info.FavorabilityChange, context);
		SetProfessionUpgrade(info.ProfessionUpgrade, context);
		SetLootYield(info.LootYield, context);
		if (!inherit)
		{
			SetCanResetWorldSettings(value: false, context);
		}
		if (GetXiangshuProgress() > 0 && bossInvasionSpeedType != info.BossInvasionSpeedType)
		{
			Events.RaiseBossInvasionSpeedTypeChanged(context, bossInvasionSpeedType);
		}
	}

	[DomainMethod]
	public WorldCreationInfo GetWorldCreationInfo()
	{
		WorldCreationInfo result = default(WorldCreationInfo);
		result.WorldPopulationType = GetWorldPopulationType();
		result.CharacterLifespanType = GetCharacterLifespanType();
		result.CombatDifficulty = GetCombatDifficulty();
		result.ReadingDifficulty = GetReadingDifficulty();
		result.BreakoutDifficulty = GetBreakoutDifficulty();
		result.LoopingDifficulty = GetLoopingDifficulty();
		result.EnemyPracticeLevel = GetEnemyPracticeLevel();
		result.FavorabilityChange = GetFavorabilityChange();
		result.ProfessionUpgrade = GetProfessionUpgrade();
		result.LootYield = GetLootYield();
		result.HereticsAmountType = GetHereticsAmountType();
		result.BossInvasionSpeedType = GetBossInvasionSpeedType();
		result.WorldResourceAmountType = GetWorldResourceAmountType();
		result.AllowRandomTaiwuHeir = GetAllowRandomTaiwuHeir();
		result.RestrictOptionsBehaviorType = GetRestrictOptionsBehaviorType();
		result.TaiwuVillageStateTemplateId = GetTaiwuVillageStateTemplateId();
		result.TaiwuVillageLandFormType = GetTaiwuVillageLandFormType();
		return result;
	}

	public WorldInfo GetWorldInfo()
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		(string surname, string givenName) realName = CharacterDomain.GetRealName(taiwu);
		string item = realName.surname;
		string item2 = realName.givenName;
		Location location = taiwu.GetLocation();
		if (!location.IsValid())
		{
			location = taiwu.GetValidLocation();
		}
		var (mapStateTemplateId, mapAreaTemplateId) = DomainManager.Map.GetStateAndAreaNameTemplateIdByAreaId(location.AreaId);
		return new WorldInfo
		{
			CurrDate = GetCurrDate(),
			TaiwuGenerationsCount = DomainManager.Taiwu.GetTaiwuGenerationsCount(),
			SavingTimestamp = DateTime.UtcNow.Ticks,
			TaiwuSurname = item,
			TaiwuGivenName = item2,
			Gender = taiwu.GetGender(),
			AvatarRelatedData = taiwu.GenerateAvatarRelatedData(),
			CharacterLifespanType = GetCharacterLifespanType(),
			CombatDifficulty = GetCombatDifficulty(),
			BreakoutDifficulty = GetBreakoutDifficulty(),
			ReadingDifficulty = GetReadingDifficulty(),
			LoopingDifficulty = GetLoopingDifficulty(),
			EnemyPracticeLevel = GetEnemyPracticeLevel(),
			FavorabilityChange = GetFavorabilityChange(),
			ProfessionUpgrade = GetProfessionUpgrade(),
			LootYield = GetLootYield(),
			HereticsAmountType = GetHereticsAmountType(),
			BossInvasionSpeedType = GetBossInvasionSpeedType(),
			WorldResourceAmountType = GetWorldResourceAmountType(),
			WorldPopulationType = GetWorldPopulationType(),
			AllowRandomTaiwuHeir = GetAllowRandomTaiwuHeir(),
			RestrictOptionsBehaviorType = GetRestrictOptionsBehaviorType(),
			StateTaskStatuses = DomainManager.Story.GetSectMainStoryTaskStatuses().ToArray(),
			XiangshuAvatarTaskStatuses = _xiangshuAvatarTaskStatuses.ToArray(),
			MainStoryLineProgress = _mainStoryLineProgress,
			BeatRanChenZi = _beatRanChenZi,
			ModIds = ModDomain.GetLoadedModIds(),
			DlcIds = DlcManager.GetAllInstalledDlcIds(),
			GameVersionInfo = GetWorldVersionInfo(),
			TotalTaiwuLifeSummaryInfo = DomainManager.Taiwu.GetTotalTaiwuLifeSummaryInfo(),
			WorldFunctionStatuses = GetWorldFunctionsStatuses(),
			MapStateTemplateId = mapStateTemplateId,
			MapAreaTemplateId = mapAreaTemplateId
		};
	}

	public void UpdateCurrWorldGameVersion()
	{
		GameVersionInfo worldVersionInfo = GetWorldVersionInfo();
		_currWorldGameVersion = ((worldVersionInfo != null && !string.IsNullOrEmpty(worldVersionInfo.GameVersionLastSaving)) ? GameVersionInfo.ParseGameVersion(worldVersionInfo.GameVersionLastSaving) : null);
	}

	public Version GetCurrWorldGameVersion()
	{
		return _currWorldGameVersion;
	}

	public bool IsCurrWorldBeforeVersion(int major, int minor = 0, int build = 0, int revision = 0)
	{
		if (_currWorldGameVersion == null)
		{
			return false;
		}
		if (_currWorldGameVersion.Major != major)
		{
			return _currWorldGameVersion.Major < major;
		}
		if (_currWorldGameVersion.Minor != minor)
		{
			return _currWorldGameVersion.Minor < minor;
		}
		if (_currWorldGameVersion.Build != build)
		{
			return _currWorldGameVersion.Build < build;
		}
		if (_currWorldGameVersion.Revision != revision)
		{
			return _currWorldGameVersion.Revision < revision;
		}
		return false;
	}

	public bool IsCurrWorldAfterVersion(int major, int minor = 0, int build = 0, int revision = 0)
	{
		if (_currWorldGameVersion == null)
		{
			return false;
		}
		if (_currWorldGameVersion.Major != major)
		{
			return _currWorldGameVersion.Major > major;
		}
		if (_currWorldGameVersion.Minor != minor)
		{
			return _currWorldGameVersion.Minor > minor;
		}
		if (_currWorldGameVersion.Build != build)
		{
			return _currWorldGameVersion.Build > build;
		}
		if (_currWorldGameVersion.Revision != revision)
		{
			return _currWorldGameVersion.Revision > revision;
		}
		return false;
	}

	public bool IsCurrWorldSavedWithVersion(int major, int minor, int build, int revision)
	{
		if (_currWorldGameVersion == null)
		{
			return false;
		}
		if (_currWorldGameVersion.Major != major)
		{
			return false;
		}
		if (_currWorldGameVersion.Minor != minor)
		{
			return false;
		}
		if (_currWorldGameVersion.Build != build)
		{
			return false;
		}
		if (_currWorldGameVersion.Revision != revision)
		{
			return false;
		}
		return true;
	}

	public int RegisterCustomText(DataContext context, string text)
	{
		if (text == null)
		{
			throw new Exception("Text can not be null");
		}
		int num = GenerateNextCustomTextId(context);
		AddElement_CustomTexts(num, text, context);
		return num;
	}

	public void UnregisterCustomText(DataContext context, int id)
	{
		RemoveElement_CustomTexts(id, context);
	}

	public IReadOnlyDictionary<int, string> GetCustomTexts()
	{
		return _customTexts;
	}

	[DomainMethod]
	public List<Location> GetJuniorXiangshuLocations()
	{
		List<Location> list = new List<Location>();
		XiangshuAvatarTaskStatus[] xiangshuAvatarTaskStatuses = _xiangshuAvatarTaskStatuses;
		for (int i = 0; i < xiangshuAvatarTaskStatuses.Length; i++)
		{
			XiangshuAvatarTaskStatus xiangshuAvatarTaskStatus = xiangshuAvatarTaskStatuses[i];
			if (xiangshuAvatarTaskStatus.JuniorXiangshuCharId < 0)
			{
				list.Add(Location.Invalid);
				continue;
			}
			Location location = DomainManager.Character.GetElement_Objects(xiangshuAvatarTaskStatus.JuniorXiangshuCharId).GetLocation();
			list.Add(location);
		}
		return list;
	}

	public void ChangeXiangshuAvatarFavorability(DataContext context, sbyte xiangshuAvatarId, int delta)
	{
		XiangshuAvatarTaskStatus xiangshuAvatarTaskStatus = _xiangshuAvatarTaskStatuses[xiangshuAvatarId];
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		GameData.Domains.Character.Character element_Objects = DomainManager.Character.GetElement_Objects(xiangshuAvatarTaskStatus.JuniorXiangshuCharId);
		DomainManager.Character.DirectlyChangeFavorabilityOptional(context, element_Objects, taiwu, delta, 4);
	}

	public short GetXiangshuAvatarFavorability(sbyte xiangshuAvatarId)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		XiangshuAvatarTaskStatus xiangshuAvatarTaskStatus = _xiangshuAvatarTaskStatuses[xiangshuAvatarId];
		return DomainManager.Character.GetFavorability(xiangshuAvatarTaskStatus.JuniorXiangshuCharId, taiwuCharId);
	}

	public sbyte GetXiangshuAvatarFavorabilityType(sbyte xiangshuAvatarId)
	{
		return FavorabilityType.GetFavorabilityType(DomainManager.World.GetXiangshuAvatarFavorability(xiangshuAvatarId));
	}

	public void TransferXiangshuAvatarRelations(DataContext context, int oldTaiwuCharId, int newTaiwuCharId)
	{
		for (int i = 0; i < 9; i++)
		{
			XiangshuAvatarTaskStatus value = _xiangshuAvatarTaskStatuses[i];
			int juniorXiangshuCharId = value.JuniorXiangshuCharId;
			if (DomainManager.Character.TryGetElement_Objects(juniorXiangshuCharId, out var _))
			{
				RelatedCharacter relation = DomainManager.Character.GetRelation(oldTaiwuCharId, juniorXiangshuCharId);
				RelatedCharacter relation2 = DomainManager.Character.GetRelation(juniorXiangshuCharId, oldTaiwuCharId);
				DomainManager.Character.DirectlySetFavorabilities(context, newTaiwuCharId, juniorXiangshuCharId, relation.Favorability, relation2.Favorability);
				SetElement_XiangshuAvatarTaskStatuses(i, value, context);
			}
		}
	}

	public void SetJuniorXiangshuTaskStatus(DataContext context, sbyte xiangshuAvatarId, sbyte taskStatus)
	{
		if (xiangshuAvatarId >= 9)
		{
			throw new ArgumentOutOfRangeException("xiangshuAvatarId", xiangshuAvatarId, $"Valid range [0, {8}");
		}
		XiangshuAvatarTaskStatus element_XiangshuAvatarTaskStatuses = GetElement_XiangshuAvatarTaskStatuses(xiangshuAvatarId);
		if (element_XiangshuAvatarTaskStatuses.JuniorXiangshuTaskStatus != taskStatus)
		{
			element_XiangshuAvatarTaskStatuses.JuniorXiangshuTaskStatus = taskStatus;
			SetElement_XiangshuAvatarTaskStatuses(xiangshuAvatarId, element_XiangshuAvatarTaskStatuses, context);
			if ((uint)(taskStatus - 5) <= 1u)
			{
				DomainManager.Taiwu.RecordLifeSummary(context, 104 + xiangshuAvatarId);
			}
		}
	}

	public bool IsXiangshuAvatarTaskStatusesGood(sbyte xiangshuAvatarId)
	{
		return DomainManager.World.GetElement_XiangshuAvatarTaskStatuses(xiangshuAvatarId).JuniorXiangshuTaskStatus == 6;
	}

	public string GetWorldDateKey()
	{
		int value = GetCurrYear() + 1;
		int value2 = GetCurrMonthInYear() + 1;
		return $"{_worldId}_{value}_{value2}";
	}

	[DomainMethod]
	public WorldStateData RequestWorldStateData()
	{
		return GetWorldStateData();
	}

	private int GenerateNextCustomTextId(DataContext context)
	{
		int nextCustomTextId = _nextCustomTextId;
		_nextCustomTextId++;
		if ((uint)_nextCustomTextId > 2147483647u)
		{
			_nextCustomTextId = 0;
		}
		SetNextCustomTextId(_nextCustomTextId, context);
		return nextCustomTextId;
	}

	public override void PackCrossArchiveGameData(CrossArchiveGameData crossArchiveGameData)
	{
		crossArchiveGameData.CustomTexts = _customTexts;
		crossArchiveGameData.NextCustomTextId = _nextCustomTextId;
		crossArchiveGameData.FinalDateBeforeDreamBack = _currDate;
		crossArchiveGameData.WorldCreationInfo = GetWorldCreationInfo();
		crossArchiveGameData.WorldId = _worldId;
	}

	public override void UnpackCrossArchiveGameData(DataContext context, CrossArchiveGameData crossArchiveGameData)
	{
		foreach (KeyValuePair<int, string> customText in crossArchiveGameData.CustomTexts)
		{
			if (_customTexts.ContainsKey(customText.Key))
			{
				SetElement_CustomTexts(customText.Key, customText.Value, context);
			}
			else
			{
				AddElement_CustomTexts(customText.Key, customText.Value, context);
			}
		}
		SetNextCustomTextId(Math.Max(crossArchiveGameData.NextCustomTextId, _nextCustomTextId), context);
		SetWorldCreationInfo(context, crossArchiveGameData.WorldCreationInfo, inherit: false);
		if (crossArchiveGameData.WorldId != _worldId)
		{
			PredefinedLog.Show(16);
		}
	}

	[DomainMethod]
	public void GmCmd_AddSectJieqingNpcExtraLegacyPoints(DataContext context, int charId, int delta)
	{
		DomainManager.Extra.AddSectJieqingNpcExtraLegacyPoints(context, charId, delta);
	}

	[DomainMethod]
	public void GmCmd_AddExtraTask(DataContext context, int taskChainId, int taskInfoId)
	{
		TriggerExtraTask(context, taskChainId, taskInfoId);
	}

	[DomainMethod]
	public void GmCmd_RemoveTriggeredExtraTask(DataContext context, int taskChainId, int taskInfoId)
	{
		FinishTriggeredExtraTask(context, taskChainId, taskInfoId);
	}

	[DomainMethod]
	public void GmCmd_AddResetWorldSettingsChance(DataContext context)
	{
		SetCanResetWorldSettings(value: true, context);
	}

	[DomainMethod]
	public void TriggeredGuidingChapter(DataContext context, short templateId, EGuidingChapterState state = EGuidingChapterState.NewTriggered)
	{
		if (templateId >= 0 && templateId < GuidingChapter.Instance.Count && ((state >= EGuidingChapterState.NewTriggered && state <= EGuidingChapterState.Finished) || 1 == 0))
		{
			if (!_triggeredGuidingChapterDictionary.TryGetValue(templateId, out var value))
			{
				AddElement_TriggeredGuidingChapterDictionary(templateId, (sbyte)state, context);
			}
			else if (value < (sbyte)state)
			{
				SetElement_TriggeredGuidingChapterDictionary(templateId, (sbyte)state, context);
			}
		}
	}

	[DomainMethod]
	public void GmCmd_SetAllGuidingChapter(DataContext context, bool value)
	{
		if (!value)
		{
			ClearTriggeredGuidingChapterDictionary(context);
			return;
		}
		for (short num = 0; num < GuidingChapter.Instance.Count; num++)
		{
			TriggeredGuidingChapter(context, num);
		}
	}

	public InstantNotificationCollection GetInstantNotificationCollection()
	{
		return _instantNotifications;
	}

	public void CommitInstantNotifications(DataContext context)
	{
		int num = _instantNotifications.Size - _instantNotificationsCommittedOffset;
		if (num > 0)
		{
			CommitInsert_InstantNotifications(context, _instantNotificationsCommittedOffset, num);
			CommitSetMetadata_InstantNotifications(context);
			_instantNotificationsCommittedOffset = _instantNotifications.Size;
		}
	}

	private void RemoveObsoletedInstantNotifications(DataContext context)
	{
		int num = RemoveObsoletedInstantNotificationsInternal(context);
		_instantNotificationsCommittedOffset -= num;
	}

	private unsafe int RemoveObsoletedInstantNotificationsInternal(DataContext context)
	{
		int num = GetCurrDate() - 12;
		int index = -1;
		int offset = -1;
		bool flag = false;
		fixed (byte* ptr = _instantNotifications.RawData)
		{
			while (_instantNotifications.Next(ref index, ref offset))
			{
				byte* ptr2 = ptr + offset;
				int num2 = *(int*)(ptr2 + 1);
				if (num2 >= num)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (index <= 0)
			{
				return 0;
			}
			_instantNotifications.Remove(0, offset);
			_instantNotifications.Count -= index;
			CommitRemove_InstantNotifications(context, 0, offset);
			CommitSetMetadata_InstantNotifications(context);
			return offset;
		}
		if (_instantNotifications.Count <= 0)
		{
			return 0;
		}
		int size = _instantNotifications.Size;
		_instantNotifications.Remove(0, size);
		_instantNotifications.Count = 0;
		CommitRemove_InstantNotifications(context, 0, size);
		CommitSetMetadata_InstantNotifications(context);
		return size;
	}

	public void PrepareTestInstantNotificationRelatedData()
	{
		if (_instantNotificationTemplateIds.Count <= 0)
		{
			InitializeTestInstantNotificationRelatedData();
		}
	}

	public void AddRandomInstantNotification(DataContext context, InstantNotificationCollection notifications)
	{
		int index = context.Random.Next(_instantNotificationTemplateIds.Count);
		short index2 = _instantNotificationTemplateIds[index];
		InstantNotificationItem instantNotificationItem = InstantNotification.Instance[index2];
		string text = _instantNotificationTemplateId2Name[instantNotificationItem.TemplateId];
		MethodInfo method = _instantNotificationCollectionType.GetMethod("Add" + text);
		Tester.Assert(method != null);
		List<object> list = new List<object>();
		GameData.Domains.Character.Character character = null;
		int i = 0;
		for (int num = instantNotificationItem.Parameters.Length; i < num; i++)
		{
			string text2 = instantNotificationItem.Parameters[i];
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			sbyte paramType = ParameterType.Parse(text2);
			AddNotificationArguments(context.Random, list, paramType, ref character);
		}
		method.Invoke(notifications, list.ToArray());
	}

	private void InitializeTestInstantNotificationRelatedData()
	{
		_instantNotificationTemplateIds.Clear();
		_instantNotificationTemplateId2Name.Clear();
		Type type = Type.GetType("Config.InstantNotification+DefKey");
		Tester.Assert(type != null);
		FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			string name = fieldInfo.Name;
			short num = (short)fieldInfo.GetValue(null);
			_instantNotificationTemplateIds.Add(num);
			_instantNotificationTemplateId2Name.Add(num, name);
		}
		_instantNotificationCollectionType = Type.GetType("GameData.Domains.World.Notification.InstantNotificationCollection");
	}

	[DomainMethod]
	public void OnClickDamageHugeSword(DataContext context)
	{
		DomainManager.TaiwuEvent.OnEvent_ClickDamageHugeSword();
	}

	public void CheckMonthlyEvents(DataContext context)
	{
		AddTestMonthlyEvent(context);
		if (_isTaiwuVillageDestroyed)
		{
			_monthlyEventCollection.Clear();
			_monthlyEventCollection.AddTaiwuVillageBeDestoryed();
			ResetFlag();
			Logger.Info("CheckMonthlyEvents: TaiwuVillageBeDestroyed.");
			return;
		}
		if (DomainManager.Taiwu.GetTaiwu().GetLocation().AreaId == 138 && EventHelper.GlobalArgBoxContainsKey<Location>("WangliuLocation"))
		{
			Location objectFromGlobalArgBox = EventHelper.GetObjectFromGlobalArgBox<Location>("WangliuLocation");
			List<Location> mapBlocksNearLocation = EventHelper.GetMapBlocksNearLocation(objectFromGlobalArgBox, 3);
			List<Location> innerLocations = EventHelper.GetMapBlocksNearLocation(objectFromGlobalArgBox, 2);
			mapBlocksNearLocation.RemoveAll((Location e) => innerLocations.Contains(e));
			bool flag = true;
			foreach (Location item in mapBlocksNearLocation)
			{
				MapBlockData block = DomainManager.Map.GetBlock(item);
				if (block.BlockSubType != EMapBlockSubType.Ruin)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				_monthlyEventCollection.Clear();
				_monthlyEventCollection.AddAreaTotallyDestoryed(DomainManager.Taiwu.GetTaiwuCharId());
				Logger.Info("CheckMonthlyEvents: AreaTotallyDestoryed.");
				return;
			}
		}
		if (_isTaiwuDying || _isTaiwuGettingCompletelyInfected)
		{
			_monthlyEventCollection.Clear();
			GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
			if (_isTaiwuDying)
			{
				_monthlyEventCollection.AddTaiwuDeath(taiwu.GetId(), taiwu.GetLocation());
			}
			else
			{
				_monthlyEventCollection.AddTaiwuInfected(taiwu.GetId(), taiwu.GetLocation());
				AchievementManager.RequestSetStat(context, 229, 2);
			}
			ResetFlag();
			Events.RaisePassingLegacyWhileAdvancingMonth(context);
			Logger.Info("CheckMonthlyEvents: LegacyPassing.");
			return;
		}
		KidnappedTravelData kidnappedTravelData = DomainManager.Extra.GetKidnappedTravelData();
		if (kidnappedTravelData.Valid)
		{
			_monthlyEventCollection.Clear();
			if (IsTaiwuHunterDie)
			{
				_monthlyEventCollection.AddTaiwuBeHuntedHunterDie(kidnappedTravelData.HunterCharId, DomainManager.Taiwu.GetTaiwuCharId());
				ResetFlag();
			}
			return;
		}
		DomainManager.Extra.TriggerTaiwuVillageVowMonthlyEvent(context);
		DomainManager.Taiwu.AddJieqingPunishmentMonthlyEvent(context);
		DomainManager.Adventure.CheckRandomEnemyAttackTaiwuOnAdvanceMonth();
		DomainManager.Extra.CheckAnimalAttackTaiwuOnAdvanceMonth(context.Random);
		UpdateMonthlyEventToRepayKindness(context);
		DomainManager.Taiwu.UpdateTaiwuBequests(context);
		CheckAutoTriggerMonthlyEvents(context);
		CheckWorldStateMonthlyEvents();
		CheckTaskMonthlyEvents();
		RemoveAllInvalidMonthlyEvents(context);
		TrimSpecialMonthlyEvents(context);
		Logger.Info($"{"CheckMonthlyEvents"}: {_monthlyEventCollection.Count} events detected.");
		void ResetFlag()
		{
			_isTaiwuDying = false;
			_isTaiwuGettingCompletelyInfected = false;
			_isTaiwuDyingOfDystocia = false;
			_isTaiwuVillageDestroyed = false;
			IsTaiwuHunterDie = false;
		}
	}

	[DomainMethod]
	public void HandleMonthlyEvent(DataContext context, int offset)
	{
		short recordType = _monthlyEventCollection.GetRecordType(offset);
		MonthlyEventItem monthlyEventItem = Config.MonthlyEvent.Instance[recordType];
		int recordSize = _monthlyEventCollection.GetRecordSize(offset);
		switch (recordType)
		{
		case 1:
			EventHelper.TriggerLegacyPassingEvent(isTaiwuDying: true, string.Empty);
			DomainManager.TaiwuEvent.SetEventInProcessing(monthlyEventItem.Event);
			return;
		case 3:
			EventHelper.TriggerLegacyPassingEvent(isTaiwuDying: false, string.Empty);
			DomainManager.TaiwuEvent.SetEventInProcessing(monthlyEventItem.Event);
			return;
		}
		if (!string.IsNullOrEmpty(monthlyEventItem.Event))
		{
			GameData.Domains.TaiwuEvent.TaiwuEvent @event = DomainManager.TaiwuEvent.GetEvent(monthlyEventItem.Event);
			if (@event != null)
			{
				if (@event.ArgBox == null)
				{
					@event.ArgBox = DomainManager.TaiwuEvent.GetEventArgBox();
				}
				_monthlyEventCollection.FillEventArgBox(offset, @event.ArgBox);
				if (!@event.EventConfig.CheckCondition())
				{
					throw new Exception($"monthly event {monthlyEventItem.Name} is triggering {@event.EventGuid} when OnCheckEventCondition return false.");
				}
				DomainManager.TaiwuEvent.AddTriggeredEvent(@event);
				DomainManager.TaiwuEvent.SetEventInProcessing(monthlyEventItem.Event);
			}
			else
			{
				Logger.Warn($"Monthly Event {monthlyEventItem.Name} ({monthlyEventItem.Event}) not found.");
			}
		}
		Logger.Info($"Removing monthly event {recordType} at {offset} of size {recordSize} from a collection of size {_monthlyEventCollection.Size} and count {_monthlyEventCollection.Count}");
		if (_monthlyEventCollection.Size == 0)
		{
			Logger.AppendWarning("MonthlyEventCollection is empty.");
			return;
		}
		_monthlyEventCollection.Remove(offset, recordSize);
		_monthlyEventCollection.Count--;
	}

	[DomainMethod]
	public MonthlyEventCollection GetMonthlyEventCollection()
	{
		return _monthlyEventCollection;
	}

	[DomainMethod]
	public void RemoveAllInvalidMonthlyEvents(DataContext context)
	{
		int index = -1;
		int offset = -1;
		List<int> list = ObjectPool<List<int>>.Instance.Get();
		list.Clear();
		EventArgBox eventArgBox = DomainManager.TaiwuEvent.GetEventArgBox();
		bool notInAdventure = DomainManager.Adventure.GetAdventureTaiwu().NotInAdventure;
		while (_monthlyEventCollection.Next(ref index, ref offset))
		{
			short recordType = _monthlyEventCollection.GetRecordType(offset);
			MonthlyEventItem monthlyEventItem = Config.MonthlyEvent.Instance[recordType];
			if (string.IsNullOrEmpty(monthlyEventItem.Event))
			{
				if (monthlyEventItem.TemplateId == 0)
				{
					DomainManager.Taiwu.CheckNotInInventoryBooks(context);
					if (!DomainManager.Taiwu.GetCurReadingBook().IsValid())
					{
						list.Add(offset);
					}
				}
				continue;
			}
			if (!monthlyEventItem.AllowInAdventure && !notInAdventure)
			{
				list.Add(offset);
				continue;
			}
			GameData.Domains.TaiwuEvent.TaiwuEvent @event = DomainManager.TaiwuEvent.GetEvent(monthlyEventItem.Event);
			if (@event == null)
			{
				Logger.AppendWarning("Cannot find monthly event " + monthlyEventItem.Name + ": " + monthlyEventItem.Event);
				list.Add(offset);
				continue;
			}
			_monthlyEventCollection.FillEventArgBox(offset, eventArgBox);
			@event.ArgBox = eventArgBox;
			if (!@event.EventConfig.CheckCondition())
			{
				list.Add(offset);
			}
			@event.ArgBox = null;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int num2 = list[num];
			short recordType2 = _monthlyEventCollection.GetRecordType(num2);
			int recordSize = _monthlyEventCollection.GetRecordSize(num2);
			MonthlyEventItem value = Config.MonthlyEvent.Instance[recordType2];
			Logger.Info($"Removing monthly event {value}({recordType2}) at {num2} of size {recordSize} from a collection of size {_monthlyEventCollection.Size} and count {_monthlyEventCollection.Count}");
			_monthlyEventCollection.Remove(num2, recordSize);
			_monthlyEventCollection.Count--;
		}
		DomainManager.TaiwuEvent.ReturnArgBox(eventArgBox);
		ObjectPool<List<int>>.Instance.Return(list);
	}

	private bool IsMonthlyEventInCooldown(short templateId)
	{
		if (!_monthlyEventLastTriggerDates.TryGetValue(templateId, out var value))
		{
			return false;
		}
		return _currDate - value < Config.MonthlyEvent.Instance[templateId].AutoTriggerInterval;
	}

	private void TrimSpecialMonthlyEvents(DataContext context)
	{
		int num = 15;
		int index = -1;
		int offset = -1;
		SpecialEvents.Clear();
		while (_monthlyEventCollection.Next(ref index, ref offset))
		{
			short recordType = _monthlyEventCollection.GetRecordType(offset);
			MonthlyEventItem monthlyEventItem = Config.MonthlyEvent.Instance[recordType];
			if (monthlyEventItem.Type == EMonthlyEventType.SpecialEvent)
			{
				SpecialEvents.Push((offset, monthlyEventItem.Score));
			}
		}
		List<int> obj = context.AdvanceMonthRelatedData.IntList.Occupy();
		while (SpecialEvents.Count > 0)
		{
			(int, int) tuple = SpecialEvents.Pop();
			if (num < tuple.Item2)
			{
				obj.Add(tuple.Item1);
			}
			else
			{
				num -= tuple.Item2;
			}
		}
		if (obj.Count == 0)
		{
			context.AdvanceMonthRelatedData.IntList.Release(ref obj);
			return;
		}
		obj.Sort();
		for (int num2 = obj.Count - 1; num2 >= 0; num2--)
		{
			int num3 = obj[num2];
			int recordSize = _monthlyEventCollection.GetRecordSize(num3);
			Logger.Info($"{"TrimSpecialMonthlyEvents"}: Removing monthly event {recordSize} at {num3} of size {recordSize} from a collection of size {_monthlyEventCollection.Size} and count {_monthlyEventCollection.Count}");
			_monthlyEventCollection.Remove(num3, recordSize);
			_monthlyEventCollection.Count--;
		}
		context.AdvanceMonthRelatedData.IntList.Release(ref obj);
	}

	public void ClearTrivialMonthlyEvents(DataContext context)
	{
		int index = -1;
		int offset = -1;
		EventArgBox eventArgBox = DomainManager.TaiwuEvent.GetEventArgBox();
		sbyte behaviorType = DomainManager.Taiwu.GetTaiwu().GetBehaviorType();
		while (_monthlyEventCollection.Next(ref index, ref offset))
		{
			short recordType = _monthlyEventCollection.GetRecordType(offset);
			MonthlyEventItem monthlyEventItem = Config.MonthlyEvent.Instance[recordType];
			if (monthlyEventItem.Type != EMonthlyEventType.SpecialEvent)
			{
				if (monthlyEventItem.Type == EMonthlyEventType.LockedEvent)
				{
					Logger.AppendWarning("Monthly Event " + monthlyEventItem.Name + " is a locked event which cannot be cleared or handled with default option.");
				}
				else if (!string.IsNullOrEmpty(monthlyEventItem.Event))
				{
					eventArgBox.Clear();
					eventArgBox.Set("DefaultHandleFlag", arg: true);
					_monthlyEventCollection.FillEventArgBox(offset, eventArgBox);
					DomainManager.TaiwuEvent.ProcessEventWithDefaultOption(monthlyEventItem.Event, eventArgBox, behaviorType);
				}
			}
		}
		DomainManager.TaiwuEvent.ReturnArgBox(eventArgBox);
		_monthlyEventCollection.Clear();
		SetOnHandingMonthlyEventBlock(value: false, context);
	}

	[DomainMethod]
	public void ProcessAllMonthlyEventsWithDefaultOption(DataContext context)
	{
		int index = -1;
		int offset = -1;
		EventArgBox eventArgBox = DomainManager.TaiwuEvent.GetEventArgBox();
		sbyte behaviorType = DomainManager.Taiwu.GetTaiwu().GetBehaviorType();
		while (_monthlyEventCollection.Next(ref index, ref offset))
		{
			short recordType = _monthlyEventCollection.GetRecordType(offset);
			MonthlyEventItem monthlyEventItem = Config.MonthlyEvent.Instance[recordType];
			if (monthlyEventItem.Type == EMonthlyEventType.SpecialEvent || monthlyEventItem.Type == EMonthlyEventType.LockedEvent)
			{
				Logger.AppendWarning(monthlyEventItem.Name + " is a special event that cannot be handled with default option.");
			}
			else if (!string.IsNullOrEmpty(monthlyEventItem.Event))
			{
				eventArgBox.Clear();
				eventArgBox.Set("DefaultHandleFlag", arg: true);
				_monthlyEventCollection.FillEventArgBox(offset, eventArgBox);
				DomainManager.TaiwuEvent.ProcessEventWithDefaultOption(monthlyEventItem.Event, eventArgBox, behaviorType);
			}
		}
		DomainManager.TaiwuEvent.ReturnArgBox(eventArgBox);
		_monthlyEventCollection.Clear();
		SetOnHandingMonthlyEventBlock(value: false, context);
	}

	public void EscapeDuringMonthlyEvent(DataContext context)
	{
		if (!DomainManager.Taiwu.GetNeedToEscape())
		{
			Tester.Assert(!_isTaiwuDying && !_isTaiwuGettingCompletelyInfected);
			Tester.Assert(_advancingMonthState == 14);
			DomainManager.Taiwu.SetNeedToEscape(value: true, context);
			ClearTrivialMonthlyEvents(context);
			_monthlyEventCollection.Clear();
		}
	}

	public void SetTaiwuDying(bool isTaiwuDyingOfDystocia = false)
	{
		if (!_isTaiwuDying)
		{
			_isTaiwuDying = true;
			_isTaiwuDyingOfDystocia = isTaiwuDyingOfDystocia;
		}
	}

	public void SetTaiwuGettingCompletelyInfected()
	{
		_isTaiwuGettingCompletelyInfected = true;
	}

	public void SetTaiwuVillageDestroyed()
	{
		_isTaiwuVillageDestroyed = true;
	}

	public void SetToRepayKindnessCharId(int charId)
	{
		_toRepayKindnessCharId = charId;
	}

	public void UpdateMonthlyEventToRepayKindness(DataContext context)
	{
		if (GameData.Domains.Character.Character.IsCharacterIdValid(_toRepayKindnessCharId) && DomainManager.Character.TryGetElement_Objects(_toRepayKindnessCharId, out var _))
		{
			MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
			monthlyEventCollection.AddToRepayKindness(DomainManager.Taiwu.GetTaiwu().GetValidLocation());
		}
	}

	public int GetToRepayKindnessCharId()
	{
		return _toRepayKindnessCharId;
	}

	public bool ClearMonthlyEventCollectionNotEndGame()
	{
		return _isTaiwuDying || _isTaiwuGettingCompletelyInfected || DomainManager.Extra.GetKidnappedTravelData().Valid;
	}

	private void CheckTaskMonthlyEvents()
	{
		MonthlyEventCollection monthlyEventCollection = GetMonthlyEventCollection();
		MonthlyNotificationCollection monthlyNotificationCollection = GetMonthlyNotificationCollection();
		List<TaskData> currTaskList = GetCurrTaskList();
		HashSet<int> hashSet = ObjectPool<HashSet<int>>.Instance.Get();
		foreach (TaskData item in currTaskList)
		{
			if (!item.IsInProgress)
			{
				continue;
			}
			hashSet.Add(item.TaskChainId);
			TaskInfoItem taskInfoItem = TaskInfo.Instance[item.TaskInfoId];
			AutoTriggerMonthlyEvent[] monthlyEvents = taskInfoItem.MonthlyEvents;
			if (monthlyEvents == null || monthlyEvents.Length <= 0)
			{
				continue;
			}
			sbyte sect = TaskChain.Instance[item.TaskChainId].Sect;
			EventArgBox argBox = ((sect >= 0 && OrganizationDomain.IsSect(sect)) ? DomainManager.Extra.GetSectMainStoryEventArgBox(sect) : DomainManager.TaiwuEvent.GetGlobalEventArgumentBox());
			monthlyEvents = taskInfoItem.MonthlyEvents;
			if (monthlyEvents != null && monthlyEvents.Length > 0)
			{
				AutoTriggerMonthlyEvent[] monthlyEvents2 = taskInfoItem.MonthlyEvents;
				foreach (AutoTriggerMonthlyEvent monthlyEvent in monthlyEvents2)
				{
					monthlyEventCollection.AddAutoMonthlyEvent(argBox, monthlyEvent);
				}
			}
			short[] monthlyNotifications = taskInfoItem.MonthlyNotifications;
			if (monthlyNotifications != null && monthlyNotifications.Length > 0)
			{
				short[] monthlyNotifications2 = taskInfoItem.MonthlyNotifications;
				foreach (short templateId in monthlyNotifications2)
				{
					monthlyNotificationCollection.AddMonthlyNotificationWithNoArgument(templateId);
				}
			}
		}
		foreach (int item2 in hashSet)
		{
			TaskChainItem taskChainItem = TaskChain.Instance[item2];
			sbyte sect2 = taskChainItem.Sect;
			EventArgBox argBox2 = ((sect2 >= 0 && OrganizationDomain.IsSect(sect2)) ? DomainManager.Extra.GetSectMainStoryEventArgBox(sect2) : DomainManager.TaiwuEvent.GetGlobalEventArgumentBox());
			AutoTriggerMonthlyEvent[] monthlyEvents3 = taskChainItem.MonthlyEvents;
			foreach (AutoTriggerMonthlyEvent monthlyEvent2 in monthlyEvents3)
			{
				monthlyEventCollection.AddAutoMonthlyEvent(argBox2, monthlyEvent2);
			}
		}
		ObjectPool<HashSet<int>>.Instance.Return(hashSet);
	}

	private void CheckWorldStateMonthlyEvents()
	{
		MonthlyEventCollection monthlyEventCollection = GetMonthlyEventCollection();
		WorldStateData worldStateData = GetWorldStateData();
		foreach (WorldStateItem item in (IEnumerable<WorldStateItem>)WorldState.Instance)
		{
			short[] monthlyEvents = item.MonthlyEvents;
			if (monthlyEvents != null && monthlyEvents.Length > 0 && worldStateData.GetWorldState(item.TemplateId))
			{
				short[] monthlyEvents2 = item.MonthlyEvents;
				foreach (short index in monthlyEvents2)
				{
					monthlyEventCollection.AddWorldStateMonthlyEvent(item, Config.MonthlyEvent.Instance[index]);
				}
			}
		}
	}

	private void CheckAutoTriggerMonthlyEvents(DataContext context)
	{
		MonthlyEventCollection monthlyEventCollection = GetMonthlyEventCollection();
		EventArgBox globalEventArgumentBox = DomainManager.TaiwuEvent.GetGlobalEventArgumentBox();
		foreach (MonthlyEventItem item in (IEnumerable<MonthlyEventItem>)Config.MonthlyEvent.Instance)
		{
			if (item.AutoTriggerChance > 0 && !IsMonthlyEventInCooldown(item.TemplateId))
			{
				if (_monthlyEventLastTriggerDates.ContainsKey(item.TemplateId))
				{
					SetElement_MonthlyEventLastTriggerDates(item.TemplateId, _currDate, context);
				}
				else
				{
					AddElement_MonthlyEventLastTriggerDates(item.TemplateId, _currDate, context);
				}
				if (context.Random.CheckPercentProb(item.AutoTriggerChance))
				{
					monthlyEventCollection.AddAutoMonthlyEvent(globalEventArgumentBox, item);
				}
			}
		}
	}

	public MonthlyNotificationCollection GetMonthlyNotificationCollection()
	{
		return _currMonthlyNotifications;
	}

	private void CheckMonthlyNotifications(DataContext context)
	{
		MonthlyNotificationCollection monthlyNotificationCollection = GetMonthlyNotificationCollection();
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		EventArgBox globalEventArgumentBox = DomainManager.TaiwuEvent.GetGlobalEventArgumentBox();
		int arg = -1;
		if (globalEventArgumentBox.Get("Yiren", ref arg) && DomainManager.Character.TryGetElement_Objects(arg, out var element))
		{
			Location taiwuVillageLocation = DomainManager.Taiwu.GetTaiwuVillageLocation();
			if (!taiwu.GetLocation().Equals(taiwuVillageLocation) && element.GetLocation().IsValid())
			{
				monthlyNotificationCollection.AddYirenAppearInTaiwuArea(taiwu.GetId());
			}
		}
		DomainManager.Taiwu.CheckAboutToDieVillagersAndTaiwuPeople(context);
		DomainManager.Taiwu.GenerateAllFollowingMonthNotifications();
	}

	private void TransferMonthlyNotifications(DataContext context)
	{
		UpdateMonthNotifyData(context);
	}

	public void InitializeSortedMonthlyNotificationSortingGroups(Dictionary<int, NotificationSortingGroup> groups)
	{
		_sortedMonthlyNotificationSortingGroups = new List<int>();
		foreach (int key in groups.Keys)
		{
			_sortedMonthlyNotificationSortingGroups.Add(key);
		}
		_sortedMonthlyNotificationSortingGroups.Sort(CompareGroups);
	}

	public void SortMonthlyNotificationSortingGroups(DataContext context)
	{
		_sortedMonthlyNotificationSortingGroups.Sort(CompareGroups);
		SetSortedMonthlyNotificationSortingGroups(_sortedMonthlyNotificationSortingGroups, context);
	}

	private int CompareGroups(int groupId1, int groupId2)
	{
		NotificationSortingGroup element_MonthlyNotificationSortingGroups = DomainManager.Extra.GetElement_MonthlyNotificationSortingGroups(groupId1);
		NotificationSortingGroup element_MonthlyNotificationSortingGroups2 = DomainManager.Extra.GetElement_MonthlyNotificationSortingGroups(groupId2);
		if (element_MonthlyNotificationSortingGroups.IsOnTop && !element_MonthlyNotificationSortingGroups2.IsOnTop)
		{
			return -1;
		}
		if (!element_MonthlyNotificationSortingGroups.IsOnTop && element_MonthlyNotificationSortingGroups2.IsOnTop)
		{
			return 1;
		}
		return (element_MonthlyNotificationSortingGroups.Priority == element_MonthlyNotificationSortingGroups2.Priority) ? element_MonthlyNotificationSortingGroups.Id.CompareTo(element_MonthlyNotificationSortingGroups2.Id) : element_MonthlyNotificationSortingGroups.Priority.CompareTo(element_MonthlyNotificationSortingGroups2.Priority);
	}

	public void PrepareTestMonthlyNotificationRelatedData()
	{
		if (_monthlyNotificationTemplateIds.Count <= 0)
		{
			InitializeTestMonthlyNotificationRelatedData();
		}
		_candidatesCharacters.Clear();
		DomainManager.Character.FindIntelligentCharacters((GameData.Domains.Character.Character _) => true, _candidatesCharacters);
	}

	public void AddRandomMonthlyNotification(DataContext context, MonthlyNotificationCollection notifications)
	{
		int index = context.Random.Next(_monthlyNotificationTemplateIds.Count);
		short index2 = _monthlyNotificationTemplateIds[index];
		MonthlyNotificationItem monthlyNotificationItem = MonthlyNotification.Instance[index2];
		string text = _monthlyNotificationTemplateId2Name[monthlyNotificationItem.TemplateId];
		MethodInfo method = _monthlyNotificationCollectionType.GetMethod("Add" + text);
		Tester.Assert(method != null);
		List<object> list = new List<object>();
		GameData.Domains.Character.Character character = null;
		int i = 0;
		for (int num = monthlyNotificationItem.Parameters.Length; i < num; i++)
		{
			string text2 = monthlyNotificationItem.Parameters[i];
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			sbyte paramType = ParameterType.Parse(text2);
			AddNotificationArguments(context.Random, list, paramType, ref character);
		}
		method.Invoke(notifications, list.ToArray());
	}

	private void InitializeTestMonthlyNotificationRelatedData()
	{
		_monthlyNotificationTemplateIds.Clear();
		_monthlyNotificationTemplateId2Name.Clear();
		Type type = Type.GetType("Config.MonthlyNotification+DefKey");
		Tester.Assert(type != null);
		FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			string name = fieldInfo.Name;
			short num = (short)fieldInfo.GetValue(null);
			_monthlyNotificationTemplateIds.Add(num);
			_monthlyNotificationTemplateId2Name.Add(num, name);
		}
		_monthlyNotificationCollectionType = Type.GetType("GameData.Domains.World.Notification.MonthlyNotificationCollection");
		_candidateItems.Clear();
		InitializeCandidateItems(_candidateItems);
		_candidateCombatSkills.Clear();
		foreach (CombatSkillItem item in (IEnumerable<CombatSkillItem>)Config.CombatSkill.Instance)
		{
			_candidateCombatSkills.Add(item.TemplateId);
		}
		_candidateSettlements.Clear();
		InitializeCandidateSettlements(_candidateSettlements);
		_candidateBuildings.Clear();
		foreach (BuildingBlockItem item2 in (IEnumerable<BuildingBlockItem>)BuildingBlock.Instance)
		{
			_candidateBuildings.Add(item2.TemplateId);
		}
		_candidateAdventures.Clear();
		foreach (Config.AdventureItem item3 in (IEnumerable<Config.AdventureItem>)Config.Adventure.Instance)
		{
			_candidateAdventures.Add(item3.TemplateId);
		}
		_candidateCrickets.Clear();
		InitializeCandidateCrickets(_candidateCrickets);
		_candidateChickens.Clear();
		foreach (ChickenItem item4 in (IEnumerable<ChickenItem>)Config.Chicken.Instance)
		{
			_candidateChickens.Add(item4.TemplateId);
		}
	}

	private static void InitializeCandidateItems(List<TemplateKey> items)
	{
		foreach (AccessoryItem item in (IEnumerable<AccessoryItem>)Config.Accessory.Instance)
		{
			items.Add(new TemplateKey(item.ItemType, item.TemplateId));
		}
		foreach (ArmorItem item2 in (IEnumerable<ArmorItem>)Config.Armor.Instance)
		{
			items.Add(new TemplateKey(item2.ItemType, item2.TemplateId));
		}
		foreach (CarrierItem item3 in (IEnumerable<CarrierItem>)Config.Carrier.Instance)
		{
			items.Add(new TemplateKey(item3.ItemType, item3.TemplateId));
		}
		foreach (ClothingItem item4 in (IEnumerable<ClothingItem>)Config.Clothing.Instance)
		{
			items.Add(new TemplateKey(item4.ItemType, item4.TemplateId));
		}
		foreach (CraftToolItem item5 in (IEnumerable<CraftToolItem>)Config.CraftTool.Instance)
		{
			items.Add(new TemplateKey(item5.ItemType, item5.TemplateId));
		}
		foreach (CricketItem item6 in (IEnumerable<CricketItem>)Config.Cricket.Instance)
		{
			items.Add(new TemplateKey(item6.ItemType, item6.TemplateId));
		}
		foreach (FoodItem item7 in (IEnumerable<FoodItem>)Config.Food.Instance)
		{
			items.Add(new TemplateKey(item7.ItemType, item7.TemplateId));
		}
		foreach (MaterialItem item8 in (IEnumerable<MaterialItem>)Config.Material.Instance)
		{
			items.Add(new TemplateKey(item8.ItemType, item8.TemplateId));
		}
		foreach (MedicineItem item9 in (IEnumerable<MedicineItem>)Config.Medicine.Instance)
		{
			items.Add(new TemplateKey(item9.ItemType, item9.TemplateId));
		}
		foreach (MiscItem item10 in (IEnumerable<MiscItem>)Config.Misc.Instance)
		{
			items.Add(new TemplateKey(item10.ItemType, item10.TemplateId));
		}
		foreach (SkillBookItem item11 in (IEnumerable<SkillBookItem>)Config.SkillBook.Instance)
		{
			items.Add(new TemplateKey(item11.ItemType, item11.TemplateId));
		}
		foreach (TeaWineItem item12 in (IEnumerable<TeaWineItem>)Config.TeaWine.Instance)
		{
			items.Add(new TemplateKey(item12.ItemType, item12.TemplateId));
		}
		foreach (WeaponItem item13 in (IEnumerable<WeaponItem>)Config.Weapon.Instance)
		{
			items.Add(new TemplateKey(item13.ItemType, item13.TemplateId));
		}
	}

	private static void InitializeCandidateSettlements(List<short> settlementIds)
	{
		Type type = Type.GetType("GameData.Domains.Organization.OrganizationDomain");
		Tester.Assert(type != null);
		FieldInfo field = type.GetField("_settlements", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		Tester.Assert(field != null);
		Dictionary<short, Settlement> dictionary = (Dictionary<short, Settlement>)field.GetValue(DomainManager.Organization);
		Tester.Assert(dictionary != null);
		foreach (var (item, _) in dictionary)
		{
			settlementIds.Add(item);
		}
	}

	private static void InitializeCandidateCrickets(List<(short colorId, short partId)> crickets)
	{
		List<short> list = new List<short>();
		List<short> list2 = new List<short>();
		foreach (CricketPartsItem item in (IEnumerable<CricketPartsItem>)CricketParts.Instance)
		{
			switch (item.Type)
			{
			case ECricketPartsType.Trash:
			case ECricketPartsType.King:
			case ECricketPartsType.RealColor:
				crickets.Add((item.TemplateId, 0));
				break;
			case ECricketPartsType.Parts:
				list.Add(item.TemplateId);
				break;
			default:
				list2.Add(item.TemplateId);
				break;
			}
		}
		foreach (short item2 in list)
		{
			foreach (short item3 in list2)
			{
				crickets.Add((item3, item2));
			}
		}
	}

	private void AddNotificationArguments(IRandomSource random, List<object> arguments, sbyte paramType, ref GameData.Domains.Character.Character character)
	{
		switch (paramType)
		{
		case 0:
		{
			GameData.Domains.Character.Character character2 = ((character != null) ? SelectRandomCharacter(random, character.GetId()) : (character = SelectRandomCharacter(random)));
			arguments.Add(character2.GetId());
			break;
		}
		case 1:
		{
			Location location;
			if (character == null)
			{
				short areaId = (short)random.Next(141);
				location = new Location(areaId, -1);
			}
			else
			{
				location = character.GetLocation();
				if (!location.IsValid())
				{
					location = character.GetValidLocation();
				}
			}
			arguments.Add(location);
			break;
		}
		case 2:
		{
			int index7 = random.Next(_candidateItems.Count);
			TemplateKey templateKey = _candidateItems[index7];
			arguments.Add(templateKey.ItemType);
			arguments.Add(templateKey.TemplateId);
			break;
		}
		case 3:
		{
			int index6 = random.Next(_candidateCombatSkills.Count);
			short num10 = _candidateCombatSkills[index6];
			arguments.Add(num10);
			break;
		}
		case 4:
		{
			sbyte b7 = (sbyte)random.Next(0, 8);
			arguments.Add(b7);
			break;
		}
		case 5:
		{
			int index5 = random.Next(_candidateSettlements.Count);
			short num9 = _candidateSettlements[index5];
			arguments.Add(num9);
			break;
		}
		case 6:
		{
			Tester.Assert(character != null);
			OrganizationInfo organizationInfo = character.GetOrganizationInfo();
			arguments.Add(organizationInfo.OrgTemplateId);
			arguments.Add(organizationInfo.Grade);
			arguments.Add(organizationInfo.Principal);
			arguments.Add(character.GetGender());
			break;
		}
		case 7:
		{
			int index4 = random.Next(_candidateBuildings.Count);
			short num8 = _candidateBuildings[index4];
			arguments.Add(num8);
			break;
		}
		case 8:
		{
			sbyte b6 = (sbyte)random.Next(0, 9);
			arguments.Add(b6);
			break;
		}
		case 9:
		{
			sbyte b5 = (sbyte)random.Next(0, 9);
			arguments.Add(b5);
			break;
		}
		case 10:
		{
			int index3 = random.Next(_candidateAdventures.Count);
			short num7 = _candidateAdventures[index3];
			arguments.Add(num7);
			break;
		}
		case 11:
		{
			sbyte b4 = (sbyte)random.Next(0, 5);
			arguments.Add(b4);
			break;
		}
		case 12:
		{
			short favorability = (short)random.Next(-30000, 30001);
			sbyte favorabilityType = FavorabilityType.GetFavorabilityType(favorability);
			arguments.Add(favorabilityType);
			break;
		}
		case 13:
		{
			int index2 = random.Next(_candidateCrickets.Count);
			var (num5, num6) = _candidateCrickets[index2];
			arguments.Add(num5);
			arguments.Add(num6);
			break;
		}
		case 14:
		{
			short num4 = ItemSubType.GetRandom(random);
			if (!ItemSubType.IsHobbyType(num4))
			{
				num4 = -1;
			}
			arguments.Add(num4);
			break;
		}
		case 15:
		{
			int index = random.Next(_candidateChickens.Count);
			short num3 = _candidateChickens[index];
			arguments.Add(num3);
			break;
		}
		case 16:
		{
			short num2 = (short)random.Next(0, 161);
			arguments.Add(num2);
			break;
		}
		case 17:
		{
			sbyte b3 = (sbyte)random.Next(0, 7);
			arguments.Add(b3);
			break;
		}
		case 18:
		{
			sbyte b2 = (sbyte)random.Next(0, 2);
			arguments.Add(b2);
			break;
		}
		case 19:
		{
			sbyte b = (sbyte)random.Next(0, 6);
			arguments.Add(b);
			break;
		}
		case 22:
		{
			int num = random.Next(1000);
			arguments.Add(num);
			break;
		}
		default:
			throw new Exception($"Unsupported ParameterType: {paramType}");
		}
	}

	private GameData.Domains.Character.Character SelectRandomCharacter(IRandomSource random, int exceptedCharId = -1)
	{
		for (int i = 0; i < 100; i++)
		{
			int index = random.Next(_candidatesCharacters.Count);
			GameData.Domains.Character.Character character = _candidatesCharacters[index];
			if (exceptedCharId < 0 || character.GetId() != exceptedCharId)
			{
				return character;
			}
		}
		throw new Exception("Exceeded max retry count");
	}

	[DomainMethod]
	public bool GmCmd_AddMonthlyEvent(short startTemplateId, short endTemplateId, int selfCharId, int targetCharId)
	{
		bool result = false;
		if (endTemplateId == -1)
		{
			endTemplateId = startTemplateId;
		}
		for (short num = startTemplateId; num <= endTemplateId; num++)
		{
			if (_canTestMonthlyEventTemplateIdList.Contains(startTemplateId))
			{
				(short, int, int) item = (num, selfCharId, targetCharId);
				if (!_testMonthlyEventList.Contains(item))
				{
					_testMonthlyEventList.Add(item);
				}
				CharacterDomain.AddLockMovementCharSet(selfCharId);
				result = true;
			}
		}
		return result;
	}

	public void AddTestMonthlyEvent(DataContext context)
	{
		GameData.Domains.Character.Character taiwuChar = DomainManager.Taiwu.GetTaiwu();
		MonthlyEventCollection monthlyEventCollection = DomainManager.World.GetMonthlyEventCollection();
		int id = taiwuChar.GetId();
		Location validLocation = taiwuChar.GetValidLocation();
		short num = -1;
		short num2 = -1;
		byte value = CombatSkillStateHelper.GeneratePageTypesFromReadingState(context.Random, 0);
		byte b = 0;
		PoisonItem poisonConfig;
		foreach (var testMonthlyEvent in _testMonthlyEventList)
		{
			short item = testMonthlyEvent.monthlyEventTemplateId;
			int item2 = testMonthlyEvent.selfCharId;
			int item3 = testMonthlyEvent.targetCharId;
			GameData.Domains.Character.Character character = DomainManager.Character.GetElement_Objects(item2);
			switch (item)
			{
			case 87:
				monthlyEventCollection.AddRequestPlayCombat(item2, validLocation, id);
				break;
			case 88:
				monthlyEventCollection.AddRequestNormalCombat(item2, validLocation, id);
				break;
			case 89:
				monthlyEventCollection.AddRequestLifeSkillBattle(item2, validLocation, id);
				break;
			case 90:
				monthlyEventCollection.AddRequestCricketBattle(item2, validLocation, id);
				break;
			case 66:
			{
				num = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.RecoverOuterInjury).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				character.ChangeInjury(context, 0, isInnerInjury: false, 1);
				monthlyEventCollection.AddRequestHealOuterInjuryByItem(item2, validLocation, id, (ulong)itemKey, 0);
				break;
			}
			case 68:
			{
				num = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.RecoverInnerInjury).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				character.ChangeInjury(context, 0, isInnerInjury: true, 1);
				monthlyEventCollection.AddRequestHealInnerInjuryByItem(item2, validLocation, id, (ulong)itemKey, 0);
				break;
			}
			case 70:
			{
				poisonConfig = Poison.Instance.FirstOrDefault((PoisonItem p) => !taiwuChar.HasPoisonImmunity(p.TemplateId));
				num = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.DetoxPoison && m.DetoxPoisonType == poisonConfig.TemplateId).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				character.ChangePoisoned(context, poisonConfig.TemplateId, 0, 100);
				monthlyEventCollection.AddRequestHealPoisonByItem(item2, validLocation, id, (ulong)itemKey, 0);
				break;
			}
			case 72:
			{
				num = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.RecoverHealth).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				character.ChangeHealth(context, -10);
				monthlyEventCollection.AddRequestHealth(item2, validLocation, id, (ulong)itemKey);
				break;
			}
			case 73:
			{
				num = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.ChangeDisorderOfQi).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				character.ChangeDisorderOfQi(context, 1000);
				monthlyEventCollection.AddRequestHealDisorderOfQi(item2, validLocation, id, (ulong)itemKey);
				break;
			}
			case 74:
			{
				num = Config.Misc.Instance.First((MiscItem m) => m.Neili > 0).TemplateId;
				ItemKey itemKey = AddItem(context, num, 12, id);
				character.ChangeCurrNeili(context, -Math.Min(character.GetMaxNeili(), 100));
				monthlyEventCollection.AddRequestNeili(item2, validLocation, id, (ulong)itemKey);
				break;
			}
			case 75:
			{
				num = Config.Medicine.Instance.First((MedicineItem m) => m.WugType == 0).TemplateId;
				ItemKey itemKey = AddItem(context, num, 8, id);
				ItemKey itemKey2 = AddWug(context, item2);
				monthlyEventCollection.AddRequestKillWug(item2, validLocation, id, (ulong)itemKey, (ulong)itemKey2);
				break;
			}
			case 76:
			{
				num = Config.Food.Instance.First().TemplateId;
				ItemKey itemKey = AddItem(context, num, 7, id);
				monthlyEventCollection.AddRequestFood(item2, validLocation, id, (ulong)itemKey, 1);
				break;
			}
			case 77:
			{
				num = Config.TeaWine.Instance[1].TemplateId;
				ItemKey itemKey = AddItem(context, num, 9, id);
				monthlyEventCollection.AddRequestTeaWine(item2, validLocation, id, (ulong)itemKey);
				break;
			}
			case 78:
				monthlyEventCollection.AddRequestResource(item2, validLocation, id, 1, 0);
				break;
			case 79:
			{
				num = 264;
				ItemKey itemKey = AddItem(context, num, 12, id);
				monthlyEventCollection.AddRequestItem(item2, validLocation, id, (ulong)itemKey, 1);
				break;
			}
			case 80:
			{
				num = Config.Weapon.Instance.First((WeaponItem w) => w.Grade == 2 && w.ResourceType == 1).TemplateId;
				ItemKey itemKey = AddItem(context, num, 0, item2);
				num2 = Config.CraftTool.Instance.First((CraftToolItem w) => w.Grade == 2 && w.RequiredLifeSkillTypes.Contains(7)).TemplateId;
				ItemKey itemKey3 = AddItem(context, num2, 6, id);
				monthlyEventCollection.AddRequestRepairItem(item2, validLocation, id, (ulong)itemKey, (ulong)itemKey3, 1, 1);
				break;
			}
			case 81:
			{
				num = Config.Weapon.Instance.First((WeaponItem w) => w.Grade == 2 && w.ResourceType == 2).TemplateId;
				ItemKey itemKey = AddItem(context, num, 0, item2, equip: true);
				num2 = Config.Medicine.Instance.First((MedicineItem m) => m.EffectType == EMedicineEffectType.ApplyPoison).TemplateId;
				ItemKey itemKey3 = AddItem(context, num2, 8, id);
				monthlyEventCollection.AddRequestAddPoisonToItem(item2, validLocation, id, (ulong)itemKey, (ulong)itemKey3);
				break;
			}
			case 82:
			{
				SkillBookItem skillBookItem = Config.SkillBook.Instance.FirstOrDefault((SkillBookItem s) => s.LifeSkillType > 0 && character.FindLearnedLifeSkillIndex(s.LifeSkillTemplateId) < 0);
				if (skillBookItem == null)
				{
					Logger.Warn($"未找到{character}未学过的技艺书籍");
				}
				else
				{
					ItemKey itemKey = AddItem(context, skillBookItem.TemplateId, 10, item2);
					monthlyEventCollection.AddRequestInstructionOnLifeSkill(item2, validLocation, id, itemKey.ItemType, itemKey.TemplateId, 1);
				}
				break;
			}
			case 83:
			{
				SkillBookItem skillBookItem = Config.SkillBook.Instance.FirstOrDefault((SkillBookItem s) => s.CombatSkillType >= 0 && !character.GetLearnedCombatSkills().Contains(s.CombatSkillTemplateId));
				if (skillBookItem == null)
				{
					Logger.Warn($"未找到{character}未学过的功法书籍");
				}
				else
				{
					ItemKey itemKey = AddItem(context, skillBookItem.TemplateId, 10, item2);
					monthlyEventCollection.AddRequestInstructionOnCombatSkill(item2, validLocation, id, itemKey.ItemType, itemKey.TemplateId, CombatSkillStateHelper.GetPageId(b) + 1, b, value);
				}
				break;
			}
			case 84:
			{
				SkillBookItem skillBookItem = Config.SkillBook.Instance.FirstOrDefault((SkillBookItem s) => s.LifeSkillType >= 0 && character.FindLearnedLifeSkillIndex(s.LifeSkillTemplateId) < 0);
				if (skillBookItem == null)
				{
					Logger.Warn($"未找到{character}未学过的技艺书籍");
				}
				else
				{
					ItemKey itemKey = AddItem(context, skillBookItem.TemplateId, 10, item2);
					monthlyEventCollection.AddRequestInstructionOnReadingLifeSkill(item2, validLocation, id, (ulong)itemKey, 1);
				}
				break;
			}
			case 85:
			{
				SkillBookItem skillBookItem = Config.SkillBook.Instance.FirstOrDefault((SkillBookItem s) => s.CombatSkillType >= 0 && !character.GetLearnedCombatSkills().Contains(s.CombatSkillTemplateId));
				if (skillBookItem == null)
				{
					Logger.Warn($"未找到{character}未学过的功法书籍");
				}
				else
				{
					ItemKey itemKey = AddItem(context, skillBookItem.TemplateId, 10, item2);
					monthlyEventCollection.AddRequestInstructionOnReadingCombatSkill(item2, validLocation, id, (ulong)itemKey, CombatSkillStateHelper.GetPageId(b) + 1, b);
				}
				break;
			}
			case 86:
			{
				SkillBookItem skillBookItem = Config.SkillBook.Instance.FirstOrDefault((SkillBookItem s) => s.CombatSkillType >= 0 && !character.GetLearnedCombatSkills().Contains(s.CombatSkillTemplateId));
				if (skillBookItem == null)
				{
					Logger.Warn($"未找到{character}未学过的功法书籍");
				}
				else
				{
					character.LearnNewCombatSkill(context, skillBookItem.CombatSkillTemplateId, 32767);
					monthlyEventCollection.AddRequestInstructionOnBreakout(item2, validLocation, id, skillBookItem.CombatSkillTemplateId);
				}
				break;
			}
			case 114:
				taiwuChar.ChangeInjury(context, 0, isInnerInjury: true, 1);
				monthlyEventCollection.AddAdviseHealInjury(item2, validLocation, id, 1);
				break;
			case 115:
				poisonConfig = Poison.Instance.FirstOrDefault((PoisonItem p) => !taiwuChar.HasPoisonImmunity(p.TemplateId));
				taiwuChar.ChangePoisoned(context, poisonConfig.TemplateId, 0, 100);
				monthlyEventCollection.AddAdviseHealPoison(item2, validLocation, id, 1);
				break;
			case 116:
			{
				num = Config.Weapon.Instance.First((WeaponItem w) => w.Grade == 2 && w.ResourceType == 1).TemplateId;
				ItemKey itemKey = AddItem(context, num, 0, id);
				num2 = Config.CraftTool.Instance.First((CraftToolItem w) => w.Grade == 2 && w.RequiredLifeSkillTypes.Contains(7)).TemplateId;
				ItemKey itemKey3 = AddItem(context, num2, 6, item2);
				monthlyEventCollection.AddAdviseRepairItem(item2, validLocation, id, (ulong)itemKey, (ulong)itemKey3, 1, 1);
				break;
			}
			case 117:
				monthlyEventCollection.AddAdviseBarb(item2, validLocation, id);
				break;
			case 118:
				monthlyEventCollection.AddAskForMoney(item2, validLocation, id);
				break;
			case 343:
				taiwuChar.ChangeDisorderOfQi(context, 1000);
				monthlyEventCollection.AddAdviseHealDisorderOfQi(item2, validLocation, id, 1);
				break;
			case 344:
				taiwuChar.ChangeHealth(context, -10);
				monthlyEventCollection.AddAdviseHealHealth(item2, validLocation, id, 1);
				break;
			case 280:
			{
				Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(item2);
				short num3 = -1;
				num3 = charCombatSkills.Keys.FirstOrDefault((short combatSkillTemplateId) => !taiwuChar.GetLearnedCombatSkills().Contains(combatSkillTemplateId));
				if (num3 < 0 || charCombatSkills.Keys.Count == 0)
				{
					Logger.Warn("未找到可以指点的功法书籍");
				}
				else
				{
					monthlyEventCollection.AddTeachCombatSkill(item2, validLocation, id, num3);
				}
				break;
			}
			case 61:
				monthlyEventCollection.AddAskProtectByRevengeAttack(item2, validLocation, item3, id);
				break;
			default:
			{
				MonthlyEventItem item4 = Config.MonthlyEvent.Instance.GetItem(item);
				if (item4 == null)
				{
					Logger.Warn($"未找到ID为{item}的过月事件");
				}
				else
				{
					Logger.Warn("未添加过月事件 " + item4.Name + " 的测试代码");
				}
				break;
			}
			}
		}
		_testMonthlyEventList.Clear();
	}

	private ItemKey AddItem(DataContext context, short itemTemplateId, sbyte itemType, int charId, bool equip = false)
	{
		ItemKey itemKey = DomainManager.Item.CreateItem(context, itemType, itemTemplateId);
		GameData.Domains.Character.Character element_Objects = DomainManager.Character.GetElement_Objects(charId);
		element_Objects.AddInventoryItem(context, itemKey, 1);
		if (ItemType.IsEquipmentItemType(itemType))
		{
			ItemBase baseItem = DomainManager.Item.GetBaseItem(itemKey);
			baseItem.SetCurrDurability(Convert.ToInt16((float)baseItem.GetMaxDurability() * 0.5f), context);
			if (equip)
			{
				ItemKey[] equipment = element_Objects.GetEquipment();
				if (equipment[0].IsValid())
				{
					element_Objects.ChangeEquipment(context, 0, -1, equipment[0]);
				}
				element_Objects.ChangeEquipment(context, -1, 0, itemKey);
			}
		}
		return itemKey;
	}

	private ItemKey AddWug(DataContext context, int charId)
	{
		GameData.Domains.Character.Character element_Objects = DomainManager.Character.GetElement_Objects(charId);
		short templateId = 347;
		ItemKey itemKey = new ItemKey(8, 0, templateId, -1);
		element_Objects.AddWug(context, itemKey, -1);
		return itemKey;
	}

	public float GetProbAdjustOfCreatingCharacter()
	{
		return _probAdjustOfCreatingCharacter;
	}

	public void RecordWorldStandardPopulation(DataContext context)
	{
		int worldPopulation = DomainManager.Character.GetWorldPopulation();
		SetWorldStandardPopulation(worldPopulation, context);
	}

	public void ChangeWorldPopulation(DataContext context, byte oriWorldPopulationType)
	{
		int num = _worldStandardPopulation * 100 / GetWorldPopulationFactor(oriWorldPopulationType);
		int worldPopulationFactor = GetWorldPopulationFactor();
		int value = num * worldPopulationFactor / 100;
		SetWorldStandardPopulation(value, context);
	}

	public void UpdatePopulationRelatedData()
	{
		int worldStandardPopulation = GetWorldStandardPopulation();
		int worldPopulation = DomainManager.Character.GetWorldPopulation();
		_probAdjustOfCreatingCharacter = 1f;
		Logger.Info($"Currrent Population / World Standard Population: {worldPopulation}/{worldStandardPopulation}, Probability Adjustment of Creating Character: {(int)Math.Round(_probAdjustOfCreatingCharacter * 100f)}%");
	}

	[DomainMethod]
	public void SpecifyWorldPopulationType(DataContext context, byte worldPopulationType)
	{
		byte worldPopulationType2 = _worldPopulationType;
		SetWorldPopulationType(worldPopulationType, context);
		ChangeWorldPopulation(context, worldPopulationType2);
		DomainManager.Organization.ChangeSettlementStandardPopulations(context, worldPopulationType2);
	}

	public int GetWorldCreationSetting(byte worldCreationType)
	{
		if (1 == 0)
		{
		}
		int num = worldCreationType switch
		{
			1 => GetCombatDifficulty(), 
			11 => GetEnemyPracticeLevel(), 
			12 => GetFavorabilityChange(), 
			2 => GetReadingDifficulty(), 
			3 => GetBreakoutDifficulty(), 
			4 => GetLoopingDifficulty(), 
			5 => GetHereticsAmountType(), 
			6 => GetBossInvasionSpeedType(), 
			7 => GetWorldResourceAmountType(), 
			13 => GetProfessionUpgrade(), 
			14 => GetLootYield(), 
			_ => -1, 
		};
		if (1 == 0)
		{
		}
		int num2 = num;
		if (num2 < 0)
		{
			PredefinedLog.Show(19, $"GetSettingWorldCreationType by {worldCreationType}");
		}
		return num2;
	}

	public int GetWorldPopulationFactor()
	{
		return WorldCreation.Instance[(byte)8].InfluenceFactors[_worldPopulationType];
	}

	public static int GetWorldPopulationFactor(byte worldPopulationType)
	{
		return WorldCreation.Instance[(byte)8].InfluenceFactors[worldPopulationType];
	}

	public int GetCharacterLifeSpanFactor()
	{
		return WorldCreation.Instance[(byte)0].InfluenceFactors[_characterLifespanType];
	}

	public int GetHereticsAmountFactor()
	{
		return WorldCreation.Instance[(byte)5].InfluenceFactors[_hereticsAmountType];
	}

	public int GetBossInvasionSpeed()
	{
		return WorldCreation.Instance[(byte)6].InfluenceFactors[_bossInvasionSpeedType];
	}

	public int GetGainResourcePercent(byte type)
	{
		return WorldResource.Instance[type].InfluenceFactors[_worldResourceAmountType];
	}

	public (int Value, bool Reciprocal) GetFavorabilityChangePercent(short type, bool isFavorabilityGainFixed)
	{
		if (type < 0)
		{
			return (100, false);
		}
		byte favorabilityChange = DomainManager.World.GetFavorabilityChange();
		if (isFavorabilityGainFixed)
		{
			type = 6;
		}
		WorldFavorabilityItem worldFavorabilityItem = WorldFavorability.Instance[type];
		return (worldFavorabilityItem.InfluenceFactors[favorabilityChange], worldFavorabilityItem.NegativeUsingReciprocal);
	}

	public bool IsTaskInProgress(int taskInfoId)
	{
		return GetCurrTaskList().Exists((TaskData task) => task.TaskInfoId == taskInfoId && task.TaskStatus != 2);
	}

	public bool IsTaskChainInProgress(int taskChainId)
	{
		return GetCurrTaskList().Exists((TaskData task) => task.TaskChainId == taskChainId && task.TaskStatus != 2);
	}

	public bool IsTaskFinished(int taskInfoId)
	{
		return GetCurrTaskList().Exists((TaskData task) => task.TaskInfoId == taskInfoId && task.TaskStatus == 2);
	}

	[DomainMethod]
	public void SetTopTask(DataContext context, int topTaskInfoId, int targetIndex = 0)
	{
		if (targetIndex >= 0)
		{
			List<TaskData> currTaskList = GetCurrTaskList();
			TaskData taskData = currTaskList.Find((TaskData t) => t.TaskInfoId == topTaskInfoId);
			if (taskData.TaskChainId >= 0)
			{
				TaskChainItem taskChainItem = TaskChain.Instance[taskData.TaskChainId];
				ETaskChainGroup group = taskChainItem.Group;
				List<int> list = ObjectPool<List<int>>.Instance.Get();
				list.Clear();
				foreach (int pinnedTaskId in _pinnedOnTopTasks)
				{
					TaskData taskData2 = currTaskList.Find((TaskData t) => t.TaskInfoId == pinnedTaskId);
					if (taskData2.TaskChainId >= 0)
					{
						TaskChainItem taskChainItem2 = TaskChain.Instance[taskData2.TaskChainId];
						if (taskChainItem2.Group == group)
						{
							list.Add(pinnedTaskId);
						}
					}
				}
				foreach (int item in list)
				{
					_pinnedOnTopTasks.Remove(item);
				}
				ObjectPool<List<int>>.Instance.Return(list);
			}
		}
		bool flag = _pinnedOnTopTasks.Contains(topTaskInfoId);
		if (targetIndex >= 0)
		{
			if (!flag)
			{
				_pinnedOnTopTasks.Insert(targetIndex, topTaskInfoId);
			}
		}
		else if (flag)
		{
			_pinnedOnTopTasks.Remove(topTaskInfoId);
		}
		SetPinnedOnTopTasks(_pinnedOnTopTasks, context);
		int num = _taskSortingOrder.IndexOf(topTaskInfoId);
		if (num >= 0)
		{
			_taskSortingOrder.RemoveAt(num);
		}
		List<int> list2 = new List<int>();
		foreach (int pinnedOnTopTask in _pinnedOnTopTasks)
		{
			list2.Add(pinnedOnTopTask);
		}
		foreach (int item2 in _taskSortingOrder)
		{
			if (!_pinnedOnTopTasks.Contains(item2) && item2 != topTaskInfoId)
			{
				list2.Add(item2);
			}
		}
		if (!list2.Contains(topTaskInfoId))
		{
			if (_pinnedOnTopTasks.Count >= list2.Count)
			{
				list2.Add(topTaskInfoId);
			}
			else
			{
				list2.Insert(_pinnedOnTopTasks.Count, topTaskInfoId);
			}
		}
		_taskSortingOrder = list2;
		SetTaskSortingOrder(_taskSortingOrder, context);
	}

	private void RegisterTaskSortingOrderUpdate()
	{
		DataUid uid = new DataUid(1, 29, ulong.MaxValue);
		GameData.GameDataBridge.GameDataBridge.AddPostDataModificationHandler(uid, "RemoveInvalidTaskSortingOrder", RemoveInvalidTaskSortingOrder);
	}

	private void RemoveInvalidTaskSortingOrder(DataContext context, DataUid uid)
	{
		List<TaskData> taskList = DomainManager.World.GetCurrTaskList();
		if (taskList.Count < _taskSortingOrder.Count)
		{
			_taskSortingOrder.RemoveAll(IsTaskInfoIdNotInTaskList);
		}
		bool IsTaskInfoIdNotInTaskList(int taskInfoId)
		{
			for (int i = 0; i < taskList.Count; i++)
			{
				if (taskList[i].TaskInfoId == taskInfoId)
				{
					return taskList[i].IsBlocked;
				}
			}
			return true;
		}
	}

	public void TriggerExtraTask(DataContext context, int taskChainId, int taskInfoId)
	{
		TaskInfoItem taskInfoItem = TaskInfo.Instance[taskInfoId];
		if (!taskInfoItem.IsTriggeredTask)
		{
			throw new Exception("Task " + taskInfoItem.TaskTitle + " is not triggered task.");
		}
		TaskChainItem taskChainItem = TaskChain.Instance[taskChainId];
		if (!taskChainItem.TaskList.Contains(taskInfoId))
		{
			throw new Exception("Task " + taskInfoItem.TaskTitle + " is not in task chain " + taskChainItem.Name);
		}
		if (taskChainItem.RelateAdventure)
		{
			TriggerExtraTaskViaAdventure(context, taskChainId, taskInfoId);
			return;
		}
		if (taskChainItem.Type == ETaskChainType.Line)
		{
			int currDate = DomainManager.World.GetCurrDate();
			for (int i = 0; i < _extraTriggeredTasks.Count; i++)
			{
				if (_extraTriggeredTasks[i].TaskStatus != 2)
				{
					TaskData taskData = _extraTriggeredTasks[i];
					if (taskChainId == taskData.TaskChainId)
					{
						taskData.TaskStatus = 2;
						_extraTriggeredTasks[i] = taskData;
						_taskFinishedDateList.Add((taskData.TaskInfoId, currDate));
						Events.RaiseTaskFinished(context, taskData);
					}
				}
			}
		}
		int num = _extraTriggeredTasks.FindIndex((TaskData task) => task.TaskInfoId == taskInfoId && task.TaskChainId == taskChainId);
		if (num < 0)
		{
			_extraTriggeredTasks.Add(new TaskData
			{
				TaskChainId = taskChainId,
				TaskInfoId = taskInfoId,
				TaskStatus = 0
			});
		}
		else
		{
			TaskData value = _extraTriggeredTasks[num];
			value.TaskStatus = 0;
			_extraTriggeredTasks[num] = value;
		}
		for (int num2 = _taskFinishedDateList.Count - 1; num2 >= 0; num2--)
		{
			if (_taskFinishedDateList[num2].Item1 == taskInfoId)
			{
				_taskFinishedDateList.RemoveAt(num2);
				break;
			}
		}
		SetExtraTriggeredTasks(_extraTriggeredTasks, context);
		if (taskChainItem.Type != ETaskChainType.Parallel || taskChainItem.TaskList[0] == taskInfoId)
		{
			SetTopTask(context, taskInfoId);
		}
	}

	public void FinishTriggeredExtraTask(DataContext context, int taskChainId, int taskInfoId)
	{
		TaskInfoItem taskInfoItem = TaskInfo.Instance[taskInfoId];
		TaskChainItem taskChainItem = TaskChain.Instance[taskChainId];
		if (!taskInfoItem.IsTriggeredTask)
		{
			throw new Exception("Task " + taskInfoItem.TaskTitle + " is not triggered task.");
		}
		if (!taskChainItem.TaskList.Contains(taskInfoId))
		{
			throw new Exception("Task " + taskInfoItem.TaskTitle + " is not in task chain " + taskChainItem.Name);
		}
		if (taskChainItem.RelateAdventure)
		{
			FinishTriggeredExtraTaskViaAdventure(context, taskChainId, taskInfoId);
			return;
		}
		for (int i = 0; i < _extraTriggeredTasks.Count; i++)
		{
			TaskData taskData = _extraTriggeredTasks[i];
			if (taskData.TaskChainId == taskChainId && taskData.TaskInfoId == taskInfoId && taskData.TaskStatus != 2)
			{
				taskData.TaskStatus = 2;
				int currDate = DomainManager.World.GetCurrDate();
				_taskFinishedDateList.Add((taskInfoId, currDate));
				_extraTriggeredTasks[i] = taskData;
				Events.RaiseTaskFinished(context, taskData);
			}
		}
		SetExtraTriggeredTasks(_extraTriggeredTasks, context);
	}

	public void FinishAllTaskInChain(DataContext context, int taskChainId)
	{
		TaskChainItem taskChainItem = TaskChain.Instance[taskChainId];
		if (taskChainItem.RelateAdventure)
		{
			FinishAllTaskInChainViaAdventure(context, taskChainId);
			return;
		}
		for (int num = _extraTriggeredTasks.Count - 1; num >= 0; num--)
		{
			TaskData taskData = _extraTriggeredTasks[num];
			if (taskData.TaskChainId == taskChainId)
			{
				TaskData value = _extraTriggeredTasks[num];
				if (value.TaskStatus != 2)
				{
					value.TaskStatus = 2;
					int currDate = DomainManager.World.GetCurrDate();
					_taskFinishedDateList.Add((taskData.TaskInfoId, currDate));
					_extraTriggeredTasks[num] = value;
					Events.RaiseTaskFinished(context, taskData);
				}
			}
		}
		SetExtraTriggeredTasks(_extraTriggeredTasks, context);
	}

	public bool IsExtraTaskInProgress(int taskInfoId)
	{
		return _extraTriggeredTasks.Exists((TaskData task) => task.TaskInfoId == taskInfoId && task.TaskStatus != 2);
	}

	public bool IsExtraTaskChainInProgress(int taskChainId)
	{
		return _extraTriggeredTasks.Exists((TaskData task) => task.TaskChainId == taskChainId && task.TaskStatus != 2);
	}

	public bool IsExtraTaskFinished(int taskInfoId)
	{
		byte taskStatus;
		return TryGetExtraTriggeredTaskStatus(taskInfoId, out taskStatus) && taskStatus == 2;
	}

	public int GetExtraTaskChainCurrentTask(int taskChainId)
	{
		for (int i = 0; i < _extraTriggeredTasks.Count; i++)
		{
			TaskData taskData = _extraTriggeredTasks[i];
			if (taskData.TaskChainId == taskChainId && taskData.TaskStatus != 2)
			{
				return taskData.TaskInfoId;
			}
		}
		return -1;
	}

	private bool TryGetExtraTriggeredTaskStatus(int taskInfoId, out byte taskStatus)
	{
		for (int num = _extraTriggeredTasks.Count - 1; num >= 0; num--)
		{
			TaskData taskData = _extraTriggeredTasks[num];
			if (taskData.TaskInfoId == taskInfoId)
			{
				taskStatus = taskData.TaskStatus;
				return true;
			}
		}
		taskStatus = 0;
		return false;
	}

	private static void TriggerExtraTaskViaAdventure(DataContext context, int taskChainId, int taskInfoId)
	{
		AdventureTaiwu adventureTaiwu = DomainManager.Adventure.GetAdventureTaiwu();
		if (adventureTaiwu.NotInAdventure)
		{
			return;
		}
		AdventureRuntime adventure = adventureTaiwu.Adventure;
		bool flag = false;
		TaskChainItem taskChainItem = TaskChain.Instance[taskChainId];
		if (taskChainItem.Type == ETaskChainType.Line)
		{
			int current = adventure.GetParameter("ConchShipPresetKey_Task_Count").Current;
			for (int num = current - 1; num >= 0; num--)
			{
				string key = AdventureConstants.TaskKey(num);
				if (adventure.GetParameter(key).AsTask.TaskChainId == taskChainId)
				{
					flag = AdventureTaskRemoveAt(adventure, num) || flag;
				}
			}
		}
		int num2 = AdventureTaskFindIndex(adventure, taskChainId, taskInfoId);
		if (num2 < 0)
		{
			int num3 = AdventureGetTaskCount(adventure);
			adventure.SetParameter(AdventureConstants.TaskKey(num3), new TaskData
			{
				TaskChainId = taskChainId,
				TaskInfoId = taskInfoId,
				TaskStatus = 0
			});
			adventure.SetParameter("ConchShipPresetKey_Task_Count", num3 + 1);
			flag = true;
		}
		else
		{
			string key2 = AdventureConstants.TaskKey(num2);
			TaskData asTask = adventure.GetParameter(key2).AsTask;
			flag = flag || asTask.TaskStatus != 0;
			asTask.TaskStatus = 0;
			adventure.SetParameter(key2, asTask);
		}
		if (flag)
		{
			DomainManager.Adventure.SetAny(context, adventure);
		}
		if (taskChainItem.Type != ETaskChainType.Parallel || taskChainItem.TaskList[0] == taskInfoId)
		{
			DomainManager.World.SetTopTask(context, taskInfoId);
		}
	}

	private static void FinishTriggeredExtraTaskViaAdventure(DataContext context, int taskChainId, int taskInfoId)
	{
		AdventureTaiwu adventureTaiwu = DomainManager.Adventure.GetAdventureTaiwu();
		if (adventureTaiwu.NotInAdventure)
		{
			return;
		}
		AdventureRuntime adventure = adventureTaiwu.Adventure;
		int current = adventure.GetParameter("ConchShipPresetKey_Task_Count").Current;
		bool flag = false;
		for (int num = current - 1; num >= 0; num--)
		{
			string key = AdventureConstants.TaskKey(num);
			TaskData asTask = adventure.GetParameter(key).AsTask;
			if (asTask.TaskChainId == taskChainId && asTask.TaskInfoId == taskInfoId)
			{
				flag = AdventureTaskRemoveAt(adventure, num) || flag;
			}
		}
		if (flag)
		{
			DomainManager.Adventure.SetAny(context, adventure);
		}
	}

	private static void FinishAllTaskInChainViaAdventure(DataContext context, int taskChainId)
	{
		AdventureTaiwu adventureTaiwu = DomainManager.Adventure.GetAdventureTaiwu();
		if (adventureTaiwu.NotInAdventure)
		{
			return;
		}
		AdventureRuntime adventure = adventureTaiwu.Adventure;
		int current = adventure.GetParameter("ConchShipPresetKey_Task_Count").Current;
		bool flag = false;
		for (int num = current - 1; num >= 0; num--)
		{
			string key = AdventureConstants.TaskKey(num);
			if (adventure.GetParameter(key).AsTask.TaskChainId == taskChainId)
			{
				flag = AdventureTaskRemoveAt(adventure, num) || flag;
			}
		}
		if (flag)
		{
			DomainManager.Adventure.SetAny(context, adventure);
		}
	}

	private static int AdventureGetTaskCount(AdventureRuntime adventure)
	{
		return adventure.GetParameter("ConchShipPresetKey_Task_Count").Current;
	}

	private static int AdventureTaskFindIndex(AdventureRuntime adventure, int taskChainId, int taskInfoId)
	{
		int num = AdventureGetTaskCount(adventure);
		for (int i = 0; i < num; i++)
		{
			string key = AdventureConstants.TaskKey(i);
			TaskData asTask = adventure.GetParameter(key).AsTask;
			if (asTask.TaskChainId == taskChainId && asTask.TaskInfoId == taskInfoId)
			{
				return i;
			}
		}
		return -1;
	}

	private static bool AdventureTaskRemoveAt(AdventureRuntime adventure, int index)
	{
		int num = AdventureGetTaskCount(adventure);
		if (index < 0 || index >= num)
		{
			return false;
		}
		int num2 = num - 1;
		for (int i = index; i < num2; i++)
		{
			adventure.SetParameter(AdventureConstants.TaskKey(i), adventure.GetParameter(AdventureConstants.TaskKey(i + 1)));
		}
		adventure.RemoveParameter(AdventureConstants.TaskKey(num2));
		adventure.SetParameter("ConchShipPresetKey_Task_Count", num2);
		return true;
	}

	public short GetCurrYear()
	{
		return (short)(_currDate / 12);
	}

	public sbyte GetCurrMonthInYear()
	{
		return (sbyte)(_currDate % 12);
	}

	public bool CheckDateInterval(int beginDate, int expectedInterval)
	{
		int num = _currDate - beginDate;
		return num / expectedInterval > 0 && num % expectedInterval == 0;
	}

	public int GetLeftDaysInCurrMonth()
	{
		return DomainManager.Extra.GetTotalActionPointsRemaining() / 10;
	}

	public int GetActionPointPrevMonth()
	{
		return _actionPointPrevMonth;
	}

	[DomainMethod]
	public AdvanceMonthConditionsDisplayData GetAdvanceMonthSoftConditions(DataContext context)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		int taiwuCharId = taiwu.GetId();
		GameData.Domains.CombatSkill.CombatSkill element;
		return new AdvanceMonthConditionsDisplayData
		{
			HasExtraMovePoints = (GetLeftDaysInCurrMonth() > 0),
			CanLoopingNeigong = (taiwu.GetLoopingNeigong() == -1 && taiwu.GetLearnedCombatSkills().Any((short id) => Config.CombatSkill.Instance[id].EquipType == 0 && DomainManager.CombatSkill.TryGetElement_CombatSkills(new CombatSkillKey(taiwuCharId, id), out element) && !element.GetRevoked())),
			InventoryOverload = (taiwu.GetCurrInventoryLoad() > taiwu.GetMaxInventoryLoad()),
			WarehouseOverload = (DomainManager.Taiwu.GetWarehouseCurrLoad() > DomainManager.Taiwu.GetWarehouseMaxLoad()),
			EnergyBonus = DomainManager.Building.GetTaiwuLocationResourceBlockEffect(context, EBuildingScaleEffect.ActionPointRegenBonus)
		};
	}

	[DomainMethod]
	public void AdvanceDaysInMonth(DataContext context, int days)
	{
		int value = days * 10;
		DomainManager.Extra.ConsumeActionPoint(context, value);
	}

	public void ConsumeActionPoint(DataContext context, int actionPoints)
	{
		DomainManager.Extra.ConsumeActionPoint(context, actionPoints);
	}

	[DomainMethod]
	public void AdvanceMonth(DataContext context)
	{
		if (_advancingMonthState != 0)
		{
			Logger.Warn($"{"AdvanceMonth"}: Wrong AdvancingMonthState: {_advancingMonthState}.");
			return;
		}
		Logger.Info("AdvanceMonth: begin ------------------------------------------------------------");
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		var (dataMonitorManager, oriPendingNotifications) = GameData.GameDataBridge.GameDataBridge.StartSemiBlockingTask();
		dataMonitorManager.MonitorData(new DataUid(1, 28, ulong.MaxValue));
		dataMonitorManager.MonitorData(new DataUid(1, 26, ulong.MaxValue));
		AdvanceMonth_ResetTemporaryData(context);
		AdvanceMonth_CheckPrerequisites(context);
		Events.RaiseAdvanceMonthBegin(context);
		Logger.Info($"New month begin: Year {GetCurrYear() + 1}, Month {GetCurrMonthInYear() + 1} ({_currDate})");
		if (DomainManager.Global.IsInNormalWorld())
		{
			AdvanceMonth_Execute(context, dataMonitorManager);
			DlcManager.OnPostAdvanceMonth(context);
		}
		else
		{
			AdvanceMonth_SimulateProcess(context, dataMonitorManager);
		}
		DomainManager.Global.OnPostAdvanceMonth(context);
		PostAdvanceMonth_ClearRedundantData(context);
		GameData.GameDataBridge.GameDataBridge.StopSemiBlockingTask(dataMonitorManager, oriPendingNotifications);
		CheckMonthlyEvents(context);
		CheckMonthlyNotifications(context);
		TransferMonthlyNotifications(context);
		stopwatch.Stop();
		if (stopwatch.ElapsedMilliseconds < 2000)
		{
			Thread.Sleep((int)(2000 - stopwatch.ElapsedMilliseconds));
		}
		SetAdvancingMonthState(14, context);
		Logger.Info("AdvanceMonth: end --------------------------------------------------------------");
		Logger.Info($"Advance Month Time Cost: {stopwatch.ElapsedMilliseconds}ms");
	}

	[DomainMethod]
	public void AdvanceMonth_DisplayedMonthlyNotifications(DataContext context, bool saveWorld)
	{
		Logger.Info(saveWorld ? "Exit advancing month state and start saving world." : "Exit advancing month state without saving world.");
		if (_advancingMonthState != 14)
		{
			throw new Exception($"Wrong AdvancingMonthState: {_advancingMonthState}");
		}
		SetAdvancingMonthState(0, context);
		Events.RaiseAdvanceMonthFinish(context);
		Events.ClearPassingLegacyWhileAdvancingMonthHandlers(context);
		RemoveObsoletedInstantNotifications(context);
		if (saveWorld)
		{
			DomainManager.Global.SaveWorld(context);
		}
		UpdatePopulationRelatedData();
		ShowWorldStatistics();
		DomainManager.TaiwuEvent.SetNeedToNotifyNewMonth(value: true, context);
	}

	private void AdvanceMonth_ResetTemporaryData(DataContext context)
	{
		_monthlyEventCollection.Clear();
		_currMonthlyNotifications.Clear();
		GenerateMonthNotifyData();
		DomainManager.Character.ClearAlertnessRecord(context);
		DomainManager.Taiwu.UpdateVillagerRoleRecords(context);
		CharacterDomain.ClearLockMovementCharSet();
		DomainManager.LegendaryBook.ClearActCrazyShockedCharacters();
		DomainManager.Character.ClearTemporaryEnemies(context);
		DomainManager.Character.ClearTemporaryIntelligentCharacters(context);
		DomainManager.Building.RemoveTemporaryPossessionCharacter(context);
		DomainManager.Map.ClearHunterAnim(context);
		DomainManager.Character.ResetAllAdvanceMonthStatus();
		DomainManager.Map.ClearTaiwuMoveRecord();
		DomainManager.Taiwu.SetJieqingPunishmentAssassinAlreadyAdd(value: false);
		DomainManager.Taiwu.SetJieqingHuntTaiwu(DomainManager.Taiwu.GetHuntingTaiwuCharacter() >= 0);
		DomainManager.TaiwuEvent.InviteAdvanceMonth(context);
		DomainManager.TaiwuEvent.InteractedCharSet.Clear();
		DomainManager.Taiwu.AddChoosyRemainUpgradeData(context);
		DomainManager.Character.UpdateFixedCharacterEatingItems(context);
		DomainManager.Taiwu.ClearUnlockedDebateStrategyList(context);
	}

	private void AdvanceMonth_CheckPrerequisites(DataContext context)
	{
		CheckSanity();
		DomainManager.Global.CheckDriveSpace(context);
	}

	public static void CheckSanity()
	{
		DomainManager.Character.CheckCharacterCreationState();
		DomainManager.Character.CheckCharacterTemporaryModificationState();
		DomainManager.Character.Test_SoftCheckGroups();
	}

	public void ShowWorldStatistics()
	{
		DomainManager.Character.ShowCharactersStats();
		DomainManager.Character.ShowNonIntelligentCharactersStats();
		EventArgBox.ShowStatus();
		DomainManager.Item.CheckUnownedItems();
		GlobalDomain.ShowMemoryUsage();
	}

	private void AdvanceMonth_SimulateProcess(DataContext context, DataMonitorManager monitor)
	{
		foreach (AdvancingMonthStateItem item in (IEnumerable<AdvancingMonthStateItem>)AdvancingMonthState.Instance)
		{
			if (item.TemplateId != 0 && item.TemplateId != 14)
			{
				SetAndNotifyAdvancingMonthState(context, (sbyte)item.TemplateId, monitor);
				Thread.Sleep(50);
			}
		}
		EnterNextMonth(context);
		UpdateActionPoint(context);
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		taiwu.PeriAdvanceMonth_SelfImprovement_Taiwu(context);
		context.ParallelModificationsRecorder.ApplyAll(context);
	}

	private void SetAndNotifyAdvancingMonthState(DataContext context, sbyte value, DataMonitorManager monitor)
	{
		SetAdvancingMonthState(value, context);
		monitor.CheckMonitoredData();
		GameData.GameDataBridge.GameDataBridge.TransferPendingNotifications();
	}

	private void EnterNextMonth(DataContext context)
	{
		SetCurrDate(_currDate + 1, context);
		sbyte currMonthInYear = GetCurrMonthInYear();
		AddSolarTermNotification(currMonthInYear);
	}

	private void UpdateActionPoint(DataContext context)
	{
		_actionPointPrevMonth = DomainManager.Extra.GetActionPointCurrMonth();
		DomainManager.Extra.UpdateActionPoint(context);
	}

	private void AddSolarTermNotification(int month)
	{
		switch (month)
		{
		case 0:
			_currMonthlyNotifications.AddSolarTerm0();
			break;
		case 1:
			_currMonthlyNotifications.AddSolarTerm1();
			break;
		case 2:
			_currMonthlyNotifications.AddSolarTerm2();
			break;
		case 3:
			_currMonthlyNotifications.AddSolarTerm3();
			break;
		case 4:
			_currMonthlyNotifications.AddSolarTerm4();
			break;
		case 5:
			_currMonthlyNotifications.AddSolarTerm5();
			break;
		case 6:
			_currMonthlyNotifications.AddSolarTerm6();
			break;
		case 7:
			_currMonthlyNotifications.AddSolarTerm7();
			break;
		case 8:
			_currMonthlyNotifications.AddSolarTerm8();
			break;
		case 9:
			_currMonthlyNotifications.AddSolarTerm9();
			break;
		case 10:
			_currMonthlyNotifications.AddSolarTerm10();
			break;
		case 11:
			_currMonthlyNotifications.AddSolarTerm11();
			break;
		}
	}

	private void UpdateStateWeathers(DataContext context)
	{
		sbyte currSeason = TimeKit.GetCurrSeason();
		List<sbyte> list = ObjectPool<List<sbyte>>.Instance.Get();
		List<short> list2 = ObjectPool<List<short>>.Instance.Get();
		foreach (WeatherItem item in (IEnumerable<WeatherItem>)Weather.Instance)
		{
			if (item.Season.Contains(currSeason))
			{
				list.Add(item.TemplateId);
				list2.Add(item.Weight);
			}
		}
		foreach (MapStateItem item2 in (IEnumerable<MapStateItem>)MapState.Instance)
		{
			int randomIndex = RandomUtils.GetRandomIndex(list2, context.Random);
			sbyte value = list[randomIndex];
			if (_stateWeathers.ContainsKey(item2.TemplateId))
			{
				SetElement_StateWeathers(item2.TemplateId, value, context);
			}
			else
			{
				AddElement_StateWeathers(item2.TemplateId, value, context);
			}
		}
	}

	public void UpdateAreaStoryWeathers(DataContext context, short areaId, sbyte weatherTemplateId)
	{
		if (TryGetElement_AreaStoryWeathers(areaId, out var _))
		{
			if (weatherTemplateId < 0)
			{
				RemoveElement_AreaStoryWeathers(areaId, context);
			}
			else
			{
				SetElement_AreaStoryWeathers(areaId, weatherTemplateId, context);
			}
		}
		else if (weatherTemplateId >= 0)
		{
			AddElement_AreaStoryWeathers(areaId, weatherTemplateId, context);
		}
	}

	private void GenerateMonthNotifyData()
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		PoisonInts prevPoison = default(PoisonInts);
		prevPoison.Add(ref taiwu.GetPoisoned());
		MonthNotify monthNotify = new MonthNotify
		{
			Date = _currDate + 1,
			TaiwuId = taiwu.GetId(),
			PrevInjuries = taiwu.GetInjuries(),
			PrevPoison = prevPoison,
			PrevHappiness = taiwu.GetHappiness(),
			PrevHealth = taiwu.GetHealth(),
			PrevMaxLeftHealth = taiwu.GetLeftMaxHealth(),
			PrevQiDisorder = taiwu.GetDisorderOfQi(),
			PrevAttributes = taiwu.GetCurrMainAttributes(),
			PrevMaxAttributes = taiwu.GetMaxMainAttributes(),
			LoopingCombatSkillTemplateId = taiwu.GetLoopingNeigong(),
			PrevNeili = taiwu.GetCurrNeili(),
			PrevMaxNeili = taiwu.GetMaxNeili(),
			PrevNeiliPercent = taiwu.GetNeiliProportionOfFiveElements(),
			NeiliTransferType = -1,
			NeiliDstType = -1,
			NeiliTransferAmount = 0,
			PrevNeiliType = taiwu.GetNeiliType(),
			PrevExtraNeiliAllocationProgress = new List<int>(taiwu.GetExtraNeiliAllocationProgress()).ToArray(),
			ReadingBook = DomainManager.Taiwu.GetCurReadingBook(),
			ReferenceBooks = new List<ItemKey>(DomainManager.Taiwu.GetReferenceBooks())
		};
		if (monthNotify.ReadingBook.IsValid())
		{
			ItemBase baseItem = DomainManager.Item.GetBaseItem(monthNotify.ReadingBook);
			SkillBookPageDisplayData skillBookPagesInfo = DomainManager.Item.GetSkillBookPagesInfo(monthNotify.ReadingBook);
			monthNotify.BookMaxDurability[monthNotify.ReadingBook] = baseItem.GetMaxDurability();
			monthNotify.BookPrevDurability[monthNotify.ReadingBook] = baseItem.GetCurrDurability();
			monthNotify.PrevReadingProgress = skillBookPagesInfo.ReadingProgress;
			monthNotify.ReadingBookState = skillBookPagesInfo.State;
			monthNotify.ReadingBookType = skillBookPagesInfo.Type;
		}
		foreach (ItemKey referenceBook in monthNotify.ReferenceBooks)
		{
			if (referenceBook.IsValid())
			{
				ItemBase baseItem2 = DomainManager.Item.GetBaseItem(referenceBook);
				monthNotify.BookMaxDurability[referenceBook] = baseItem2.GetMaxDurability();
				monthNotify.BookPrevDurability[referenceBook] = baseItem2.GetCurrDurability();
				monthNotify.BookRefSpeed[referenceBook] = DomainManager.Taiwu.GetRefBonusSpeed(referenceBook);
			}
		}
		int id = taiwu.GetId();
		HashSet<int> hashSet = new HashSet<int>();
		DomainManager.Character.GetRelatedCharacters(id).GetAllRelatedCharIds(hashSet);
		foreach (int item in hashSet)
		{
			if (DomainManager.Character.TryGetRelation(item, id, out var relation))
			{
				monthNotify.CharacterNames[item] = DomainManager.Character.GetNameAndLifeRelatedData(item);
				monthNotify.PrevFavor[item] = relation.Favorability;
				if (monthNotify.CharacterNames[item].LifeState == 0)
				{
					monthNotify.Avatars[item] = DomainManager.Character.GetAvatarRelatedData(item);
				}
			}
		}
		monthNotify.CharacterNames[id] = DomainManager.Character.GetNameAndLifeRelatedData(id);
		monthNotify.Avatars[id] = DomainManager.Character.GetAvatarRelatedData(id);
		GenerateMonthNotifyInformationData();
		_monthNotifies.Insert(0, monthNotify);
		if (_monthNotifies.Count > GlobalConfig.Instance.MonthsMonthNotificationsKept)
		{
			_monthNotifies.RemoveAt(GlobalConfig.Instance.MonthsMonthNotificationsKept);
		}
	}

	private void GenerateMonthNotifyInformationData()
	{
		_monthNotifyInformation.Clear();
		_monthNotifySecretInformation.Clear();
		_monthNotifyInBroadcastSecretInformation.Clear();
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (DomainManager.Information.TryGetElement_Information(taiwuCharId, out var value))
		{
			foreach (NormalInformation item in value.GetList())
			{
				_monthNotifyInformation.Add(item);
			}
		}
		if (!DomainManager.Information.TryGetCharacterKnownSecret(taiwuCharId, out var knownSecret))
		{
			return;
		}
		foreach (SecretInformationId knownSecret2 in knownSecret.KnownSecrets)
		{
			if (DomainManager.Information.TryGetSecretInformationSnapshot(knownSecret2, knownSecret, out var snapshot))
			{
				_monthNotifySecretInformation.Add((int)knownSecret2, snapshot);
			}
		}
		foreach (GameData.Domains.Information.Secret.SecretInformation item2 in DomainManager.Information.QueryAllSecretInformation((SecretOccurence occurence) => occurence.InBroadcast))
		{
			_monthNotifyInBroadcastSecretInformation.Add((int)item2.Id);
		}
	}

	private void UpdateMonthNotifyData(DataContext context)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		MonthNotify monthNotify = _monthNotifies[0];
		PoisonInts currPoison = default(PoisonInts);
		currPoison.Add(ref taiwu.GetPoisoned());
		monthNotify.MonthlyNotificationCollection = _currMonthlyNotifications;
		_currMonthlyNotifications = new MonthlyNotificationCollection();
		List<RenderInfo> renderInfos = new List<RenderInfo>();
		ArgumentCollection argumentCollection = new ArgumentCollection();
		monthNotify.MonthlyNotificationCollection.GetRenderInfos(renderInfos, argumentCollection);
		foreach (int character in argumentCollection.Characters)
		{
			monthNotify.CharacterNames[character] = DomainManager.Character.GetNameAndLifeRelatedData(character);
			if (monthNotify.CharacterNames[character].LifeState == 0)
			{
				monthNotify.Avatars[character] = DomainManager.Character.GetAvatarRelatedData(character);
			}
		}
		foreach (int jiaoLoong in argumentCollection.JiaoLoongs)
		{
			monthNotify.JiaoLoongNames[jiaoLoong] = DomainManager.Extra.GetJiaoLoongNameRelatedData(jiaoLoong);
		}
		monthNotify.CurrInjuries = taiwu.GetInjuries();
		monthNotify.CurrPoison = currPoison;
		monthNotify.CurrHappiness = taiwu.GetHappiness();
		monthNotify.CurrHealth = taiwu.GetHealth();
		monthNotify.CurrMaxLeftHealth = taiwu.GetLeftMaxHealth();
		monthNotify.CurrQiDisorder = taiwu.GetDisorderOfQi();
		monthNotify.CurrAttributes = taiwu.GetCurrMainAttributes();
		monthNotify.CurrMaxAttributes = taiwu.GetMaxMainAttributes();
		monthNotify.Eaten = taiwu.GetEatingItems();
		monthNotify.CurrNeili = taiwu.GetCurrNeili();
		monthNotify.CurrMaxNeili = taiwu.GetMaxNeili();
		monthNotify.CurrNeiliPercent = taiwu.GetNeiliProportionOfFiveElements();
		monthNotify.ActiveLoopingProgress = (short)((monthNotify.LoopingCombatSkillTemplateId >= 0) ? DomainManager.Extra.GetActiveLoopingProgress() : 0);
		monthNotify.ActiveReadingProgress = (short)(monthNotify.ReadingBook.IsValid() ? DomainManager.Extra.GetActiveReadingProgress() : 0);
		monthNotify.CurrNeiliType = taiwu.GetNeiliType();
		if (monthNotify.LoopingCombatSkillTemplateId >= 0 && DomainManager.CombatSkill.TryGetElement_CombatSkills(new CombatSkillKey(taiwu.GetId(), monthNotify.LoopingCombatSkillTemplateId), out var element))
		{
			(sbyte destinationType, sbyte transferType, sbyte amount) loopingTransferNeiliProportionOfFiveElementsDataForTaiwu = DomainManager.CombatSkill.GetLoopingTransferNeiliProportionOfFiveElementsDataForTaiwu(context, taiwu);
			sbyte item = loopingTransferNeiliProportionOfFiveElementsDataForTaiwu.destinationType;
			sbyte item2 = loopingTransferNeiliProportionOfFiveElementsDataForTaiwu.transferType;
			sbyte item3 = loopingTransferNeiliProportionOfFiveElementsDataForTaiwu.amount;
			int num = ((item2 >= 0 && item >= 0) ? NeiliProportionOfFiveElements.GetTransferSource(item2, item) : (-1));
			monthNotify.NeiliDstType = item;
			monthNotify.NeiliTransferType = (sbyte)num;
			monthNotify.NeiliTransferAmount = item3;
			monthNotify.LoopingObtainedNeili = element.GetObtainedNeili();
			monthNotify.LoopingTotalObtainableNeili = element.GetTotalObtainableNeili();
		}
		monthNotify.CurrExtraNeiliAllocationProgress = new List<int>(taiwu.GetExtraNeiliAllocationProgress()).ToArray();
		if (monthNotify.ReadingBook.IsValid())
		{
			monthNotify.BookCurrDurability[monthNotify.ReadingBook] = (short)(DomainManager.Item.ItemExists(monthNotify.ReadingBook) ? DomainManager.Item.GetBaseItem(monthNotify.ReadingBook).GetCurrDurability() : 0);
			monthNotify.CurrReadingProgress = DomainManager.Item.GetSkillBookPagesInfo(monthNotify.ReadingBook).ReadingProgress;
			monthNotify.ReadingProgress = DomainManager.Taiwu.GetTotalReadingProgress(monthNotify.ReadingBook.Id);
		}
		foreach (ItemKey referenceBook in monthNotify.ReferenceBooks)
		{
			if (referenceBook.IsValid())
			{
				if (!DomainManager.Item.ItemExists(referenceBook))
				{
					monthNotify.BookCurrDurability[referenceBook] = 0;
					monthNotify.BookRefSpeed[referenceBook] = 0;
				}
				else
				{
					monthNotify.BookCurrDurability[referenceBook] = DomainManager.Item.GetBaseItem(referenceBook).GetCurrDurability();
					monthNotify.BookRefSpeed[referenceBook] = DomainManager.Taiwu.GetRefBonusSpeed(referenceBook);
				}
			}
		}
		monthNotify.ReadingEvent = DomainManager.Extra.GetReadingEventBookIdList().Contains(monthNotify.ReadingBook.Id);
		monthNotify.LoopingEvent = DomainManager.Extra.GetLoopingEventSkillIdList().Contains(monthNotify.LoopingCombatSkillTemplateId);
		int id = taiwu.GetId();
		HashSet<int> hashSet = new HashSet<int>();
		DomainManager.Character.GetRelatedCharacters(id).GetAllRelatedCharIds(hashSet);
		foreach (int item4 in hashSet)
		{
			if (DomainManager.Character.TryGetRelation(item4, id, out var relation))
			{
				monthNotify.CurrFavor[item4] = relation.Favorability;
			}
		}
		SaveMonthNotifyInformationModificationData(monthNotify);
		SaveMonthNotifyVillageOutlineData(monthNotify);
		SetMonthNotifies(_monthNotifies, context);
	}

	[DomainMethod]
	public MonthNotifyDisplayData GetNewestMonthNotifyDisplayData()
	{
		MonthNotifyDisplayData monthNotifyDisplayData = new MonthNotifyDisplayData();
		List<MonthNotify> monthNotifies = _monthNotifies;
		if (monthNotifies == null || monthNotifies.Count <= 0)
		{
			return monthNotifyDisplayData;
		}
		List<RenderInfo> renderInfos = new List<RenderInfo>();
		ArgumentCollection argumentCollection = new ArgumentCollection();
		MonthNotify monthNotify = _monthNotifies[0];
		ArgumentCollectionRenderArguments argumentCollectionRenderArguments = new ArgumentCollectionRenderArguments();
		monthNotify.MonthlyNotificationCollection.GetRenderInfos(renderInfos, argumentCollection);
		argumentCollectionRenderArguments.CharNameAndLifeDataList = new List<NameAndLifeRelatedData>();
		argumentCollectionRenderArguments.JiaoLoongNames = new List<JiaoLoongNameRelatedData>();
		argumentCollectionRenderArguments.LocationNames = new List<LocationNameRelatedData>();
		argumentCollectionRenderArguments.SettlementNames = new List<SettlementNameRelatedData>();
		foreach (int character in argumentCollection.Characters)
		{
			argumentCollectionRenderArguments.CharNameAndLifeDataList.Add(monthNotify.CharacterNames[character]);
		}
		foreach (int jiaoLoong in argumentCollection.JiaoLoongs)
		{
			argumentCollectionRenderArguments.JiaoLoongNames.Add(monthNotify.JiaoLoongNames[jiaoLoong]);
		}
		List<Location> locations = argumentCollection.Locations;
		if (locations != null && locations.Count > 0)
		{
			argumentCollectionRenderArguments.LocationNames = DomainManager.Map.GetLocationNameRelatedDataList(argumentCollection.Locations);
		}
		List<short> settlements = argumentCollection.Settlements;
		if (settlements != null && settlements.Count > 0)
		{
			argumentCollectionRenderArguments.SettlementNames = DomainManager.Organization.GetSettlementNameRelatedData(argumentCollection.Settlements);
		}
		monthNotifyDisplayData.MonthNotifies.Add(monthNotify);
		monthNotifyDisplayData.Arguments.Add(argumentCollectionRenderArguments);
		return monthNotifyDisplayData;
	}

	[DomainMethod]
	public MonthNotifyDisplayData GetMonthNotifyDisplayData()
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		MonthNotifyDisplayData monthNotifyDisplayData = new MonthNotifyDisplayData();
		List<RenderInfo> renderInfos = new List<RenderInfo>();
		ArgumentCollection argumentCollection = new ArgumentCollection();
		for (int i = 0; i < _monthNotifies.Count; i++)
		{
			MonthNotify monthNotify = _monthNotifies[i];
			argumentCollection.Clear();
			ArgumentCollectionRenderArguments argumentCollectionRenderArguments = new ArgumentCollectionRenderArguments();
			monthNotify.MonthlyNotificationCollection.GetRenderInfos(renderInfos, argumentCollection);
			argumentCollectionRenderArguments.CharNameAndLifeDataList = new List<NameAndLifeRelatedData>();
			argumentCollectionRenderArguments.JiaoLoongNames = new List<JiaoLoongNameRelatedData>();
			argumentCollectionRenderArguments.LocationNames = new List<LocationNameRelatedData>();
			argumentCollectionRenderArguments.SettlementNames = new List<SettlementNameRelatedData>();
			foreach (int character in argumentCollection.Characters)
			{
				argumentCollectionRenderArguments.CharNameAndLifeDataList.Add(monthNotify.CharacterNames[character]);
			}
			foreach (int jiaoLoong in argumentCollection.JiaoLoongs)
			{
				argumentCollectionRenderArguments.JiaoLoongNames.Add(monthNotify.JiaoLoongNames[jiaoLoong]);
			}
			List<Location> locations = argumentCollection.Locations;
			if (locations != null && locations.Count > 0)
			{
				argumentCollectionRenderArguments.LocationNames = DomainManager.Map.GetLocationNameRelatedDataList(argumentCollection.Locations);
			}
			List<short> settlements = argumentCollection.Settlements;
			if (settlements != null && settlements.Count > 0)
			{
				argumentCollectionRenderArguments.SettlementNames = DomainManager.Organization.GetSettlementNameRelatedData(argumentCollection.Settlements);
			}
			monthNotifyDisplayData.MonthNotifies.Add(monthNotify);
			monthNotifyDisplayData.Arguments.Add(argumentCollectionRenderArguments);
			foreach (var (key, secretInformationSnapshot2) in monthNotify.SecretInformationSnapshots)
			{
				monthNotifyDisplayData.SecretInformationLocation[key] = DomainManager.Map.GetBlockFullName(secretInformationSnapshot2.Location);
			}
			for (int j = 0; j < 9; j++)
			{
				ItemKey item = monthNotify.Eaten.GetItem(j);
				if (item.IsValid())
				{
					monthNotifyDisplayData.EatenItem[item] = DomainManager.Item.GetItemDisplayData(item);
				}
			}
		}
		return monthNotifyDisplayData;
	}

	private void SaveMonthNotifyInformationModificationData(MonthNotify data)
	{
		int taiwuCharId = DomainManager.Taiwu.GetTaiwuCharId();
		if (DomainManager.Information.TryGetElement_Information(taiwuCharId, out var value))
		{
			foreach (NormalInformation item in value.GetList())
			{
				if (!_monthNotifyInformation.Contains(item))
				{
					data.Information.Add(item);
				}
			}
		}
		if (!DomainManager.Information.TryGetCharacterKnownSecret(taiwuCharId, out var knownSecret))
		{
			return;
		}
		foreach (SecretInformationId knownSecret2 in knownSecret.KnownSecrets)
		{
			if (!_monthNotifySecretInformation.ContainsKey((int)knownSecret2) && DomainManager.Information.TryGetSecretInformationSnapshot(knownSecret2, knownSecret, out var snapshot))
			{
				snapshot.Type = 0;
				data.SecretInformationSnapshots[(int)knownSecret2] = snapshot;
			}
		}
		foreach (var (num2, secretInformationSnapshot2) in _monthNotifySecretInformation)
		{
			if (!knownSecret.KnownSecrets.Contains((SecretInformationId)num2))
			{
				secretInformationSnapshot2.Type = 2;
				data.SecretInformationSnapshots[num2] = secretInformationSnapshot2;
				continue;
			}
			GameData.Domains.Information.Secret.SecretInformation secretInformation = DomainManager.Information.QuerySecretInformation((SecretInformationId)num2);
			if (secretInformation != null)
			{
				SecretOccurence secretOccurence = DomainManager.Information.QuerySecretOccurence(secretInformation.Id);
				if (secretOccurence != null && secretOccurence.PackedParameters != null && InformationDomain.CalcSecretOccurenceRemainingLifeTime(secretOccurence) <= 3)
				{
					secretInformationSnapshot2.Type = 3;
					data.SecretInformationSnapshots[num2] = secretInformationSnapshot2;
				}
			}
		}
		foreach (GameData.Domains.Information.Secret.SecretInformation item2 in DomainManager.Information.QueryAllSecretInformation((SecretOccurence occurence) => occurence.InBroadcast))
		{
			if (!_monthNotifyInBroadcastSecretInformation.Contains((int)item2.Id) && DomainManager.Information.TryGetSecretInformationSnapshot(item2.Id, knownSecret, out var snapshot2))
			{
				snapshot2.Type = 1;
				data.SecretInformationSnapshots[(int)item2.Id] = snapshot2;
			}
		}
		foreach (SecretInformationSnapshot value2 in data.SecretInformationSnapshots.Values)
		{
			SecretInformationItem secretTemplate = Config.SecretInformation.Instance[value2.SecretInformationTemplateId];
			value2.ParametersPack.ExtractSecretParameters(secretTemplate, delegate(int _, int charId)
			{
				if (!data.CharacterScore.ContainsKey(charId))
				{
					AddSecretInformationCharacterData(data, charId);
				}
			});
			if (value2.SourceCharacterId >= 0)
			{
				AddSecretInformationCharacterData(data, value2.SourceCharacterId);
			}
		}
	}

	private void AddSecretInformationCharacterData(MonthNotify data, int charId)
	{
		GameData.Domains.Character.Character element;
		DeadCharacter character;
		OrganizationInfo organizationInfo = (DomainManager.Character.TryGetElement_Objects(charId, out element) ? element.GetOrganizationInfo() : (DomainManager.Character.TryGetDeadCharacter(charId, out character) ? character.OrganizationInfo : OrganizationInfo.None));
		data.TaiwuRelations[charId] = DomainManager.Information.GetHighestScoreRelation(charId);
		data.CharacterScore[charId] = (ushort)(Config.Organization.Instance[organizationInfo.OrgTemplateId].IsSect ? GlobalConfig.Instance.SecretSectFactor[organizationInfo.Grade] : GlobalConfig.Instance.SecretNonSectFactor[organizationInfo.Grade]);
		data.CharacterNames[charId] = DomainManager.Character.GetNameAndLifeRelatedData(charId);
		if (data.CharacterNames[charId].LifeState == 0)
		{
			data.Avatars[charId] = DomainManager.Character.GetAvatarRelatedData(charId);
		}
	}

	private void SaveMonthNotifyVillageOutlineData(MonthNotify data)
	{
		GameData.Domains.Character.Character taiwu = DomainManager.Taiwu.GetTaiwu();
		SettlementTreasury taiwuTreasury = DomainManager.Taiwu.GetTaiwuTreasury();
		short taiwuVillageSettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
		CivilianSettlement element_CivilianSettlements = DomainManager.Organization.GetElement_CivilianSettlements(taiwuVillageSettlementId);
		Dictionary<int, VillagerWorkData> works = DomainManager.Taiwu.GetVillagerWorkDict();
		Location taiwuVillageLocation = DomainManager.Taiwu.GetTaiwuVillageLocation();
		BuildingBlockData buildingBlockData = DomainManager.Building.GetBuildingBlockData(44);
		sbyte level = DomainManager.Building.BuildingBlockLevel(new BuildingBlockKey(taiwuVillageLocation.AreaId, taiwuVillageLocation.BlockId, buildingBlockData.BlockIndex));
		DomainManager.Building.GetAllQuickCollectionAmount(out data.GainMoney, out data.GainAuthority, out data.GainVillager, out data.GainItem, out data.PawnShopItem);
		data.Resources.Add(ref taiwu.GetResources());
		data.Resources.Add(ref taiwuTreasury.Resources);
		data.ResourceDelta = DomainManager.Taiwu.GetResourceChange();
		data.VillagerCount = DomainManager.Taiwu.GetTotalVillagerCount();
		data.YouthCount = data.VillagerCount - DomainManager.Taiwu.GetTotalAdultVillagerCount();
		data.IdleCount = DomainManager.Taiwu.GetAvailableVillagerCount();
		data.RoleCount = DomainManager.Extra.GetVillagerRoleCharacters().Count;
		data.HouseCapacity = DomainManager.Building.GetResidenceInfo().sumCapacity;
		data.StoneCurr = DomainManager.Extra.GetStoneRoomCharList().Count;
		data.StoneMax = BuildingScale.DefValue.StoneRoomCapacity.GetLevelEffect(level);
		data.DispatchCount = element_CivilianSettlements.GetMembers().Count(delegate(int charId)
		{
			VillagerRoleBase villagerRole = DomainManager.Extra.GetVillagerRole(charId);
			VillagerWorkData value;
			return (villagerRole != null && villagerRole.ArrangementTemplateId >= 0) || (works.TryGetValue(charId, out value) && value.WorkType >= 10);
		});
		data.ManagingCount = DomainManager.Building.GetShopManagerDict().Values.Sum((CharacterList characterList) => characterList.GetCollection().Count((int charId) => DomainManager.Character.TryGetElement_Objects(charId, out var element) && element.GetAgeGroup() == 2));
		data.WarehouseCurr = DomainManager.Taiwu.GetWarehouseCurrLoad();
		data.WarehouseMax = DomainManager.Taiwu.GetWarehouseMaxLoad();
		data.SafetyCurr = element_CivilianSettlements.GetSafety();
		data.SafetyMax = element_CivilianSettlements.GetMaxSafety();
		data.CultureCurr = element_CivilianSettlements.GetCulture();
		data.CultureMax = element_CivilianSettlements.GetMaxCulture();
		data.BuildingCount = DomainManager.Taiwu.GetBuildingSpaceCurr();
		data.BuildingCapacity = DomainManager.Taiwu.GetBuildingSpaceLimit();
	}

	private void AdvanceMonth_Execute(DataContext context, DataMonitorManager monitor)
	{
		Stopwatch sw = GlobalDomain.StartTimer();
		DomainManager.Map.BlockCharacterFix(context);
		SetAndNotifyAdvancingMonthState(context, 1, monitor);
		EnterNextMonth(context);
		UpdateActionPoint(context);
		DomainManager.Taiwu.LoseOverloadWarehouseItems(context);
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			DomainManager.Taiwu.CalcVillagerWorkLocation(context);
		}
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			DomainManager.Taiwu.CalcVillagerWorkOnMap(context);
		}
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			PreAdvanceMonth_Building(context);
		}
		DomainManager.Organization.UpdateApprovingRateEffectOnAdvanceMonth(context);
		DomainManager.Building.UpdateMakingProgressOnMonthChange(context);
		DomainManager.Organization.MakeNoneOrgCharactersBecomeBeggar(context);
		DomainManager.Character.AssassinationByJieqing(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] PreAdvanceMonth");
		SetAndNotifyAdvancingMonthState(context, 2, monitor);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterMixedPoisonEffect>.Instance);
		sw = GlobalDomain.StartTimer();
		ParallelActionManager.Execute(monitor, CharacterParallelAction<UpdateCharacterStatus>.Instance);
		DomainManager.Character.UpdateCharacterAliveStates(context);
		DomainManager.Character.RecoverGuards(context);
		DomainManager.Character.UpdateGroupFavorabilities(context);
		DomainManager.Character.UpdateKidnappedCharacters(context);
		DomainManager.Character.UpdatePregnancyUnlockDates(context);
		DomainManager.LegendaryBook.UpdateLegendaryBookOwnersStatuses(context);
		DomainManager.Character.TryRestoreCharacterAvatars(context);
		DomainManager.Character.PostAdvanceMonthCalcDarkAsh(context);
		DomainManager.Character.UpdateTwelveImmortals(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] UpdateStatus");
		SetAndNotifyAdvancingMonthState(context, 3, monitor);
		WorkerThreadManager.Run(DomainManager.Adventure.PreAdvanceMonth_UpdateRandomEnemies, 0, 141, monitor, 100);
		sw = GlobalDomain.StartTimer();
		SetAndNotifyAdvancingMonthState(context, 4, monitor);
		DomainManager.Taiwu.UpdateReadingLoopingOnAdvanceMonth(context);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterSelfImprovement>.Instance);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterSelfImprovement_LearnNewSkills>.Instance);
		DomainManager.Character.UpdateSeniorityForCharacterProfessions(context);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterSelfImprovement_Reading>.Instance);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterSelfImprovement_PracticeAndBreakout>.Instance);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] SelfImprovement");
		sw = GlobalDomain.StartTimer();
		SetAndNotifyAdvancingMonthState(context, 5, monitor);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterPreparation_GetSupply>.Instance);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterPreparation_CombatSkillAndItemEquipping>.Instance);
		DomainManager.Item.UpdateCrickets(context);
		DomainManager.Building.UpdateCricketRoom(context);
		if (GameData.Domains.Taiwu.SharedMethods.NeedCostMoreResource)
		{
			DomainManager.Taiwu.CostResources(context);
		}
		SetAndNotifyAdvancingMonthState(context, 6, monitor);
		ParallelActionManager.Execute(monitor, CharacterParallelAction<CharacterPreparation_LoseOverloadItems>.Instance);
		DomainManager.Taiwu.UpdateVillagerTreasuryNeed(context);
		DomainManager.Taiwu.LoseOverloadResources(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] CharacterPreparation");
		sw = GlobalDomain.StartTimer();
		SetAndNotifyAdvancingMonthState(context, 7, monitor);
		ParallelActionManager.Execute(monitor, CharacterParallelActionWithTarget<CharacterRelationsUpdate>.Instance);
		DomainManager.Character.UpdateDistantMarriages(context);
		DomainManager.Character.UpdateAdoreRelationsInMarriage(context);
		DomainManager.Organization.ExpandAllFactions(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] CharacterRelationsUpdate");
		sw = GlobalDomain.StartTimer();
		if (DomainManager.World.GetWorldFunctionsStatus(30))
		{
			DomainManager.Character.PrepareForPrioritizedAction(context);
		}
		SetAndNotifyAdvancingMonthState(context, 8, monitor);
		if (DomainManager.World.GetWorldFunctionsStatus(30))
		{
			ParallelActionManager.Execute(monitor, CharacterParallelAction<UpdateCharacterMission>.Instance);
		}
		ParallelActionManager.Execute(monitor, CharacterParallelAction<UpdateCharacterGoal>.Instance);
		DomainManager.Character.UpdateInfectedCharacterActions(context);
		DomainManager.LegendaryBook.UpdateLegendaryBookOwnersActions(context);
		SetAndNotifyAdvancingMonthState(context, 9, monitor);
		if (DomainManager.World.GetWorldFunctionsStatus(30))
		{
			ParallelActionManager.Execute(monitor, CharacterParallelAction<UpdatePrimaryGoalAndActions>.Instance);
		}
		SetAndNotifyAdvancingMonthState(context, 10, monitor);
		if (DomainManager.World.GetWorldFunctionsStatus(30))
		{
			ParallelActionManager.Execute(monitor, CharacterParallelAction<UpdateSecondaryGoalAndActions>.Instance);
		}
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] CharacterActionPlanning");
		sw = GlobalDomain.StartTimer();
		SetAndNotifyAdvancingMonthState(context, 11, monitor);
		if (DomainManager.World.GetWorldFunctionsStatus(30))
		{
			PeriAdvanceMonth_CharacterFixedAction(context, monitor);
		}
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] CharacterFixedAction");
		DomainManager.Taiwu.MoveVillagersToWorkLocation(context);
		DomainManager.Character.RecoverSkillBookLibraries(context);
		DomainManager.Extra.UpdateItemPriceFluctuations(context);
		Events.RaisePostAdvanceMonthBegin(context);
		sw = GlobalDomain.StartTimer();
		SetAndNotifyAdvancingMonthState(context, 12, monitor);
		DomainManager.Information.ProcessAdvanceMonth(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] UpdateInformation");
		DomainManager.Character.UpdateLuckEvents(context);
		DomainManager.Merchant.OnPostAdvanceMonth(context);
		PostAdvanceMonth_Map(context, monitor);
		DomainManager.TaiwuEvent.XiangshuMinionSurroundTaiwuVillage(context);
		sw = GlobalDomain.StartTimer();
		DomainManager.Character.UpdateInfectedCharacterMovements(context);
		DomainManager.Map.UpdateXiangshuInfectedDemons(context);
		DomainManager.Character.UpdateLegendaryBookInsaneCharacterMovements(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] UpdateInfectedCharacters");
		sw = GlobalDomain.StartTimer();
		DomainManager.Character.UpdateFixedCharacterMovements(context);
		DomainManager.Character.UpdateIntelligentCharacterMovements(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] UpdateCharacterMovements");
		PostAdvanceMonth_Taming(context, monitor);
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			PostAdvanceMonth_Building(context);
		}
		sw = GlobalDomain.StartTimer();
		DomainManager.Organization.UpdateOrganizationMembers(context);
		GlobalDomain.StopTimer(sw, "[AdvanceMonth_Execute] UpdateOrganizationMembers");
		DomainManager.Character.DecayGraves(context);
		DomainManager.Organization.UpdateSectPrisonersOnAdvanceMonth(context);
		DomainManager.Character.UpdateCharacterTimers(context);
		DomainManager.LegendaryBook.CreateLegendaryBooksAccordingToXiangshuProgress(context);
		DomainManager.Organization.UpdateMartialArtTournament(context);
		DomainManager.Adventure.UpdateAdventures(context);
		ProfessionSkillHandle.OnPostAdvanceMonth(context);
		DomainManager.Story.InvokeAdvanceSwordFragmentSkillEvent();
		DomainManager.Story.OnAdvanceMonth(context);
		DomainManager.Organization.UpdateSpecialCustomizedSeverity(context);
		DomainManager.Extra.UpdateArtisanOrderProgress(context);
		DomainManager.Taiwu.UpdateChildrenEducation(context);
	}

	private void PeriAdvanceMonth_CharacterFixedAction(DataContext context, DataMonitorManager monitor)
	{
		if (!DomainManager.TaiwuEvent.GetGlobalEventArgumentBox().Get("MainStoryLine_SpiritualWanderPlace_TaiwuVillagersCenter", out Location _))
		{
			ParallelActionManager.Execute(monitor, CharacterParallelActionWithTarget<CharacterFixedAction>.Instance);
			DomainManager.Character.UpdateExceedingGroupChars(context);
			DomainManager.Taiwu.UpdateVillagerFixedActions(context);
		}
	}

	private static void TestCreateChildren(DataContext context)
	{
		List<(GameData.Domains.Character.Character, GameData.Domains.Character.Character)> list = new List<(GameData.Domains.Character.Character, GameData.Domains.Character.Character)>();
		float num = 0.01f * DomainManager.World.GetProbAdjustOfCreatingCharacter();
		for (short num2 = 0; num2 < 135; num2++)
		{
			Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(num2);
			int i = 0;
			for (int length = areaBlocks.Length; i < length; i++)
			{
				HashSet<int> characterSet = areaBlocks[i].CharacterSet;
				if (characterSet == null)
				{
					continue;
				}
				foreach (int item2 in characterSet)
				{
					GameData.Domains.Character.Character element_Objects = DomainManager.Character.GetElement_Objects(item2);
					if (element_Objects.GetGender() == 0 && element_Objects.GetAgeGroup() == 2)
					{
						HashSet<int> relatedCharIds = DomainManager.Character.GetRelatedCharIds(item2, 1024);
						int aliveSpouse = DomainManager.Character.GetAliveSpouse(item2);
						if ((relatedCharIds.Count <= 0 || aliveSpouse >= 0) && !(context.Random.NextFloat() >= num))
						{
							GameData.Domains.Character.Character item = ((aliveSpouse >= 0) ? DomainManager.Character.GetElement_Objects(aliveSpouse) : null);
							list.Add((element_Objects, item));
						}
					}
				}
			}
		}
		foreach (var (mother, father) in list)
		{
			DomainManager.Character.TestAddPregnantState(context, mother, father);
			DomainManager.Character.ParallelCreateNewbornChildren(context, mother, isDystocia: false, isMotherDead: false);
		}
		context.ParallelModificationsRecorder.ApplyAll(context);
	}

	private static void TestGenerateLifeRecords(DataContext context)
	{
		LifeRecordCollection lifeRecordCollection = DomainManager.LifeRecord.GetLifeRecordCollection();
		DomainManager.LifeRecord.InitializeTestRelatedData();
		for (short num = 0; num < 135; num++)
		{
			Span<MapBlockData> areaBlocks = DomainManager.Map.GetAreaBlocks(num);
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
					GameData.Domains.Character.Character element_Objects = DomainManager.Character.GetElement_Objects(item);
					DomainManager.LifeRecord.AddRandomLifeRecord(context, lifeRecordCollection, element_Objects, areaBlocks[i]);
				}
			}
		}
	}

	private void TestGenerateMonthlyNotifications(DataContext context)
	{
		MonthlyNotificationCollection monthlyNotificationCollection = GetMonthlyNotificationCollection();
		PrepareTestMonthlyNotificationRelatedData();
		int num = context.Random.Next(6, 25);
		for (int i = 0; i < num; i++)
		{
			AddRandomMonthlyNotification(context, monthlyNotificationCollection);
		}
	}

	private void TestGenerateInstantNotifications(DataContext context)
	{
		InstantNotificationCollection instantNotificationCollection = GetInstantNotificationCollection();
		PrepareTestInstantNotificationRelatedData();
		int num = context.Random.Next(15, 31);
		for (int i = 0; i < num; i++)
		{
			AddRandomInstantNotification(context, instantNotificationCollection);
		}
	}

	private void PostAdvanceMonth_Map(DataContext context, DataMonitorManager monitor)
	{
		WorkerThreadManager.Run(MapDomain.ParallelUpdateOnMonthChange, 0, 45, monitor, 100);
		WorkerThreadManager.Run(MapDomain.ParallelUpdateBrokenBlockOnMonthChange, 45, 135, monitor, 100);
		UpdateStateWeathers(context);
		DomainManager.Map.UpdateCricketPlaceData(context);
		DomainManager.Extra.UpdateAnimalAreaData(context);
		DomainManager.Extra.UpdateMapBlockRecoveryUnlockDates(context);
		if (DomainManager.World.GetWorldFunctionsStatus(29))
		{
			DomainManager.Character.GenerateSkeletons(context);
		}
		DomainManager.Extra.MapPickupsPostAdvanceMonth(context);
	}

	private void PostAdvanceMonth_Building(DataContext context)
	{
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			DomainManager.Building.UpdateBrokenBuildings(context);
			DomainManager.Building.ParallelUpdate(context);
			context.ParallelModificationsRecorder.ApplyAll(context);
			DomainManager.Taiwu.MakeVillagerWorkSettlementsVisited(context);
			DomainManager.Taiwu.UpdateVillagerRoleNewClothing(context);
			DomainManager.Extra.UpdateBuildingAreaEffectProgresses(context);
			DomainManager.Building.FeastAdvanceMonth_Complement(context);
			short availableVillagerCount = DomainManager.Taiwu.GetAvailableVillagerCount();
			if (availableVillagerCount > 0)
			{
				short taiwuVillageSettlementId = DomainManager.Taiwu.GetTaiwuVillageSettlementId();
				InstantNotificationCollection instantNotificationCollection = DomainManager.World.GetInstantNotificationCollection();
				instantNotificationCollection.AddTaiwuVillageIdleCount(taiwuVillageSettlementId, availableVillagerCount);
			}
		}
	}

	private void PostAdvanceMonth_Taming(DataContext context, DataMonitorManager monitor)
	{
		DomainManager.Extra.UpdateTaiwuTeammateTaming(context);
		WorkerThreadManager.Run(DomainManager.Extra.PostAdvanceMonth_UpdateNpcTaming, 0, 141, monitor, 100);
		Thread.Sleep(20);
		DomainManager.Extra.UpdateTaiwuTaming(context);
	}

	private static void PostAdvanceMonth_ClearRedundantData(DataContext context)
	{
		DomainManager.Taiwu.ClearAdvanceMonthData();
		if (DomainManager.World.GetCurrMonthInYear() == 0)
		{
			DomainManager.Character.TryRemoveRecentDeadCharacters(context);
			DomainManager.Character.TryRemoveDeadCharacters(context);
			short currYear = DomainManager.World.GetCurrYear();
			if (currYear % 10 == 0)
			{
				DomainManager.Character.RemoveObsoleteActualBloodParents(context);
			}
		}
		DomainManager.Merchant.RemoveObsoleteMerchantData(context);
		DomainManager.Merchant.SetVillagerRoleMerchantType(context);
		DomainManager.Character.ClearArtisanCostMoneyBehaviorEffect();
		DomainManager.Character.SetDivineFlameRelationTargetLocation(context, Location.Invalid);
		DomainManager.Character.SetDivineFlameMoralityTargetLocation(context, Location.Invalid, isGood: true);
		DomainManager.Character.SetDivineFlameMoralityTargetLocation(context, Location.Invalid, isGood: false);
		WorkerThreadManager.RunPostAction(RemoveWorldItemsToBeRemoved);
		RemoveWorldItemsToBeRemoved(context);
	}

	private static void RemoveWorldItemsToBeRemoved(DataContext context)
	{
		List<ItemKey> worldItemsToBeRemoved = context.AdvanceMonthRelatedData.WorldItemsToBeRemoved;
		DomainManager.Item.RemoveItems(context, worldItemsToBeRemoved);
		worldItemsToBeRemoved.Clear();
	}

	private void PreAdvanceMonth_Building(DataContext context)
	{
		if (DomainManager.World.GetWorldFunctionsStatus(10))
		{
			DomainManager.Building.UpdateTaiwuBuildingAutoOperation(context);
			DomainManager.Building.SerialUpdate(context);
			DomainManager.Building.UpdateResourceBlockEffectsOnAdvanceMonth(context);
			DomainManager.Extra.FeastAdvanceMonth(context);
			DomainManager.Extra.UpdateResourceBlockBuildingCoreProducing(context);
		}
	}

	private void CheckWorldGameVersion()
	{
		DomainManager.World.UpdateCurrWorldGameVersion();
		GameVersionInfo worldVersionInfo = GetWorldVersionInfo();
		if (worldVersionInfo != null)
		{
			if (worldVersionInfo.TimestampCreating != 0)
			{
				Logger.Info($"WorldCreatingTime: {DateTime.MinValue.AddTicks(worldVersionInfo.TimestampCreating).ToLocalTime():yyyy-MM-dd [HH:mm]}");
			}
			if (!string.IsNullOrEmpty(worldVersionInfo.GameVersionCreating))
			{
				Logger.Info("GameVersionCreating: " + worldVersionInfo.GameVersionCreating);
			}
			if (!string.IsNullOrEmpty(worldVersionInfo.GameVersionLastSaving))
			{
				Logger.Info("GameVersionLastSaving: " + worldVersionInfo.GameVersionLastSaving);
			}
		}
	}

	public void InitializeWorldVersionInfo(DataContext context)
	{
		GameVersionInfo gameVersionInfo = GetWorldVersionInfo() ?? new GameVersionInfo();
		gameVersionInfo.TimestampCreating = DateTime.UtcNow.Ticks;
		gameVersionInfo.TimestampLastSaving = DateTime.UtcNow.Ticks;
		gameVersionInfo.GameVersionCreating = DomainManager.Global.GetGameVersion();
		gameVersionInfo.GameVersionLastSaving = DomainManager.Global.GetGameVersion();
		gameVersionInfo.GameBuildDateCreating = DomainManager.Global.GetGameBuildDate();
		gameVersionInfo.GameBuildDateLastSaving = DomainManager.Global.GetGameBuildDate();
		SetWorldVersionInfo(gameVersionInfo, context);
		DomainManager.World.UpdateCurrWorldGameVersion();
	}

	public void UpdateSavingWorldVersionInfo(DataContext context)
	{
		GameVersionInfo gameVersionInfo = GetWorldVersionInfo() ?? new GameVersionInfo();
		gameVersionInfo.TimestampLastSaving = DateTime.UtcNow.Ticks;
		gameVersionInfo.GameVersionLastSaving = DomainManager.Global.GetGameVersion();
		gameVersionInfo.GameBuildDateLastSaving = DomainManager.Global.GetGameBuildDate();
		SetWorldVersionInfo(gameVersionInfo, context);
		DomainManager.World.UpdateCurrWorldGameVersion();
	}

	public List<int> GetHintsByTiming(int timing)
	{
		cachedResult.Clear();
		switch (timing)
		{
		case 0:
			if (CheckFunctionUnlockHintAndNotTriggered(0))
			{
				cachedResult.Add(0);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(1))
			{
				cachedResult.Add(1);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(2))
			{
				cachedResult.Add(2);
			}
			return cachedResult;
		case 1:
			if (CheckFunctionUnlockHintAndNotTriggered(20))
			{
				cachedResult.Add(20);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(21))
			{
				cachedResult.Add(21);
			}
			return cachedResult;
		case 2:
			if (CheckFunctionUnlockHintAndNotTriggered(3))
			{
				cachedResult.Add(3);
			}
			return cachedResult;
		case 3:
			if (CheckFunctionUnlockHintAndNotTriggered(4))
			{
				cachedResult.Add(4);
			}
			return cachedResult;
		case 4:
			if (CheckFunctionUnlockHintAndNotTriggered(5))
			{
				cachedResult.Add(5);
			}
			return cachedResult;
		case 5:
			if (CheckFunctionUnlockHintAndNotTriggered(6))
			{
				cachedResult.Add(6);
			}
			return cachedResult;
		case 6:
			if (CheckFunctionUnlockHintAndNotTriggered(7))
			{
				cachedResult.Add(7);
			}
			return cachedResult;
		case 7:
			if (CheckFunctionUnlockHintAndNotTriggered(8))
			{
				cachedResult.Add(8);
			}
			return cachedResult;
		case 17:
			if (CheckFunctionUnlockHintAndNotTriggered(9))
			{
				cachedResult.Add(9);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(10))
			{
				cachedResult.Add(10);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(19))
			{
				cachedResult.Add(19);
			}
			return cachedResult;
		case 8:
			return cachedResult;
		case 9:
			if (CheckFunctionUnlockHintAndNotTriggered(11))
			{
				cachedResult.Add(11);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(12))
			{
				cachedResult.Add(12);
			}
			return cachedResult;
		case 10:
			if (CheckFunctionUnlockHintAndNotTriggered(13))
			{
				cachedResult.Add(13);
			}
			return cachedResult;
		case 11:
			if (CheckFunctionUnlockHintAndNotTriggered(14))
			{
				cachedResult.Add(14);
			}
			return cachedResult;
		case 12:
			cachedResult.Add(15);
			cachedResult.Add(16);
			return cachedResult;
		case 14:
			if (CheckFunctionUnlockHintAndNotTriggered(22))
			{
				cachedResult.Add(22);
			}
			return cachedResult;
		case 15:
			if (CheckFunctionUnlockHintAndNotTriggered(23))
			{
				cachedResult.Add(23);
			}
			return cachedResult;
		case 16:
			if (CheckFunctionUnlockHintAndNotTriggered(24))
			{
				cachedResult.Add(24);
			}
			return cachedResult;
		case 13:
			if (CheckFunctionUnlockHintAndNotTriggered(17))
			{
				cachedResult.Add(17);
			}
			if (CheckFunctionUnlockHintAndNotTriggered(18))
			{
				cachedResult.Add(18);
			}
			return cachedResult;
		default:
			return cachedResult;
		}
	}

	public void CheckAndNotifyFunctionUnlock(int templateId)
	{
		if (CheckFunctionUnlockHintAndNotTriggered(templateId))
		{
			NotifyFunctionUnlock(templateId);
		}
	}

	public bool CheckFunctionUnlockHintAndNotTriggered(int templateId)
	{
		if (_newfeatureTriggered.Contains(templateId))
		{
			return false;
		}
		switch (templateId)
		{
		case 22:
			if (!GetWorldFunctionsStatus(21))
			{
				return false;
			}
			break;
		case 3:
			if (!GetWorldFunctionsStatus(5))
			{
				return false;
			}
			break;
		case 9:
			if (!GetWorldFunctionsStatus(1))
			{
				return false;
			}
			break;
		case 11:
		case 12:
			if (!GetWorldFunctionsStatus(10))
			{
				return false;
			}
			break;
		case 15:
			if (!GetWorldFunctionsStatus(11))
			{
				return false;
			}
			break;
		case 16:
			if (!GetWorldFunctionsStatus(4))
			{
				return false;
			}
			break;
		case 17:
			if (!GetWorldFunctionsStatus(15))
			{
				return false;
			}
			break;
		case 18:
			return true;
		case 19:
			return true;
		case 20:
			if (!GetWorldFunctionsStatus(23))
			{
				return false;
			}
			foreach (BuildingBlockData item in DomainManager.Building.GetBuildingBlocksAtLocation(DomainManager.Organization.GetSettlementByOrgTemplateId(16).GetLocation()))
			{
				if (item.TemplateId == 51 && item.CanUse())
				{
					return true;
				}
			}
			return false;
		case 21:
		{
			if (!GetWorldFunctionsStatus(12))
			{
				return false;
			}
			Location location = DomainManager.Organization.GetSettlementByOrgTemplateId(16).GetLocation();
			IEnumerable<BuildingBlockData> buildingBlocksAtLocation = DomainManager.Building.GetBuildingBlocksAtLocation(location);
			foreach (BuildingBlockData item2 in buildingBlocksAtLocation)
			{
				if (item2.TemplateId == 50 && item2.CanUse())
				{
					return true;
				}
			}
			return false;
		}
		case 23:
			if (!GetWorldFunctionsStatus(24))
			{
				return false;
			}
			break;
		case 24:
			if (!GetWorldFunctionsStatus(25))
			{
				return false;
			}
			break;
		case 2:
			if (!CheckSkillBreakPlateNeedFeatureHint())
			{
				return false;
			}
			break;
		}
		return true;
	}

	public void CheckFunctionUnlockHints(List<int> templateIds)
	{
		if (templateIds == null)
		{
			return;
		}
		for (int i = 0; i < templateIds.Count; i++)
		{
			if (!CheckFunctionUnlockHintAndNotTriggered(templateIds[i]))
			{
				templateIds.RemoveAt(i);
				i--;
			}
		}
	}

	public void NotifyFunctionUnlock(int templateId)
	{
		_newfeatureTriggered.Add(templateId);
		GameData.GameDataBridge.GameDataBridge.AddDisplayEvent(DisplayEventType.NewFeatureUnlock, templateId);
	}

	public void NotifyFunctionUnlock(List<int> templateIds)
	{
		if (templateIds == null || templateIds.Count == 0)
		{
			return;
		}
		foreach (int templateId in templateIds)
		{
			_newfeatureTriggered.Add(templateId);
			GameData.GameDataBridge.GameDataBridge.AddDisplayEvent(DisplayEventType.NewFeatureUnlock, templateId);
		}
	}

	private bool CheckSkillBreakPlateNeedFeatureHint()
	{
		bool result = false;
		Dictionary<short, GameData.Domains.CombatSkill.CombatSkill> charCombatSkills = DomainManager.CombatSkill.GetCharCombatSkills(DomainManager.Taiwu.GetTaiwuCharId());
		foreach (KeyValuePair<short, GameData.Domains.CombatSkill.CombatSkill> item in charCombatSkills)
		{
			item.Deconstruct(out var key, out var value);
			short num = key;
			GameData.Domains.CombatSkill.CombatSkill combatSkill = value;
			ushort activationState = combatSkill.GetActivationState();
			if (combatSkill.CanBreakout())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	[DomainMethod]
	public void GmCmd_SetWorldFunctionUnlockHint(int templateId, bool trigger)
	{
		if (trigger)
		{
			CheckAndNotifyFunctionUnlock(templateId);
		}
		else if (_newfeatureTriggered.Contains(templateId))
		{
			_newfeatureTriggered.Remove(templateId);
		}
	}

	public WorldDomain()
		: base(58)
	{
		_worldId = 0u;
		_xiangshuProgress = 0;
		_xiangshuAvatarTaskStatuses = new XiangshuAvatarTaskStatus[9];
		_xiangshuAvatarTasksInOrder = new sbyte[9];
		_mainStoryLineProgress = 0;
		_beatRanChenZi = false;
		_worldFunctionsStatuses = 0uL;
		_customTexts = new Dictionary<int, string>(0);
		_nextCustomTextId = 0;
		_instantNotifications = new InstantNotificationCollection(1024);
		_onHandingMonthlyEventBlock = false;
		_lastMonthlyNotifications = new MonthlyNotificationCollection(0);
		_worldPopulationType = 0;
		_characterLifespanType = 0;
		_combatDifficulty = 0;
		_hereticsAmountType = 0;
		_bossInvasionSpeedType = 0;
		_worldResourceAmountType = 0;
		_allowRandomTaiwuHeir = false;
		_restrictOptionsBehaviorType = false;
		_taiwuVillageStateTemplateId = 0;
		_taiwuVillageLandFormType = 0;
		_hideTaiwuOriginalSurname = false;
		_allowExecute = false;
		_archiveFilesBackupInterval = 0;
		_worldStandardPopulation = 0;
		_currDate = 0;
		_daysInCurrMonth = 0;
		_advancingMonthState = 0;
		_currTaskList = new List<TaskData>();
		_sortedTaskList = new List<TaskDisplayData>();
		_worldStateData = default(WorldStateData);
		_archiveFilesBackupCount = 0;
		_sortedMonthlyNotificationSortingGroups = new List<int>();
		_monthlyEventLastTriggerDates = new Dictionary<short, int>(0);
		_professionUpgrade = 0;
		_canResetWorldSettings = false;
		_favorabilityChange = 0;
		_enemyPracticeLevel = 0;
		_loopingDifficulty = 0;
		_breakoutDifficulty = 0;
		_readingDifficulty = 0;
		_lootYield = 0;
		_bigEvents = new Dictionary<short, BigEventRecord>(0);
		_stateWeathers = new Dictionary<sbyte, sbyte>(0);
		_extraTriggeredTasks = new List<TaskData>();
		_taskSortingOrder = new List<int>();
		_pinnedOnTopTasks = new List<int>();
		_worldVersionInfo = new GameVersionInfo();
		_newfeatureTriggered = new List<int>();
		_taskFinishedDateList = new List<(int, int)>();
		_challengeModeData = new ChallengeModeData();
		_exorcismEnabled = false;
		_monthNotifies = new List<MonthNotify>();
		_gameStatSaved = new Dictionary<short, GameStatRecordWrapper>(0);
		_triggeredGuidingChapterDictionary = new Dictionary<short, sbyte>(0);
		_permanentMonthNotifies = new Dictionary<int, PermanentMonthNotify>(0);
		_areaStoryWeathers = new Dictionary<short, sbyte>(0);
		OnInitializedDomainData();
	}

	public uint GetWorldId()
	{
		return _worldId;
	}

	private void SetWorldId(uint value, DataContext context)
	{
		_worldId = value;
		SetModifiedAndInvalidateInfluencedCache(0, DataStates, CacheInfluences, context);
	}

	public sbyte GetXiangshuProgress()
	{
		Thread.MemoryBarrier();
		if (BaseGameDataDomain.IsCached(DataStates, 1))
		{
			return _xiangshuProgress;
		}
		sbyte xiangshuProgress = CalcXiangshuProgress();
		bool lockTaken = false;
		try
		{
			_spinLockXiangshuProgress.Enter(ref lockTaken);
			_xiangshuProgress = xiangshuProgress;
			BaseGameDataDomain.SetCached(DataStates, 1);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLockXiangshuProgress.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _xiangshuProgress;
	}

	public XiangshuAvatarTaskStatus GetElement_XiangshuAvatarTaskStatuses(int index)
	{
		return _xiangshuAvatarTaskStatuses[index];
	}

	public void SetElement_XiangshuAvatarTaskStatuses(int index, XiangshuAvatarTaskStatus value, DataContext context)
	{
		_xiangshuAvatarTaskStatuses[index] = value;
		SetModifiedAndInvalidateInfluencedCache(index, _dataStatesXiangshuAvatarTaskStatuses, CacheInfluencesXiangshuAvatarTaskStatuses, context);
	}

	public sbyte[] GetXiangshuAvatarTasksInOrder()
	{
		return _xiangshuAvatarTasksInOrder;
	}

	public void SetXiangshuAvatarTasksInOrder(sbyte[] value, DataContext context)
	{
		_xiangshuAvatarTasksInOrder = value;
		SetModifiedAndInvalidateInfluencedCache(3, DataStates, CacheInfluences, context);
	}

	public short GetMainStoryLineProgress()
	{
		return _mainStoryLineProgress;
	}

	public void SetMainStoryLineProgress(short value, DataContext context)
	{
		_mainStoryLineProgress = value;
		SetModifiedAndInvalidateInfluencedCache(4, DataStates, CacheInfluences, context);
	}

	public bool GetBeatRanChenZi()
	{
		return _beatRanChenZi;
	}

	public void SetBeatRanChenZi(bool value, DataContext context)
	{
		_beatRanChenZi = value;
		SetModifiedAndInvalidateInfluencedCache(5, DataStates, CacheInfluences, context);
	}

	public ulong GetWorldFunctionsStatuses()
	{
		return _worldFunctionsStatuses;
	}

	public void SetWorldFunctionsStatuses(ulong value, DataContext context)
	{
		_worldFunctionsStatuses = value;
		SetModifiedAndInvalidateInfluencedCache(6, DataStates, CacheInfluences, context);
	}

	public string GetElement_CustomTexts(int elementId)
	{
		return _customTexts[elementId];
	}

	public bool TryGetElement_CustomTexts(int elementId, out string value)
	{
		return _customTexts.TryGetValue(elementId, out value);
	}

	private void AddElement_CustomTexts(int elementId, string value, DataContext context)
	{
		_customTexts.Add(elementId, value);
		_modificationsCustomTexts.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(7, DataStates, CacheInfluences, context);
	}

	private void SetElement_CustomTexts(int elementId, string value, DataContext context)
	{
		_customTexts[elementId] = value;
		_modificationsCustomTexts.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(7, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_CustomTexts(int elementId, DataContext context)
	{
		_customTexts.Remove(elementId);
		_modificationsCustomTexts.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(7, DataStates, CacheInfluences, context);
	}

	private void ClearCustomTexts(DataContext context)
	{
		_customTexts.Clear();
		_modificationsCustomTexts.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(7, DataStates, CacheInfluences, context);
	}

	private int GetNextCustomTextId()
	{
		return _nextCustomTextId;
	}

	private void SetNextCustomTextId(int value, DataContext context)
	{
		_nextCustomTextId = value;
		SetModifiedAndInvalidateInfluencedCache(8, DataStates, CacheInfluences, context);
	}

	public InstantNotificationCollection GetInstantNotifications()
	{
		return _instantNotifications;
	}

	private void CommitInsert_InstantNotifications(DataContext context, int offset, int size)
	{
		_modificationsInstantNotifications.RecordInserting(offset, size);
		SetModifiedAndInvalidateInfluencedCache(9, DataStates, CacheInfluences, context);
	}

	private void CommitWrite_InstantNotifications(DataContext context, int offset, int size)
	{
		_modificationsInstantNotifications.RecordWriting(offset, size);
		SetModifiedAndInvalidateInfluencedCache(9, DataStates, CacheInfluences, context);
	}

	private void CommitRemove_InstantNotifications(DataContext context, int offset, int size)
	{
		_modificationsInstantNotifications.RecordRemoving(offset, size);
		SetModifiedAndInvalidateInfluencedCache(9, DataStates, CacheInfluences, context);
	}

	private void CommitSetMetadata_InstantNotifications(DataContext context)
	{
		_modificationsInstantNotifications.RecordSettingMetadata();
		SetModifiedAndInvalidateInfluencedCache(9, DataStates, CacheInfluences, context);
	}

	public bool GetOnHandingMonthlyEventBlock()
	{
		return _onHandingMonthlyEventBlock;
	}

	public void SetOnHandingMonthlyEventBlock(bool value, DataContext context)
	{
		_onHandingMonthlyEventBlock = value;
		SetModifiedAndInvalidateInfluencedCache(10, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _lastMonthlyNotifications is no longer in use.")]
	public MonthlyNotificationCollection GetLastMonthlyNotifications()
	{
		return _lastMonthlyNotifications;
	}

	[Obsolete("DomainData _lastMonthlyNotifications is no longer in use.")]
	private void SetLastMonthlyNotifications(MonthlyNotificationCollection value, DataContext context)
	{
		_lastMonthlyNotifications = value;
		SetModifiedAndInvalidateInfluencedCache(11, DataStates, CacheInfluences, context);
	}

	public byte GetWorldPopulationType()
	{
		return _worldPopulationType;
	}

	private void SetWorldPopulationType(byte value, DataContext context)
	{
		_worldPopulationType = value;
		SetModifiedAndInvalidateInfluencedCache(12, DataStates, CacheInfluences, context);
	}

	public byte GetCharacterLifespanType()
	{
		return _characterLifespanType;
	}

	public void SetCharacterLifespanType(byte value, DataContext context)
	{
		_characterLifespanType = value;
		SetModifiedAndInvalidateInfluencedCache(13, DataStates, CacheInfluences, context);
	}

	public byte GetCombatDifficulty()
	{
		return _combatDifficulty;
	}

	public void SetCombatDifficulty(byte value, DataContext context)
	{
		_combatDifficulty = value;
		SetModifiedAndInvalidateInfluencedCache(14, DataStates, CacheInfluences, context);
	}

	public byte GetHereticsAmountType()
	{
		return _hereticsAmountType;
	}

	public void SetHereticsAmountType(byte value, DataContext context)
	{
		_hereticsAmountType = value;
		SetModifiedAndInvalidateInfluencedCache(15, DataStates, CacheInfluences, context);
	}

	public byte GetBossInvasionSpeedType()
	{
		return _bossInvasionSpeedType;
	}

	public void SetBossInvasionSpeedType(byte value, DataContext context)
	{
		_bossInvasionSpeedType = value;
		SetModifiedAndInvalidateInfluencedCache(16, DataStates, CacheInfluences, context);
	}

	public byte GetWorldResourceAmountType()
	{
		return _worldResourceAmountType;
	}

	public void SetWorldResourceAmountType(byte value, DataContext context)
	{
		_worldResourceAmountType = value;
		SetModifiedAndInvalidateInfluencedCache(17, DataStates, CacheInfluences, context);
	}

	public bool GetAllowRandomTaiwuHeir()
	{
		return _allowRandomTaiwuHeir;
	}

	public void SetAllowRandomTaiwuHeir(bool value, DataContext context)
	{
		_allowRandomTaiwuHeir = value;
		SetModifiedAndInvalidateInfluencedCache(18, DataStates, CacheInfluences, context);
	}

	public bool GetRestrictOptionsBehaviorType()
	{
		return _restrictOptionsBehaviorType;
	}

	public void SetRestrictOptionsBehaviorType(bool value, DataContext context)
	{
		_restrictOptionsBehaviorType = value;
		SetModifiedAndInvalidateInfluencedCache(19, DataStates, CacheInfluences, context);
	}

	public sbyte GetTaiwuVillageStateTemplateId()
	{
		return _taiwuVillageStateTemplateId;
	}

	public void SetTaiwuVillageStateTemplateId(sbyte value, DataContext context)
	{
		_taiwuVillageStateTemplateId = value;
		SetModifiedAndInvalidateInfluencedCache(20, DataStates, CacheInfluences, context);
	}

	public sbyte GetTaiwuVillageLandFormType()
	{
		return _taiwuVillageLandFormType;
	}

	public void SetTaiwuVillageLandFormType(sbyte value, DataContext context)
	{
		_taiwuVillageLandFormType = value;
		SetModifiedAndInvalidateInfluencedCache(21, DataStates, CacheInfluences, context);
	}

	public bool GetHideTaiwuOriginalSurname()
	{
		return _hideTaiwuOriginalSurname;
	}

	public void SetHideTaiwuOriginalSurname(bool value, DataContext context)
	{
		_hideTaiwuOriginalSurname = value;
		SetModifiedAndInvalidateInfluencedCache(22, DataStates, CacheInfluences, context);
	}

	public bool GetAllowExecute()
	{
		return _allowExecute;
	}

	public void SetAllowExecute(bool value, DataContext context)
	{
		_allowExecute = value;
		SetModifiedAndInvalidateInfluencedCache(23, DataStates, CacheInfluences, context);
	}

	public sbyte GetArchiveFilesBackupInterval()
	{
		return _archiveFilesBackupInterval;
	}

	public void SetArchiveFilesBackupInterval(sbyte value, DataContext context)
	{
		_archiveFilesBackupInterval = value;
		SetModifiedAndInvalidateInfluencedCache(24, DataStates, CacheInfluences, context);
	}

	public int GetWorldStandardPopulation()
	{
		return _worldStandardPopulation;
	}

	private void SetWorldStandardPopulation(int value, DataContext context)
	{
		_worldStandardPopulation = value;
		SetModifiedAndInvalidateInfluencedCache(25, DataStates, CacheInfluences, context);
	}

	public int GetCurrDate()
	{
		return _currDate;
	}

	private void SetCurrDate(int value, DataContext context)
	{
		_currDate = value;
		SetModifiedAndInvalidateInfluencedCache(26, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _daysInCurrMonth is no longer in use.")]
	public sbyte GetDaysInCurrMonth()
	{
		return _daysInCurrMonth;
	}

	[Obsolete("DomainData _daysInCurrMonth is no longer in use.")]
	private void SetDaysInCurrMonth(sbyte value, DataContext context)
	{
		_daysInCurrMonth = value;
		SetModifiedAndInvalidateInfluencedCache(27, DataStates, CacheInfluences, context);
	}

	public sbyte GetAdvancingMonthState()
	{
		return _advancingMonthState;
	}

	private void SetAdvancingMonthState(sbyte value, DataContext context)
	{
		_advancingMonthState = value;
		SetModifiedAndInvalidateInfluencedCache(28, DataStates, CacheInfluences, context);
	}

	public List<TaskData> GetCurrTaskList()
	{
		Thread.MemoryBarrier();
		if (BaseGameDataDomain.IsCached(DataStates, 29))
		{
			return _currTaskList;
		}
		List<TaskData> list = new List<TaskData>();
		CalcCurrTaskList(list);
		bool lockTaken = false;
		try
		{
			_spinLockCurrTaskList.Enter(ref lockTaken);
			_currTaskList.Assign(list);
			BaseGameDataDomain.SetCached(DataStates, 29);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLockCurrTaskList.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _currTaskList;
	}

	public List<TaskDisplayData> GetSortedTaskList()
	{
		Thread.MemoryBarrier();
		if (BaseGameDataDomain.IsCached(DataStates, 30))
		{
			return _sortedTaskList;
		}
		List<TaskDisplayData> list = new List<TaskDisplayData>();
		CalcSortedTaskList(list);
		bool lockTaken = false;
		try
		{
			_spinLockSortedTaskList.Enter(ref lockTaken);
			_sortedTaskList.Assign(list);
			BaseGameDataDomain.SetCached(DataStates, 30);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLockSortedTaskList.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return _sortedTaskList;
	}

	public ref WorldStateData GetWorldStateData()
	{
		Thread.MemoryBarrier();
		if (BaseGameDataDomain.IsCached(DataStates, 31))
		{
			return ref _worldStateData;
		}
		WorldStateData worldStateData = CalcWorldStateData();
		bool lockTaken = false;
		try
		{
			_spinLockWorldStateData.Enter(ref lockTaken);
			_worldStateData = worldStateData;
			BaseGameDataDomain.SetCached(DataStates, 31);
		}
		finally
		{
			if (lockTaken)
			{
				_spinLockWorldStateData.Exit(useMemoryBarrier: false);
			}
		}
		Thread.MemoryBarrier();
		return ref _worldStateData;
	}

	public sbyte GetArchiveFilesBackupCount()
	{
		return _archiveFilesBackupCount;
	}

	public void SetArchiveFilesBackupCount(sbyte value, DataContext context)
	{
		_archiveFilesBackupCount = value;
		SetModifiedAndInvalidateInfluencedCache(32, DataStates, CacheInfluences, context);
	}

	public List<int> GetSortedMonthlyNotificationSortingGroups()
	{
		return _sortedMonthlyNotificationSortingGroups;
	}

	public void SetSortedMonthlyNotificationSortingGroups(List<int> value, DataContext context)
	{
		_sortedMonthlyNotificationSortingGroups = value;
		SetModifiedAndInvalidateInfluencedCache(33, DataStates, CacheInfluences, context);
	}

	private int GetElement_MonthlyEventLastTriggerDates(short elementId)
	{
		return _monthlyEventLastTriggerDates[elementId];
	}

	private bool TryGetElement_MonthlyEventLastTriggerDates(short elementId, out int value)
	{
		return _monthlyEventLastTriggerDates.TryGetValue(elementId, out value);
	}

	private void AddElement_MonthlyEventLastTriggerDates(short elementId, int value, DataContext context)
	{
		_monthlyEventLastTriggerDates.Add(elementId, value);
		SetModifiedAndInvalidateInfluencedCache(34, DataStates, CacheInfluences, context);
	}

	private void SetElement_MonthlyEventLastTriggerDates(short elementId, int value, DataContext context)
	{
		_monthlyEventLastTriggerDates[elementId] = value;
		SetModifiedAndInvalidateInfluencedCache(34, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_MonthlyEventLastTriggerDates(short elementId, DataContext context)
	{
		_monthlyEventLastTriggerDates.Remove(elementId);
		SetModifiedAndInvalidateInfluencedCache(34, DataStates, CacheInfluences, context);
	}

	private void ClearMonthlyEventLastTriggerDates(DataContext context)
	{
		_monthlyEventLastTriggerDates.Clear();
		SetModifiedAndInvalidateInfluencedCache(34, DataStates, CacheInfluences, context);
	}

	public byte GetProfessionUpgrade()
	{
		return _professionUpgrade;
	}

	public void SetProfessionUpgrade(byte value, DataContext context)
	{
		_professionUpgrade = value;
		SetModifiedAndInvalidateInfluencedCache(35, DataStates, CacheInfluences, context);
	}

	public bool GetCanResetWorldSettings()
	{
		return _canResetWorldSettings;
	}

	public void SetCanResetWorldSettings(bool value, DataContext context)
	{
		_canResetWorldSettings = value;
		SetModifiedAndInvalidateInfluencedCache(36, DataStates, CacheInfluences, context);
	}

	public byte GetFavorabilityChange()
	{
		return _favorabilityChange;
	}

	public void SetFavorabilityChange(byte value, DataContext context)
	{
		_favorabilityChange = value;
		SetModifiedAndInvalidateInfluencedCache(37, DataStates, CacheInfluences, context);
	}

	public byte GetEnemyPracticeLevel()
	{
		return _enemyPracticeLevel;
	}

	public void SetEnemyPracticeLevel(byte value, DataContext context)
	{
		_enemyPracticeLevel = value;
		SetModifiedAndInvalidateInfluencedCache(38, DataStates, CacheInfluences, context);
	}

	public byte GetLoopingDifficulty()
	{
		return _loopingDifficulty;
	}

	public void SetLoopingDifficulty(byte value, DataContext context)
	{
		_loopingDifficulty = value;
		SetModifiedAndInvalidateInfluencedCache(39, DataStates, CacheInfluences, context);
	}

	public byte GetBreakoutDifficulty()
	{
		return _breakoutDifficulty;
	}

	public void SetBreakoutDifficulty(byte value, DataContext context)
	{
		_breakoutDifficulty = value;
		SetModifiedAndInvalidateInfluencedCache(40, DataStates, CacheInfluences, context);
	}

	public byte GetReadingDifficulty()
	{
		return _readingDifficulty;
	}

	public void SetReadingDifficulty(byte value, DataContext context)
	{
		_readingDifficulty = value;
		SetModifiedAndInvalidateInfluencedCache(41, DataStates, CacheInfluences, context);
	}

	public short GetLootYield()
	{
		return _lootYield;
	}

	public void SetLootYield(short value, DataContext context)
	{
		_lootYield = value;
		SetModifiedAndInvalidateInfluencedCache(42, DataStates, CacheInfluences, context);
	}

	public BigEventRecord GetElement_BigEvents(short elementId)
	{
		return _bigEvents[elementId];
	}

	public bool TryGetElement_BigEvents(short elementId, out BigEventRecord value)
	{
		return _bigEvents.TryGetValue(elementId, out value);
	}

	private void AddElement_BigEvents(short elementId, BigEventRecord value, DataContext context)
	{
		_bigEvents.Add(elementId, value);
		_modificationsBigEvents.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(43, DataStates, CacheInfluences, context);
	}

	private void SetElement_BigEvents(short elementId, BigEventRecord value, DataContext context)
	{
		_bigEvents[elementId] = value;
		_modificationsBigEvents.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(43, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_BigEvents(short elementId, DataContext context)
	{
		_bigEvents.Remove(elementId);
		_modificationsBigEvents.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(43, DataStates, CacheInfluences, context);
	}

	private void ClearBigEvents(DataContext context)
	{
		_bigEvents.Clear();
		_modificationsBigEvents.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(43, DataStates, CacheInfluences, context);
	}

	public sbyte GetElement_StateWeathers(sbyte elementId)
	{
		return _stateWeathers[elementId];
	}

	public bool TryGetElement_StateWeathers(sbyte elementId, out sbyte value)
	{
		return _stateWeathers.TryGetValue(elementId, out value);
	}

	private void AddElement_StateWeathers(sbyte elementId, sbyte value, DataContext context)
	{
		_stateWeathers.Add(elementId, value);
		_modificationsStateWeathers.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(44, DataStates, CacheInfluences, context);
	}

	private void SetElement_StateWeathers(sbyte elementId, sbyte value, DataContext context)
	{
		_stateWeathers[elementId] = value;
		_modificationsStateWeathers.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(44, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_StateWeathers(sbyte elementId, DataContext context)
	{
		_stateWeathers.Remove(elementId);
		_modificationsStateWeathers.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(44, DataStates, CacheInfluences, context);
	}

	private void ClearStateWeathers(DataContext context)
	{
		_stateWeathers.Clear();
		_modificationsStateWeathers.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(44, DataStates, CacheInfluences, context);
	}

	public List<TaskData> GetExtraTriggeredTasks()
	{
		return _extraTriggeredTasks;
	}

	private void SetExtraTriggeredTasks(List<TaskData> value, DataContext context)
	{
		_extraTriggeredTasks = value;
		SetModifiedAndInvalidateInfluencedCache(45, DataStates, CacheInfluences, context);
	}

	public List<int> GetTaskSortingOrder()
	{
		return _taskSortingOrder;
	}

	private void SetTaskSortingOrder(List<int> value, DataContext context)
	{
		_taskSortingOrder = value;
		SetModifiedAndInvalidateInfluencedCache(46, DataStates, CacheInfluences, context);
	}

	public List<int> GetPinnedOnTopTasks()
	{
		return _pinnedOnTopTasks;
	}

	private void SetPinnedOnTopTasks(List<int> value, DataContext context)
	{
		_pinnedOnTopTasks = value;
		SetModifiedAndInvalidateInfluencedCache(47, DataStates, CacheInfluences, context);
	}

	public GameVersionInfo GetWorldVersionInfo()
	{
		return _worldVersionInfo;
	}

	private void SetWorldVersionInfo(GameVersionInfo value, DataContext context)
	{
		_worldVersionInfo = value;
		SetModifiedAndInvalidateInfluencedCache(48, DataStates, CacheInfluences, context);
	}

	public List<int> GetNewfeatureTriggered()
	{
		return _newfeatureTriggered;
	}

	public void SetNewfeatureTriggered(List<int> value, DataContext context)
	{
		_newfeatureTriggered = value;
		SetModifiedAndInvalidateInfluencedCache(49, DataStates, CacheInfluences, context);
	}

	public List<(int, int)> GetTaskFinishedDateList()
	{
		return _taskFinishedDateList;
	}

	private void SetTaskFinishedDateList(List<(int, int)> value, DataContext context)
	{
		_taskFinishedDateList = value;
		SetModifiedAndInvalidateInfluencedCache(50, DataStates, CacheInfluences, context);
	}

	public ChallengeModeData GetChallengeModeData()
	{
		return _challengeModeData;
	}

	private void SetChallengeModeData(ChallengeModeData value, DataContext context)
	{
		_challengeModeData = value;
		SetModifiedAndInvalidateInfluencedCache(51, DataStates, CacheInfluences, context);
	}

	public bool GetExorcismEnabled()
	{
		return _exorcismEnabled;
	}

	public void SetExorcismEnabled(bool value, DataContext context)
	{
		_exorcismEnabled = value;
		SetModifiedAndInvalidateInfluencedCache(52, DataStates, CacheInfluences, context);
	}

	public List<MonthNotify> GetMonthNotifies()
	{
		return _monthNotifies;
	}

	public void SetMonthNotifies(List<MonthNotify> value, DataContext context)
	{
		_monthNotifies = value;
		SetModifiedAndInvalidateInfluencedCache(53, DataStates, CacheInfluences, context);
	}

	public GameStatRecordWrapper GetElement_GameStatSaved(short elementId)
	{
		return _gameStatSaved[elementId];
	}

	public bool TryGetElement_GameStatSaved(short elementId, out GameStatRecordWrapper value)
	{
		return _gameStatSaved.TryGetValue(elementId, out value);
	}

	private void AddElement_GameStatSaved(short elementId, GameStatRecordWrapper value, DataContext context)
	{
		_gameStatSaved.Add(elementId, value);
		_modificationsGameStatSaved.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(54, DataStates, CacheInfluences, context);
	}

	private void SetElement_GameStatSaved(short elementId, GameStatRecordWrapper value, DataContext context)
	{
		_gameStatSaved[elementId] = value;
		_modificationsGameStatSaved.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(54, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_GameStatSaved(short elementId, DataContext context)
	{
		_gameStatSaved.Remove(elementId);
		_modificationsGameStatSaved.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(54, DataStates, CacheInfluences, context);
	}

	private void ClearGameStatSaved(DataContext context)
	{
		_gameStatSaved.Clear();
		_modificationsGameStatSaved.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(54, DataStates, CacheInfluences, context);
	}

	public sbyte GetElement_TriggeredGuidingChapterDictionary(short elementId)
	{
		return _triggeredGuidingChapterDictionary[elementId];
	}

	public bool TryGetElement_TriggeredGuidingChapterDictionary(short elementId, out sbyte value)
	{
		return _triggeredGuidingChapterDictionary.TryGetValue(elementId, out value);
	}

	private void AddElement_TriggeredGuidingChapterDictionary(short elementId, sbyte value, DataContext context)
	{
		_triggeredGuidingChapterDictionary.Add(elementId, value);
		_modificationsTriggeredGuidingChapterDictionary.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(55, DataStates, CacheInfluences, context);
	}

	private void SetElement_TriggeredGuidingChapterDictionary(short elementId, sbyte value, DataContext context)
	{
		_triggeredGuidingChapterDictionary[elementId] = value;
		_modificationsTriggeredGuidingChapterDictionary.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(55, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_TriggeredGuidingChapterDictionary(short elementId, DataContext context)
	{
		_triggeredGuidingChapterDictionary.Remove(elementId);
		_modificationsTriggeredGuidingChapterDictionary.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(55, DataStates, CacheInfluences, context);
	}

	private void ClearTriggeredGuidingChapterDictionary(DataContext context)
	{
		_triggeredGuidingChapterDictionary.Clear();
		_modificationsTriggeredGuidingChapterDictionary.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(55, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	public PermanentMonthNotify GetElement_PermanentMonthNotifies(int elementId)
	{
		return _permanentMonthNotifies[elementId];
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	public bool TryGetElement_PermanentMonthNotifies(int elementId, out PermanentMonthNotify value)
	{
		return _permanentMonthNotifies.TryGetValue(elementId, out value);
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	private void AddElement_PermanentMonthNotifies(int elementId, PermanentMonthNotify value, DataContext context)
	{
		_permanentMonthNotifies.Add(elementId, value);
		_modificationsPermanentMonthNotifies.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(56, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	private void SetElement_PermanentMonthNotifies(int elementId, PermanentMonthNotify value, DataContext context)
	{
		_permanentMonthNotifies[elementId] = value;
		_modificationsPermanentMonthNotifies.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(56, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	private void RemoveElement_PermanentMonthNotifies(int elementId, DataContext context)
	{
		_permanentMonthNotifies.Remove(elementId);
		_modificationsPermanentMonthNotifies.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(56, DataStates, CacheInfluences, context);
	}

	[Obsolete("DomainData _permanentMonthNotifies is no longer in use.")]
	private void ClearPermanentMonthNotifies(DataContext context)
	{
		_permanentMonthNotifies.Clear();
		_modificationsPermanentMonthNotifies.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(56, DataStates, CacheInfluences, context);
	}

	public sbyte GetElement_AreaStoryWeathers(short elementId)
	{
		return _areaStoryWeathers[elementId];
	}

	public bool TryGetElement_AreaStoryWeathers(short elementId, out sbyte value)
	{
		return _areaStoryWeathers.TryGetValue(elementId, out value);
	}

	private void AddElement_AreaStoryWeathers(short elementId, sbyte value, DataContext context)
	{
		_areaStoryWeathers.Add(elementId, value);
		_modificationsAreaStoryWeathers.RecordAdding(elementId);
		SetModifiedAndInvalidateInfluencedCache(57, DataStates, CacheInfluences, context);
	}

	private void SetElement_AreaStoryWeathers(short elementId, sbyte value, DataContext context)
	{
		_areaStoryWeathers[elementId] = value;
		_modificationsAreaStoryWeathers.RecordSetting(elementId);
		SetModifiedAndInvalidateInfluencedCache(57, DataStates, CacheInfluences, context);
	}

	private void RemoveElement_AreaStoryWeathers(short elementId, DataContext context)
	{
		_areaStoryWeathers.Remove(elementId);
		_modificationsAreaStoryWeathers.RecordRemoving(elementId);
		SetModifiedAndInvalidateInfluencedCache(57, DataStates, CacheInfluences, context);
	}

	private void ClearAreaStoryWeathers(DataContext context)
	{
		_areaStoryWeathers.Clear();
		_modificationsAreaStoryWeathers.RecordClearing();
		SetModifiedAndInvalidateInfluencedCache(57, DataStates, CacheInfluences, context);
	}

	public override void OnInitializeGameDataModule()
	{
		InitializeOnInitializeGameDataModule();
	}

	public override void OnEnterNewWorld()
	{
		InitializeOnEnterNewWorld();
		InitializeInternalDataOfCollections();
	}

	public override void OnSaveWorld(ArchiveFileBase archive)
	{
		archive.WriteSingleValueUnmanaged((ushort)44);
		archive.WriteDomainDataMeta(0);
		archive.WriteSingleValueUnmanaged(_worldId);
		archive.WriteDomainDataMeta(2);
		archive.WriteElementListCustom(_xiangshuAvatarTaskStatuses);
		archive.WriteDomainDataMeta(3);
		archive.WriteSingleValueUnmanagedArray(_xiangshuAvatarTasksInOrder);
		archive.WriteDomainDataMeta(4);
		archive.WriteSingleValueUnmanaged(_mainStoryLineProgress);
		archive.WriteDomainDataMeta(5);
		archive.WriteSingleValueUnmanaged(_beatRanChenZi);
		archive.WriteDomainDataMeta(6);
		archive.WriteSingleValueUnmanaged(_worldFunctionsStatuses);
		archive.WriteDomainDataMeta(7);
		archive.WriteSingleValueCollectionUnmanagedKeyValue(_customTexts);
		archive.WriteDomainDataMeta(8);
		archive.WriteSingleValueUnmanaged(_nextCustomTextId);
		archive.WriteDomainDataMeta(9);
		archive.WriteBinary(_instantNotifications);
		archive.WriteDomainDataMeta(12);
		archive.WriteSingleValueUnmanaged(_worldPopulationType);
		archive.WriteDomainDataMeta(13);
		archive.WriteSingleValueUnmanaged(_characterLifespanType);
		archive.WriteDomainDataMeta(14);
		archive.WriteSingleValueUnmanaged(_combatDifficulty);
		archive.WriteDomainDataMeta(15);
		archive.WriteSingleValueUnmanaged(_hereticsAmountType);
		archive.WriteDomainDataMeta(16);
		archive.WriteSingleValueUnmanaged(_bossInvasionSpeedType);
		archive.WriteDomainDataMeta(17);
		archive.WriteSingleValueUnmanaged(_worldResourceAmountType);
		archive.WriteDomainDataMeta(18);
		archive.WriteSingleValueUnmanaged(_allowRandomTaiwuHeir);
		archive.WriteDomainDataMeta(19);
		archive.WriteSingleValueUnmanaged(_restrictOptionsBehaviorType);
		archive.WriteDomainDataMeta(20);
		archive.WriteSingleValueUnmanaged(_taiwuVillageStateTemplateId);
		archive.WriteDomainDataMeta(21);
		archive.WriteSingleValueUnmanaged(_taiwuVillageLandFormType);
		archive.WriteDomainDataMeta(25);
		archive.WriteSingleValueUnmanaged(_worldStandardPopulation);
		archive.WriteDomainDataMeta(26);
		archive.WriteSingleValueUnmanaged(_currDate);
		archive.WriteDomainDataMeta(34);
		archive.WriteSingleValueCollectionUnmanagedKeyValue(_monthlyEventLastTriggerDates);
		archive.WriteDomainDataMeta(35);
		archive.WriteSingleValueUnmanaged(_professionUpgrade);
		archive.WriteDomainDataMeta(36);
		archive.WriteSingleValueUnmanaged(_canResetWorldSettings);
		archive.WriteDomainDataMeta(37);
		archive.WriteSingleValueUnmanaged(_favorabilityChange);
		archive.WriteDomainDataMeta(38);
		archive.WriteSingleValueUnmanaged(_enemyPracticeLevel);
		archive.WriteDomainDataMeta(39);
		archive.WriteSingleValueUnmanaged(_loopingDifficulty);
		archive.WriteDomainDataMeta(40);
		archive.WriteSingleValueUnmanaged(_breakoutDifficulty);
		archive.WriteDomainDataMeta(41);
		archive.WriteSingleValueUnmanaged(_readingDifficulty);
		archive.WriteDomainDataMeta(42);
		archive.WriteSingleValueUnmanaged(_lootYield);
		archive.WriteDomainDataMeta(43);
		archive.WriteSingleValueCollectionUnmanagedKeyCustomValue(_bigEvents);
		archive.WriteDomainDataMeta(44);
		archive.WriteSingleValueCollectionUnmanagedKeyValue(_stateWeathers);
		archive.WriteDomainDataMeta(45);
		archive.WriteSingleValueCustomList(_extraTriggeredTasks);
		archive.WriteDomainDataMeta(46);
		archive.WriteSingleValueUnmanagedList(_taskSortingOrder);
		archive.WriteDomainDataMeta(47);
		archive.WriteSingleValueUnmanagedList(_pinnedOnTopTasks);
		archive.WriteDomainDataMeta(48);
		archive.WriteSingleValueCustom(_worldVersionInfo);
		archive.WriteDomainDataMeta(49);
		archive.WriteSingleValueUnmanagedList(_newfeatureTriggered);
		archive.WriteDomainDataMeta(50);
		archive.WriteSingleValueUnmanagedList<(int, int)>((IList<(int, int)>)_taskFinishedDateList);
		archive.WriteDomainDataMeta(51);
		archive.WriteSingleValueCustom(_challengeModeData);
		archive.WriteDomainDataMeta(52);
		archive.WriteSingleValueUnmanaged(_exorcismEnabled);
		archive.WriteDomainDataMeta(53);
		archive.WriteSingleValueCustomList(_monthNotifies);
		archive.WriteDomainDataMeta(54);
		archive.WriteSingleValueCollectionUnmanagedKeyCustomValue(_gameStatSaved);
		archive.WriteDomainDataMeta(55);
		archive.WriteSingleValueCollectionUnmanagedKeyValue(_triggeredGuidingChapterDictionary);
		archive.WriteDomainDataMeta(57);
		archive.WriteSingleValueCollectionUnmanagedKeyValue(_areaStoryWeathers);
	}

	public override void OnLoadWorld(ArchiveFileBase archive)
	{
		ushort value = 0;
		archive.ReadSingleValueUnmanaged(ref value);
		for (int i = 0; i < value; i++)
		{
			DomainDataMeta domainDataMeta = archive.ReadDomainDataMeta();
			switch (domainDataMeta.DataId)
			{
			case 0:
				archive.ReadSingleValueUnmanaged(ref _worldId);
				break;
			case 2:
				archive.ReadElementListCustom(_xiangshuAvatarTaskStatuses);
				break;
			case 3:
				archive.ReadSingleValueUnmanagedArray(ref _xiangshuAvatarTasksInOrder);
				break;
			case 4:
				archive.ReadSingleValueUnmanaged(ref _mainStoryLineProgress);
				break;
			case 5:
				archive.ReadSingleValueUnmanaged(ref _beatRanChenZi);
				break;
			case 6:
				archive.ReadSingleValueUnmanaged(ref _worldFunctionsStatuses);
				break;
			case 7:
				archive.ReadSingleValueCollectionUnmanagedKeyValue(_customTexts);
				break;
			case 8:
				archive.ReadSingleValueUnmanaged(ref _nextCustomTextId);
				break;
			case 9:
				archive.ReadBinary(_instantNotifications);
				break;
			case 11:
				archive.ReadBinary(ref _lastMonthlyNotifications);
				break;
			case 12:
				archive.ReadSingleValueUnmanaged(ref _worldPopulationType);
				break;
			case 13:
				archive.ReadSingleValueUnmanaged(ref _characterLifespanType);
				break;
			case 14:
				archive.ReadSingleValueUnmanaged(ref _combatDifficulty);
				break;
			case 15:
				archive.ReadSingleValueUnmanaged(ref _hereticsAmountType);
				break;
			case 16:
				archive.ReadSingleValueUnmanaged(ref _bossInvasionSpeedType);
				break;
			case 17:
				archive.ReadSingleValueUnmanaged(ref _worldResourceAmountType);
				break;
			case 18:
				archive.ReadSingleValueUnmanaged(ref _allowRandomTaiwuHeir);
				break;
			case 19:
				archive.ReadSingleValueUnmanaged(ref _restrictOptionsBehaviorType);
				break;
			case 20:
				archive.ReadSingleValueUnmanaged(ref _taiwuVillageStateTemplateId);
				break;
			case 21:
				archive.ReadSingleValueUnmanaged(ref _taiwuVillageLandFormType);
				break;
			case 25:
				archive.ReadSingleValueUnmanaged(ref _worldStandardPopulation);
				break;
			case 26:
				archive.ReadSingleValueUnmanaged(ref _currDate);
				break;
			case 27:
				archive.ReadSingleValueUnmanaged(ref _daysInCurrMonth);
				break;
			case 34:
				archive.ReadSingleValueCollectionUnmanagedKeyValue(_monthlyEventLastTriggerDates);
				break;
			case 35:
				archive.ReadSingleValueUnmanaged(ref _professionUpgrade);
				break;
			case 36:
				archive.ReadSingleValueUnmanaged(ref _canResetWorldSettings);
				break;
			case 37:
				archive.ReadSingleValueUnmanaged(ref _favorabilityChange);
				break;
			case 38:
				archive.ReadSingleValueUnmanaged(ref _enemyPracticeLevel);
				break;
			case 39:
				archive.ReadSingleValueUnmanaged(ref _loopingDifficulty);
				break;
			case 40:
				archive.ReadSingleValueUnmanaged(ref _breakoutDifficulty);
				break;
			case 41:
				archive.ReadSingleValueUnmanaged(ref _readingDifficulty);
				break;
			case 42:
				archive.ReadSingleValueUnmanaged(ref _lootYield);
				break;
			case 43:
				archive.ReadSingleValueCollectionUnmanagedKeyCustomValue(_bigEvents);
				break;
			case 44:
				archive.ReadSingleValueCollectionUnmanagedKeyValue(_stateWeathers);
				break;
			case 45:
				archive.ReadSingleValueCustomList(ref _extraTriggeredTasks);
				break;
			case 46:
				archive.ReadSingleValueUnmanagedList(ref _taskSortingOrder);
				break;
			case 47:
				archive.ReadSingleValueUnmanagedList(ref _pinnedOnTopTasks);
				break;
			case 48:
				archive.ReadSingleValueCustom(ref _worldVersionInfo);
				break;
			case 49:
				archive.ReadSingleValueUnmanagedList(ref _newfeatureTriggered);
				break;
			case 50:
				archive.ReadSingleValueUnmanagedList<(int, int)>(ref _taskFinishedDateList);
				break;
			case 51:
				archive.ReadSingleValueCustom(ref _challengeModeData);
				break;
			case 52:
				archive.ReadSingleValueUnmanaged(ref _exorcismEnabled);
				break;
			case 53:
				archive.ReadSingleValueCustomList(ref _monthNotifies);
				break;
			case 54:
				archive.ReadSingleValueCollectionUnmanagedKeyCustomValue(_gameStatSaved);
				break;
			case 55:
				archive.ReadSingleValueCollectionUnmanagedKeyValue(_triggeredGuidingChapterDictionary);
				break;
			case 56:
				archive.ReadSingleValueCollectionUnmanagedKeyCustomValue(_permanentMonthNotifies);
				break;
			case 57:
				archive.ReadSingleValueCollectionUnmanagedKeyValue(_areaStoryWeathers);
				break;
			default:
				throw new Exception($"Unsupported dataId {domainDataMeta.DataId}");
			}
			RecordLoadedDomainData(domainDataMeta.DataId);
		}
		InitializeInternalDataOfCollections();
		OnLoadedArchiveData();
		DomainManager.Global.CompleteLoading(1);
	}

	public override int GetData(ushort dataId, ulong subId0, uint subId1, RawDataPool dataPool, bool resetModified)
	{
		switch (dataId)
		{
		case 0:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 0);
			}
			return GameData.Serializer.Serializer.Serialize(_worldId, dataPool);
		case 1:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 1);
			}
			return GameData.Serializer.Serializer.Serialize(GetXiangshuProgress(), dataPool);
		case 2:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0);
			}
			return GameData.Serializer.Serializer.Serialize(_xiangshuAvatarTaskStatuses[(uint)subId0], dataPool);
		case 3:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 3);
			}
			return GameData.Serializer.Serializer.Serialize(_xiangshuAvatarTasksInOrder, dataPool);
		case 4:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 4);
			}
			return GameData.Serializer.Serializer.Serialize(_mainStoryLineProgress, dataPool);
		case 5:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 5);
			}
			return GameData.Serializer.Serializer.Serialize(_beatRanChenZi, dataPool);
		case 6:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 6);
			}
			return GameData.Serializer.Serializer.Serialize(_worldFunctionsStatuses, dataPool);
		case 7:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 7);
				_modificationsCustomTexts.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_customTexts, dataPool);
		case 8:
			throw new Exception($"Not allow to get value of dataId: {dataId}");
		case 9:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 9);
				_modificationsInstantNotifications.Reset(_instantNotifications.GetSize());
			}
			return GameData.Serializer.Serializer.SerializeModifications(_instantNotifications, dataPool);
		case 10:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 10);
			}
			return GameData.Serializer.Serializer.Serialize(_onHandingMonthlyEventBlock, dataPool);
		case 11:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 11);
			}
			return GameData.Serializer.Serializer.Serialize(_lastMonthlyNotifications, dataPool);
		case 12:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 12);
			}
			return GameData.Serializer.Serializer.Serialize(_worldPopulationType, dataPool);
		case 13:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 13);
			}
			return GameData.Serializer.Serializer.Serialize(_characterLifespanType, dataPool);
		case 14:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 14);
			}
			return GameData.Serializer.Serializer.Serialize(_combatDifficulty, dataPool);
		case 15:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 15);
			}
			return GameData.Serializer.Serializer.Serialize(_hereticsAmountType, dataPool);
		case 16:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 16);
			}
			return GameData.Serializer.Serializer.Serialize(_bossInvasionSpeedType, dataPool);
		case 17:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 17);
			}
			return GameData.Serializer.Serializer.Serialize(_worldResourceAmountType, dataPool);
		case 18:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 18);
			}
			return GameData.Serializer.Serializer.Serialize(_allowRandomTaiwuHeir, dataPool);
		case 19:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 19);
			}
			return GameData.Serializer.Serializer.Serialize(_restrictOptionsBehaviorType, dataPool);
		case 20:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 20);
			}
			return GameData.Serializer.Serializer.Serialize(_taiwuVillageStateTemplateId, dataPool);
		case 21:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 21);
			}
			return GameData.Serializer.Serializer.Serialize(_taiwuVillageLandFormType, dataPool);
		case 22:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 22);
			}
			return GameData.Serializer.Serializer.Serialize(_hideTaiwuOriginalSurname, dataPool);
		case 23:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 23);
			}
			return GameData.Serializer.Serializer.Serialize(_allowExecute, dataPool);
		case 24:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 24);
			}
			return GameData.Serializer.Serializer.Serialize(_archiveFilesBackupInterval, dataPool);
		case 25:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 25);
			}
			return GameData.Serializer.Serializer.Serialize(_worldStandardPopulation, dataPool);
		case 26:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 26);
			}
			return GameData.Serializer.Serializer.Serialize(_currDate, dataPool);
		case 27:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 27);
			}
			return GameData.Serializer.Serializer.Serialize(_daysInCurrMonth, dataPool);
		case 28:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 28);
			}
			return GameData.Serializer.Serializer.Serialize(_advancingMonthState, dataPool);
		case 29:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 29);
			}
			return GameData.Serializer.Serializer.Serialize(GetCurrTaskList(), dataPool);
		case 30:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 30);
			}
			return GameData.Serializer.Serializer.Serialize(GetSortedTaskList(), dataPool);
		case 31:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 31);
			}
			return GameData.Serializer.Serializer.Serialize(GetWorldStateData(), dataPool);
		case 32:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 32);
			}
			return GameData.Serializer.Serializer.Serialize(_archiveFilesBackupCount, dataPool);
		case 33:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 33);
			}
			return GameData.Serializer.Serializer.Serialize(_sortedMonthlyNotificationSortingGroups, dataPool);
		case 34:
			throw new Exception($"Not allow to get value of dataId: {dataId}");
		case 35:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 35);
			}
			return GameData.Serializer.Serializer.Serialize(_professionUpgrade, dataPool);
		case 36:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 36);
			}
			return GameData.Serializer.Serializer.Serialize(_canResetWorldSettings, dataPool);
		case 37:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 37);
			}
			return GameData.Serializer.Serializer.Serialize(_favorabilityChange, dataPool);
		case 38:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 38);
			}
			return GameData.Serializer.Serializer.Serialize(_enemyPracticeLevel, dataPool);
		case 39:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 39);
			}
			return GameData.Serializer.Serializer.Serialize(_loopingDifficulty, dataPool);
		case 40:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 40);
			}
			return GameData.Serializer.Serializer.Serialize(_breakoutDifficulty, dataPool);
		case 41:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 41);
			}
			return GameData.Serializer.Serializer.Serialize(_readingDifficulty, dataPool);
		case 42:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 42);
			}
			return GameData.Serializer.Serializer.Serialize(_lootYield, dataPool);
		case 43:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 43);
				_modificationsBigEvents.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_bigEvents, dataPool);
		case 44:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 44);
				_modificationsStateWeathers.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_stateWeathers, dataPool);
		case 45:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 45);
			}
			return GameData.Serializer.Serializer.Serialize(_extraTriggeredTasks, dataPool);
		case 46:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 46);
			}
			return GameData.Serializer.Serializer.Serialize(_taskSortingOrder, dataPool);
		case 47:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 47);
			}
			return GameData.Serializer.Serializer.Serialize(_pinnedOnTopTasks, dataPool);
		case 48:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 48);
			}
			return GameData.Serializer.Serializer.Serialize(_worldVersionInfo, dataPool);
		case 49:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 49);
			}
			return GameData.Serializer.Serializer.Serialize(_newfeatureTriggered, dataPool);
		case 50:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 50);
			}
			return GameData.Serializer.Serializer.Serialize(_taskFinishedDateList, dataPool);
		case 51:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 51);
			}
			return GameData.Serializer.Serializer.Serialize(_challengeModeData, dataPool);
		case 52:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 52);
			}
			return GameData.Serializer.Serializer.Serialize(_exorcismEnabled, dataPool);
		case 53:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 53);
			}
			return GameData.Serializer.Serializer.Serialize(_monthNotifies, dataPool);
		case 54:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 54);
				_modificationsGameStatSaved.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_gameStatSaved, dataPool);
		case 55:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 55);
				_modificationsTriggeredGuidingChapterDictionary.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_triggeredGuidingChapterDictionary, dataPool);
		case 56:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 56);
				_modificationsPermanentMonthNotifies.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_permanentMonthNotifies, dataPool);
		case 57:
			if (resetModified)
			{
				BaseGameDataDomain.ResetModified(DataStates, 57);
				_modificationsAreaStoryWeathers.Reset();
			}
			return GameData.Serializer.Serializer.SerializeModifications(_areaStoryWeathers, dataPool);
		default:
			throw new Exception($"Unsupported dataId {dataId}");
		}
	}

	public override void SetData(ushort dataId, ulong subId0, uint subId1, int valueOffset, RawDataPool dataPool, DataContext context)
	{
		switch (dataId)
		{
		case 0:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 1:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 2:
		{
			XiangshuAvatarTaskStatus item = default(XiangshuAvatarTaskStatus);
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref item);
			_xiangshuAvatarTaskStatuses[(uint)subId0] = item;
			SetElement_XiangshuAvatarTaskStatuses((int)subId0, item, context);
			break;
		}
		case 3:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _xiangshuAvatarTasksInOrder);
			SetXiangshuAvatarTasksInOrder(_xiangshuAvatarTasksInOrder, context);
			break;
		case 4:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _mainStoryLineProgress);
			SetMainStoryLineProgress(_mainStoryLineProgress, context);
			break;
		case 5:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _beatRanChenZi);
			SetBeatRanChenZi(_beatRanChenZi, context);
			break;
		case 6:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _worldFunctionsStatuses);
			SetWorldFunctionsStatuses(_worldFunctionsStatuses, context);
			break;
		case 7:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 8:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 9:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 10:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _onHandingMonthlyEventBlock);
			SetOnHandingMonthlyEventBlock(_onHandingMonthlyEventBlock, context);
			break;
		case 11:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 12:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 13:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _characterLifespanType);
			SetCharacterLifespanType(_characterLifespanType, context);
			break;
		case 14:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _combatDifficulty);
			SetCombatDifficulty(_combatDifficulty, context);
			break;
		case 15:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _hereticsAmountType);
			SetHereticsAmountType(_hereticsAmountType, context);
			break;
		case 16:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _bossInvasionSpeedType);
			SetBossInvasionSpeedType(_bossInvasionSpeedType, context);
			break;
		case 17:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _worldResourceAmountType);
			SetWorldResourceAmountType(_worldResourceAmountType, context);
			break;
		case 18:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _allowRandomTaiwuHeir);
			SetAllowRandomTaiwuHeir(_allowRandomTaiwuHeir, context);
			break;
		case 19:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _restrictOptionsBehaviorType);
			SetRestrictOptionsBehaviorType(_restrictOptionsBehaviorType, context);
			break;
		case 20:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _taiwuVillageStateTemplateId);
			SetTaiwuVillageStateTemplateId(_taiwuVillageStateTemplateId, context);
			break;
		case 21:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _taiwuVillageLandFormType);
			SetTaiwuVillageLandFormType(_taiwuVillageLandFormType, context);
			break;
		case 22:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _hideTaiwuOriginalSurname);
			SetHideTaiwuOriginalSurname(_hideTaiwuOriginalSurname, context);
			break;
		case 23:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _allowExecute);
			SetAllowExecute(_allowExecute, context);
			break;
		case 24:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _archiveFilesBackupInterval);
			SetArchiveFilesBackupInterval(_archiveFilesBackupInterval, context);
			break;
		case 25:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 26:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 27:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 28:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 29:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 30:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 31:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 32:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _archiveFilesBackupCount);
			SetArchiveFilesBackupCount(_archiveFilesBackupCount, context);
			break;
		case 33:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _sortedMonthlyNotificationSortingGroups);
			SetSortedMonthlyNotificationSortingGroups(_sortedMonthlyNotificationSortingGroups, context);
			break;
		case 34:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 35:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _professionUpgrade);
			SetProfessionUpgrade(_professionUpgrade, context);
			break;
		case 36:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _canResetWorldSettings);
			SetCanResetWorldSettings(_canResetWorldSettings, context);
			break;
		case 37:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _favorabilityChange);
			SetFavorabilityChange(_favorabilityChange, context);
			break;
		case 38:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _enemyPracticeLevel);
			SetEnemyPracticeLevel(_enemyPracticeLevel, context);
			break;
		case 39:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _loopingDifficulty);
			SetLoopingDifficulty(_loopingDifficulty, context);
			break;
		case 40:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _breakoutDifficulty);
			SetBreakoutDifficulty(_breakoutDifficulty, context);
			break;
		case 41:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _readingDifficulty);
			SetReadingDifficulty(_readingDifficulty, context);
			break;
		case 42:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _lootYield);
			SetLootYield(_lootYield, context);
			break;
		case 43:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 44:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 45:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 46:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 47:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 48:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 49:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _newfeatureTriggered);
			SetNewfeatureTriggered(_newfeatureTriggered, context);
			break;
		case 50:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 51:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 52:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _exorcismEnabled);
			SetExorcismEnabled(_exorcismEnabled, context);
			break;
		case 53:
			GameData.Serializer.Serializer.Deserialize(dataPool, valueOffset, ref _monthNotifies);
			SetMonthNotifies(_monthNotifies, context);
			break;
		case 54:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 55:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 56:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		case 57:
			throw new Exception($"Not allow to set value of dataId {dataId}");
		default:
			throw new Exception($"Unsupported dataId {dataId}");
		}
	}

	public override int CallMethod(Operation operation, RawDataPool argDataPool, RawDataPool returnDataPool, DataContext context)
	{
		int argsOffset = operation.ArgsOffset;
		switch (operation.MethodId)
		{
		case 0:
		{
			int argsCount8 = operation.ArgsCount;
			int num8 = argsCount8;
			if (num8 == 2)
			{
				WorldCreationInfo item12 = default(WorldCreationInfo);
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item12);
				List<int> item13 = null;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item13);
				CreateWorld(context, item12, item13);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 1:
		{
			int argsCount = operation.ArgsCount;
			int num = argsCount;
			if (num == 2)
			{
				WorldCreationInfo item = default(WorldCreationInfo);
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item);
				bool item2 = false;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item2);
				SetWorldCreationInfo(context, item, item2);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 2:
			if (operation.ArgsCount == 0)
			{
				WorldCreationInfo worldCreationInfo = GetWorldCreationInfo();
				return GameData.Serializer.Serializer.Serialize(worldCreationInfo, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 3:
			if (operation.ArgsCount == 0)
			{
				List<Location> juniorXiangshuLocations = GetJuniorXiangshuLocations();
				return GameData.Serializer.Serializer.Serialize(juniorXiangshuLocations, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 4:
		{
			int argsCount4 = operation.ArgsCount;
			int num4 = argsCount4;
			if (num4 == 1)
			{
				int item6 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item6);
				HandleMonthlyEvent(context, item6);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 5:
			if (operation.ArgsCount == 0)
			{
				MonthlyEventCollection monthlyEventCollection = GetMonthlyEventCollection();
				return GameData.Serializer.Serializer.Serialize(monthlyEventCollection, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 6:
			if (operation.ArgsCount == 0)
			{
				RemoveAllInvalidMonthlyEvents(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 7:
			if (operation.ArgsCount == 0)
			{
				ProcessAllMonthlyEventsWithDefaultOption(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 8:
		{
			int argsCount10 = operation.ArgsCount;
			int num10 = argsCount10;
			if (num10 == 1)
			{
				byte item22 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item22);
				SpecifyWorldPopulationType(context, item22);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 9:
		{
			int argsCount6 = operation.ArgsCount;
			int num6 = argsCount6;
			if (num6 == 1)
			{
				int item9 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item9);
				AdvanceDaysInMonth(context, item9);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 10:
			if (operation.ArgsCount == 0)
			{
				AdvanceMonth(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 11:
		{
			int argsCount13 = operation.ArgsCount;
			int num13 = argsCount13;
			if (num13 == 1)
			{
				bool item31 = false;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item31);
				AdvanceMonth_DisplayedMonthlyNotifications(context, item31);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 12:
		{
			int argsCount11 = operation.ArgsCount;
			int num11 = argsCount11;
			if (num11 == 4)
			{
				short item23 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item23);
				short item24 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item24);
				int item25 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item25);
				int item26 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item26);
				bool item27 = GmCmd_AddMonthlyEvent(item23, item24, item25, item26);
				return GameData.Serializer.Serializer.Serialize(item27, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 13:
		{
			int argsCount9 = operation.ArgsCount;
			int num9 = argsCount9;
			if (num9 == 2)
			{
				int item20 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item20);
				int item21 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item21);
				GmCmd_AddSectJieqingNpcExtraLegacyPoints(context, item20, item21);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 14:
			switch (operation.ArgsCount)
			{
			case 1:
			{
				int item16 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item16);
				SetTopTask(context, item16);
				return -1;
			}
			case 2:
			{
				int item14 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item14);
				int item15 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item15);
				SetTopTask(context, item14, item15);
				return -1;
			}
			default:
				throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
			}
		case 15:
		{
			int argsCount5 = operation.ArgsCount;
			int num5 = argsCount5;
			if (num5 == 2)
			{
				int item7 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item7);
				int item8 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item8);
				GmCmd_AddExtraTask(context, item7, item8);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 16:
		{
			int argsCount3 = operation.ArgsCount;
			int num3 = argsCount3;
			if (num3 == 2)
			{
				int item4 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item4);
				int item5 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item5);
				GmCmd_RemoveTriggeredExtraTask(context, item4, item5);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 17:
			if (operation.ArgsCount == 0)
			{
				AdvanceMonthConditionsDisplayData advanceMonthSoftConditions = GetAdvanceMonthSoftConditions(context);
				return GameData.Serializer.Serializer.Serialize(advanceMonthSoftConditions, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 18:
		{
			int argsCount12 = operation.ArgsCount;
			int num12 = argsCount12;
			if (num12 == 2)
			{
				int item29 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item29);
				bool item30 = false;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item30);
				GmCmd_SetWorldFunctionUnlockHint(item29, item30);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 19:
			if (operation.ArgsCount == 0)
			{
				WorldStateData item28 = RequestWorldStateData();
				return GameData.Serializer.Serializer.Serialize(item28, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 20:
			if (operation.ArgsCount == 0)
			{
				GmCmd_AddResetWorldSettingsChance(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 21:
			if (operation.ArgsCount == 0)
			{
				MonthNotifyDisplayData monthNotifyDisplayData = GetMonthNotifyDisplayData();
				return GameData.Serializer.Serializer.Serialize(monthNotifyDisplayData, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 22:
			switch (operation.ArgsCount)
			{
			case 1:
			{
				short item19 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item19);
				TriggeredGuidingChapter(context, item19);
				return -1;
			}
			case 2:
			{
				short item17 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item17);
				EGuidingChapterState item18 = EGuidingChapterState.NewTriggered;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item18);
				TriggeredGuidingChapter(context, item17, item18);
				return -1;
			}
			default:
				throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
			}
		case 23:
		{
			int argsCount7 = operation.ArgsCount;
			int num7 = argsCount7;
			if (num7 == 2)
			{
				short item10 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item10);
				int item11 = 0;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item11);
				RequestSetStat(context, item10, item11);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 24:
			if (operation.ArgsCount == 0)
			{
				ResetStatsAndAchievements(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 25:
			if (operation.ArgsCount == 0)
			{
				MonthNotifyDisplayData newestMonthNotifyDisplayData = GetNewestMonthNotifyDisplayData();
				return GameData.Serializer.Serializer.Serialize(newestMonthNotifyDisplayData, returnDataPool);
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		case 26:
		{
			int argsCount2 = operation.ArgsCount;
			int num2 = argsCount2;
			if (num2 == 1)
			{
				bool item3 = false;
				argsOffset += GameData.Serializer.Serializer.Deserialize(argDataPool, argsOffset, ref item3);
				GmCmd_SetAllGuidingChapter(context, item3);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		}
		case 27:
			if (operation.ArgsCount == 0)
			{
				OnClickDamageHugeSword(context);
				return -1;
			}
			throw new Exception($"Unsupported argsCount of methodId: {operation.MethodId}");
		default:
			throw new Exception($"Unsupported methodId {operation.MethodId}");
		}
	}

	public override void OnMonitorData(ushort dataId, ulong subId0, uint subId1, bool monitoring)
	{
		switch (dataId)
		{
		case 0:
			break;
		case 1:
			break;
		case 2:
			break;
		case 3:
			break;
		case 4:
			break;
		case 5:
			break;
		case 6:
			break;
		case 7:
			_modificationsCustomTexts.ChangeRecording(monitoring);
			break;
		case 8:
			break;
		case 9:
			_modificationsInstantNotifications.ChangeRecording(monitoring, _instantNotifications.GetSize());
			break;
		case 10:
			break;
		case 11:
			break;
		case 12:
			break;
		case 13:
			break;
		case 14:
			break;
		case 15:
			break;
		case 16:
			break;
		case 17:
			break;
		case 18:
			break;
		case 19:
			break;
		case 20:
			break;
		case 21:
			break;
		case 22:
			break;
		case 23:
			break;
		case 24:
			break;
		case 25:
			break;
		case 26:
			break;
		case 27:
			break;
		case 28:
			break;
		case 29:
			break;
		case 30:
			break;
		case 31:
			break;
		case 32:
			break;
		case 33:
			break;
		case 34:
			break;
		case 35:
			break;
		case 36:
			break;
		case 37:
			break;
		case 38:
			break;
		case 39:
			break;
		case 40:
			break;
		case 41:
			break;
		case 42:
			break;
		case 43:
			_modificationsBigEvents.ChangeRecording(monitoring);
			break;
		case 44:
			_modificationsStateWeathers.ChangeRecording(monitoring);
			break;
		case 45:
			break;
		case 46:
			break;
		case 47:
			break;
		case 48:
			break;
		case 49:
			break;
		case 50:
			break;
		case 51:
			break;
		case 52:
			break;
		case 53:
			break;
		case 54:
			_modificationsGameStatSaved.ChangeRecording(monitoring);
			break;
		case 55:
			_modificationsTriggeredGuidingChapterDictionary.ChangeRecording(monitoring);
			break;
		case 56:
			_modificationsPermanentMonthNotifies.ChangeRecording(monitoring);
			break;
		case 57:
			_modificationsAreaStoryWeathers.ChangeRecording(monitoring);
			break;
		default:
			throw new Exception($"Unsupported dataId {dataId}");
		}
	}

	public override int CheckModified(ushort dataId, ulong subId0, uint subId1, RawDataPool dataPool)
	{
		switch (dataId)
		{
		case 0:
			if (!BaseGameDataDomain.IsModified(DataStates, 0))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 0);
			return GameData.Serializer.Serializer.Serialize(_worldId, dataPool);
		case 1:
			if (!BaseGameDataDomain.IsModified(DataStates, 1))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 1);
			return GameData.Serializer.Serializer.Serialize(GetXiangshuProgress(), dataPool);
		case 2:
			if (!BaseGameDataDomain.IsModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0);
			return GameData.Serializer.Serializer.Serialize(_xiangshuAvatarTaskStatuses[(uint)subId0], dataPool);
		case 3:
			if (!BaseGameDataDomain.IsModified(DataStates, 3))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 3);
			return GameData.Serializer.Serializer.Serialize(_xiangshuAvatarTasksInOrder, dataPool);
		case 4:
			if (!BaseGameDataDomain.IsModified(DataStates, 4))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 4);
			return GameData.Serializer.Serializer.Serialize(_mainStoryLineProgress, dataPool);
		case 5:
			if (!BaseGameDataDomain.IsModified(DataStates, 5))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 5);
			return GameData.Serializer.Serializer.Serialize(_beatRanChenZi, dataPool);
		case 6:
			if (!BaseGameDataDomain.IsModified(DataStates, 6))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 6);
			return GameData.Serializer.Serializer.Serialize(_worldFunctionsStatuses, dataPool);
		case 7:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 7))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 7);
			int result8 = GameData.Serializer.Serializer.SerializeModifications(_customTexts, dataPool, _modificationsCustomTexts);
			_modificationsCustomTexts.Reset();
			return result8;
		}
		case 8:
			throw new Exception($"Not allow to check modification of dataId {dataId}");
		case 9:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 9))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 9);
			int result5 = GameData.Serializer.Serializer.SerializeModifications(_instantNotifications, dataPool, _modificationsInstantNotifications);
			_modificationsInstantNotifications.Reset(_instantNotifications.GetSize());
			return result5;
		}
		case 10:
			if (!BaseGameDataDomain.IsModified(DataStates, 10))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 10);
			return GameData.Serializer.Serializer.Serialize(_onHandingMonthlyEventBlock, dataPool);
		case 11:
			if (!BaseGameDataDomain.IsModified(DataStates, 11))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 11);
			return GameData.Serializer.Serializer.Serialize(_lastMonthlyNotifications, dataPool);
		case 12:
			if (!BaseGameDataDomain.IsModified(DataStates, 12))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 12);
			return GameData.Serializer.Serializer.Serialize(_worldPopulationType, dataPool);
		case 13:
			if (!BaseGameDataDomain.IsModified(DataStates, 13))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 13);
			return GameData.Serializer.Serializer.Serialize(_characterLifespanType, dataPool);
		case 14:
			if (!BaseGameDataDomain.IsModified(DataStates, 14))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 14);
			return GameData.Serializer.Serializer.Serialize(_combatDifficulty, dataPool);
		case 15:
			if (!BaseGameDataDomain.IsModified(DataStates, 15))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 15);
			return GameData.Serializer.Serializer.Serialize(_hereticsAmountType, dataPool);
		case 16:
			if (!BaseGameDataDomain.IsModified(DataStates, 16))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 16);
			return GameData.Serializer.Serializer.Serialize(_bossInvasionSpeedType, dataPool);
		case 17:
			if (!BaseGameDataDomain.IsModified(DataStates, 17))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 17);
			return GameData.Serializer.Serializer.Serialize(_worldResourceAmountType, dataPool);
		case 18:
			if (!BaseGameDataDomain.IsModified(DataStates, 18))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 18);
			return GameData.Serializer.Serializer.Serialize(_allowRandomTaiwuHeir, dataPool);
		case 19:
			if (!BaseGameDataDomain.IsModified(DataStates, 19))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 19);
			return GameData.Serializer.Serializer.Serialize(_restrictOptionsBehaviorType, dataPool);
		case 20:
			if (!BaseGameDataDomain.IsModified(DataStates, 20))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 20);
			return GameData.Serializer.Serializer.Serialize(_taiwuVillageStateTemplateId, dataPool);
		case 21:
			if (!BaseGameDataDomain.IsModified(DataStates, 21))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 21);
			return GameData.Serializer.Serializer.Serialize(_taiwuVillageLandFormType, dataPool);
		case 22:
			if (!BaseGameDataDomain.IsModified(DataStates, 22))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 22);
			return GameData.Serializer.Serializer.Serialize(_hideTaiwuOriginalSurname, dataPool);
		case 23:
			if (!BaseGameDataDomain.IsModified(DataStates, 23))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 23);
			return GameData.Serializer.Serializer.Serialize(_allowExecute, dataPool);
		case 24:
			if (!BaseGameDataDomain.IsModified(DataStates, 24))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 24);
			return GameData.Serializer.Serializer.Serialize(_archiveFilesBackupInterval, dataPool);
		case 25:
			if (!BaseGameDataDomain.IsModified(DataStates, 25))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 25);
			return GameData.Serializer.Serializer.Serialize(_worldStandardPopulation, dataPool);
		case 26:
			if (!BaseGameDataDomain.IsModified(DataStates, 26))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 26);
			return GameData.Serializer.Serializer.Serialize(_currDate, dataPool);
		case 27:
			if (!BaseGameDataDomain.IsModified(DataStates, 27))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 27);
			return GameData.Serializer.Serializer.Serialize(_daysInCurrMonth, dataPool);
		case 28:
			if (!BaseGameDataDomain.IsModified(DataStates, 28))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 28);
			return GameData.Serializer.Serializer.Serialize(_advancingMonthState, dataPool);
		case 29:
			if (!BaseGameDataDomain.IsModified(DataStates, 29))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 29);
			return GameData.Serializer.Serializer.Serialize(GetCurrTaskList(), dataPool);
		case 30:
			if (!BaseGameDataDomain.IsModified(DataStates, 30))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 30);
			return GameData.Serializer.Serializer.Serialize(GetSortedTaskList(), dataPool);
		case 31:
			if (!BaseGameDataDomain.IsModified(DataStates, 31))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 31);
			return GameData.Serializer.Serializer.Serialize(GetWorldStateData(), dataPool);
		case 32:
			if (!BaseGameDataDomain.IsModified(DataStates, 32))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 32);
			return GameData.Serializer.Serializer.Serialize(_archiveFilesBackupCount, dataPool);
		case 33:
			if (!BaseGameDataDomain.IsModified(DataStates, 33))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 33);
			return GameData.Serializer.Serializer.Serialize(_sortedMonthlyNotificationSortingGroups, dataPool);
		case 34:
			throw new Exception($"Not allow to check modification of dataId {dataId}");
		case 35:
			if (!BaseGameDataDomain.IsModified(DataStates, 35))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 35);
			return GameData.Serializer.Serializer.Serialize(_professionUpgrade, dataPool);
		case 36:
			if (!BaseGameDataDomain.IsModified(DataStates, 36))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 36);
			return GameData.Serializer.Serializer.Serialize(_canResetWorldSettings, dataPool);
		case 37:
			if (!BaseGameDataDomain.IsModified(DataStates, 37))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 37);
			return GameData.Serializer.Serializer.Serialize(_favorabilityChange, dataPool);
		case 38:
			if (!BaseGameDataDomain.IsModified(DataStates, 38))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 38);
			return GameData.Serializer.Serializer.Serialize(_enemyPracticeLevel, dataPool);
		case 39:
			if (!BaseGameDataDomain.IsModified(DataStates, 39))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 39);
			return GameData.Serializer.Serializer.Serialize(_loopingDifficulty, dataPool);
		case 40:
			if (!BaseGameDataDomain.IsModified(DataStates, 40))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 40);
			return GameData.Serializer.Serializer.Serialize(_breakoutDifficulty, dataPool);
		case 41:
			if (!BaseGameDataDomain.IsModified(DataStates, 41))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 41);
			return GameData.Serializer.Serializer.Serialize(_readingDifficulty, dataPool);
		case 42:
			if (!BaseGameDataDomain.IsModified(DataStates, 42))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 42);
			return GameData.Serializer.Serializer.Serialize(_lootYield, dataPool);
		case 43:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 43))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 43);
			int result7 = GameData.Serializer.Serializer.SerializeModifications(_bigEvents, dataPool, _modificationsBigEvents);
			_modificationsBigEvents.Reset();
			return result7;
		}
		case 44:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 44))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 44);
			int result6 = GameData.Serializer.Serializer.SerializeModifications(_stateWeathers, dataPool, _modificationsStateWeathers);
			_modificationsStateWeathers.Reset();
			return result6;
		}
		case 45:
			if (!BaseGameDataDomain.IsModified(DataStates, 45))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 45);
			return GameData.Serializer.Serializer.Serialize(_extraTriggeredTasks, dataPool);
		case 46:
			if (!BaseGameDataDomain.IsModified(DataStates, 46))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 46);
			return GameData.Serializer.Serializer.Serialize(_taskSortingOrder, dataPool);
		case 47:
			if (!BaseGameDataDomain.IsModified(DataStates, 47))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 47);
			return GameData.Serializer.Serializer.Serialize(_pinnedOnTopTasks, dataPool);
		case 48:
			if (!BaseGameDataDomain.IsModified(DataStates, 48))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 48);
			return GameData.Serializer.Serializer.Serialize(_worldVersionInfo, dataPool);
		case 49:
			if (!BaseGameDataDomain.IsModified(DataStates, 49))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 49);
			return GameData.Serializer.Serializer.Serialize(_newfeatureTriggered, dataPool);
		case 50:
			if (!BaseGameDataDomain.IsModified(DataStates, 50))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 50);
			return GameData.Serializer.Serializer.Serialize(_taskFinishedDateList, dataPool);
		case 51:
			if (!BaseGameDataDomain.IsModified(DataStates, 51))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 51);
			return GameData.Serializer.Serializer.Serialize(_challengeModeData, dataPool);
		case 52:
			if (!BaseGameDataDomain.IsModified(DataStates, 52))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 52);
			return GameData.Serializer.Serializer.Serialize(_exorcismEnabled, dataPool);
		case 53:
			if (!BaseGameDataDomain.IsModified(DataStates, 53))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 53);
			return GameData.Serializer.Serializer.Serialize(_monthNotifies, dataPool);
		case 54:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 54))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 54);
			int result4 = GameData.Serializer.Serializer.SerializeModifications(_gameStatSaved, dataPool, _modificationsGameStatSaved);
			_modificationsGameStatSaved.Reset();
			return result4;
		}
		case 55:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 55))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 55);
			int result3 = GameData.Serializer.Serializer.SerializeModifications(_triggeredGuidingChapterDictionary, dataPool, _modificationsTriggeredGuidingChapterDictionary);
			_modificationsTriggeredGuidingChapterDictionary.Reset();
			return result3;
		}
		case 56:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 56))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 56);
			int result2 = GameData.Serializer.Serializer.SerializeModifications(_permanentMonthNotifies, dataPool, _modificationsPermanentMonthNotifies);
			_modificationsPermanentMonthNotifies.Reset();
			return result2;
		}
		case 57:
		{
			if (!BaseGameDataDomain.IsModified(DataStates, 57))
			{
				return -1;
			}
			BaseGameDataDomain.ResetModified(DataStates, 57);
			int result = GameData.Serializer.Serializer.SerializeModifications(_areaStoryWeathers, dataPool, _modificationsAreaStoryWeathers);
			_modificationsAreaStoryWeathers.Reset();
			return result;
		}
		default:
			throw new Exception($"Unsupported dataId {dataId}");
		}
	}

	public override void ResetModifiedWrapper(ushort dataId, ulong subId0, uint subId1)
	{
		switch (dataId)
		{
		case 0:
			if (BaseGameDataDomain.IsModified(DataStates, 0))
			{
				BaseGameDataDomain.ResetModified(DataStates, 0);
			}
			break;
		case 1:
			if (BaseGameDataDomain.IsModified(DataStates, 1))
			{
				BaseGameDataDomain.ResetModified(DataStates, 1);
			}
			break;
		case 2:
			if (BaseGameDataDomain.IsModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0))
			{
				BaseGameDataDomain.ResetModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0);
			}
			break;
		case 3:
			if (BaseGameDataDomain.IsModified(DataStates, 3))
			{
				BaseGameDataDomain.ResetModified(DataStates, 3);
			}
			break;
		case 4:
			if (BaseGameDataDomain.IsModified(DataStates, 4))
			{
				BaseGameDataDomain.ResetModified(DataStates, 4);
			}
			break;
		case 5:
			if (BaseGameDataDomain.IsModified(DataStates, 5))
			{
				BaseGameDataDomain.ResetModified(DataStates, 5);
			}
			break;
		case 6:
			if (BaseGameDataDomain.IsModified(DataStates, 6))
			{
				BaseGameDataDomain.ResetModified(DataStates, 6);
			}
			break;
		case 7:
			if (BaseGameDataDomain.IsModified(DataStates, 7))
			{
				BaseGameDataDomain.ResetModified(DataStates, 7);
				_modificationsCustomTexts.Reset();
			}
			break;
		case 8:
			throw new Exception($"Not allow to reset modification state of dataId {dataId}");
		case 9:
			if (BaseGameDataDomain.IsModified(DataStates, 9))
			{
				BaseGameDataDomain.ResetModified(DataStates, 9);
			}
			break;
		case 10:
			if (BaseGameDataDomain.IsModified(DataStates, 10))
			{
				BaseGameDataDomain.ResetModified(DataStates, 10);
			}
			break;
		case 11:
			if (BaseGameDataDomain.IsModified(DataStates, 11))
			{
				BaseGameDataDomain.ResetModified(DataStates, 11);
			}
			break;
		case 12:
			if (BaseGameDataDomain.IsModified(DataStates, 12))
			{
				BaseGameDataDomain.ResetModified(DataStates, 12);
			}
			break;
		case 13:
			if (BaseGameDataDomain.IsModified(DataStates, 13))
			{
				BaseGameDataDomain.ResetModified(DataStates, 13);
			}
			break;
		case 14:
			if (BaseGameDataDomain.IsModified(DataStates, 14))
			{
				BaseGameDataDomain.ResetModified(DataStates, 14);
			}
			break;
		case 15:
			if (BaseGameDataDomain.IsModified(DataStates, 15))
			{
				BaseGameDataDomain.ResetModified(DataStates, 15);
			}
			break;
		case 16:
			if (BaseGameDataDomain.IsModified(DataStates, 16))
			{
				BaseGameDataDomain.ResetModified(DataStates, 16);
			}
			break;
		case 17:
			if (BaseGameDataDomain.IsModified(DataStates, 17))
			{
				BaseGameDataDomain.ResetModified(DataStates, 17);
			}
			break;
		case 18:
			if (BaseGameDataDomain.IsModified(DataStates, 18))
			{
				BaseGameDataDomain.ResetModified(DataStates, 18);
			}
			break;
		case 19:
			if (BaseGameDataDomain.IsModified(DataStates, 19))
			{
				BaseGameDataDomain.ResetModified(DataStates, 19);
			}
			break;
		case 20:
			if (BaseGameDataDomain.IsModified(DataStates, 20))
			{
				BaseGameDataDomain.ResetModified(DataStates, 20);
			}
			break;
		case 21:
			if (BaseGameDataDomain.IsModified(DataStates, 21))
			{
				BaseGameDataDomain.ResetModified(DataStates, 21);
			}
			break;
		case 22:
			if (BaseGameDataDomain.IsModified(DataStates, 22))
			{
				BaseGameDataDomain.ResetModified(DataStates, 22);
			}
			break;
		case 23:
			if (BaseGameDataDomain.IsModified(DataStates, 23))
			{
				BaseGameDataDomain.ResetModified(DataStates, 23);
			}
			break;
		case 24:
			if (BaseGameDataDomain.IsModified(DataStates, 24))
			{
				BaseGameDataDomain.ResetModified(DataStates, 24);
			}
			break;
		case 25:
			if (BaseGameDataDomain.IsModified(DataStates, 25))
			{
				BaseGameDataDomain.ResetModified(DataStates, 25);
			}
			break;
		case 26:
			if (BaseGameDataDomain.IsModified(DataStates, 26))
			{
				BaseGameDataDomain.ResetModified(DataStates, 26);
			}
			break;
		case 27:
			if (BaseGameDataDomain.IsModified(DataStates, 27))
			{
				BaseGameDataDomain.ResetModified(DataStates, 27);
			}
			break;
		case 28:
			if (BaseGameDataDomain.IsModified(DataStates, 28))
			{
				BaseGameDataDomain.ResetModified(DataStates, 28);
			}
			break;
		case 29:
			if (BaseGameDataDomain.IsModified(DataStates, 29))
			{
				BaseGameDataDomain.ResetModified(DataStates, 29);
			}
			break;
		case 30:
			if (BaseGameDataDomain.IsModified(DataStates, 30))
			{
				BaseGameDataDomain.ResetModified(DataStates, 30);
			}
			break;
		case 31:
			if (BaseGameDataDomain.IsModified(DataStates, 31))
			{
				BaseGameDataDomain.ResetModified(DataStates, 31);
			}
			break;
		case 32:
			if (BaseGameDataDomain.IsModified(DataStates, 32))
			{
				BaseGameDataDomain.ResetModified(DataStates, 32);
			}
			break;
		case 33:
			if (BaseGameDataDomain.IsModified(DataStates, 33))
			{
				BaseGameDataDomain.ResetModified(DataStates, 33);
			}
			break;
		case 34:
			throw new Exception($"Not allow to reset modification state of dataId {dataId}");
		case 35:
			if (BaseGameDataDomain.IsModified(DataStates, 35))
			{
				BaseGameDataDomain.ResetModified(DataStates, 35);
			}
			break;
		case 36:
			if (BaseGameDataDomain.IsModified(DataStates, 36))
			{
				BaseGameDataDomain.ResetModified(DataStates, 36);
			}
			break;
		case 37:
			if (BaseGameDataDomain.IsModified(DataStates, 37))
			{
				BaseGameDataDomain.ResetModified(DataStates, 37);
			}
			break;
		case 38:
			if (BaseGameDataDomain.IsModified(DataStates, 38))
			{
				BaseGameDataDomain.ResetModified(DataStates, 38);
			}
			break;
		case 39:
			if (BaseGameDataDomain.IsModified(DataStates, 39))
			{
				BaseGameDataDomain.ResetModified(DataStates, 39);
			}
			break;
		case 40:
			if (BaseGameDataDomain.IsModified(DataStates, 40))
			{
				BaseGameDataDomain.ResetModified(DataStates, 40);
			}
			break;
		case 41:
			if (BaseGameDataDomain.IsModified(DataStates, 41))
			{
				BaseGameDataDomain.ResetModified(DataStates, 41);
			}
			break;
		case 42:
			if (BaseGameDataDomain.IsModified(DataStates, 42))
			{
				BaseGameDataDomain.ResetModified(DataStates, 42);
			}
			break;
		case 43:
			if (BaseGameDataDomain.IsModified(DataStates, 43))
			{
				BaseGameDataDomain.ResetModified(DataStates, 43);
				_modificationsBigEvents.Reset();
			}
			break;
		case 44:
			if (BaseGameDataDomain.IsModified(DataStates, 44))
			{
				BaseGameDataDomain.ResetModified(DataStates, 44);
				_modificationsStateWeathers.Reset();
			}
			break;
		case 45:
			if (BaseGameDataDomain.IsModified(DataStates, 45))
			{
				BaseGameDataDomain.ResetModified(DataStates, 45);
			}
			break;
		case 46:
			if (BaseGameDataDomain.IsModified(DataStates, 46))
			{
				BaseGameDataDomain.ResetModified(DataStates, 46);
			}
			break;
		case 47:
			if (BaseGameDataDomain.IsModified(DataStates, 47))
			{
				BaseGameDataDomain.ResetModified(DataStates, 47);
			}
			break;
		case 48:
			if (BaseGameDataDomain.IsModified(DataStates, 48))
			{
				BaseGameDataDomain.ResetModified(DataStates, 48);
			}
			break;
		case 49:
			if (BaseGameDataDomain.IsModified(DataStates, 49))
			{
				BaseGameDataDomain.ResetModified(DataStates, 49);
			}
			break;
		case 50:
			if (BaseGameDataDomain.IsModified(DataStates, 50))
			{
				BaseGameDataDomain.ResetModified(DataStates, 50);
			}
			break;
		case 51:
			if (BaseGameDataDomain.IsModified(DataStates, 51))
			{
				BaseGameDataDomain.ResetModified(DataStates, 51);
			}
			break;
		case 52:
			if (BaseGameDataDomain.IsModified(DataStates, 52))
			{
				BaseGameDataDomain.ResetModified(DataStates, 52);
			}
			break;
		case 53:
			if (BaseGameDataDomain.IsModified(DataStates, 53))
			{
				BaseGameDataDomain.ResetModified(DataStates, 53);
			}
			break;
		case 54:
			if (BaseGameDataDomain.IsModified(DataStates, 54))
			{
				BaseGameDataDomain.ResetModified(DataStates, 54);
				_modificationsGameStatSaved.Reset();
			}
			break;
		case 55:
			if (BaseGameDataDomain.IsModified(DataStates, 55))
			{
				BaseGameDataDomain.ResetModified(DataStates, 55);
				_modificationsTriggeredGuidingChapterDictionary.Reset();
			}
			break;
		case 56:
			if (BaseGameDataDomain.IsModified(DataStates, 56))
			{
				BaseGameDataDomain.ResetModified(DataStates, 56);
				_modificationsPermanentMonthNotifies.Reset();
			}
			break;
		case 57:
			if (BaseGameDataDomain.IsModified(DataStates, 57))
			{
				BaseGameDataDomain.ResetModified(DataStates, 57);
				_modificationsAreaStoryWeathers.Reset();
			}
			break;
		default:
			throw new Exception($"Unsupported dataId {dataId}");
		}
	}

	public override bool IsModifiedWrapper(ushort dataId, ulong subId0, uint subId1)
	{
		return dataId switch
		{
			0 => BaseGameDataDomain.IsModified(DataStates, 0), 
			1 => BaseGameDataDomain.IsModified(DataStates, 1), 
			2 => BaseGameDataDomain.IsModified(_dataStatesXiangshuAvatarTaskStatuses, (int)subId0), 
			3 => BaseGameDataDomain.IsModified(DataStates, 3), 
			4 => BaseGameDataDomain.IsModified(DataStates, 4), 
			5 => BaseGameDataDomain.IsModified(DataStates, 5), 
			6 => BaseGameDataDomain.IsModified(DataStates, 6), 
			7 => BaseGameDataDomain.IsModified(DataStates, 7), 
			8 => throw new Exception($"Not allow to verify modification state of dataId {dataId}"), 
			9 => BaseGameDataDomain.IsModified(DataStates, 9), 
			10 => BaseGameDataDomain.IsModified(DataStates, 10), 
			11 => BaseGameDataDomain.IsModified(DataStates, 11), 
			12 => BaseGameDataDomain.IsModified(DataStates, 12), 
			13 => BaseGameDataDomain.IsModified(DataStates, 13), 
			14 => BaseGameDataDomain.IsModified(DataStates, 14), 
			15 => BaseGameDataDomain.IsModified(DataStates, 15), 
			16 => BaseGameDataDomain.IsModified(DataStates, 16), 
			17 => BaseGameDataDomain.IsModified(DataStates, 17), 
			18 => BaseGameDataDomain.IsModified(DataStates, 18), 
			19 => BaseGameDataDomain.IsModified(DataStates, 19), 
			20 => BaseGameDataDomain.IsModified(DataStates, 20), 
			21 => BaseGameDataDomain.IsModified(DataStates, 21), 
			22 => BaseGameDataDomain.IsModified(DataStates, 22), 
			23 => BaseGameDataDomain.IsModified(DataStates, 23), 
			24 => BaseGameDataDomain.IsModified(DataStates, 24), 
			25 => BaseGameDataDomain.IsModified(DataStates, 25), 
			26 => BaseGameDataDomain.IsModified(DataStates, 26), 
			27 => BaseGameDataDomain.IsModified(DataStates, 27), 
			28 => BaseGameDataDomain.IsModified(DataStates, 28), 
			29 => BaseGameDataDomain.IsModified(DataStates, 29), 
			30 => BaseGameDataDomain.IsModified(DataStates, 30), 
			31 => BaseGameDataDomain.IsModified(DataStates, 31), 
			32 => BaseGameDataDomain.IsModified(DataStates, 32), 
			33 => BaseGameDataDomain.IsModified(DataStates, 33), 
			34 => throw new Exception($"Not allow to verify modification state of dataId {dataId}"), 
			35 => BaseGameDataDomain.IsModified(DataStates, 35), 
			36 => BaseGameDataDomain.IsModified(DataStates, 36), 
			37 => BaseGameDataDomain.IsModified(DataStates, 37), 
			38 => BaseGameDataDomain.IsModified(DataStates, 38), 
			39 => BaseGameDataDomain.IsModified(DataStates, 39), 
			40 => BaseGameDataDomain.IsModified(DataStates, 40), 
			41 => BaseGameDataDomain.IsModified(DataStates, 41), 
			42 => BaseGameDataDomain.IsModified(DataStates, 42), 
			43 => BaseGameDataDomain.IsModified(DataStates, 43), 
			44 => BaseGameDataDomain.IsModified(DataStates, 44), 
			45 => BaseGameDataDomain.IsModified(DataStates, 45), 
			46 => BaseGameDataDomain.IsModified(DataStates, 46), 
			47 => BaseGameDataDomain.IsModified(DataStates, 47), 
			48 => BaseGameDataDomain.IsModified(DataStates, 48), 
			49 => BaseGameDataDomain.IsModified(DataStates, 49), 
			50 => BaseGameDataDomain.IsModified(DataStates, 50), 
			51 => BaseGameDataDomain.IsModified(DataStates, 51), 
			52 => BaseGameDataDomain.IsModified(DataStates, 52), 
			53 => BaseGameDataDomain.IsModified(DataStates, 53), 
			54 => BaseGameDataDomain.IsModified(DataStates, 54), 
			55 => BaseGameDataDomain.IsModified(DataStates, 55), 
			56 => BaseGameDataDomain.IsModified(DataStates, 56), 
			57 => BaseGameDataDomain.IsModified(DataStates, 57), 
			_ => throw new Exception($"Unsupported dataId {dataId}"), 
		};
	}

	public override void InvalidateCache(BaseGameDataObject sourceObject, DataInfluence influence, DataContext context, bool unconditionallyInfluenceAll)
	{
		switch (influence.TargetIndicator.DataId)
		{
		case 1:
			BaseGameDataDomain.InvalidateSelfAndInfluencedCache(1, DataStates, CacheInfluences, context);
			break;
		case 29:
			BaseGameDataDomain.InvalidateSelfAndInfluencedCache(29, DataStates, CacheInfluences, context);
			break;
		case 30:
			BaseGameDataDomain.InvalidateSelfAndInfluencedCache(30, DataStates, CacheInfluences, context);
			break;
		case 31:
			BaseGameDataDomain.InvalidateSelfAndInfluencedCache(31, DataStates, CacheInfluences, context);
			break;
		default:
			throw new Exception($"Unsupported dataId {influence.TargetIndicator.DataId}");
		case 0:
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
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 32:
		case 33:
		case 34:
		case 35:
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
		case 47:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
			throw new Exception($"Cannot invalidate cache state of non-cache data {influence.TargetIndicator.DataId}");
		}
	}

	private void InitializeInternalDataOfCollections()
	{
	}
}
