using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleController : SingletonMonoBehaviour<BattleController>, ISingletonNotAutoCreate, ISingletonMonoHost
{
    public const int INITIAL_OBJECT_CAPACITY = 1024;
    public const int INITIAL_BUFF_PRELOAD_CNT = 100;
    public static GameModeMeta s_cachedModeMeta;
    public static uint s_fixedFrameCnt;
    public static FP s_fixedPlayTime;
    public static FP s_fixedPlayTimeIgnored;
    public static float s_fixedPlayTimeFloat;
    public static IBattleRandom s_randomImp;
    public static IBattleRandom s_randomTrivial;
    public static uint s_battleUidCounter;
    public static FP s_deltaPlayTimeFP;
    public static int s_buildCountInOneFrame;
    public static ListPool<Entity> s_entityListPool;
    public static ListPool<Projectile> s_projectileListPool;
    public static ListPool<Tile> s_tileListPool;
    public static ListPool<GridPosition> s_gridListPool;
    public ListDict<uint, List<ObjectPtr<Buff>>> m_delayToRecycleBuffContainer;
    public Map _map;
    public Scheduler _scheduler;
    public BattleFactory _factory;
    public GridRangeDrawer _gridRangeDrawer;
    public Transform _dragPlane;
    public Transform[] _predefinedLocations;
    public List<IBattleModule> m_modules;
    public EventPool<BattleEvent> m_eventPool;
    public List<GlobalBuff> m_globalBuffs;
    public GlobalEnvSystemController m_globalEnvSystemController;
    public ObjectManager m_objectManger;
    public BattleBGMManager m_bgmManager;
    public Context m_context;
    public Torappu.ObjectPool.ObjectPool<Buff> m_buffPool;
    public Torappu.ObjectPool.ObjectPool<Deck.Card.DeckBuffWrapper> m_deckBuffPool;
    public Torappu.ObjectPool.ObjectPool<CachePointData> m_cachePointPool;
    public HashSet<PlayerSide> m_inactivePlayers;
    public List<PlayerSide> m_sortedActivePlayers;
    public ListDict<PlayerSide, Deck> m_deckDict;
    public List<IPhysicObject> m_physicObjects;
    public BattleLogger m_logger;
    public ReplayController m_replayController;
    public BattleAttackRangeController m_attackRangeController;
    public LevelData.PredefinedData m_predefines;
    public Torappu.Battle.Runes.RuneManager m_runeManager;
    public SpineShaderManager m_spineShaderManager;
    public BattleCostManager m_costManager;
    public PlayerOperationQueue m_playerOpQueue;
    public bool m_additionalFrame;
    public FixedEventHandler<IPtrObject> m_fixedEventHandler;
    public System.Action m_pendingGameReadyCallbacks;
    public CoroutineSimulator m_coroutineSimulator;
    public HashCodeBuilder m_hashCodeBuilder;
    public System.Text.StringBuilder m_snapshotBuilder;
    public System.Text.StringBuilder m_playerOperationBuilder;
    public BattleTweenMgr m_battleTweenMgr;
    public LevelData m_levelData;
    public MapData m_mapData;
    public List<BattlePlayerData> m_playerDataList;
    public Torappu.Battle.GameMode.IGameMode m_gameMode;
    public OperaController m_operaController;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_operaHoldEffect;
    public System.Action m_tick;
    public Torappu.Battle.Dialog.DialogController m_dialogController;
    public BattleSpineOutlineManager m_spineOutlineManager;
    public SkinHookerDataController m_skinHookerDataController;
    public Torappu.Battle.TPhysic2D.TPhysicManager m_physicManager;
    public Torappu.Battle.LevelScript.LevelScriptManager m_levelScriptManager;
    public Torappu.Battle.LevelScript.ActionExecutorManager m_actionExecutorManager;
    public Torappu.Battle.LevelScript.LevelScriptEventManager m_levelScriptEventManager;
    public int m_slowMotionReason;
    public System.Action m_onGameDoFinish;
    public bool m_haveGameLoaded;
    public BattlePluginExternalHost m_externalPluginHost;
    public bool m_buildableHighLightUpdaterDirty;
    public Dictionary<string, Torappu.Battle.Effects.CameraEffect> m_cameraEffects;
    public State m_state;
    public GameResult m_result;
    public SpeedLevel m_speedLevel;
    public bool m_speedLevelSlowFlag;
    public bool m_alwaysWinWhenFinish;
    public BattleGlobalBlackboard m_globalBlackboard;
    public EnableStateWithKey<Consts.BattlePauseKey> m_pauseState;
    public float m_originTimeScale;
    public float m_realPlayTime;
    public FP m_timeDeltaNoEnemy;
    public Queue<Torappu.ObjectPool.PoolManager.ObjectConfig> m_paddingPools;
    public Func<object[], bool> m_unloadCb;
    public bool m_isAutoReplayOn;
    public float m_enemyBossCountDown;
    public float m_enemyBossConntDownTurnRedFloor;
    public float m_enemyBossConntDownTurnRedFloorVal;
    public bool m_isSingleSelectCardMode;
    public bool m_isSelectCardMode;
    public SingletonHost m_singletonHost;
    public static TargetingCollectionPool<HashSet<GridPosition>> s_searchGridSetPool;
    public static TargetingCollectionPool<HashSet<uint>> s_selectedUidSetPool;
    public static TargetingCollectionPool<List<Collider2D>> s_colliderListPool;
    public static TargetingCollectionPool<PriorityQueue<FilterUtil.WeightedTarget<Entity>>> s_entityWeightQueuePool;
    public static TargetingCollectionPool<PriorityQueue<FilterUtil.WeightedTarget<Tile>>> s_tileWeightQueuePool;

    public static bool isDeterministic { get; set; }
    public bool isOnline
    {
        [Rva(0x67a1e0)] get {
            return gameMode != null && gameMode.isOnline;
        }
    }
    public bool isMultiActivePlayers
    {
        [Rva(0x67a140)] get { throw new NoImpl(0x67a140); }
    }
    public PlayerSide playerSide { get; set; }
    public PlayerSide playerSideNext
    {
        [Rva(0x67b020)] get { throw new NoImpl(0x67b020); }
    }
    public List<PlayerSide> sortedActivePlayers
    {
        [Rva(0x67bbb0)] get { return m_sortedActivePlayers; }
    }
    public HashSet<PlayerSide> inactivePlayers
    {
        [Rva(0x679680)] get { return m_inactivePlayers; }
    }
    public MapLayer playerLayer
    {
        [Rva(0x67afa0)] get { throw new NoImpl(0x67afa0); }
    }
    public MapLayer currentLayer
    {
        [Rva(0x678850)] get { return m_gameMode.isMultiLayerMap?CameraController.instance.currentLayer:MapLayer.DEFAULT; }
    }
    public bool isLegionMode
    {
        [Rva(0x67a0a0)] get { return (int)gameMode.gameModeType==4; }
    }
    public bool isSandBox
    {
        [Rva(0x67a5e0)] get { return (int)gameMode.gameModeType==7; }
    }
    public bool isFunLivePlayMode
    {
        [Rva(0x679f60)] get { throw new NoImpl(0x679f60); }
    }
    public bool isStrifeMode
    {
        [Rva(0x67a8c0)] get { throw new NoImpl(0x67a8c0); }
    }
    public bool isRacingMode
    {
        [Rva(0x67a540)] get { throw new NoImpl(0x67a540); }
    }
    public bool isDouququMode
    {
        [Rva(0x679d00)] get { throw new NoImpl(0x679d00); }
    }
    public bool isEnemyDuel
    {
        [Rva(0x679da0)] get { throw new NoImpl(0x679da0); }
    }
    public bool isArkDexMode
    {
        [Rva(0x679810)] get { throw new NoImpl(0x679810); }
    }
    public bool isCooperateMode
    {
        [Rva(0x6799d0)] get { return (int)gameMode.gameModeType==13; }
    }
    public bool isFootballCupMode
    {
        [Rva(0x679ec0)] get { throw new NoImpl(0x679ec0); }
    }
    public bool isAutoChessMode
    {
        [Rva(0x6798b0)] get { return (int)gameMode.gameModeType==15; }
    }
    public bool isPvpOrSeperateMode
    {
        [Rva(0x67a4d0)] get { return false; }
    }
    public bool isGameCityMode
    {
        [Rva(0x67a000)] get { throw new NoImpl(0x67a000); }
    }
    public bool isSandboxV3
    {
        [Rva(0x67a720)] get { throw new NoImpl(0x67a720); }
    }
    public bool isSandboxV3Build
    {
        [Rva(0x67a680)] get { throw new NoImpl(0x67a680); }
    }
    public static uint fixedFrameCnt
    {
        [Rva(0x6791a0)] get { return s_fixedFrameCnt; }
    }
    public static FP fixedPlayTime
    {
        [Rva(0x679230)] get { if (!isDeterministic && Torappu.Config.DynamicConfig.instance.enableUndeterDirtyFix) return (FP)s_fixedPlayTimeFloat; return s_fixedPlayTime; }
    }
    public static FP userFixedPlayTime
    {
        [Rva(0x67bfd0)] get { return fixedPlayTime - s_fixedPlayTimeIgnored; }
    }
    public static IBattleRandom randomImp
    {
        [Rva(0x67b1d0)] get { return s_randomImp; }
    }
    public static IBattleRandom randomTrivial
    {
        [Rva(0x67b300)] get { return s_randomTrivial; }
    }
    public bool enemyBossCountDownActivated
    {
        [Rva(0x678f60)] get { throw new NoImpl(0x678f60); }
    }
    public float enemyBossCountDown
    {
        [Rva(0x679020)] get { return m_enemyBossCountDown; }
        [Rva(0x67c400)] set { m_enemyBossCountDown = value; }
    }
    public float enemyBossConntDownTurnRedFloor
    {
        [Rva(0x678ee0)] get { return m_enemyBossConntDownTurnRedFloor; }
        [Rva(0x67c370)] set { m_enemyBossConntDownTurnRedFloor = value; }
    }
    public float enemyBossConntDownTurnRedFloorVal
    {
        [Rva(0x678e60)] get { return m_enemyBossConntDownTurnRedFloorVal; }
        [Rva(0x67c2e0)] set { m_enemyBossConntDownTurnRedFloorVal = value; }
    }
    public int randomSeed
    {
        [Rva(0x67b260)] get { throw new NoImpl(0x67b260); }
    }
    public BattleTweenMgr battleTweenMgr
    {
        [Rva(0x6780b0)] get { return m_battleTweenMgr ??=new BattleTweenMgr(0); }
    }
    public BattleAttackRangeController attackRangeController
    {
        [Rva(0x677f60)] get { return m_attackRangeController??=new BattleAttackRangeController(); }
    }
    public BattleBGMManager bgmManager
    {
        [Rva(0x678180)] get { return m_bgmManager; }
    }
    public Map map
    {
        [Rva(0x67ac60)] get { return _map; }
    }
    public MapData mapData
    {
        [Rva(0x67abe0)] get { return m_mapData; }
    }
    public LevelData levelData
    {
        [Rva(0x67a960)] get { return m_levelData; }
    }
    public List<BattlePlayerData> playerDataList
    {
        [Rva(0x67af20)] get { return m_playerDataList; }
    }
    public bool shouldQueueOps
    {
        [Rva(0x67baa0)] get { throw new NoImpl(0x67baa0); }
    }
    public bool buildableHighLightUpdaterDirty
    {
        [Rva(0x678280)] get { throw new NoImpl(0x678280); }
        [Rva(0x67c0a0)] set { m_buildableHighLightUpdaterDirty = value; }
    }
    public SchedulerDriver schedulerDriver { get; set; }
    public Scheduler scheduler
    {
        [Rva(0x67b920)] get { if(m_gameMode!=null && m_gameMode.isMultiLayerMap){var src=context.m_source.Peek();var layer=src!=null?src.mapLayer:currentLayer;var wrapper=schedulerDriver.GetSchedulerWrapper(layer);if(wrapper!=null)return wrapper.scheduler;}return schedulerDriver.m_mainScheduler.scheduler; }
    }
    public GridRangeDrawer gridRangeDrawer
    {
        [Rva(0x679500)] get { return _gridRangeDrawer; }
        [Rva(0x67c490)] set { _gridRangeDrawer = value; }
    }
    public UnitManager unitManager { get; set; }
    public EventPool<BattleEvent> eventPool
    {
        [Rva(0x6790a0)] get { return Core.BattleEventCenter.oriEventPool; }
    }
    public Context context
    {
        [Rva(0x678570)] get { return m_context; }
    }
    public BattleFactory factory
    {
        [Rva(0x679120)] get { return _factory; }
    }
    public BattleLogger logger
    {
        [Rva(0x67ab60)] get { return m_logger; }
    }
    public Transform dragPlane
    {
        [Rva(0x678cd0)] get { return _dragPlane; }
    }
    public Torappu.Battle.Runes.RuneManager runeManager
    {
        [Rva(0x67b520)] get { return m_runeManager; }
    }
    public BattleCostManager costManager
    {
        [Rva(0x6786f0)] get { return m_costManager ??= new BattleCostManager(this); }
    }
    public Torappu.ObjectPool.ObjectPool<Buff> buffPool
    {
        [Rva(0x678200)] get { return m_buffPool; }
    }
    public Torappu.ObjectPool.ObjectPool<Deck.Card.DeckBuffWrapper> deckBuffPool
    {
        [Rva(0x678910)] get { return m_deckBuffPool; }
    }
    public Torappu.ObjectPool.ObjectPool<CachePointData> cachePointPool
    {
        [Rva(0x678310)] get { return m_cachePointPool; }
    }
    public ReplayController replayController
    {
        [Rva(0x67b4a0)] get { return m_replayController; }
    }
    public Torappu.Battle.GameMode.IGameMode gameMode
    {
        [Rva(0x679380)] get { return m_gameMode; }
    }
    public Torappu.Battle.GameMode.GameModeFactory.SandboxGameMode sandboxGameMode
    {
        [Rva(0x67b5a0)] get { return m_gameMode as Torappu.Battle.GameMode.GameModeFactory.SandboxGameMode; }
    }
    public Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode cooperateGameMode
    {
        [Rva(0x6785f0)] get { throw new NoImpl(0x6785f0); }
    }
    public Torappu.Battle.GameMode.GameModeFactory.SandboxV3GameMode sandboxV3GameMode
    {
        [Rva(0x67b7a0)] get { throw new NoImpl(0x67b7a0); }
    }
    public Torappu.Battle.GameMode.GameModeFactory.SandboxV3BuildGameMode sandboxV3BuildGameMode
    {
        [Rva(0x67b6a0)] get { throw new NoImpl(0x67b6a0); }
    }
    public OperaController operaController
    {
        [Rva(0x67ae20)] get { return m_operaController; }
    }
    public SpineShaderManager spineShaderManager
    {
        [Rva(0x67bd40)] get { return m_spineShaderManager; }
    }
    public BattleSpineOutlineManager spineOutlineManager
    {
        [Rva(0x67bcc0)] get { return m_spineOutlineManager; }
    }
    public SkinHookerDataController skinHookerDataController
    {
        [Rva(0x67bb30)] get { return m_skinHookerDataController; }
    }
    public Torappu.Battle.LevelScript.LevelScriptManager levelScriptManager
    {
        [Rva(0x67aae0)] get { return m_levelScriptManager; }
    }
    public Torappu.Battle.TPhysic2D.TPhysicManager physicManager
    {
        [Rva(0x67aea0)] get { return m_physicManager; }
    }
    public Torappu.Battle.LevelScript.ActionExecutorManager actionExecutorManager
    {
        [Rva(0x677ce0)] get { return m_actionExecutorManager; }
    }
    public Torappu.Battle.LevelScript.LevelScriptEventManager levelScriptEventManager
    {
        [Rva(0x67aa60)] get { return m_levelScriptEventManager; }
    }
    public Torappu.Battle.Dialog.DialogController dialogController
    {
        [Rva(0x678ad0)] get { return m_dialogController; }
    }
    public ObjectManager objectManager
    {
        [Rva(0x67ada0)] get { return m_objectManger; }
    }
    public bool isPlaying
    {
        [Rva(0x67a450)] get { return (int)state == 2; }
    }
    public bool isFinished
    {
        [Rva(0x679e40)] get { return state==(State)3; }
    }
    public bool isPausedOrNotPlaying
    {
        [Rva(0x67a320)] get { throw new NoImpl(0x67a320); }
    }
    public bool isAutoReplayOn
    {
        [Rva(0x679950)] get { return m_isAutoReplayOn; }
        [Rva(0x67c5d0)] set { m_isAutoReplayOn = value; }
    }
    public bool isDisableSlowMotion
    {
        [Rva(0x679b90)] get { throw new NoImpl(0x679b90); }
    }
    public BattleGlobalBlackboard globalBlackboard
    {
        [Rva(0x679480)] get { return m_globalBlackboard; }
    }
    public bool disableDragCard { get; set; }
    public bool disableDragCardForced { get; set; }
    public bool disableToggleCard { get; set; }
    public bool isCostLocked
    {
        [Rva(0x679a70)] get { throw new NoImpl(0x679a70); }
    }
    public bool isSingleSelectCardMode
    {
        [Rva(0x67a840)] get { return m_isSingleSelectCardMode; }
        [Rva(0x67c790)] set { throw new NoImpl(0x67c790); }
    }
    public bool isSelectCardMode
    {
        [Rva(0x67a7c0)] get { return m_isSelectCardMode; }
        [Rva(0x67c6f0)] set { throw new NoImpl(0x67c6f0); }
    }
    public bool selectCardModeCheckCost { get; set; }
    public bool shouldCardListUseToggleGroup
    {
        [Rva(0x67ba20)] get { return m_isSelectCardMode == false; }
    }
    public bool isAdditionalFrame
    {
        [Rva(0x679790)] get { return m_additionalFrame; }
    }
    public bool haveGameLoaded
    {
        [Rva(0x679580)] get { return m_haveGameLoaded; }
    }
    public State state
    {
        [Rva(0x67bdc0)] get { return m_state; }
        [Rva(0x67cf40)] set { if (m_state != value) { m_state = value; eventPool.Emit(BattleEvent.ON_STATE_CHANGED, m_state); } }
    }
    public float realPlayTime
    {
        [Rva(0x67b390)] get { return m_realPlayTime; }
    }
    public FP timeDeltaNoEnemy
    {
        [Rva(0x67be40)] get { return m_timeDeltaNoEnemy; }
    }
    public string levelId { get; set; }
    public bool isActive
    {
        [Rva(0x679700)] get { throw new NoImpl(0x679700); }
        [Rva(0x67c520)] set { throw new NoImpl(0x67c520); }
    }
    public bool isPaused
    {
        [Rva(0x67a3b0)] get { return !m_pauseState.m_keys.isEmpty; }
    }
    public SpeedLevel speedLevel
    {
        [Rva(0x67bc30)] get { return m_speedLevelSlowFlag ? 0 : m_speedLevel; }
        [Rva(0x67c9f0)] set { if ((isAutoReplayOn || !Torappu.Battle.UI.UIController.instance.HasFunction((BattleFunctionDisableMask)0x100) || !m_gameMode.isSupportSlowMotion) && value == 0) return; if (speedLevel == value) return; if (value == 0) m_speedLevelSlowFlag = true; else if (!m_speedLevelSlowFlag) m_speedLevel = value; else { m_speedLevelSlowFlag = false; if (!BattleOptions.BATTLE_ROLLBACK_SPEED) value = m_speedLevel; m_speedLevel = value; } var level = gameMode.HookSpeedLevel(m_speedLevelSlowFlag ? 0 : m_speedLevel); timeScale = Consts.TIMESCALE_PER_SPEED_LEVELS[(int)level]; eventPool.Emit(BattleEvent.ON_SPEED_LEVEL_CHANGED, level); }
    }
    public bool inSlowMotion
    {
        [Rva(0x679600)] get { throw new NoImpl(0x679600); }
    }
    public int maxLifePoint
    {
        [Rva(0x67ace0)] get { throw new NoImpl(0x67ace0); }
    }
    public bool alwaysWinWhenFinish
    {
        [Rva(0x677d60)] get { throw new NoImpl(0x677d60); }
    }
    public GameResult gameResult
    {
        [Rva(0x679400)] get { return m_result; }
    }
    public PlayerBattleRank battleRank
    {
        [Rva(0x678030)] get { throw new NoImpl(0x678030); }
    }
    public float costTimerPeriodTime
    {
        [Rva(0x6787c0)] get { throw new NoImpl(0x6787c0); }
    }
    public int remainingEnemiesCnt
    {
        [Rva(0x67b410)] get { throw new NoImpl(0x67b410); }
    }
    public float completeProgress
    {
        [Rva(0x678390)] get { throw new NoImpl(0x678390); }
    }
    public bool enablePause
    {
        [Rva(0x678d50)] get { throw new NoImpl(0x678d50); }
    }
    public float timeScale
    {
        [Rva(0x67bec0)] get { throw new NoImpl(0x67bec0); }
        [Rva(0x67d0c0)] set { if(isPaused)m_originTimeScale=value;else Time.timeScale=value; }
    }
    public static FP deltaPlayTimeFP
    {
        [Rva(0x678990)] get { return s_deltaPlayTimeFP; }
    }
    public static float deltaPlayTime
    {
        [Rva(0x678a20)] get { return (float)deltaPlayTimeFP; }
    }
    [Rva(0x65aed0)] public static uint GenNextUniqueId() { return unchecked(++s_battleUidCounter); }
    [Rva(0x650bc0)] public static ReusableList<Entity> AllocateEntityList_DISPOSE() { return Torappu.Config.DynamicConfig.instance.enableListPool ? s_entityListPool.Allocate() : ReusableList<Entity>.FlagOnly_CreateFakeReusableList(); }
    [Rva(0x650ef0)] public static ReusableList<Projectile> AllocateProjectileList_DISPOSE() { throw new NoImpl(0x650ef0); }
    [Rva(0x651250)] public static ReusableList<Tile> AllocateTileList_DISPOSE() { return Torappu.Config.DynamicConfig.instance.enableListPool ? s_tileListPool.Allocate() : ReusableList<Tile>.FlagOnly_CreateFakeReusableList(); }
    [Rva(0x650df0)] public static ReusableList<GridPosition> AllocateGridList_DISPOSE() { throw new NoImpl(0x650df0); }
    [Rva(0x65b4f0)] public Deck GetDeck(PlayerSide side) { var decks=m_deckDict;return decks[side==0?playerSide:side]; }
    [Rva(0x65b400)] public Deck GetDeck(Entity entity) { return GetDeck(entity==null?PlayerSide.DEFAULT:entity.playerSide); }
    [Rva(0x65ab20)] public void ForeachActiveDecks(Action<Deck> action) { foreach(var side in m_sortedActivePlayers)action(GetDeck(side)); }
    [Rva(0x65aca0)] public void ForeachCard(PlayerSide selectSide, Action<Deck.Card[]> action) {
        var closure = new __c__DisplayClass204_0 { action = action };
        if (!isCooperateMode && (int)gameMode.gameModeType != 15)
        {
            if (!isPvpOrSeperateMode)
                selectSide = PlayerSide.DEFAULT;
            closure.action(GetDeck(selectSide).cards);
            return;
        }
        ForeachActiveDecks(closure._ForeachCard_b__0);
    }
    [Rva(0x675b80)] public void _UpdateCardListToggleGroupForSelectMode() { throw new NoImpl(0x675b80); }
    [Rva(0x65bd60)] public int GetNumCharacterLimit(PlayerSide side) { throw new NoImpl(0x65bd60); }
    [Rva(0x674fe0)] public int _SetNumCharacterLimit(int value, PlayerSide side) { throw new NoImpl(0x674fe0); }
    [Rva(0x65c0c0)] public int GetRemainingAvailableCharacterCnt(PlayerSide playerSide) { throw new NoImpl(0x65c0c0); }
    [Rva(0x66f470)] public Scheduler _GetScheduler() { throw new NoImpl(0x66f470); }
    [Rva(0x65c1f0)] public SchedulerWrapper GetSchedulerWrapper(MapLayer mapLayer) { throw new NoImpl(0x65c1f0); }
    [Rva(0x667d50)] public void SetCurrentPlayerSide(PlayerSide side) { playerSide = side; }
    [Rva(0x65f8e0)] public void MarkAllPlayerActive(bool active) { throw new NoImpl(0x65f8e0); }
    [Rva(0x65fcd0)] public void MarkPlayerActive(PlayerSide playerSide, bool active) { throw new NoImpl(0x65fcd0); }
    [Rva(0x65ba40)] public int GetLifePoint(PlayerSide side) { throw new NoImpl(0x65ba40); }
    [Rva(0x667de0)] public void SetLifePoint(int value, PlayerSide side, bool force) { throw new NoImpl(0x667de0); }
    [Rva(0x65c2b0)] public int GetTempLifePoint(PlayerSide side) { throw new NoImpl(0x65c2b0); }
    [Rva(0x6687d0)] public void SetTempLifePoint(int value, PlayerSide side) { throw new NoImpl(0x6687d0); }
    [Rva(0x65d000)] public int LifePointToShow(PlayerSide side) { throw new NoImpl(0x65d000); }
    [Rva(0x65b820)] public int GetLifePointLossByEnemy(PlayerSide side) { throw new NoImpl(0x65b820); }
    [Rva(0x65b930)] public int GetLifePointLossByOthers(PlayerSide side) { throw new NoImpl(0x65b930); }
    [Rva(0x65fc40)] public void MarkAlwaysWinWhenFinish(bool enable) { m_alwaysWinWhenFinish = enable; }
    [Rva(0x65af60)] public CostStatus GetCostStatus(PlayerSide side) { throw new NoImpl(0x65af60); }
    [Rva(0x65c740)] public bool IsCostFull(PlayerSide side) { throw new NoImpl(0x65c740); }
    [Rva(0x65b350)] public int GetCost(PlayerSide side) { return costManager.GetCost(side); }
    [Rva(0x667c90)] public int SetCost(int value, PlayerSide side) { throw new NoImpl(0x667c90); }
    [Rva(0x65bb70)] public int GetMaxCost(PlayerSide side) { throw new NoImpl(0x65bb70); }
    [Rva(0x6680d0)] public int SetMaxCost(int value, PlayerSide side) { throw new NoImpl(0x6680d0); }
    [Rva(0x65bc20)] public int GetMinCost(PlayerSide side) { throw new NoImpl(0x65bc20); }
    [Rva(0x668190)] public int SetMinCost(int value, PlayerSide side, bool force) { throw new NoImpl(0x668190); }
    [Rva(0x65c680)] public bool IsCostEnough(int costToConsume, PlayerSide side) { return costManager.GetMinCost(side)<=costManager.GetCost(side)-costToConsume; }
    [Rva(0x660d00)] public bool ModifyMinCost(int value, Entity source, PlayerSide side) { throw new NoImpl(0x660d00); }
    [Rva(0x65f2b0)] public void LockCostIncreasement(bool isLock, CostLockReason reason) { throw new NoImpl(0x65f2b0); }
    [Rva(0x65b2a0)] public PrecisePeriodicTimer GetCostTimer(PlayerSide side) { throw new NoImpl(0x65b2a0); }
    [Rva(0x65b010)] public FP GetCostTimerProgress(bool next) { throw new NoImpl(0x65b010); }
    [Rva(0x65b1f0)] public FP GetCostTimerProgress(PlayerSide side) { throw new NoImpl(0x65b1f0); }
    [Rva(0x676d80)] public BattleController() { throw new NoImpl(0x676d80); }
    [Rva(0x668310)] public void SetPaused(bool value, Consts.BattlePauseKey pauseKey) { throw new NoImpl(0x668310); }
    [Rva(0x663910)] public void OnTileClicked(Tile tile) { throw new NoImpl(0x663910); }
    [Rva(0x668910)] public void SetTimeScale_DialogControllerOnly(float value) { throw new NoImpl(0x668910); }
    [Rva(0x65f110)] public void LoadGame(List<BattlePlayerData> playerDataList, LevelData levelData, MapData mapData, LevelData.Difficulty difficulty) { throw new NoImpl(0x65f110); }
    [Rva(0x65d1e0)] public void LoadAutoReplayGame(List<BattlePlayerData> playerDataList, LevelData levelData, MapData mapData, BattleLogger.Journal journal, LevelData.Difficulty difficulty) { throw new NoImpl(0x65d1e0); }
    [Rva(0x66a120)] public void StartGame() { throw new NoImpl(0x66a120); }
    [Rva(0x6663d0)] public void ResetAll() { throw new NoImpl(0x6663d0); }
    [Rva(0x65a620)] public void FinishGame(GameResult result, bool silent, System.Action gameDoFinishCallback) {
        if (!isPlaying)
            return;
        bool win = m_alwaysWinWhenFinish || BattleInOut.instance.input.IsCampaign();
        m_onGameDoFinish = gameDoFinishCallback;
        gameMode.FinishGame(_DoFinishGame, win ? GameResult.WIN : result, silent);
    }
    [Rva(0x66e250)] public void _DoFinishGame(GameResult result, bool silent) {
        m_bgmManager.Dispose();
        m_gameMode.OnGameOver(ref result);
        m_result = result;
        for (int row = 0; row < map.height; ++row)
            for (int col = 0; col < map.width; ++col)
                map[row, col].OnGameOver(m_result);
        var units = unitManager.allUnits;
        int unitCount = units.count;
        for (int i = 0; i < unitCount; ++i)
        {
            var unit = units[i];
            if (unit != null && unit.alive)
                unit.OnGameOver();
        }
        for (int i = 0; i < m_modules.Count; ++i)
            m_modules[i].OnGameOver(m_result);
        var characters = unitManager.characters;
        int count = characters.count;
        for (int i = 0; i < count; ++i)
        {
            var character = characters[i] as Character;
            if (character != null && character.alive)
                character.LogSnapshotIfNot();
        }
        state = State.FINISHED;
        Core.BattleEventCenter.oriEventPool.Emit(BattleEvent.ON_GAME_OVER, result);
        if (!silent)
            _PlayBattleFinishAudio(result);
        CallbackExtensions.NullableInvoke(m_onGameDoFinish);
    }
    [Rva(0x65c3e0)] public void GiveUpGame() { throw new NoImpl(0x65c3e0); }
    [Rva(0x65d440)] public void LoadCamera(bool needPostprocess) { throw new NoImpl(0x65d440); }
    [Rva(0x674280)] public void _PreLoadGameInternal(LevelData data) { throw new NoImpl(0x674280); }
    [Rva(0x675af0)] public void _TryCreateTimelineController() { throw new NoImpl(0x675af0); }
    [Rva(0x660230)] public bool ModifyCost(int value, Entity source, PlayerSide side, bool forceToDisplayNumber, bool forceToDisplayNegativeNumber, bool isRetriggerSkill, bool isCastSkillWithCost, bool isDeployCostPostDelta) {
        if (!isPlaying)
            return false;
        var modifier = Modifier.NewCost((FP)value, source, side);
        if (forceToDisplayNumber) modifier.SetSharedFlag(2);
        if (forceToDisplayNegativeNumber) modifier.SetSharedFlag(0x40);
        if (isRetriggerSkill) modifier.SetSharedFlag(0x20000);
        if (isCastSkillWithCost) modifier.SetSharedFlag(0x40000);
        if (isDeployCostPostDelta) modifier.SetSharedFlag(0x200000);
        if (!_ApplyGlobalModifier(ref modifier, source))
            return false;
        _PlayBattle(isRetriggerSkill ? "ON_SKILL_RETRIGGER_MODIFIER_COST" : "ON_MODIFIER_COST", source, null);
        return true;
    }
    [Rva(0x660160)] public bool ModifyCostIncreaseTime(float mulValue, PlayerSide side) { throw new NoImpl(0x660160); }
    [Rva(0x6506a0)] public bool AddCostTimerModifier(float mulValue, Entity source, int priority, bool costAddLocked, PlayerSide side) { throw new NoImpl(0x6506a0); }
    [Rva(0x665de0)] public bool RemoveCostTimerModifier(Entity source, PlayerSide side) { throw new NoImpl(0x665de0); }
    [Rva(0x667bc0)] public bool SetCostIncreaseTime(float value, PlayerSide side) { throw new NoImpl(0x667bc0); }
    [Rva(0x65bcd0)] public float GetNegativeRecoveryMultiplier() { throw new NoImpl(0x65bcd0); }
    [Rva(0x668260)] public bool SetNegativeRecoveryMultiplier(float value) { throw new NoImpl(0x668260); }
    [Rva(0x660a70)] public bool ModifyMaxCost(int value, Entity source, PlayerSide side, bool ensureCurCostNotExceedMax, bool playAudio) { throw new NoImpl(0x660a70); }
    [Rva(0x660590)] public bool ModifyLegionGold(int value) { throw new NoImpl(0x660590); }
    [Rva(0x65ff60)] public bool ModifyCharacterLimit(int value, Entity source, PlayerSide side) { throw new NoImpl(0x65ff60); }
    [Rva(0x660720)] public bool ModifyLifePoint(int value, Entity source, PlayerSide side, bool isReachExit) {
        if (!isPlaying)
            return false;
        var modifier = Modifier.NewLifePointDelta(value, source, side);
        if (isReachExit) modifier.SetSharedFlag(0x200);
        if (!_ApplyGlobalModifier(ref modifier, source))
            return false;
        gameMode.OnModifyLifePoint(ref modifier);
        eventPool.Emit(BattleEvent.ON_LIFE_POINT_CHANGED, modifier.finalDelta);
        _PlayBattle("ON_MODIFIER_LIFE_POINT", source, null);
        return true;
    }
    [Rva(0x6508a0)] public bool AddTempLifePoint(int value, Entity source, PlayerSide side) { throw new NoImpl(0x6508a0); }
    [Rva(0x65a560)] public void EnsureMinCost(int cost, PlayerSide playerSide) { throw new NoImpl(0x65a560); }
    [Rva(0x664960)] public void PlayAudioSignal(string ev, Unit unit, bool ignorePredefined) { if (unit != null && !gameMode.HookPlayAudioSignal(ev,unit,ignorePredefined)) unit.PlayAudioSignal(ev,ignorePredefined); }
    [Rva(0x664be0)] public void PlayBAVGAudioSignal(string ev, string signalKey, Vector3 worldPos) { throw new NoImpl(0x664be0); }
    [Rva(0x65a3a0)] public void EnableBuildableHighlight(Func<Tile, bool> checker) { throw new NoImpl(0x65a3a0); }
    [Rva(0x65a0d0)] public void EnableBuildableHighlight(BattleCharacterData sourceData, BuildCondition condition, bool overflowOccupiedCnt) { throw new NoImpl(0x65a0d0); }
    [Rva(0x6599d0)] public void DisableBuildableHighlight() { throw new NoImpl(0x6599d0); }
    [Rva(0x66c500)] public void _ChangeTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { throw new NoImpl(0x66c500); }
    [Rva(0x66c2d0)] public void _ChangeOverlapTargetColor(Character target, bool enable) { throw new NoImpl(0x66c2d0); }
    [Rva(0x65bfe0)] public Vector3 GetPredefinedLocationPosition(PredefinedLocation predefinedLocation) { throw new NoImpl(0x65bfe0); }
    [Rva(0x66b180)] public bool TryGetCardPositionByUI(uint uniqueId, out Vector3 position) {
        if (UI.UIController.instance.TryGetCardPositionByUI(uniqueId, out position))
            return true;
        position = Vector3.zero;
        return false;
    }
    [Rva(0x6678c0)] public Vector3 ScreenPointToWorldPositionAtMapHeight(Vector3 screenPoint, float heightOffset) { throw new NoImpl(0x6678c0); }
    [Rva(0x65b5d0)] public GlobalEnvSystem GetEnvSystemByKey(string key, bool tryRuntimeLoad, Blackboard blackboard) { return m_globalEnvSystemController.GetEnvSystemByKey(key,tryRuntimeLoad,blackboard); }
    [Rva(0x66b3d0)] public bool TryGetEnvSystemByKey(string key, out GlobalEnvSystem envSystem) { throw new NoImpl(0x66b3d0); }
    public T GetEnvSystemManager<T>() where T : GlobalEnvSystem.EnvManager { return m_globalEnvSystemController.GetEnvSystemManager<T>(); }
    [Rva(0x663b60)] public void OnTutorialCommand(Torappu.AVG.Command command) { throw new NoImpl(0x663b60); }
    [Rva(0x663c00)] public void OnTutorialStoryEnd() { throw new NoImpl(0x663c00); }
    public T GetEnvSystemManagerByKey<T>(string key, bool allowRuntimeLoad) where T : GlobalEnvSystem.EnvManager { throw new NoImpl(0x0); }
    public T GetEnvSystemManagerByKeyNullable<T>(string key) where T : GlobalEnvSystem.EnvManager { throw new NoImpl(0x0); }
    public bool TryGetEnvSystemManagerByKey<T>(string key, out T manager) where T : GlobalEnvSystem.EnvManager { throw new NoImpl(0x0); }
    [Rva(0x652c90)] public void CreateAndInitGlobalEnvSystem(GlobalEnvSystemData envSystemData) { throw new NoImpl(0x652c90); }
    [Rva(0x665eb0)] public void RemoveEnvSystem(string key) { throw new NoImpl(0x665eb0); }
    [Rva(0x668600)] public void SetRuntimeMapTag(string mapTag, bool isSet) { throw new NoImpl(0x668600); }
    [Rva(0x6523c0)] public bool ContainsMapTag(string mapTag) { throw new NoImpl(0x6523c0); }
    [Rva(0x6524c0)] public bool ContainsOneOfMapTag(IList<string> mapTags) { foreach(var tag in mapTags){if(globalBlackboard.TryGetInt((BattleGlobalBlackboard.BlackboardChannel)2,tag,out int v) && v>0)return true;if(Map.instance.CheckHasTag(tag))return true;}return false; }
    [Rva(0x650390)] public bool ActivateInternalHiddenCard(string alias, string hiddenKey) { throw new NoImpl(0x650390); }
    [Rva(0x6657a0)] public void RefreshDeck(ref List<BattlePlayerData> data) { throw new NoImpl(0x6657a0); }
    [Rva(0x6674d0)] public void ResetSeed() { throw new NoImpl(0x6674d0); }
    [Rva(0x667250)] public void ResetSeed(int newSeed) { throw new NoImpl(0x667250); }
    [Rva(0x667120)] public void ResetImpRandom(int newSeed, IBattleRandom battleRandom) { throw new NoImpl(0x667120); }
    [Rva(0x659810)] public void CriticalAlertAndForceExit(string content, string sceneName) { throw new NoImpl(0x659810); }
    [Rva(0x6643c0)] public void PaddingPreload(Torappu.ObjectPool.PoolManager.ObjectConfig config) { throw new NoImpl(0x6643c0); }
    [Rva(0x651a70)] public void ClearPadding() { throw new NoImpl(0x651a70); }
    [Rva(0x65c7f0)] public bool IsPadding() { throw new NoImpl(0x65c7f0); }
    [Rva(0x66ae80)] public void TrigOrQueueFixedEntityEvent(Entity target, uint secondaryCompareUid, uint thirdCompareWeight, Action<Entity> callback) {
        var closure = new __c__DisplayClass453_0 { callback = callback };
        if (isDeterministic)
            m_fixedEventHandler.QueueEvent(target, secondaryCompareUid, thirdCompareWeight, closure._TrigOrQueueFixedEntityEvent_b__0);
        else
            closure.callback(target);
    }
    [Rva(0x66b050)] public void TrigOrQueueFixedPtrEvent(IPtrObject target, uint secondaryCompareUid, uint thirdCompareWeight, Action<IPtrObject> callback) { if(isDeterministic)m_fixedEventHandler.QueueEvent(target,secondaryCompareUid,thirdCompareWeight,callback);else callback(target); }
    [Rva(0x66b2b0)] public void TryGetDeckBuffFromGlobalBuff(Unit unit, ref List<DeckBuff> deckBuff, ref List<Blackboard> blackboardList) { throw new NoImpl(0x66b2b0); }
    [Rva(0x65f710)] public void ManualFrameTick(FrameData frameData, bool additionalFrame) { throw new NoImpl(0x65f710); }
    [Rva(0x65f200)] public void LoadPredefinedData(LevelData.PredefinedData predefinedData) { throw new NoImpl(0x65f200); }
    [Rva(0x6653e0)] public void ReDoPostInit() { throw new NoImpl(0x6653e0); }
    [Rva(0x6515a0)] public static void BattleInitializerOnly_EarlyInit(GameModeMeta meta) { throw new NoImpl(0x6515a0); }
    [Rva(0x665840)] public void RegisterBObject(BObject obj) { if (state != State.NONE) m_objectManger.Register(obj); }
    [Rva(0x66b880)] public void UnregisterBObject(BObject obj) { if (state != State.NONE) m_objectManger.Unregister(obj); }
    [Rva(0x665af0)] public void RegisterUnit(Unit unit) { if ((int)state == 0) return; unitManager.Register(unit); gameMode.OnUnitRegistered(unit); for (int i = 0; i < m_globalBuffs.Count; ++i) m_globalBuffs[i].TryAddBuff(unit, true); }
    [Rva(0x662b10)] public void OnRallyPointLikeReborn(Unit unit) { for(int i=0;i<m_globalBuffs.Count;i++)m_globalBuffs[i].TryRemoveBuff(unit,true,false);for(int i=0;i<m_globalBuffs.Count;i++)m_globalBuffs[i].TryAddBuff(unit,true); }
    [Rva(0x662320)] public void OnEnemyRebornAfterFakeDeath(Unit unit) { for(int i=0;i<m_globalBuffs.Count;i++)m_globalBuffs[i].TryRemoveBuff(unit,true,false);for(int i=0;i<m_globalBuffs.Count;i++)m_globalBuffs[i].TryAddBuff(unit,true); }
    [Rva(0x6639d0)] public void OnTokenCategoryChanged(Unit unit) { for (int i = 0; i < m_globalBuffs.Count; i++) m_globalBuffs[i].TryRemoveBuff(unit, true, true); for (int i = 0; i < m_globalBuffs.Count; i++) m_globalBuffs[i].TryAddBuff(unit, true); }
    [Rva(0x66b9e0)] public void UnregisterUnit(Unit unit) { if ((int)state == 0) return; unitManager.Unregister(unit); gameMode.OnUnitUnregistered(unit); }
    [Rva(0x6658f0)] public void RegisterModule(IBattleModule module) { throw new NoImpl(0x6658f0); }
    [Rva(0x66b930)] public void UnregisterModule(IBattleModule module) { throw new NoImpl(0x66b930); }
    [Rva(0x6659a0)] public void RegisterMustInvokeGameReadyCallback(System.Action callback) { throw new NoImpl(0x6659a0); }
    [Rva(0x6651d0)] public bool PlayerOp_Withdraw(Character character) { if (isAutoReplayOn || character == null || !character.aliveOrDying) return false; return m_gameMode.HookPlayerOp_Withdraw(character) || m_playerOpQueue.AppendWithdraw(character, PlayerSide.DEFAULT); }
    [Rva(0x664d60)] public bool PlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { if(isAutoReplayOn)return false;return m_gameMode.HookPlayerOp_Spawn(uniqueId,direction,tile) || m_playerOpQueue.AppendSpawn(uniqueId,direction,tile,PlayerSide.DEFAULT); }
    [Rva(0x664e80)] public bool PlayerOp_TrigSkill(Character character, string extraInfo) { if(isAutoReplayOn)return false;if(m_gameMode.HookPlayerOp_TrigSkill(character))return true;var s=speedLevel;float previous=isPaused?m_originTimeScale:Time.timeScale;if(s==0)timeScale=Consts.TIMESCALE_PER_SPEED_LEVELS[(int)m_speedLevel];bool result=character!=null && character.alive && m_playerOpQueue.AppendTrigSkill(character,PlayerSide.DEFAULT,extraInfo);if(s==0)timeScale=previous;return result; }
    [Rva(0x668ef0)] public bool SpawnPredefinedInstanceByAlias(string alias) { throw new NoImpl(0x668ef0); }
    [Rva(0x6697f0)] public bool SpawnPredefinedInstance(bool isCharacter, GridPosition pos) { throw new NoImpl(0x6697f0); }
    [Rva(0x657a80)] public bool CreatePredefinedCharacter(LevelData.PredefinedData.PredefinedCharacter slot, bool isToken) { throw new NoImpl(0x657a80); }
    [Rva(0x6691f0)] public bool SpawnPredefinedInstanceByAlias(string alias, LevelData.PredefinedData predefines) { throw new NoImpl(0x6691f0); }
    [Rva(0x66be20)] public bool WithdrawPredefinedInstByAlias(string alias) { throw new NoImpl(0x66be20); }
    [Rva(0x669490)] public Character SpawnPredefinedInstanceWithTile(string alias, Tile tile, SharedConsts.Direction direction) { throw new NoImpl(0x669490); }
    [Rva(0x65c880)] public bool IsPredefinedAndNeedToTakeSnapshot(string characterId) { 
        if (!BattleInOut.instance.input.IsPredefine()) return false;
        if (BattleInOut.instance.input.stageInfo.stageType == StageType.GUIDE) return false;
        LevelData.PredefinedData.PredefinedCard found = null;
        if (m_predefines != null && m_predefines.characterCards != null)
            foreach (var card in m_predefines.characterCards)
                if (string.Equals(card.inst.characterKey, characterId)) { found = card; break; }
        return found != null;
     }
    [Rva(0x65be90)] public LevelData.PredefinedData.PredefinedInst GetPredefineCharacter(string charId) { throw new NoImpl(0x65be90); }
    [Rva(0x65cc30)] public bool IsPredefinedAssistCharacter(string charId) { throw new NoImpl(0x65cc30); }
    [Rva(0x669af0)] public bool SpawnTokenBySkillFreely(string key, Character host, SharedConsts.Direction direction, Tile tile, out Character token, PlayerSide side, bool refreshCooldown, bool ignoreAdvancedBuildableMask, bool forceSpawn, bool dontUpdateState) { return GetDeck(side).SpawnTokenFreely(key, host, direction, tile, false, false, refreshCooldown, out token, ignoreAdvancedBuildableMask, forceSpawn, dontUpdateState); }
    [Rva(0x675810)] public bool _SpawnInternal(BattleCharacterData.Signiture signiture, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually) { throw new NoImpl(0x675810); }
    [Rva(0x6756b0)] public bool _SpawnInternal(uint uniqueId, SharedConsts.Direction direction, Tile tile, bool strict, bool spawnManually, PlayerSide opSide) { return tile!=null && GetDeck(opSide).SpawnCharacterOrToken(uniqueId,direction,tile,strict,spawnManually,false,false); }
    [Rva(0x676320)] public bool _WithdrawInternal(BattleCharacterData.Signiture signiture, GridPosition gridPos) { throw new NoImpl(0x676320); }
    [Rva(0x6761d0)] public bool _WithdrawInternal(Character character, PlayerSide opSide) { return character != null && character.aliveOrDying && character.IsControllable(opSide) && character.Withdraw(false, false, true, false); }
    [Rva(0x6734b0)] public bool _OpTrigSkillInternal(BattleCharacterData.Signiture signiture, GridPosition gridPos, bool requireNotHidden, string extraInfo) { throw new NoImpl(0x6734b0); }
    [Rva(0x673640)] public bool _OpTrigSkillInternal(Character character, bool requireNotHidden, PlayerSide side, string extraInfo) { if(character == null || !character.alive || !character.IsControllable(side))return false; if(requireNotHidden && character.hasSkill && character.skill.hidden)return false; return character.OpTrigSkill(side,extraInfo); }
    [Rva(0x66ea70)] public Character _FindCharacterBySignitureAndPos(BattleCharacterData.Signiture signiture, GridPosition gridPos) { throw new NoImpl(0x66ea70); }
    [Rva(0x66e910)] public Character _FindCharacterByIdAndPos(string id, GridPosition gridPos) { throw new NoImpl(0x66e910); }
    [Rva(0x657b70)] public PreviewCursor CreatePreviewCursor(int routeIndex, bool isExtraRoute, Scheduler.SchedulerSnapshot snapshot, System.Action finishCb, string overrideEffect) { var route=map.GetRouteOrNull(routeIndex,isExtraRoute); if(route==null){DLog.LogError(string.Format("[BattleController] Failed to get route of index: {0}{1}",routeIndex,isExtraRoute?"[extra]":""));return null;} var cursor=_factory.CreatePreviewCursor(route.motionMode);if(cursor==null){DLog.LogError(string.Format("[BattleController] Failed to allocate cursor at route index: {0}{1}",routeIndex,isExtraRoute?"[extra]":""));return null;} cursor.Spawn(route,snapshot,finishCb,overrideEffect);eventPool.Emit(BattleEvent.ON_PREVIEW_CURSOR_SPAWND,cursor);return cursor; }
    [Rva(0x656d00)] public Enemy CreateEnemy(LevelData.EnemyData enemyData, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, int routeIndex, Enemy.Options options, bool isExtraRoute) { var route=map.GetRouteOrNull(routeIndex,isExtraRoute); if(route==null){DLog.LogError(string.Format("[BattleController] Failed to get route of index: {0}{1}",routeIndex,isExtraRoute?"[extra]":""));return null;} var enemy=_factory.CreateEnemy(enemyData.key); if(enemy==null){DLog.LogError(string.Concat("[BattleController] Failed to allocate enemy ",enemyData.key));return null;} enemy.Spawn(enemyData,handbookData,snapshot,route,options);return enemy; }
    [Rva(0x656a90)] public Enemy CreateEnemy(LevelData.EnemyData enemyData, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, Route route, Enemy.Options options) { { var e = _factory.CreateEnemy(enemyData.key); if (e == null) { DLog.LogError("[BattleController] Failed to allocate enemy " + enemyData.key); return null; } e.Spawn(enemyData, handbookData, snapshot, route, options); return e; } }
    [Rva(0x6539c0)] public Character CreateCharacter(Deck.Card characterCard, SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, Deck.SpawnDetailsTracker spawnDetailsTracker, bool force) {
        var data = characterCard.data;
        var character = _factory.CreateCharacter(data);
        character.cardUid = data.uniqueId;
        if (character == null)
        {
            CriticalAlertAndForceExit(StringRes.ALERT_BATTLE_RES_CORRUPTED_ERROR, "hot_update");
            return null;
        }
        if (spawnManually && isLegionMode &&
            (gameMode as GameMode.GameModeFactory.LegionGameMode).ReplaceCharacter(character, tile.GetCharacter()))
        {
            if ((gameMode as GameMode.GameModeFactory.LegionGameMode).CheckCharacterNoOverlap(tile.GetCharacter()))
            {
                var card = GetDeck(PlayerSide.DEFAULT).FindCardById(character.id);
                if (card != null)
                {
                    (gameMode as GameMode.GameModeFactory.LegionGameMode).PutCardToUsed(card);
                    GetDeck(PlayerSide.DEFAULT).OnCardListChanged(card);
                }
            }
            else
                tile.ClearCharacterIfExistsBeforeReplace(character);
        }
        bool ok = force || tile.CheckBuildable(data, spawnManually);
        if (ok) spawnDetailsTracker.isSpawnOperationSucceed = true; // Missing from the reference; see machine code at 0x653cc5
        if (ok && tile.OnEntityWillBuild(character, direction, spawnManually))
        {
            character.BuildAt(characterCard, tile, direction);
            if (tile.LocateCharacter(character, spawnManually, freelyFromDeck))
                return character;
        }
        Torappu.ObjectPool.PoolManager.Recycle(character);
        return null;
    }
    [Rva(0x659560)] public Character CreateToken(Deck.Card tokenCard, SharedConsts.Direction direction, Tile tile, bool spawnManually, bool freelyFromDeck, Deck.SpawnDetailsTracker spawnDetailsTracker) { var data = tokenCard.data;
        var token = _factory.CreateToken(data);
        token.cardUid = data.uniqueId;
        token.AssignDataForOverlapCheck(data);
        if (spawnManually && token.OnEntityOverlapLikeOperationSucceed(direction, tile, spawnDetailsTracker, token.assignDirectionToBBWhenTryingOverlapCharacter))
            spawnDetailsTracker.isSpawnOperationSucceed = true;
        else if (tile.CheckBuildable(data, spawnManually))
        {
            spawnDetailsTracker.isSpawnOperationSucceed = true;
            if (tile.OnEntityWillBuild(token, direction, spawnManually))
            {
                token.BuildAt(tokenCard, tile, direction);
                if (tile.LocateCharacter(token, spawnManually, freelyFromDeck))
                    return token;
            }
        }
        Torappu.ObjectPool.PoolManager.Recycle(token);
        return null; }
    [Rva(0x657740)] public Character CreateNpc(string npcId, SharedConsts.Direction direction, GridPosition gridPosition, bool isToken, int skillIndex, Blackboard skillBlackboard) { throw new NoImpl(0x657740); }
    [Rva(0x658a20)] public Character CreateRuntimeInst(SharedConsts.Direction direction, GridPosition gridPosition, bool isToken, AdvancedCharacterInst inst, bool isDialogTarget, Blackboard skillBlackboard, SideType sideType, PlayerSide playerSide, bool doPreprocess) { throw new NoImpl(0x658a20); }
    [Rva(0x658de0)] public Character CreateRuntimeInstance(AdvancedCharacterInst inst, SharedConsts.Direction direction, Tile tile, bool isToken, SideType sideType, PlayerSide pSide, bool checkBuildValid, bool force, bool doPreprocess) { throw new NoImpl(0x658de0); }
    [Rva(0x658f50)] public Character CreateRuntimeInstance(BattleCharacterData data, SharedConsts.Direction direction, Tile tile, bool isToken, SideType sideType, PlayerSide pSide, bool checkBuildValid, bool force, bool doPreprocess) { throw new NoImpl(0x658f50); }
    [Rva(0x658490)] public Projectile CreateProjectile(string key, Entity source, ILocatable start, ILocatable target, Ability ability, out Projectile graphicProjectile) { return CreateProjectile(key,source,start,target,ability,null,out graphicProjectile); }
    [Rva(0x658580)] public Projectile CreateProjectile(string key, Entity source, ILocatable start, ILocatable target, Ability ability, Blackboard sharedActionBlackboard, out Projectile graphicProjectile) {
        string graphicKey = null, logicKey = null;
        Entity.MountPointType muzzlePoint = default;
        var pairs = source == null ? null : source.GetEffectReplacePairs();
        bool hooked = source != null && source.TryHookProjectile(key, out graphicKey, out logicKey, out muzzlePoint);
        bool useMuzzle = _ShouldUseSkinLogicalMuzzle(source, start, key, hooked);
        if (!hooked)
        {
            var normal = _factory.CreateProjectile(key);
            if (normal != null)
                normal.Init(key, start, target, ability, Projectile.Type.NORMAL, key, pairs, sharedActionBlackboard);
            graphicProjectile = null;
            return normal;
        }
        var logic = _factory.CreateProjectile(logicKey);
        graphicProjectile = _factory.CreateProjectile(graphicKey);
        if (logic != null && graphicProjectile != null)
        {
            var logicStart = useMuzzle ? source.GetMountPoint(muzzlePoint) : start;
            logic.Init(logicKey, logicStart, target, ability, Projectile.Type.ONLY_LOGIC, key, pairs, sharedActionBlackboard);
            graphicProjectile.Init(graphicKey, start, target, ability, Projectile.Type.ONLY_GRAPHIC, key, pairs, null);
            logic.AttachGraphicProjectile(graphicProjectile);
        }
        else
            DLog.LogError(string.Format("[SKIN] Missing fake projectile: {0} or {1}", logicKey, graphicKey));
        return logic;
    }
    [Rva(0x658000)] public Projectile CreateProjectileUseSourceAsProjectileSource(string key, Entity source, ILocatable start, ILocatable target, Ability ability, out Projectile graphicProjectile) { string graphicKey=null,logicKey=null;Entity.MountPointType muzzlePoint=default;var pairs=source==null?null:source.GetEffectReplacePairs();bool hooked=source!=null && source.TryHookProjectile(key,out graphicKey,out logicKey,out muzzlePoint);bool useMuzzle=_ShouldUseSkinLogicalMuzzle(source,start,key,hooked);
if(!hooked){var normal=_factory.CreateProjectile(key);if(normal!=null)normal.Init(key,source,start,target,ability,Projectile.Type.NORMAL,key,pairs);graphicProjectile=null;return normal;}
var logic=_factory.CreateProjectile(logicKey);graphicProjectile=_factory.CreateProjectile(graphicKey);
if(logic!=null && graphicProjectile!=null){logic.Init(logicKey,source,useMuzzle?source.GetMountPoint(muzzlePoint):start,target,ability,Projectile.Type.ONLY_LOGIC,key,pairs);graphicProjectile.Init(graphicKey,source,start,target,ability,Projectile.Type.ONLY_GRAPHIC,key,pairs);logic.AttachGraphicProjectile(graphicProjectile);return logic;}
DLog.LogError(string.Format("[SKIN] Missing fake projectile: {0} or {1}",logicKey,graphicKey));return logic; }
    [Rva(0x6751b0)] public static bool _ShouldUseSkinLogicalMuzzle(Entity source, ILocatable start, string projectileKey, bool hasFakeProjectile) {
        if (!(source is Unit unit) || !(unit.animator is SpineAnimator animator))
            return hasFakeProjectile;
        var hooker = animator.skinHooker;
        if (hooker is null || hooker.battleLogicConfig?.enabled != true)
            return hasFakeProjectile;
        if (!(start is MountPoint point) || point.entity != source || point.m_transform == null)
            return false;
        if (point.m_transform != source.GetMountPoint(Entity.MountPointType.MUZZLE)?.m_transform
            && point.m_transform != animator.GetMountPoint(Entity.MountPointType.MUZZLE))
            return false;
        if (hasFakeProjectile)
            return true;
        DLog.LogError(string.Concat("[SkinBattleLogic] Missing fake-projectile mapping for \"", projectileKey,
            "\" on unit \"", unit.id, "\". Using normal projectile."));
        return false;
    }
    [Rva(0x657e90)] public Projectile CreateProjectileFromProjectile(string key, Projectile sourceProjectile, ILocatable target, Projectile.Type type, string originalKey, EffectReplacePair[] effectReplacePairs) { throw new NoImpl(0x657e90); }
    [Rva(0x653840)] public Character CreateCharacterDummy(BattleCharacterData characterData, AdditionalBuildCondition additionalBuildCondition, bool useOutline) { throw new NoImpl(0x653840); }
    [Rva(0x6593e0)] public Character CreateTokenDummy(BattleCharacterData tokenData, AdditionalBuildCondition additionalBuildCondition, bool useOutline) { throw new NoImpl(0x6593e0); }
    [Rva(0x659320)] public BasicSkill CreateSkill(SkillData skillData) { if(skillData==null || !skillData.isValid)return null;return _factory.CreateSkill(skillData.prefabKey); }
    [Rva(0x655590)] public Torappu.Battle.Effects.Effect CreateEffect(string key, ILocatable locatable, Entity source, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var changed))key=changed;var fx=_factory.CreateEffect(key);if(fx==null)return null;var v=locatable.faceTo;fx.Play(locatable,new Vector3(v.x,v.y,0f),playbackSpeed,null);return fx; }
    [Rva(0x655780)] public Torappu.Battle.Effects.Effect CreateEffect(string key, ILocatable locatable, Entity source, Vector3 direction, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var changed))key=changed;var fx=_factory.CreateEffect(key);if(fx==null)return null;fx.Play(locatable,direction,playbackSpeed,null);return fx; }
    [Rva(0x654c10)] public Torappu.Battle.Effects.Effect CreateEffectHoldBySource(string key, ILocatable locatable, Entity source, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var changed))key=changed;var fx=_factory.CreateEffect(key);if(fx==null)return null;var v=locatable.faceTo;fx.Play(locatable,new Vector3(v.x,v.y,0f),playbackSpeed,source);return fx; }
    [Rva(0x654e00)] public Torappu.Battle.Effects.Effect CreateEffectHoldBySource(string key, ILocatable locatable, Entity source, Vector3 direction, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var changed))key=changed;var fx=_factory.CreateEffect(key);if(fx==null)return null;fx.Play(locatable,direction,playbackSpeed,source);return fx; }
    [Rva(0x6552b0)] public Torappu.Battle.Effects.Effect CreateEffect(string key, Transform transform, Entity source, bool setAsParent, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var hook))key=hook;var fx=_factory.CreateEffect(key);if(fx==null)return null;var tr=fx.transform;if(setAsParent){tr.parentInternal=transform;Misc.Reset(fx.transform);}else{tr.position=transform.position;fx.transform.rotation=transform.rotation;fx.transform.localScale=Vector3.one;}fx.Play(playbackSpeed);return fx; }
    [Rva(0x6549a0)] public Torappu.Battle.Effects.Effect CreateEffectAtWorldPos(string key, Vector3 position, Entity source, float playbackSpeed, PlayerSide side) { if(source!=null && source.TryHookEffect(key,out var k))key=k;var fx=_factory.CreateEffect(key);if(fx==null)return null;fx.transform.position=position;fx.transform.localScale=Vector3.one;fx.playerSide=side;fx.Play(playbackSpeed);return fx; }
    [Rva(0x654430)] public Torappu.Battle.Effects.Effect CreateEffectAtWorldPos(string key, Vector3 position, Vector3 direction, Entity source, float playbackSpeed, bool useOverwriteHeight) { throw new NoImpl(0x654430); }
    [Rva(0x654700)] public Torappu.Battle.Effects.Effect CreateEffectAtWorldPos(string key, Vector3 position, Quaternion rotation, Entity source, float playbackSpeed) { throw new NoImpl(0x654700); }
    [Rva(0x653f40)] public Torappu.Battle.Effects.Effect CreateEffectAtMapPos(string key, Vector3 mapPos, Entity source, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var k))key=k;var fx=_factory.CreateEffect(key);if(fx==null)return null;fx.transform.localPosition=mapPos;fx.transform.localScale=Vector3.one;fx.Play(playbackSpeed);return fx; }
    [Rva(0x654190)] public Torappu.Battle.Effects.Effect CreateEffectAtMapPos(string key, Vector3 mapPos, Entity source, Vector3 direction, float playbackSpeed) { throw new NoImpl(0x654190); }
    [Rva(0x653e00)] public Torappu.Battle.Effects.Effect CreateEffectAtMapPosAndHold(string key, Vector3 mapPos, Entity source, float playbackSpeed) { throw new NoImpl(0x653e00); }
    [Rva(0x65a900)] public void FinishOperaHoldEffectIfExist() { throw new NoImpl(0x65a900); }
    [Rva(0x657100)] public Torappu.Battle.Effects.Effect CreateMapEffect(MapEffectData data, ILocatable locator, Transform parent) { throw new NoImpl(0x657100); }
    [Rva(0x655970)] public Torappu.Battle.Effects.Effect CreateEffect(string key, Entity target, Entity source, float playSpeed) { if(target==null)return null; var face=target.faceTo;return CreateEffect(key,target,source,new Vector3(face.x,face.y,0f),playSpeed); }
    [Rva(0x655af0)] public Torappu.Battle.Effects.Effect CreateEffect(string key, Entity target, Entity source, Vector3 direction, float playbackSpeed) { if(source!=null && source.TryHookEffect(key,out var hook))key=hook;if(target!=null && target.TryIgnoreEffect(key))key="common_empty";if(string.IsNullOrEmpty(key))return null;var fx=_factory.CreateEffect(key);if(fx==null)return null;if(source!=null)fx.playerSide=source.playerSide;fx.Play(target,direction,playbackSpeed);return fx; }
    [Rva(0x655150)] public Torappu.Battle.Effects.Effect CreateEffectWithoutEntity(string key, Vector3 direction, float playbackSpeed) { throw new NoImpl(0x655150); }
    [Rva(0x652d30)] public Torappu.Battle.Effects.CameraEffect CreateCameraEffect(string key, bool collectedToController) { throw new NoImpl(0x652d30); }
    [Rva(0x650500)] public bool ActiveCameraEffect(string key, bool active) { throw new NoImpl(0x650500); }
    [Rva(0x656040)] public void CreateEffects(IList<string> keys, ILocatable position, Entity source, float playbackSpeed) { throw new NoImpl(0x656040); }
    [Rva(0x656700)] public void CreateEffects(IList<string> keys, Entity entity, Entity source) { if(keys==null)return;for(int i=0;i<keys.Count;++i){var k=keys[i];if(entity!=null){var f=entity.faceTo;CreateEffect(k,entity,source,new Vector3(f.x,f.y,0f),1f);}} }
    [Rva(0x656450)] public void CreateEffects(IList<string> keys, Entity target, Entity source, Vector3 direction, float playbackSpeed) { if(keys==null)return;for(int i=0;i<keys.Count;i++)CreateEffect(keys[i],target,source,direction,playbackSpeed); }
    [Rva(0x655db0)] public void CreateEffectsAtMapPos(IList<string> keys, Vector3 mapPos, Entity source, float playbackSpeed) { if (keys == null) return; for (int i = 0; i < keys.Count; i++) CreateEffectAtMapPos(keys[i], mapPos, source, playbackSpeed); }
    [Rva(0x6574e0)] public void CreateMapEffects(IList<MapEffectData> effects, ILocatable locator, Transform parent) { throw new NoImpl(0x6574e0); }
    [Rva(0x668af0)] public void SortDeckRuntime(PlayerSide side, IComparer<Deck.Card> sorter) {
        var deck = GetDeck(side);
        sorter ??= deck;
        using (GenericListPool<Deck.Card>.Get(out var original))
        {
            original.AddRange(deck.cards);
            Torappu.CollectionExtensions.StableBubbleSort<Deck.Card>(deck.cards, sorter.Compare, -1);
            gameMode.SortDeckRuntime(deck.cards);
            deck.OnDeckSorted();
        }
    }
    [Rva(0x654ff0)] public Torappu.Battle.Effects.Effect CreateEffectOn(string key, Transform parent) { throw new NoImpl(0x654ff0); }
    [Rva(0x66ad70)] public void ThrowEffect(ObjectPtr<Torappu.Battle.Effects.Effect> effect) { if(effect.isValid)effect.Lock().transform.parentInternal=factory.effectFolder; }
    [Rva(0x6644d0)] public static void PlayAudioAtPos(string signal, string key, Vector3 worldPosition, Entity bindTo) { /* sound only */ }
    [Rva(0x673980)] public static void _PlayBattleCharFX(string signal, string key, Vector3 worldPosition, Torappu.CharWord.VoiceQuery query) { throw new NoImpl(0x673980); }
    [Rva(0x673b60)] [Visual] public void _PlayBattleFinishAudio(GameResult result) { }
    [Rva(0x669ca0)] public static CoroutineId StartBattleCoroutine(MonoBehaviour mono, IEnumerator routine) { if(!isDeterministic)return (CoroutineId)mono.StartCoroutine(routine);if(hasInstance)return (CoroutineId)instance.m_coroutineSimulator.StartCoroutine(mono,routine);DLog.LogError("[BattleController] Failed to start coroutine since BattleController is invalid.");return CoroutineId.NULL; }
    [Rva(0x66a580)] public static void StopBattleCoroutine(MonoBehaviour mono, CoroutineId coroutineId) {
        if (!isDeterministic)
            mono.StopCoroutine(coroutineId.coroutine);
        else if (hasInstance)
            instance.m_coroutineSimulator.StopCoroutine(coroutineId.simulatorId);
        else
            DLog.LogError("[BattleController] Failed to start coroutine since BattleController is invalid.");
    }
    [Rva(0x66a400)] public static void StopAllBattleCoroutines(MonoBehaviour mono, bool checkInstance) { if(!isDeterministic){mono.StopAllCoroutines();return;}if(hasInstance && instance.m_coroutineSimulator!=null){instance.m_coroutineSimulator.StopAllCoroutines(mono);return;}if(checkInstance)DLog.LogError("[BattleController] Failed to stop coroutine since BattleController is invalid."); }
    [Rva(0x667730)] public static void RestoreDeltaTimeScale() { throw new NoImpl(0x667730); }
    [Rva(0x666340)] public static void ReqChangeDeltaTimeFPInStepMode(FP deltaTime) { throw new NoImpl(0x666340); }
    [Rva(0x669e90)] public static BattleTweenMgr.Tween StartBattleTween(FP startValue, Action<FP> func, FP endValue, FP duration) { var battle=instance;return battle==null?null:battle.battleTweenMgr.To(startValue,func,endValue,duration); }
    [Rva(0x669fd0)] public static BattleTweenMgr.Tween StartBattleTween(Vector2 startPos, Action<Vector2> func, Vector2 endPos, FP duration) { var bc=BattleController.instance;return bc==null?null:bc.battleTweenMgr.To(startPos,func,endPos,duration); }
    [Rva(0x66a6f0)] public uint TakeSnapshotAsHashCode() { throw new NoImpl(0x66a6f0); }
    [Rva(0x672260)] public void _LogSnapshot(uint hash) { throw new NoImpl(0x672260); }
    [Rva(0x665470)] public void RecycleBuffNextFrame(ObjectPtr<Buff> buff) { uint tick = fixedFrameCnt + 1; if (m_delayToRecycleBuffContainer.TryGetValue(tick, out var list)) { list.Add(buff); return; } var fresh = Hypergryph.ToolKits.GenericPool<List<ObjectPtr<Buff>>>.Get(); fresh.Add(buff); m_delayToRecycleBuffContainer[tick] = fresh; }
    [Rva(0x675cc0)] public void _UpdateDelayToRecycleBuffContainer() { if (!m_delayToRecycleBuffContainer.TryGetValue(fixedFrameCnt, out var buffs)) return; if (buffs != null) foreach (var pointer in buffs) if (pointer.isValid) m_buffPool.Recycle(pointer.Lock()); if (System.Collections.Generic.CollectionExtensions.Remove(m_delayToRecycleBuffContainer, fixedFrameCnt, out var freed)) { freed.Clear(); Hypergryph.ToolKits.GenericPool<List<ObjectPtr<Buff>>>.Release(freed); } }
    [Rva(0x674990)] public void _RecycleBuffContainerImmediatelly() { throw new NoImpl(0x674990); }
    [Rva(0x668720)] public void SetSlowMotion(SlowMotionReason reason) { throw new NoImpl(0x668720); }
    [Rva(0x667800)] public void RevertSlowMotion(SlowMotionReason reason) { throw new NoImpl(0x667800); }
    [Rva(0x65f380)] public void LogPlayerOperation(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0x65f380); }
    [Rva(0x6502b0)] public BattleLogger.Journal AchieveBattleJournal() { throw new NoImpl(0x6502b0); }
    [Rva(0x651700)] public void CancelAutoReplayIfOn() { throw new NoImpl(0x651700); }
    [Rva(0x65c5e0)] public bool IsAutoBattleUnsync() { throw new NoImpl(0x65c5e0); }
    [Rva(0x6627e0)] public void OnPhysicObjectInit(IPhysicObject obj) { m_physicObjects.Add(obj); }
    [Rva(0x662890)] public void OnPhysicObjectRecycle(IPhysicObject obj) { m_physicObjects.Remove(obj); }
    [Rva(0x663c90)] public void OnUnitBorn(Unit unit) { eventPool.Emit(BattleEvent.ON_UNIT_BORN,unit); if (!(unit is Character ch) || ch.ShouldPlayBornAudioSignal()) PlayAudioSignal("ON_UNIT_BORN",unit,true); eventPool.Emit(BattleEvent.ON_UNIT_POST_BORN,unit); }
    [Rva(0x663e20)] public void OnUnitFinished(Unit unit, Entity.FinishReason reason) { eventPool.Emit(BattleEvent.ON_UNIT_FINISH,unit); if (reason == Entity.FinishReason.WITHDRAW) PlayAudioSignal("ON_CHARACTER_WITHDRAW",unit,false); else if (Entity.IfReasonIsDeath(reason)) PlayAudioSignal("ON_UNIT_DEAD",unit,false); }
    [Rva(0x661300)] public void OnCharacterLocate(Character character) { eventPool.Emit(BattleEvent.ON_CHARACTER_LOCATE,character);PlayAudioSignal("ON_CHARACTER_LOCATE",character,true); }
    [Rva(0x661130)] public void OnCharacterFinished(Character character, Entity.FinishReason reason) {
        if (gameMode != null)
            gameMode.OnCharacterFinished(character, reason);
        var deck = GetDeck(character);
        if (character == null || deck == null || reason == Entity.FinishReason.RESPAWN_SELF ||
            reason == Entity.FinishReason.MOVE_LIKE_RESPAWN_SELF)
            return;
        deck.RecycleCard(character.cardUid);
        if (character.data.isPredefined && !character.data.isToken && character.data.tokenOrHostUniqueId != 0)
            deck.RecycleTokenCard(character.data.tokenOrHostUniqueId);
    }
    [Rva(0x665630)] public void RecycleCard(Character character) { throw new NoImpl(0x665630); }
    [Rva(0x661070)] public void OnCharacterAtkOrCbt(Character character) { eventPool.Emit(BattleEvent.ON_CHARACTER_ATK_OR_CBT,character); }
    [Rva(0x661930)] public void OnDummyTouchedToTile(Character character, Tile tile) { throw new NoImpl(0x661930); }
    [Rva(0x661a30)] public void OnDummyTouchedToTile(Character character, Tile tile, Vector3 dummyPos) { throw new NoImpl(0x661a30); }
    [Rva(0x65c4d0)] public bool Hook_OnDummyDragging() { throw new NoImpl(0x65c4d0); }
    [Rva(0x661e50)] public void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { if (gameMode != null) gameMode.OnEnemyFinished(enemy,reason); if (enemy.isGiantBoss && enemy.isBoss) gridRangeDrawer.ResetGiantBossLocateRange(); }
    [Rva(0x661f90)] public void OnEnemyReachedExit(Enemy enemy, Tile tile) { gameMode.OnEnemyReachExit(enemy,tile);eventPool.Emit(BattleEvent.ON_ENEMY_REACHED_EXIT,enemy);if(!gameMode.HookEnemyReachedExitAudio(enemy))_PlayBattle("ON_ENEMY_REACHED_EXIT",enemy,null); }
    [Rva(0x6624b0)] public void OnEnemyRecycled(Enemy enemy) { eventPool.Emit(BattleEvent.ON_ENEMY_RECYCLED,enemy); }
    [Rva(0x660f00)] public void OnBossEnter(Enemy enemy) { eventPool.Emit((BattleEvent)9,enemy);_PlayBattle("ON_BOSS_ENTER",enemy,enemy.id);if(enemy.isGiantBoss && !enemy.disableRenderLocateRange)gridRangeDrawer.RecordGiantBossLocateRange(enemy.locateRange); }
    [Rva(0x662570)] public void OnGiantBossHudUsed(IUseGiantBossInfoPanel target) { throw new NoImpl(0x662570); }
    [Rva(0x662940)] public void OnPredefinedLocationReached(object info) { throw new NoImpl(0x662940); }
    [Rva(0x673f70)] public void _PlayBattle(string signal, Entity source, string subSignal) { if(source!=null && !CameraController.instance.CheckSameLayer(source.mapLayer))return;TorappuAudio.PlayBattle(signal,subSignal); }
    [Rva(0x6732f0)] public void _OnPauseToggled(bool isPaused) { throw new NoImpl(0x6732f0); }
    [Rva(0x6733d0)] public void _OnSpeedLevelChanged(SpeedLevel level) { throw new NoImpl(0x6733d0); }
    [Rva(0x664160)] public void OnWaveWillStart(LevelData.WaveData wave) { m_gameMode.OnWaveWillStart(wave); eventPool.Emit(BattleEvent.ON_WAVE_WILL_START, wave.preDelay); }
    [Rva(0x663fa0)] public void OnWaveWillFinish(LevelData.WaveData wave) { m_gameMode.OnWaveWillFinish(wave); eventPool.Emit(BattleEvent.ON_WAVE_WILL_FINISH, wave.postDelay); }
    [Rva(0x662ca0)] public void OnSpecialUITrigger(object param) { throw new NoImpl(0x662ca0); }
    [Rva(0x6737c0)] public PlayerBattleRank _ParseBattleRank() { throw new NoImpl(0x6737c0); }
    [Rva(0x66cfe0)] public Character _CreatePredefinedCharacter(LevelData.PredefinedData.PredefinedCharacter slot, bool isToken, out bool isExcluded) { throw new NoImpl(0x66cfe0); }
    [Rva(0x676480)] public void _WithdrawPredefinedCharacter(LevelData.PredefinedData.PredefinedCharacter slot) { throw new NoImpl(0x676480); }
    [Rva(0x674420)] public void _PreprocessPredefinedCharacter(BattleCharacterData data, bool isToken, out bool isExcluded) { throw new NoImpl(0x674420); }
    [Rva(0x671f30)] public void _LoadPredefinedData(LevelData.PredefinedData predefines) { throw new NoImpl(0x671f30); }
    [Rva(0x66ff10)] public void _InitRunes(IRuneDataHolder runeInput, IList<LegacyInLevelRuneData> legacyRunes, LevelData.Difficulty difficulty) { throw new NoImpl(0x66ff10); }
    [Rva(0x66cbc0)] public void _CreateAndInitGlobalBuffs(IList<LevelData.GlobalBuffData> data) { throw new NoImpl(0x66cbc0); }
    [Rva(0x652ae0)] public GlobalBuff CreateAndInitGlobalBuff(LevelData.GlobalBuffData globalBuffData) { throw new NoImpl(0x652ae0); }
    [Rva(0x6527e0)] public GlobalBuff CreateAndAttachAllUnitGlobalBuff(LevelData.GlobalBuffData globalBuffData) { throw new NoImpl(0x6527e0); }
    [Rva(0x65b6a0)] public GlobalBuff GetFirstGlobalBuffByKey(string key) { throw new NoImpl(0x65b6a0); }
    [Rva(0x66cec0)] public void _CreateAndInitGlobalEnvSystem(IList<GlobalEnvSystemData> globalEnvSystemData) { throw new NoImpl(0x66cec0); }
    [Rva(0x651b10)] public void ClearRunTimeData() { throw new NoImpl(0x651b10); }
    [Rva(0x666e80)] public void ResetCoroutineSimulator() { throw new NoImpl(0x666e80); }
    [Rva(0x66c680)] public void _ClearResourcesInHolder() { throw new NoImpl(0x66c680); }
    [Rva(0x666f80)] public void ResetGlobalBuff() { throw new NoImpl(0x666f80); }
    [Rva(0x666180)] public void RemoveGlobalBuff(uint instanceUid) { throw new NoImpl(0x666180); }
    [Rva(0x665f50)] public void RemoveGlobalBuffByAlias(string alias) { throw new NoImpl(0x665f50); }
    [Rva(0x674da0)] public void _ResetGlobalBuffStatics() { throw new NoImpl(0x674da0); }
    [Rva(0x653210)] public Deck.Card.CardBuff CreateCardBuffWithBlackboardByCardBuffKey(string cardBuffKey, Blackboard blackboard, Deck.Card card, Deck.Card.CardBuff.LifeType lifeType, bool isRatio) {
        var respawn = Deck.Card.RuntimeRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio);
        var remaining = Deck.Card.RemainingRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio);
        var cost = Deck.Card.RuntimeCostModifier.CreateRuntimeModifier(blackboard);
        var misc = Deck.Card.MiscSettingModifier.CreateRuntimeModifier(blackboard);
        string anim = blackboard.GetStringOrDefault("card_anim", string.Empty, false);
        var modifiers = new Deck.Card.CardBuffModifier[] { cost, respawn, remaining, misc };
        return new Deck.Card.CardBuff(cardBuffKey, lifeType, anim, modifiers);
    }
    [Rva(0x653520)] public Deck.Card.CardBuff CreateCardBuffWithBlackboard(Buff sourceBuff, Blackboard blackboard, Deck.Card card, Deck.Card.CardBuff.LifeType lifeType, bool isRatio, string key) {
        var respawn = Deck.Card.RuntimeRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio);
        var remaining = Deck.Card.RemainingRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio);
        var cost = Deck.Card.RuntimeCostModifier.CreateRuntimeModifier(blackboard);
        var misc = Deck.Card.MiscSettingModifier.CreateRuntimeModifier(blackboard);
        string anim = blackboard.GetStringOrDefault("card_anim", string.Empty, false);
        var modifiers = new Deck.Card.CardBuffModifier[] { cost, respawn, remaining, misc };
        return card.CreateCardBuffByBuff(sourceBuff, lifeType, key, anim, modifiers);
    }
    [Rva(0x652ef0)] public Deck.Card.CardBuff CreateCardBuffByCardWithBlackboard(Deck.Card sourceCard, Blackboard blackboard, Deck.Card card, Deck.Card.CardBuff.LifeType lifeType, bool isRatio, string key) { { var respawn = Deck.Card.RuntimeRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio); var remain = Deck.Card.RemainingRespawnTimeModifier.CreateRuntimeModifier(blackboard, isRatio); var cost = Deck.Card.RuntimeCostModifier.CreateRuntimeModifier(blackboard); var misc = Deck.Card.MiscSettingModifier.CreateRuntimeModifier(blackboard); var anim = blackboard.GetStringOrDefault("card_anim", string.Empty, false); return card.CreateCardBuffByCard(sourceCard, lifeType, key, anim, new Deck.Card.CardBuffModifier[] { cost, respawn, remain, misc }); } }
    [Rva(0x6507a0)] public void AddDeckBuff(Deck.Card card, DeckBuff deckBuff, Blackboard nullableBlackboard) { card.AddDeckBuff(deckBuff,nullableBlackboard); }
    [Rva(0x675970)] public void _SwitchState(State newState, State oldState) { throw new NoImpl(0x675970); }
    [Rva(0x674cf0)] public void _RegisterModules() { throw new NoImpl(0x674cf0); }
    [Rva(0x675fe0)] public void _UpdateGameInfo(FP deltaTime) { throw new NoImpl(0x675fe0); }
    [Rva(0x676100)] public void _UpdatePlayerOrReplayInput() { throw new NoImpl(0x676100); }
    [Rva(0x66f5f0)] public IEnumerable<SchedulerPreInitInfo> _GetSubSchedulers() { throw new NoImpl(0x66f5f0); }
    [Rva(0x675a80)] public static void _TryAutoStartBuffActionTrace_EditorOnly() { }
    [Rva(0x6702f0)] public void _LoadGameInternal(List<BattlePlayerData> playerDataList, LevelData levelData, MapData mapData, LevelData.Difficulty difficulty, int randomSeed) { throw new NoImpl(0x6702f0); }
    [Rva(0x65d610)] public void LoadGameWithRune(List<BattlePlayerData> playerDataList, LevelData levelData, MapData mapData, LevelData.Difficulty difficulty, IRuneDataHolder runeInput, out LevelData.Options levelOptions, out Torappu.Battle.Runes.Rune.RuneLevelExtraOutput runeExtraData) { throw new NoImpl(0x65d610); }
    [Rva(0x66ebc0)] public void _GenerateDeckDict(ref List<BattlePlayerData> playerDataList, LevelData levelData) { throw new NoImpl(0x66ebc0); }
    [Rva(0x672b80)] public void _MergeDeckModifiers(ref List<BattlePlayerData> playerDataList) { throw new NoImpl(0x672b80); }
    [Rva(0x6740c0)] public void _PostProcessCharacters() { throw new NoImpl(0x6740c0); }
    [Rva(0x66f700)] public void _InitCameraAndMapEffects(MapData mapData, Map map, IList<GridPosition> extraDisableLocations) { throw new NoImpl(0x66f700); }
    [Rva(0x66f350)] public string _GetFinalCameraEffect(string originCameraEffect) { throw new NoImpl(0x66f350); }
    [Rva(0x66d5a0)] public bool _DoApplyGlobalModifier(ref Modifier modifier, Entity source) { throw new NoImpl(0x66d5a0); }
    [Rva(0x66c090)] public bool _ApplyGlobalModifier(ref Modifier modifier, Entity source) { throw new NoImpl(0x66c090); }
    [Rva(0x673100)] public void _OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0x673100); }
    [Rva(0x66fca0)] public bool _InitPostprocessSettings(CameraController.PostprocessMask mask) { throw new NoImpl(0x66fca0); }
    [Rva(0x671d50)] public void _LoadPools() { throw new NoImpl(0x671d50); }
    [Rva(0x651480)] public override void Awake() { throw new NoImpl(0x651480); }
    [Rva(0x66bb50)] public void Update() { int max = state == State.INITED_BUT_NOT_START ? 2 : state == State.PLAYING ? 1 : 0; for (int i = 0; i < max && m_paddingPools.Count != 0; ++i) { while (m_paddingPools.Count > 0) { var cfg = m_paddingPools.Dequeue(); if (Torappu.ObjectPool.PoolManager.ContainsPool(cfg.assetName)) continue; Torappu.ObjectPool.PoolManager.LoadPool(cfg); break; } } if (isPlaying && !isPaused) m_realPlayTime = Time.unscaledDeltaTime + m_realPlayTime; }
    [Rva(0x65cee0)] public void LateUpdate() { if (!SpineAnimatorBatchUpdater.s_enabled) return; SpineAnimatorBatchUpdater.FlushMesh(); var m = m_spineOutlineManager; if (m.m_isEnabled) foreach (var option in m.m_options.Values) { option.UpdateOutlineOption(null,false); option.DoLateUpdate(); } }
    [Rva(0x65a9d0)] public void FixedUpdate() { if(isPlaying && (Torappu.Config.DynamicConfig.instance.alwaysMoveNextWhenPause || !isPaused)){m_tick??=OnTick;m_gameMode.Tick(m_tick);} }
    [Rva(0x662d60)] public void OnTick() { throw new NoImpl(0x662d60); }
    [Rva(0x662630)] public override void OnInit() { throw new NoImpl(0x662630); }
    [Rva(0x6689b0)] public void ShowSubLevelScene(int index) { throw new NoImpl(0x6689b0); }
    [Rva(0x6518e0)] public bool CheckEnemyCanExit(Enemy enemy) { throw new NoImpl(0x6518e0); }
    [Rva(0x65d0f0)] public static IEnumerator LiteDisposeBattle(Coroutine showMaskCoro, LatchUtils.InvokeWhenUnlock enableNextScene) { throw new NoImpl(0x65d0f0); }
    [Rva(0x651e30)] public void ClearTweensIfNecessary() { throw new NoImpl(0x651e30); }
    [Rva(0x66c8c0)] public void _ClearStaticVariables() { throw new NoImpl(0x66c8c0); }
    [Rva(0x659d10)] public void DoNoDestroyRelease(bool clearAll) { throw new NoImpl(0x659d10); }
    [Rva(0x6613f0)] public override void OnDestroy() { throw new NoImpl(0x6613f0); }
    public TSingleton GetOrCreateSingleton<TSingleton, THost>(Func<TSingleton> creator) where TSingleton : class where THost : SingletonMonoBehaviour<THost>, ISingletonMonoHost { return m_singletonHost.GetOrCreate(creator); }
    [Rva(0x650ff0)] public static TargetingPoolRef<HashSet<GridPosition>> AllocateSearchGridSet_DISPOSE(out HashSet<GridPosition> result) { return s_searchGridSetPool.Allocate(out result); }
    [Rva(0x651120)] public static TargetingPoolRef<HashSet<uint>> AllocateSelectedUidSet_DISPOSE(out HashSet<uint> result) { return s_selectedUidSetPool.Allocate(out result); }
    [Rva(0x650a90)] public static TargetingPoolRef<List<Collider2D>> AllocateColliderList_DISPOSE(out List<Collider2D> result) { return s_colliderListPool.Allocate(out result); }
    [Rva(0x650cc0)] public static TargetingPoolRef<PriorityQueue<FilterUtil.WeightedTarget<Entity>>> AllocateEntityWeightQueue_DISPOSE(out PriorityQueue<FilterUtil.WeightedTarget<Entity>> result) { return s_entityWeightQueuePool.Allocate(out result); }
    [Rva(0x651350)] public static TargetingPoolRef<PriorityQueue<FilterUtil.WeightedTarget<Tile>>> AllocateTileWeightQueue_DISPOSE(out PriorityQueue<FilterUtil.WeightedTarget<Tile>> result) { return s_tileWeightQueuePool.Allocate(out result); }
    [Rva(0x674e60)] public static void _ResetTargetingPools() { throw new NoImpl(0x674e60); }
    static BattleController() { } // .cctor 0x6765c0: static data is imported from original memory
    [Rva(0x66b490)] public void _StartGame_b__400_0() { throw new NoImpl(0x66b490); }
    [Rva(0x66b850)] public void __InitRunes_b__583_0(RuneData runeData) { throw new NoImpl(0x66b850); }
    [Rva(0x66b850)] public void __InitRunes_b__583_1(RuneData runeData) { throw new NoImpl(0x66b850); }

    public enum State
    {
        NONE = 0,
        INITED_BUT_NOT_START = 1,
        PLAYING = 2,
        FINISHED = 3,
    }

    public enum GameResult
    {
        NOT_YET = 0,
        WIN = 1,
        LOSE = 2,
    }

    public partial class ReplayController
    {
        public bool m_isEarlyFinished;
        public Options m_options;
        public BattleLogger.Journal m_journal;
        public Queue<BattleLogger.LogItem> m_pendingLogs;
        public List<BattleLogger.LogItem> m_readyLogs;
        public FP m_playTimeCheckCorrection;

        public bool isEnabled { get; set; }
        public int savedRemainingLifePoint
        {
            [Rva(0x53eba0)] get { throw new NoImpl(0x53eba0); }
        }
        public bool hasUnsyncLogs
        {
            [Rva(0x693120)] get { throw new NoImpl(0x693120); }
        }
        [Rva(0x692ef0)] public ReplayController(BattleLogger.Journal journal, Options options) { throw new NoImpl(0x692ef0); }
        [Rva(0x692530)] public void Tick(FP playTime) { throw new NoImpl(0x692530); }
        [Rva(0x6924a0)] public void Cancel() { throw new NoImpl(0x6924a0); }
        [Rva(0x692910)] public bool _TryExecuteOperation(BattleLogger.LogItem log, ref int indexInReadyLogsQueue) { throw new NoImpl(0x692910); }
        protected ReplayController() { } // Placeholder: for subclasses and for loading snapshots

        public partial struct Options
        {
            public static Options DEFAULT;
            public bool retryFailedLogs;
            public bool manualTrigSkill;

            static Options() { } // .cctor 0x6d2760: static data is imported from original memory
        }
    }

    public partial class PlayerOperationQueue
    {
        public bool m_shouldQueueOps;
        public BattleController m_controller;
        public Queue<OperationEntry> m_queue;

        public bool shouldQueueOps
        {
            [Rva(0x5244c0)] get { return m_shouldQueueOps; }
            [Rva(0x5245a0)] set { m_shouldQueueOps = value; }
        }
        [Rva(0x6d3040)] public PlayerOperationQueue(BattleController controller, bool shouldQueueOps) { throw new NoImpl(0x6d3040); }
        [Rva(0x6d2bb0)] public void Clear() { throw new NoImpl(0x6d2bb0); }
        [Rva(0x6d27b0)] public bool AppendSpawn(uint uniqueId, SharedConsts.Direction direction, Tile tile, PlayerSide side) { OperationEntry e=default;e.opType=PlayerOperationType.SPAWN;e.target=new TargetUnion(uniqueId);e.direction=direction;e.tile=tile;e.side=side;if(!m_shouldQueueOps)return _DoExecuteOperation(ref e);m_queue.Enqueue(e);return true; }
        [Rva(0x6d2a70)] public bool AppendWithdraw(Character target, PlayerSide side) { OperationEntry e = default; e.opType = PlayerOperationType.WITHDRAW; e.target = new TargetUnion(target); e.side = side; if (!m_shouldQueueOps) return _DoExecuteOperation(ref e); m_queue.Enqueue(e); return true; }
        [Rva(0x6d2910)] public bool AppendTrigSkill(Character target, PlayerSide side, string extraInfo) { OperationEntry e=default;e.opType=PlayerOperationType.SKILL;e.target=new TargetUnion(target);e.side=side;e.extraInfo=extraInfo;if(!m_shouldQueueOps)return _DoExecuteOperation(ref e);m_queue.Enqueue(e);return true; }
        [Rva(0x6d2c00)] public void Drain() {
            while (m_queue.Count > 0)
            {
                var entry = m_queue.Dequeue();
                _DoExecuteOperation(ref entry);
            }
        }
        [Rva(0x6d2e70)] public bool _DoExecuteOperation(ref OperationEntry entry) {
            switch (entry.opType)
            {
                case PlayerOperationType.SPAWN:
                    return m_controller._SpawnInternal(entry.target.uniqueId, entry.direction, entry.tile, true, true, entry.side);
                case PlayerOperationType.WITHDRAW:
                    return m_controller._WithdrawInternal(entry.target.target.Lock(), entry.side);
                case PlayerOperationType.SKILL:
                    return m_controller._OpTrigSkillInternal(entry.target.target.Lock(), false, entry.side, entry.extraInfo);
                default:
                    DLog.LogError(string.Concat("Invalid PlayerOperationType: ", entry.opType.ToString()));
                    return false;
            }
        }
        protected PlayerOperationQueue() { } // Placeholder: for subclasses and for loading snapshots

        public partial struct TargetUnion
        {
            public ObjectPtr<Character> target;
            public uint uniqueId;

            [Rva(0x6d3330)] public TargetUnion(Character target_) : this() { uniqueId = 0; target = target_; }
            [Rva(0x539a00)] public TargetUnion(ObjectPtr<Character> target_) : this() { throw new NoImpl(0x539a00); }
            [Rva(0x6d33a0)] public TargetUnion(uint uniqueId_) : this() { target = null; uniqueId = uniqueId_; }
        }

        public partial struct OperationEntry
        {
            public PlayerOperationType opType;
            public TargetUnion target;
            public SharedConsts.Direction direction;
            public Tile tile;
            public PlayerSide side;
            public string extraInfo;

            [Rva(0x6d2720)] public Character GetTargetOrNull() { throw new NoImpl(0x6d2720); }
        }
    }

    public partial class FrameData
    {
        public Queue<Operation> opQueue;

        [Rva(0x6d1bb0)] public void AppendWithdraw(BattleCharacterData.Signiture sig, GridPosition pos, PlayerSide side) { throw new NoImpl(0x6d1bb0); }
        [Rva(0x6d1ad0)] public void AppendSpawn(BattleCharacterData.Signiture sig, SharedConsts.Direction direction, GridPosition pos, PlayerSide side) { throw new NoImpl(0x6d1ad0); }
        [Rva(0x6d19f0)] public void AppendSkill(BattleCharacterData.Signiture sig, GridPosition pos, PlayerSide side) { throw new NoImpl(0x6d19f0); }
        [Rva(0x6d1840)] public void AppendCheat(BattleCharacterData.Signiture sig, PlayerSide side) { throw new NoImpl(0x6d1840); }
        [Rva(0x6d1910)] public void AppendCheat(BattleCharacterData.Signiture sig, PlayerSide side, GridPosition grid, SharedConsts.Direction dir) { throw new NoImpl(0x6d1910); }
        [Rva(0x6d1e60)] public void Reset() { throw new NoImpl(0x6d1e60); }
        [Rva(0x6d1c90)] public void DumpToPlayerOpQueue(PlayerOperationQueue target) { throw new NoImpl(0x6d1c90); }
        [Rva(0x6d1eb0)] public FrameData() { throw new NoImpl(0x6d1eb0); }

        public partial struct Operation
        {
            public PlayerOperationType op;
            public BattleCharacterData.Signiture signiture;
            public SharedConsts.Direction direction;
            public GridPosition pos;
            public PlayerSide side;

        }
    }

    public partial struct CostTimerModifier : IComparable<CostTimerModifier>
    {
        public ObjectPtr<Entity> source;
        public float value;
        public int priority;
        public bool costAddLocked;

        [Rva(0x6d1830)] public int CompareTo(CostTimerModifier other) { throw new NoImpl(0x6d1830); }
    }

    public partial class SingletonHost : IDisposable
    {
        public Dictionary<Type, object> m_instStore;

        public T GetOrCreate<T>(Func<T> creator) where T : class { if (m_instStore == null) return null; var key = typeof(T); if (!m_instStore.TryGetValue(key, out object inst)) { inst = creator(); m_instStore[key] = inst; } return inst as T; }
        [Rva(0x6d3100)] public void Dispose() { throw new NoImpl(0x6d3100); }
        [Rva(0x6d32a0)] public SingletonHost() { throw new NoImpl(0x6d32a0); }
    }

    public sealed partial class TargetingCollectionPool<T> where T : class, new()
    {
        public Action<T> m_reset;
        public Hypergryph.ToolKits.LocalGenericPool<T> m_pool;

        public TargetingCollectionPool(Action<T> reset) { throw new NoImpl(0x0); }
        public TargetingPoolRef<T> Allocate(out T result) { if (Torappu.Config.DynamicConfig.instance.enableListPool) { result = m_pool.Get(); return new TargetingPoolRef<T> { m_pool = m_pool, m_collection = result }; } result = new T(); return default; }
        public void Reset() { throw new NoImpl(0x0); }
        protected TargetingCollectionPool() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial struct TargetingPoolRef<T> : IDisposable where T : class, new()
    {
        public Hypergryph.ToolKits.LocalGenericPool<T> m_pool;
        public T m_collection;

        public TargetingPoolRef(Hypergryph.ToolKits.LocalGenericPool<T> pool, T collection) : this() { throw new NoImpl(0x0); }
        public void Dispose() { if (m_collection == null) return; m_pool.Release(m_collection); m_collection = null; m_pool = null; }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<PlayerSide> __9__323_0;
        public static Comparison<PlayerSide> __9__324_0;
        public static System.Action __9__449_0;
        public static Comparison<PlayerSide> __9__607_0;
        public static Comparison<BattlePlayerData> __9__609_0;

        static __c() { } // .cctor 0x6d3d50: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x6d37f0)] public int _MarkAllPlayerActive_b__323_0(PlayerSide a, PlayerSide b) { throw new NoImpl(0x6d37f0); }
        [Rva(0x6d37f0)] public int _MarkPlayerActive_b__324_0(PlayerSide a, PlayerSide b) { throw new NoImpl(0x6d37f0); }
        [Rva(0x6d3770)] public void _CriticalAlertAndForceExit_b__449_0() { throw new NoImpl(0x6d3770); }
        [Rva(0x6d37f0)] public int _LoadGameWithRune_b__607_0(PlayerSide a, PlayerSide b) { throw new NoImpl(0x6d37f0); }
        [Rva(0x6d3800)] public int __MergeDeckModifiers_b__609_0(BattlePlayerData a, BattlePlayerData b) { throw new NoImpl(0x6d3800); }
        [Rva(0x6d39e0)] public void __cctor_b__647_0(HashSet<GridPosition> set) { set.Clear(); }
        [Rva(0x6d3a30)] public void __cctor_b__647_1(HashSet<uint> set) { set.Clear(); }
        [Rva(0x6d3a80)] public void __cctor_b__647_2(List<Collider2D> list) {
            list.Clear();
        }
        [Rva(0x6d3ae0)] public void __cctor_b__647_3(PriorityQueue<FilterUtil.WeightedTarget<Entity>> queue) {
            queue.Clear();
        }
        [Rva(0x6d3b30)] public void __cctor_b__647_4(PriorityQueue<FilterUtil.WeightedTarget<Tile>> queue) {
            queue.Clear();
        }
    }
}
