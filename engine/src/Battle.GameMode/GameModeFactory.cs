using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.GameMode;

public static partial class GameModeFactory
{
    [Rva(0xc8f770)] public static IGameMode Create(ref GameModeMeta meta) { throw new NoImpl(0xc8f770); }
    [Rva(0xc900f0)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xc900f0); }
    [Rva(0xc91fb0)] public static GameObject LoadUIPlugin() { throw new NoImpl(0xc91fb0); }
    [Rva(0xc91430)] public static GameObject LoadCameraPlugin() { throw new NoImpl(0xc91430); }
    [Rva(0xc91cb0)] public static GameObject LoadTimelinePlugin() { throw new NoImpl(0xc91cb0); }
    [Rva(0xc90500)] public static List<TipData> GetLoadingTips() { throw new NoImpl(0xc90500); }
    [Rva(0xc93070)] public static List<TipData> _GetSandboxLoadingTips(string topicId) { throw new NoImpl(0xc93070); }
    [Rva(0xc92990)] public static List<TipData> _GetActMultiV3LoadingTips(string actId) { throw new NoImpl(0xc92990); }
    [Rva(0xc92bd0)] public static List<TipData> _GetArkhubLoadingTips(string actId) { throw new NoImpl(0xc92bd0); }
    [Rva(0xc92d90)] public static List<TipData> _GetEnemyDuelLoadingTips(string actId, string subModeId) { throw new NoImpl(0xc92d90); }
    [Rva(0xc93150)] public static List<TipData> _GetSandboxV3LoadingTips(string topicId) { throw new NoImpl(0xc93150); }
    [Rva(0xc93230)] public static GameObject _LoadAutoChessActUIPlugin() { throw new NoImpl(0xc93230); }

    public partial class CooperateGameMode : DefaultGameMode, IFootballMode, IMultiplayerGameMode, IGameMode
    {
        public const string FORTRESS_FIXER_KEY = "fortress_fixer";
        public static BattleOutlineConfig MULTIV2_CONFIG;
        public bool blockWaveFinished;
        public int restingTime;
        public bool skipRestStage;
        public List<string> sideSharedEnemyKeys;
        public CooperateSubMode m_curSubModeManager;
        public CooperateNormalModeManager m_normalManager;
        public CooperateFootballModeManager m_footballManager;
        public CooperateDefenceModeManager m_defenceManager;
        public CooperateSailBoatModeManager m_sailBoatManager;
        public BattleController.FrameData m_frameData;
        public uint m_lastUpdatedDummyMoveFrame;
        public Character m_cachedDummy;
        public GridPosition m_cachedDummyGrid;
        public SharedConsts.Direction m_cachedDummyDirection;
        public Torappu.Battle.Effects.Effect m_cachedDummyEffect;
        public Torappu.Battle.Cooperate.InternalState m_state;
        public Torappu.Battle.Cooperate.InternalSpeedType m_speed;
        public Torappu.Battle.Cooperate.InternalSpeedType m_cachedSpeed;
        public SubGameModeType m_subGameModeType;
        public CooperatePreProcessor m_processor;
        public bool m_isResting;
        public int m_playerSkipRestingMask;
        public Torappu.Battle.UI.Cooperate.CooperateUIPlugin m_cooperateUIPlugin;
        public Scheduler.DefaultWaveHandler m_waveHandler;
        public bool m_playerInCostRequest;
        public bool m_playerInPauseRequest;
        public bool m_speedUp;
        public bool m_mateSpeedUp;
        public bool m_isGiveUp;
        public Torappu.Battle.Cooperate.CooperateGuideOutPut m_guideOutPut;
        public Torappu.Battle.Cooperate.OnLineType m_onLineType;
        public Torappu.Battle.Cooperate.OnLineType m_mateOnLineType;
        public bool m_isSpeedChange;
        public ListDict<PlayerSide, FP> m_playerDamageMelee;
        public ListDict<PlayerSide, FP> m_playerDamageRange;
        public ListDict<PlayerSide, FP> m_playerTakeDamage;
        public ListDict<PlayerSide, FP> m_playerHeal;
        public ListDict<PlayerSide, int> m_playerDieTime;
        public ListDict<PlayerSide, int> m_playerSkill;
        public ListDict<PlayerSide, int> m_lifePointReduce;
        public Dictionary<ProfessionCategory, int> m_characterDeploy;
        public int m_giveCost;
        public int m_receiveCost;
        public CooperateCommonGlobalBuff m_commonGBuff;
        public ListDict<PlayerSide, bool> m_playerDead;
        public List<LevelData.GlobalBuffData> m_globalBuffs;
        public List<string> m_whitelistEnemies;

        public bool isInPenaltyShootout
        {
            [Rva(0xca81b0)] get { return false; }
        }
        public bool isAllyRoundInPenalty
        {
            [Rva(0xca7f50)] get { return false; }
        }
        public bool isPrepared
        {
            [Rva(0xca8380)] get { throw new NoImpl(0xca8380); }
        }
        public bool isRunning
        {
            [Rva(0xca8480)] get { throw new NoImpl(0xca8480); }
        }
        public bool isUnstable
        {
            [Rva(0xca8600)] get { throw new NoImpl(0xca8600); }
        }
        public bool isPlaying
        {
            [Rva(0xca8300)] get { throw new NoImpl(0xca8300); }
        }
        public bool m_isQuit
        {
            [Rva(0xca8680)] get { throw new NoImpl(0xca8680); }
        }
        public bool m_mateIsQuit
        {
            [Rva(0xca8710)] get { throw new NoImpl(0xca8710); }
        }
        public SubGameModeType subGameModeType
        {
            [Rva(0xca8ad0)] get { return m_subGameModeType; }
        }
        public bool isResting
        {
            [Rva(0xca8400)] get { return m_isResting; }
        }
        public bool isSpeedUp
        {
            [Rva(0xca8510)] get { throw new NoImpl(0xca8510); }
        }
        public Torappu.Battle.Cooperate.InternalState state
        {
            [Rva(0xca8a50)] get { return m_state; }
        }
        public bool isFail
        {
            [Rva(0xca7fc0)] get { throw new NoImpl(0xca7fc0); }
        }
        public Torappu.Battle.Cooperate.CooperateGuideOutPut guideOutPut
        {
            [Rva(0xca7e30)] get { return m_guideOutPut; }
        }
        public CooperateNormalModeManager normalMgr
        {
            [Rva(0xca87a0)] get { return m_normalManager; }
        }
        public CooperateDefenceModeManager defenceMgr
        {
            [Rva(0xca7c50)] get { return m_defenceManager; }
        }
        public CooperateFootballModeManager footballMgr
        {
            [Rva(0xca7d40)] get { return m_footballManager; }
        }
        public CooperateSailBoatModeManager sailBoatMgr
        {
            [Rva(0xca89d0)] get { return m_sailBoatManager; }
        }
        public bool playerInPauseRequest
        {
            [Rva(0xca8950)] get { return m_playerInPauseRequest; }
            [Rva(0xca8d60)] set { throw new NoImpl(0xca8d60); }
        }
        public bool isInPause
        {
            [Rva(0xca80d0)] get { throw new NoImpl(0xca80d0); }
        }
        public bool playerInCostRequest
        {
            [Rva(0xca88d0)] get { return m_playerInCostRequest; }
            [Rva(0xca8cd0)] set { m_playerInCostRequest = value; }
        }
        public bool isGiveUp
        {
            [Rva(0xca8050)] get { return m_isGiveUp; }
            [Rva(0xca8c40)] set { m_isGiveUp = value; }
        }
        public CooperatePreProcessor coopProcessor
        {
            [Rva(0xca7b80)] get { throw new NoImpl(0xca7b80); }
        }
        public override bool allowManualTick
        {
            [Rva(0xca7aa0)] get { return true; }
        }
        public override bool isOnline
        {
            [Rva(0xca8290)] get { return true; }
        }
        public override bool isLargeMap
        {
            [Rva(0xca8220)] get { return true; }
        }
        public override bool enableHudSlowTicker
        {
            [Rva(0xca7cd0)] get { return true; }
        }
        public override bool allowPoolManagerUnload
        {
            [Rva(0xca7b10)] get { return true; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xca7eb0)] get { throw new NoImpl(0xca7eb0); }
        }
        public override bool isSupportSlowMotion
        {
            [Rva(0xca8590)] get { return false; }
        }
        public override BattleOutlineConfig outlineConfig
        {
            [Rva(0xca8820)] get { throw new NoImpl(0xca8820); }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xca7dc0)] get { throw new NoImpl(0xca7dc0); }
        }
        public override bool HookGetNextWave
        {
            [Rva(0xca79f0)] get { throw new NoImpl(0xca79f0); }
        }
        public Scheduler.DefaultWaveHandler waveHandler
        {
            [Rva(0xca8b50)] get { throw new NoImpl(0xca8b50); }
        }
        [Rva(0xca0410)] public void OnFootballManualTick(FP deltaTime) { throw new NoImpl(0xca0410); }
        [Rva(0xc9e260)] public void InitFootball(Vector2 position, FootballEnemy enemy) { throw new NoImpl(0xc9e260); }
        [Rva(0xc9ecf0)] public void LandFootball(Vector2 position, bool force) { throw new NoImpl(0xc9ecf0); }
        [Rva(0xc9f470)] public void OnAllyHoldFootball(FP holdingFootballRemainTime, Tile tile, PlayerSide playerSide) { throw new NoImpl(0xc9f470); }
        [Rva(0xc9d190)] public int GetGoal(SideTypeIndex side) { throw new NoImpl(0xc9d190); }
        [Rva(0xca0a00)] public void OnScoreAGoal(SideTypeIndex sideTypeIndex, int value) { throw new NoImpl(0xca0a00); }
        [Rva(0xca0ac0)] public void OnScoreFinished() { throw new NoImpl(0xca0ac0); }
        [Rva(0xca04b0)] public void OnHoldFootball(Tile tile, PlayerSide playerSide) { }
        [Rva(0xc9b620)] public bool CheckInWaitingForWaveStart() { return false; }
        [Rva(0xca2590)] public void SetReady() { throw new NoImpl(0xca2590); }
        [Rva(0xca2510)] public void SetPrepared() { throw new NoImpl(0xca2510); }
        [Rva(0xca2490)] public void SetPlaying() { throw new NoImpl(0xca2490); }
        [Rva(0xca2610)] public void SetUnstable() { throw new NoImpl(0xca2610); }
        [Rva(0xc9f2b0)] public bool NextFrame(bool additional) { throw new NoImpl(0xc9f2b0); }
        [Rva(0xca6270)] public void _NextFrameInPause() { throw new NoImpl(0xca6270); }
        [Rva(0xc9aad0)] public void ApplyOprt(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xc9aad0); }
        [Rva(0xca64c0)] public void _OnRevMapMarkResponse(object arg) { throw new NoImpl(0xca64c0); }
        [Rva(0xca3590)] public void _ApplyOprt_Character(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xca3590); }
        [Rva(0xca3940)] public void _ApplyOprt_DummyDragMate(Torappu.Multiplayer.GameMarkData oprt) { throw new NoImpl(0xca3940); }
        [Rva(0xca53c0)] public void _FinishDummyWhenDisable() { throw new NoImpl(0xca53c0); }
        [Rva(0xca3760)] public void _ApplyOprt_Cost(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xca3760); }
        [Rva(0xca3200)] public void _ApplyCostOprt_Receive(PlayerSide side, int status) { throw new NoImpl(0xca3200); }
        [Rva(0xca2f60)] public void _ApplyCostOprt_Accept(PlayerSide side, int status) { throw new NoImpl(0xca2f60); }
        [Rva(0xca3480)] public void _ApplyCostOprt_Refuse(PlayerSide side, int status) { throw new NoImpl(0xca3480); }
        [Rva(0xca42f0)] public void _ApplyOprt_Pause(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xca42f0); }
        [Rva(0xca47c0)] public void _ApplyPauseOprt_Receive(PlayerSide side) { throw new NoImpl(0xca47c0); }
        [Rva(0xca46d0)] public void _ApplyPauseOprt_Accept(PlayerSide side) { throw new NoImpl(0xca46d0); }
        [Rva(0xca4990)] public void _ApplyPauseOprt_Refuse(PlayerSide side) { throw new NoImpl(0xca4990); }
        [Rva(0xca4a70)] public void _ApplyPauseOprt_Resume(PlayerSide side) { throw new NoImpl(0xca4a70); }
        [Rva(0xca4060)] public void _ApplyOprt_Online(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xca4060); }
        [Rva(0xca4630)] public void _ApplyOprt_SpeedUp(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xca4630); }
        [Rva(0xca6ce0)] public void _SetPlaySpeed(PlayerSide side) { throw new NoImpl(0xca6ce0); }
        [Rva(0xca4530)] public void _ApplyOprt_SkipResting(PlayerSide side) { throw new NoImpl(0xca4530); }
        [Rva(0xca23f0)] public void SendSpeedUpRequest() { throw new NoImpl(0xca23f0); }
        [Rva(0xca2340)] public void SendPauseResponseRequest(int param) { throw new NoImpl(0xca2340); }
        [Rva(0xca2170)] public void SendCooperatePauseRequest() { throw new NoImpl(0xca2170); }
        [Rva(0xca2230)] public void SendCooperateRequest(Torappu.Multiplayer.PlayerOperator opt, int status) { throw new NoImpl(0xca2230); }
        [Rva(0xca69b0)] public void _SendDragDummyOprt(BattleCharacterData.Signiture sig, GridPosition grid, SharedConsts.Direction dir) { throw new NoImpl(0xca69b0); }
        [Rva(0xca6ac0)] public void _SendOprtCharacter(Torappu.Multiplayer.CharacterAction oprt, BattleCharacterData.Signiture sig, GridPosition grid, SharedConsts.Direction dir) { throw new NoImpl(0xca6ac0); }
        [Rva(0xc9bf30)] public void DoCostRequestLocal() { throw new NoImpl(0xc9bf30); }
        [Rva(0xca5960)] public void _HardSetPlayerSpeed(PlayerSide side, bool speedOn) { throw new NoImpl(0xca5960); }
        [Rva(0xca6610)] public void _RefreshSpeed(Torappu.Battle.Cooperate.InternalSpeedType speedType) { throw new NoImpl(0xca6610); }
        [Rva(0xca6c20)] public void _SetPauseAndSpeedStateWhenPlayerDie(PlayerSide side) { throw new NoImpl(0xca6c20); }
        [Rva(0xc9c460)] public Torappu.Battle.Cooperate.CooperateGuideOutPut FetchMultiGuideOutPut() { throw new NoImpl(0xc9c460); }
        [Rva(0xc9d230)] public int GetHpForGameCheck() { throw new NoImpl(0xc9d230); }
        [Rva(0xc9f790)] public IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xc9f790); }
        [Rva(0xc9edb0)] public void MakePlayerCharacterRevive(PlayerSide side) { throw new NoImpl(0xc9edb0); }
        [Rva(0xc9f670)] public bool OnBeforeEnemyReachExit(Enemy enemy) { throw new NoImpl(0xc9f670); }
        [Rva(0xca1e20)] public bool ReplaceActionKey(string key) { throw new NoImpl(0xca1e20); }
        [Rva(0xca1cb0)] public void RecordDefenceBossStatus(FP hp, FP maxHp) { throw new NoImpl(0xca1cb0); }
        [Rva(0xc9b9b0)] public void ClearUnitsOnStageEnd() { throw new NoImpl(0xc9b9b0); }
        [Rva(0xc9eb50)] public void KillUnit(Unit unit) { throw new NoImpl(0xc9eb50); }
        [Rva(0xc9d0b0)] public FP GetDefenceBossDamageTaking() { throw new NoImpl(0xc9d0b0); }
        [Rva(0xc9e900)] public bool IsFootballMode() { throw new NoImpl(0xc9e900); }
        [Rva(0xc9e7c0)] public bool IsDefenceMode() { throw new NoImpl(0xc9e7c0); }
        [Rva(0xc9ea30)] public bool IsNormalMode() { throw new NoImpl(0xc9ea30); }
        [Rva(0xc9eac0)] public bool IsSailBoatMode() { throw new NoImpl(0xc9eac0); }
        [Rva(0xc9e850)] public bool IsEnemyInWhiteListWhenClearByMode(string id) { throw new NoImpl(0xc9e850); }
        [Rva(0xca71f0)] public CooperateGameMode(ref GameModeMeta meta) { throw new NoImpl(0xca71f0); }
        [Rva(0xc9e100)] public override bool Hook_OnDummyDragging() { throw new NoImpl(0xc9e100); }
        [Rva(0xc9e320)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc9e320); }
        [Rva(0xca6750)] public void _RegisterEventListener() { throw new NoImpl(0xca6750); }
        [Rva(0xca6e40)] public void _UnRegisterEventListener() { throw new NoImpl(0xca6e40); }
        [Rva(0xca52e0)] public CooperateSubMode _CreateSubModeManager() { throw new NoImpl(0xca52e0); }
        [Rva(0xca55a0)] public void _GetEnemyWhitelist() { throw new NoImpl(0xca55a0); }
        [Rva(0xc9d940)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xc9d940); }
        [Rva(0xca2690)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xca2690); }
        [Rva(0xc9ddd0)] public override bool HookPlayerOp_Withdraw(Character character) { throw new NoImpl(0xc9ddd0); }
        [Rva(0xc9da10)] public override bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { throw new NoImpl(0xc9da10); }
        [Rva(0xca0b40)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xca0b40); }
        [Rva(0xca0ea0)] public override void OnUnitUnregistered(Unit unit) { throw new NoImpl(0xca0ea0); }
        [Rva(0xc9fd30)] public override void OnDummyTouchedToTile(Character character, Tile tile, Vector3 dummyPos) { throw new NoImpl(0xc9fd30); }
        [Rva(0xc9fb90)] public override void OnDummySetBodyAndFaceDirection(Character character, SharedConsts.Direction direction) { throw new NoImpl(0xc9fb90); }
        [Rva(0xc9dc30)] public override bool HookPlayerOp_TrigSkill(Character character) { throw new NoImpl(0xc9dc30); }
        [Rva(0xc9df70)] public override SpeedLevel HookSpeedLevel(SpeedLevel originSpeedLevel) { throw new NoImpl(0xc9df70); }
        [Rva(0xc9f900)] public override void OnCardSpawned(Deck.Card card, bool spawnManually) { throw new NoImpl(0xc9f900); }
        [Rva(0xc9f850)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xc9f850); }
        [Rva(0xc9b240)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xc9b240); }
        [Rva(0xca1030)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xca1030); }
        [Rva(0xc9b060)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xc9b060); }
        [Rva(0xca11b0)] public override void PreprocessPlayerData(List<BattlePlayerData> dataList) { throw new NoImpl(0xca11b0); }
        [Rva(0xca10f0)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xca10f0); }
        [Rva(0xca1960)] public override void PreprocessRuneInput(IRuneDataHolder runeInput) { throw new NoImpl(0xca1960); }
        [Rva(0xca0540)] public override void OnPlayerLifeToZero(PlayerSide side) { throw new NoImpl(0xca0540); }
        [Rva(0xc9c750)] public override void FinishGame(Action<BattleController.GameResult, bool> gameOverCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xc9c750); }
        [Rva(0xca2910)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xca2910); }
        [Rva(0xc9d5a0)] public override string GetModeTileEffect(Tile tile) { throw new NoImpl(0xc9d5a0); }
        [Rva(0xca0f70)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xca0f70); }
        [Rva(0xc9f540)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xc9f540); }
        [Rva(0xca00a0)] public override void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { throw new NoImpl(0xca00a0); }
        [Rva(0xca2a30)] public override bool TryShowTileInfoToast(Tile tile, out int id) { throw new NoImpl(0xca2a30); }
        [Rva(0xc9c980)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xc9c980); }
        [Rva(0xca2850)] public override bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xca2850); }
        [Rva(0xc9b800)] public override bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { throw new NoImpl(0xc9b800); }
        [Rva(0xca62f0)] public void _OnCharacterUseSkill(object param) { throw new NoImpl(0xca62f0); }
        [Rva(0xca5e40)] public void _MakePlayerCharacterDying(PlayerSide side) { throw new NoImpl(0xca5e40); }
        [Rva(0xca4b20)] public void _CollectModifier(object obj) { throw new NoImpl(0xca4b20); }
        [Rva(0xc9e990)] public override bool IsMultiplayerLocal() { throw new NoImpl(0xc9e990); }
        [Rva(0xca07d0)] public override void OnPostInit() { throw new NoImpl(0xca07d0); }
        [Rva(0xca2740)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xca2740); }
        [Rva(0xc9e1a0)] public void IgnorePauseRequest() { throw new NoImpl(0xc9e1a0); }
        [Rva(0xca20d0)] public void ResumePause() { throw new NoImpl(0xca20d0); }
        [Rva(0xc9cbb0)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xc9cbb0); }
        [Rva(0xc9d740)] public FP GetPlayerReviveTimePeriod() { throw new NoImpl(0xc9d740); }
        [Rva(0xc9d840)] public FP GetPlayerReviveTimeRemainingTime() { throw new NoImpl(0xc9d840); }
        [Rva(0xc9b4b0)] public override bool CheckEnemyCanExit(Enemy enemy) { throw new NoImpl(0xc9b4b0); }
        [Rva(0xc9d2e0)] public CooperateIdentityInfo GetIdentityInfo() { throw new NoImpl(0xc9d2e0); }
        [Rva(0xca5750)] public int _GetPlayerDeployCharCnt(ProfessionCategory profession) { throw new NoImpl(0xca5750); }
        [Rva(0xca5b30)] public void _LogPlayerDataOnFinishGame() { throw new NoImpl(0xca5b30); }
        [Rva(0xc9be70)] public override Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler) { throw new NoImpl(0xc9be70); }
        [Rva(0xc9d020)] public int GetCurLevel(PlayerSide side) { return 1; }
        [Rva(0xca2ee0)] public void UpgradePlayerBuffLevel(int count) { }
        [Rva(0xc9fad0)] public override void OnDestroy() { throw new NoImpl(0xc9fad0); }
        [Rva(0xca70a0)] public void _UnloadPool() { throw new NoImpl(0xca70a0); }
        [Rva(0xc9b690)] public bool CheckLastWave() { throw new NoImpl(0xc9b690); }
        [Rva(0xca1d70)] public bool RegistStageBuff(ObjectPtr<Buff> buff) { throw new NoImpl(0xca1d70); }
        [Rva(0xc9c120)] public void DoPlayerResting() { throw new NoImpl(0xc9c120); }
        [Rva(0xca08a0)] public void OnRestingFinished() { throw new NoImpl(0xca08a0); }
        [Rva(0xc9c6c0)] public float FindMaxDistance() { throw new NoImpl(0xc9c6c0); }
        [Rva(0xc9a9f0)] public void AddSharedEnemyKey(string enemyKey) { throw new NoImpl(0xc9a9f0); }
        [Rva(0xc9b410)] public bool CheckContainsEnemy(string enemyId) { throw new NoImpl(0xc9b410); }
        [Rva(0xca2030)] public void ResetTargetEnemies(string enemyId) { throw new NoImpl(0xca2030); }
        [Rva(0xc9b750)] public bool CheckPlayerDead(PlayerSide side) { throw new NoImpl(0xc9b750); }
        static CooperateGameMode() { } // .cctor 0xca7140: static data is imported from original memory
        protected CooperateGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public partial class CooperateFootballModeManager : CooperateSubMode
        {
            public const int LAND_FOOTBALL_PREDELAY = 2;
            public const int FOOTBALL_RESPAWN_COST_MULTI_CNT = 0;
            public const int FOOTBALL_RESPAWN_COST_MULTIPLIER = 1;
            public const int FOOTBALL_RESPAWN_COST_MAX_MULTIPLIER = 1;
            public CooperateGameMode m_mode;
            public SideTypeIndex m_cachedScoreSideTypeIndex;
            public ObjectPtr<FootballEnemy> m_football;
            public FP m_footballMaxPlayTime;
            public FP m_footballRemainTime;
            public FP m_holdingFootballRemainTime;
            public PlayerSide m_holdFootballPlayerSide;
            public PeriodicTimer m_landingFootballTimer;
            public Deck.Card m_landBallCard;
            public Vector2 m_targetLandPosition;
            public Vector2 m_defaultLandPosition;
            public bool m_isAllyHoldingFootball;
            public bool m_isLandingFootball;
            public bool m_hasScored;
            public int m_curWave;
            public Torappu.Battle.Effects.Effect m_cachedLandBallEffect;
            public GridPosition m_landBallOffset;
            public Blackboard m_enemyScoreBlackboard;
            public int[] scoreStatus;

            public bool hasScored
            {
                [Rva(0xcd71d0)] get { return m_hasScored; }
            }
            public FP footballMaxPlayTime
            {
                [Rva(0xcd7110)] get { return m_footballMaxPlayTime; }
            }
            public FP footballRemainTime
            {
                [Rva(0xcd7170)] get { return m_footballRemainTime; }
            }
            public SideTypeIndex cachedScoreSideTypeIndex
            {
                [Rva(0xcd70b0)] get { throw new NoImpl(0xcd70b0); }
            }
            [Rva(0xcd5120)] public override bool HookGetNextWave() { throw new NoImpl(0xcd5120); }
            [Rva(0xcd5250)] public override void Init(CooperateGameMode gameMode, LevelData levelData, ActMultiV3Data actData) { throw new NoImpl(0xcd5250); }
            [Rva(0xcd5190)] public void InitFootball(Vector2 position, FootballEnemy enemy) { throw new NoImpl(0xcd5190); }
            [Rva(0xcd6640)] public override bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xcd6640); }
            [Rva(0xcd6490)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcd6490); }
            [Rva(0xcd6410)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xcd6410); }
            [Rva(0xcd5ee0)] public override int OnGetHpForGameCheck() { throw new NoImpl(0xcd5ee0); }
            [Rva(0xcd5b90)] public void OnFootballManualTick(FP deltaTime) { throw new NoImpl(0xcd5b90); }
            [Rva(0xcd53a0)] public void LandFootball(Vector2 position, bool force) { throw new NoImpl(0xcd53a0); }
            [Rva(0xcd56c0)] public void OnAllyHoldFootball(FP holdingFootballRemainTime, Tile tile, PlayerSide playerSide) { throw new NoImpl(0xcd56c0); }
            [Rva(0xcd5f60)] public void OnScoreAGoal(SideTypeIndex sideTypeIndex, int value) { throw new NoImpl(0xcd5f60); }
            [Rva(0xcd60a0)] public void OnScoreFinished() { throw new NoImpl(0xcd60a0); }
            [Rva(0xcd5090)] public int GetGoal(SideTypeIndex side) { throw new NoImpl(0xcd5090); }
            [Rva(0xcd5ae0)] public override IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xcd5ae0); }
            [Rva(0xcd69e0)] public void _DoLandFootball() { throw new NoImpl(0xcd69e0); }
            [Rva(0xcd6b80)] public void _InitLandFootballPosition(GridPosition holdFootballGridPos) { throw new NoImpl(0xcd6b80); }
            [Rva(0xcd6d40)] public void _ProcessDeckOnScoreFinished(Deck deck) { throw new NoImpl(0xcd6d40); }
            [Rva(0xcd6ee0)] public CooperateFootballModeManager() { throw new NoImpl(0xcd6ee0); }
        }

        public enum SubGameModeType
        {
            NORMAL = 0,
            FOOTBALL = 1,
            DEFENCE = 2,
            GUIDE_NORMAL = 3,
            GUIDE_FOOTBALL = 4,
            GUIDE_FORTRESS = 5,
            SAIL_BOAT = 6,
            GUIDE_SAIL_BOAT = 7,
            ENUM = 8,
        }

        public partial struct CooperateIdentityInfo
        {
            public bool inversed;
            public string selfIdentityId;
            public string oppositeIdentityId;
            public SubGameModeType gameModeType;

        }

        public abstract partial class CooperateSubMode
        {
            [Rva(0xcdd050)] public virtual void Init(CooperateGameMode gameMode, LevelData levelData, ActMultiV3Data actData) { throw new NoImpl(0xcdd050); }
            [Rva(0xcd4560)] public virtual bool HookGetNextWave() { return false; }
            [Rva(0xcd6970)] public virtual bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xcd6970); }
            [Rva(0xcd8ad0)] public virtual void OnFinishGame() { }
            [Rva(0xcd46a0)] public virtual void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcd46a0); }
            [Rva(0xcd4640)] public virtual void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xcd4640); }
            [Rva(0xcdba80)] public virtual void OnUnitRegistered(Unit unit) { throw new NoImpl(0xcdba80); }
            [Rva(0xcdbae0)] public virtual void OnUnitUnregistered(Unit unit) { throw new NoImpl(0xcdbae0); }
            [Rva(0xcd45e0)] public virtual int OnGetHpForGameCheck() { return 0; }
            [Rva(0xcd4700)] public virtual void RegisterEventListener() { }
            [Rva(0xcd4760)] public virtual void UnRegisterEventListener() { }
            [Rva(0xcdb9c0)] public virtual void OnLateManualFrameTick() { }
            [Rva(0xcdba20)] public virtual void OnModeDestroy() { }
            [Rva(0xcdbb40)] public virtual void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xcdbb40); }
            [Rva(0xcdd0e0)] public virtual IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xcdd0e0); }
            [Rva(0xcdd170)] public CooperateSubMode() { }
        }

        public partial class CooperateNormalModeManager : CooperateSubMode
        {
            public CooperateGameMode m_mode;
            public int m_curWave;
            public int m_curStage;
            public int m_curScore;
            public Torappu.Battle.Cooperate.CoopStageType m_curStageType;
            public ObjectPtr<Buff> m_stageBuff;
            public List<string> m_targetEnemies;
            public int m_dieTime;
            public int m_hpReduceMeStage;
            public int m_hpReduceMateStage;
            public int m_hpReduceSharedStage;
            public bool m_isMeFailStage;
            public Blackboard m_restingBlackboard;

            public bool isLastWave
            {
                [Rva(0xcd9140)] get { throw new NoImpl(0xcd9140); }
            }
            public int curStage
            {
                [Rva(0xcd8f90)] get { return m_curStage; }
            }
            public int curScore
            {
                [Rva(0xcd8f30)] get { return m_curScore; }
            }
            public List<int> hpReduce
            {
                [Rva(0xcd9050)] get { throw new NoImpl(0xcd9050); }
            }
            public bool isMeFailStage
            {
                [Rva(0xcd91d0)] get { return m_isMeFailStage; }
            }
            public int dieTime
            {
                [Rva(0xcd8ff0)] get { return m_dieTime; }
            }
            [Rva(0xcd76d0)] public override bool HookGetNextWave() { return false; }
            [Rva(0xcd7730)] public override void Init(CooperateGameMode gameMode, LevelData levelData, ActMultiV3Data actData) { throw new NoImpl(0xcd7730); }
            [Rva(0xcd8630)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcd8630); }
            [Rva(0xcd8360)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xcd8360); }
            [Rva(0xcd7850)] public void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xcd7850); }
            [Rva(0xcd7ca0)] public void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { throw new NoImpl(0xcd7ca0); }
            [Rva(0xcd80d0)] public void OnPlayerLifeToZero(PlayerSide side) { throw new NoImpl(0xcd80d0); }
            [Rva(0xcd82b0)] public void OnRestingFinished() { throw new NoImpl(0xcd82b0); }
            [Rva(0xcd8190)] public bool OnRegistStageBuff(ObjectPtr<Buff> buff) { throw new NoImpl(0xcd8190); }
            [Rva(0xcd7f70)] public override void OnFinishGame() { throw new NoImpl(0xcd7f70); }
            [Rva(0xcd8020)] public override int OnGetHpForGameCheck() { throw new NoImpl(0xcd8020); }
            [Rva(0xcd7630)] public float FindMaxDistance() { throw new NoImpl(0xcd7630); }
            [Rva(0xcd7590)] public bool CheckContainsEnemy(string enemyId) { throw new NoImpl(0xcd7590); }
            [Rva(0xcd88f0)] public void ResetTargetEnemies(string enemyId) { throw new NoImpl(0xcd88f0); }
            [Rva(0xcd77e0)] public void ModifyStateType(Torappu.Battle.Cooperate.CoopStageType type) { throw new NoImpl(0xcd77e0); }
            [Rva(0xcd8b30)] public void UpdateScoreManually(int score) { throw new NoImpl(0xcd8b30); }
            [Rva(0xcd8ce0)] public void _ResetStage() { throw new NoImpl(0xcd8ce0); }
            [Rva(0xcd8be0)] public void _OnMakePlayerCharacterRevive(PlayerSide side) { throw new NoImpl(0xcd8be0); }
            [Rva(0xcd79c0)] public void OnDoPlayerResting() { throw new NoImpl(0xcd79c0); }
            [Rva(0xcd8d80)] public CooperateNormalModeManager() { throw new NoImpl(0xcd8d80); }
            [Rva(0xcd89d0)] public void _OnDoPlayerResting_b__43_0(Deck deck) { throw new NoImpl(0xcd89d0); }
        }

        public partial class CooperateDefenceModeManager : CooperateSubMode
        {
            public CooperateGameMode m_mode;
            public bool m_rechallengeCurWave;
            public int m_waveIndexInDefenceMode;
            public int m_waveFinishIndex;
            public CooperateFortressFixerBuildableChecker m_tileBuildableChecker;
            public List<GridPosition> m_pinnedTiles;
            public int m_mapWidth;
            public int m_mapHeight;
            public FP m_bossCurHp;
            public FP m_bossMaxHp;
            public bool m_waveFinishEventOn;

            public bool isLastWave
            {
                [Rva(0xcd4ee0)] get { throw new NoImpl(0xcd4ee0); }
            }
            public int curWave
            {
                [Rva(0xcd4e20)] get { return m_waveIndexInDefenceMode; }
            }
            public int fortressFinishWave
            {
                [Rva(0xcd4e80)] get { return m_waveFinishIndex; }
            }
            public FP bossCurHp
            {
                [Rva(0xcd4d60)] get { return m_bossCurHp; }
            }
            public FP bossMaxHp
            {
                [Rva(0xcd4dc0)] get { return m_bossMaxHp; }
            }
            [Rva(0xcd3a40)] public override bool HookGetNextWave() { return false; }
            [Rva(0xcd3aa0)] public override void Init(CooperateGameMode gameMode, LevelData levelData, ActMultiV3Data actData) { throw new NoImpl(0xcd3aa0); }
            [Rva(0xcd42e0)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcd42e0); }
            [Rva(0xcd4260)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xcd4260); }
            [Rva(0xcd3fd0)] public override int OnGetHpForGameCheck() { throw new NoImpl(0xcd3fd0); }
            [Rva(0xcd4460)] public override void RegisterEventListener() { throw new NoImpl(0xcd4460); }
            [Rva(0xcd47c0)] public override void UnRegisterEventListener() { throw new NoImpl(0xcd47c0); }
            [Rva(0xcd3f20)] public void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xcd3f20); }
            [Rva(0xcd40e0)] public void OnTryHookCheckWaveNotFinish(bool schedulerResult) { throw new NoImpl(0xcd40e0); }
            [Rva(0xcd4080)] public void OnRestingFinished() { }
            [Rva(0xcd3e70)] public override IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xcd3e70); }
            [Rva(0xcd43d0)] public void RecordBossStatus(FP hp, FP maxHp) { throw new NoImpl(0xcd43d0); }
            [Rva(0xcd48c0)] public void _OnUnitBorn(object arg) { throw new NoImpl(0xcd48c0); }
            [Rva(0xcd4c20)] public CooperateDefenceModeManager() { throw new NoImpl(0xcd4c20); }

            public partial class CooperateFortressFixerBuildableChecker : ITileBuildableChecker
            {
                public CooperateGameMode m_mode;

                [Rva(0xcd73b0)] public void OnInit() { throw new NoImpl(0xcd73b0); }
                [Rva(0xcd7230)] public bool IsCharacterBuildableOnTile(Tile tile, BattleCharacterData sourceData) { throw new NoImpl(0xcd7230); }
                [Rva(0xcd7530)] public CooperateFortressFixerBuildableChecker() { }
            }
        }

        public partial class CooperateSailBoatModeManager : CooperateSubMode
        {
            public CooperateGameMode m_mode;
            public BoatMoveController m_boatMoveCtrl;
            public SideTypeIndex m_cachedScoreSideTypeIndex;
            public int m_curWave;
            public int m_totalWave;
            public bool m_skipCurWave;
            public BoatSize m_sizeOfBoat;
            public Torappu.Battle.Cooperate.BoatDirection m_boatExit;
            public Torappu.Battle.Cooperate.BoatDirection m_previousExit;
            public bool m_isInTransitionRegion;
            public int m_score;
            public bool m_scoreChanged;
            public int m_scoreThroughBlock;
            public List<int> m_scoreGoalList;
            public int m_originTotalTime;
            public int m_extraTime;
            public static int MAP_SIZE_REACHABLE;
            public static int MAP_SIZE_MAX;
            public static int BOAT_EXIT_MAP_OFFSET;
            public static int BOAT_ENTER_TRAN_OFFSET;
            public static float POS_OFFSET;
            public static float MAP_START_OFFSET;

            public int score
            {
                [Rva(0xcdcfe0)] get { return m_score; }
            }
            public int originTotalTime
            {
                [Rva(0xcdcf70)] get { return m_originTotalTime; }
            }
            public int extraTime
            {
                [Rva(0xcdcf00)] get { return m_extraTime; }
            }
            public float boatMaxForce
            {
                [Rva(0xcdce30)] get { throw new NoImpl(0xcdce30); }
            }
            [Rva(0xcd9ea0)] public override void Init(CooperateGameMode gameMode, LevelData levelData, ActMultiV3Data actData) { throw new NoImpl(0xcd9ea0); }
            [Rva(0xcd9e30)] public override bool HookGetNextWave() { return false; }
            [Rva(0xcdb930)] public override bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xcdb930); }
            [Rva(0xcdb770)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xcdb770); }
            [Rva(0xcda430)] public override void OnFinishGame() { throw new NoImpl(0xcda430); }
            [Rva(0xcdb360)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcdb360); }
            [Rva(0xcdb2e0)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xcdb2e0); }
            [Rva(0xcda370)] public override IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xcda370); }
            [Rva(0xcdad80)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xcdad80); }
            [Rva(0xcdb050)] public override void OnUnitUnregistered(Unit unit) { throw new NoImpl(0xcdb050); }
            [Rva(0xcda4b0)] public override void OnLateManualFrameTick() { throw new NoImpl(0xcda4b0); }
            [Rva(0xcd9b50)] public void DoRealStart() { throw new NoImpl(0xcd9b50); }
            [Rva(0xcd92d0)] public void ApplyDamageByDir(SharedConsts.Direction dir, FP damage) { throw new NoImpl(0xcd92d0); }
            [Rva(0xcd95e0)] public void ApplyForce(Vector2 mapPos, int force) { throw new NoImpl(0xcd95e0); }
            [Rva(0xcd94b0)] public void ApplyForceDirectly(Vector2 direct, int force) { throw new NoImpl(0xcd94b0); }
            [Rva(0xcda140)] public void InverseVelocity(bool inverseX, bool inverseY, FP velocity) { throw new NoImpl(0xcda140); }
            [Rva(0xcd9d30)] public Vector2 GetVelocity() { throw new NoImpl(0xcd9d30); }
            [Rva(0xcd9230)] public void AddScore(int score) { throw new NoImpl(0xcd9230); }
            [Rva(0xcdbba0)] public void UpdateWaterFlowForce(int waterForce, int level) { throw new NoImpl(0xcdbba0); }
            [Rva(0xcd9a20)] public void AssignWaterFlowForceInterval(float waterForceInterval) { throw new NoImpl(0xcd9a20); }
            [Rva(0xcd98c0)] public void AssignScoreGoals(List<int> goals) { throw new NoImpl(0xcd98c0); }
            [Rva(0xcd9990)] public void AssignScoreThroughBlock(int score) { throw new NoImpl(0xcd9990); }
            [Rva(0xcd9810)] public void AssignGameTime(int totalTime, int extraTime) { throw new NoImpl(0xcd9810); }
            [Rva(0xcd9cb0)] public List<int> GetScoreGoals() { throw new NoImpl(0xcd9cb0); }
            [Rva(0xcd9bd0)] public Torappu.Battle.Cooperate.BoatDirection GetBoatExit() { throw new NoImpl(0xcd9bd0); }
            [Rva(0xcd9c40)] public Torappu.Battle.Cooperate.BoatDirection GetBoatPreviousExit() { throw new NoImpl(0xcd9c40); }
            [Rva(0xcdc590)] public bool _CheckExitCurMap(Vector2 boatPos) { throw new NoImpl(0xcdc590); }
            [Rva(0xcdbe40)] public Vector2 _CalcuBoatCurPos(Torappu.Battle.Cooperate.BoatDirection previousExit) { throw new NoImpl(0xcdbe40); }
            [Rva(0xcdc420)] public Torappu.Battle.Cooperate.BoatTouchMask _CheckBoatTouchBound(Vector2 boatPos) { throw new NoImpl(0xcdc420); }
            [Rva(0xcdc070)] public Torappu.Battle.Cooperate.BoatEdgeDistance _CalcuBoatEdgeDistance(Vector2 boatPos) { throw new NoImpl(0xcdc070); }
            [Rva(0xcdca60)] public void _TriggerSailBoatUIEvent() { throw new NoImpl(0xcdca60); }
            [Rva(0xcdcb40)] public void _UpdateBoatInTransitionRegion(bool isInTransitionRegion) { throw new NoImpl(0xcdcb40); }
            [Rva(0xcdc1a0)] public BoatSize _CalcuBoatSize(Vector2 centerPos) { throw new NoImpl(0xcdc1a0); }
            [Rva(0xcdc880)] public void _LogDataOnBlockStart() { throw new NoImpl(0xcdc880); }
            [Rva(0xcdc950)] public void _LogWaterForceData(int level) { throw new NoImpl(0xcdc950); }
            [Rva(0xcdac40)] public override void OnModeDestroy() { throw new NoImpl(0xcdac40); }
            [Rva(0xcdccd0)] public CooperateSailBoatModeManager() { throw new NoImpl(0xcdccd0); }
            static CooperateSailBoatModeManager() { } // .cctor 0xcdcc20: static data is imported from original memory

            public partial struct BoatSize
            {
                public Vector2 m_centerPos;
                public HashSet<Vector2Int> m_boatPosSet;

                public float up { get; set; }
                public float right { get; set; }
                public float down { get; set; }
                public float left { get; set; }
                [Rva(0xcd0a90)] public BoatSize(Vector2 centerPos, HashSet<Vector2> boatSizeList) : this() { throw new NoImpl(0xcd0a90); }
                [Rva(0xcd06a0)] public void AddBoatPos(Vector2 pos) { throw new NoImpl(0xcd06a0); }
                [Rva(0xcd0730)] public void RemoveBoatPos(Vector2 pos) { throw new NoImpl(0xcd0730); }
                [Rva(0xcd07c0)] public void _UpdateSize() { throw new NoImpl(0xcd07c0); }
            }
        }

        public partial class CooperateBoatEffectController
        {
            public float m_waterFlowSpeedFactor;
            public Vector2 m_waterFlowForceDir;
            public float m_waterFlowIntensitySpeed;
            public MeshRenderer m_meshRenderer;
            public const float WATER_RIPPLE_SCALE = 2f;
            public const float BOAT_SPEED_MAX_FAC = 0.125f;
            public float m_edgeMiddlePos;
            public float m_edgeMinPos;
            public float m_edgeMaxPos;
            public bool m_startEffPlayed;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_upEdgeEffect;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_leftEdgeEffect;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_downEdgeEffect;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_rightEdgeEffect;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_boatStartffect;
            public Torappu.Battle.Effects.SailBoatEdgeEffect m_upEffBehaviour;
            public Torappu.Battle.Effects.SailBoatEdgeEffect m_leftEffBehaviour;
            public Torappu.Battle.Effects.SailBoatEdgeEffect m_downEffBehaviour;
            public Torappu.Battle.Effects.SailBoatEdgeEffect m_rightEffBehaviour;
            public Torappu.Battle.Cooperate.BoatDirection m_boatExit;
            public Torappu.Battle.Cooperate.BoatDirection m_previousExit;
            public Vector2 m_lastRippleDir;
            public Torappu.Rendering.WaterRippleEffect m_waterRippleEff;

            [Rva(0xcd0f20)] public void OnInit(Vector2 boatMapPos, Vector2 boatInitPos, float speedFactor) { throw new NoImpl(0xcd0f20); }
            [Rva(0xcd1170)] public void OnWaveWillStart(Torappu.Battle.Cooperate.BoatDirection curExit, Torappu.Battle.Cooperate.BoatDirection previousExit, Vector2 boatPos) { throw new NoImpl(0xcd1170); }
            [Rva(0xcd23e0)] public Torappu.Battle.Effects.Effect _UpdateEdgeEffect(Torappu.Battle.Cooperate.BoatDirection dir, Vector2 boatPos) { throw new NoImpl(0xcd23e0); }
            [Rva(0xcd1690)] public void UpdateEdgePos(Vector2 deltaPos) { throw new NoImpl(0xcd1690); }
            [Rva(0xcd1c40)] public void UpdateWaterRippleEffect(Vector2 boatVelocity) { throw new NoImpl(0xcd1c40); }
            [Rva(0xcd14d0)] public void UpdateBoatEdgeDistance(Torappu.Battle.Cooperate.BoatEdgeDistance boatEdgeDistance) { throw new NoImpl(0xcd14d0); }
            [Rva(0xcd1ae0)] public void UpdateWaterFlowDir(Vector2 waterFlowDir) { throw new NoImpl(0xcd1ae0); }
            [Rva(0xcd1bc0)] public void UpdateWaterFlowLevel(int level) { throw new NoImpl(0xcd1bc0); }
            [Rva(0xcd0e90)] public void AddWaterRippleMask(Tile tile) { throw new NoImpl(0xcd0e90); }
            [Rva(0xcd1440)] public void RemoveWaterRippleMask(Tile tile) { throw new NoImpl(0xcd1440); }
            [Rva(0xcd2220)] public void _ResetEdgeEffect() { throw new NoImpl(0xcd2220); }
            [Rva(0xcd1f40)] public void _PlayStartEffect() { throw new NoImpl(0xcd1f40); }
            [Rva(0xcd1dc0)] public void _InitWaterFlow() { throw new NoImpl(0xcd1dc0); }
            [Rva(0xcd26f0)] public void _UpdateWaterFlowEffect() { throw new NoImpl(0xcd26f0); }
            [Rva(0xcd27b0)] public CooperateBoatEffectController() { throw new NoImpl(0xcd27b0); }
        }

        public partial class CooperateBoatItemsController
        {
            public int m_remainCntToRelocate;
            public Vector2 m_itemViewRange;
            public Vector2 m_itemMaxRange;
            public Vector2 m_itemCenter;
            public List<UnderWaterItem> m_randomItems;
            public Transform m_itemGroup;
            public const int RANGE_X_EXTRA = 4;
            public const int RANDOM_ITEM_CNT = 4;
            public const int FRAME_CNT_TO_RELOCATE = 30;
            public static string ITEMS_NAME_1;
            public static string ITEMS_NAME_2;

            [Rva(0xcd28a0)] public void OnInit(Vector2 boatMapPos) { throw new NoImpl(0xcd28a0); }
            [Rva(0xcd2b70)] public void UpdateAllSceneItemPos(Vector2 deltaPos) { throw new NoImpl(0xcd2b70); }
            [Rva(0xcd2ce0)] public void _InitSceneElement() { throw new NoImpl(0xcd2ce0); }
            [Rva(0xcd3290)] public void _RelocateOutOfRangeItems() { throw new NoImpl(0xcd3290); }
            [Rva(0xcd3730)] public static float _WrapAxis(float v, float c, float half) { throw new NoImpl(0xcd3730); }
            [Rva(0xcd2970)] public void OnModeDestroy() { throw new NoImpl(0xcd2970); }
            [Rva(0xcd38c0)] public CooperateBoatItemsController() { throw new NoImpl(0xcd38c0); }
            static CooperateBoatItemsController() { } // .cctor 0xcd3810: static data is imported from original memory

            public partial class UnderWaterItem
            {
                public Vector2 pos;
                public Transform obj;

                [Rva(0x52acc0)] public UnderWaterItem() { }
            }
        }

        public partial class BoatMoveController
        {
            public float m_boatAirFactor;
            public float m_boatFrictionFactor;
            public float m_boatForceInterval;
            public float m_boatExchangeDamageMax;
            public float m_boatExchangeDamageMin;
            public float m_boatExchangeForceMax;
            public float m_boatExchangeForceMin;
            public float m_boatCollisionLossSpeedFactor;
            public float m_frictionBase;
            public float m_airBase;
            public int m_mass;
            public Vector2 m_velocity;
            public Vector2 m_waterFlowForce;
            public float m_waterFlowForceInterval;
            public int m_waterFlowIntensity;
            public int m_waterForceLevel;
            public float m_deltaTime;
            public Vector2 m_boatOriginPos;
            public Vector2 m_boatCurPos;
            public Torappu.Battle.Cooperate.BoatDirection m_waterDir;
            public CooperateBoatEffectController m_boatEffCtrl;
            public CooperateBoatItemsController m_boatItemsCtrl;
            public FP[] m_dirDamageArray;
            public Vector2[] m_forceDirArray;
            public PrecisePeriodicTimer m_triggerForceTimer;
            public PrecisePeriodicTimer m_triggerWaterForceTimer;
            public const float MIN_VELOCITY = 9.99999975e-05f;
            public static string EDGE_EFFECT;

            [Rva(0xccd950)] public void OnInit(Vector2 boatMapPos, Vector2 boatCurPos, ActMultiV3Data actData) { throw new NoImpl(0xccd950); }
            [Rva(0xcce4b0)] public void OnWaveWillStart(Torappu.Battle.Cooperate.BoatDirection curExit, Torappu.Battle.Cooperate.BoatDirection previousExit, Vector2 boatPos) { throw new NoImpl(0xcce4b0); }
            [Rva(0xccddf0)] public void OnLateManualFrameTick(Torappu.Battle.Cooperate.BoatTouchMask touchMask, Torappu.Battle.Cooperate.BoatEdgeDistance boatEdgeDistance) { throw new NoImpl(0xccddf0); }
            [Rva(0xccd1f0)] public void ApplyDamageByDir(SharedConsts.Direction dir, FP damage) { throw new NoImpl(0xccd1f0); }
            [Rva(0xccd420)] public void ApplyForce(Vector2 mapPos, int force) { throw new NoImpl(0xccd420); }
            [Rva(0xccd350)] public void ApplyForceDirectly(Vector2 direct, int force) { throw new NoImpl(0xccd350); }
            [Rva(0xccd710)] public Vector2 GetVelocity() { throw new NoImpl(0xccd710); }
            [Rva(0xccd790)] public void InverseVelocity(bool inverseX, bool inverseY, FP velocity) { throw new NoImpl(0xccd790); }
            [Rva(0xcce6e0)] public void UpdateWaterFlowForce(int waterForce, int level) { throw new NoImpl(0xcce6e0); }
            [Rva(0xccd550)] public void AssignWaterFlowForceInterval(float waterForceInterval) { throw new NoImpl(0xccd550); }
            [Rva(0xccd620)] public Vector2 GetBoatCurPos() { throw new NoImpl(0xccd620); }
            [Rva(0xccd6a0)] public float GetBoatMaxForce() { throw new NoImpl(0xccd6a0); }
            [Rva(0xccd110)] public void AddWaterRippleMask(Tile tile) { throw new NoImpl(0xccd110); }
            [Rva(0xcce600)] public void RemoveWaterRippleMask(Tile tile) { throw new NoImpl(0xcce600); }
            [Rva(0xccfc10)] public void _UpdateWaterFlowForceTimer() { throw new NoImpl(0xccfc10); }
            [Rva(0xccfdc0)] public void _UpdateWaterFlowForce() { throw new NoImpl(0xccfdc0); }
            [Rva(0xcce8e0)] public void _ApplyWaterFlowForce() { throw new NoImpl(0xcce8e0); }
            [Rva(0xcce9e0)] public void _CalculateForceAndApply() { throw new NoImpl(0xcce9e0); }
            [Rva(0xcced60)] public Vector2 _GetForceByDirectionAndDamage(FP damage, Vector2 dir) { throw new NoImpl(0xcced60); }
            [Rva(0xccf1e0)] public void _ResetCachedDamage() { throw new NoImpl(0xccf1e0); }
            [Rva(0xccf4a0)] public void _UpdateAllUnitDeltaPos(Vector2 deltaPosCurFrame) { throw new NoImpl(0xccf4a0); }
            [Rva(0xccf3e0)] public void _UpdateAllRoutesOffset(Vector2 deltaPosCurFrame) { throw new NoImpl(0xccf3e0); }
            [Rva(0xcce810)] public void _ApplyForce(Vector2 force) { throw new NoImpl(0xcce810); }
            [Rva(0xccf840)] public void _UpdateVelocityAndPos(Torappu.Battle.Cooperate.BoatTouchMask touchMask) { throw new NoImpl(0xccf840); }
            [Rva(0xcceba0)] public void _DealTouchBound(Torappu.Battle.Cooperate.BoatTouchMask touchMask) { throw new NoImpl(0xcceba0); }
            [Rva(0xccef80)] public void _InitBoatMoveFactor(ActMultiV3Data actData) { throw new NoImpl(0xccef80); }
            [Rva(0xccf2f0)] public void _TriggerWaterForceChanged() { throw new NoImpl(0xccf2f0); }
            [Rva(0xccf110)] public void _LogBoatTouchBound() { throw new NoImpl(0xccf110); }
            [Rva(0xcce420)] public void OnModeDestroy() { throw new NoImpl(0xcce420); }
            [Rva(0xcd0020)] public BoatMoveController() { throw new NoImpl(0xcd0020); }
            static BoatMoveController() { } // .cctor 0xccffb0: static data is imported from original memory
        }
    }

    public partial class DefaultGameMode : IGameMode
    {
        public bool m_allowManualTick;

        public virtual bool allowManualTick
        {
            [Rva(0xce8ef0)] get { return m_allowManualTick; }
        }
        public virtual bool isOnline
        {
            [Rva(0xce94f0)] get { return false; }
        }
        public virtual bool isLargeMap
        {
            [Rva(0xce93d0)] get { return false; }
        }
        public virtual bool isMultiLayerMap
        {
            [Rva(0xce9490)] get { return false; }
        }
        public virtual bool hasExtraBuildCondition
        {
            [Rva(0xce9310)] get { return false; }
        }
        public virtual bool isSupportSlowMotion
        {
            [Rva(0xce9550)] get { return true; }
        }
        public virtual bool doDefaultSchedule
        {
            [Rva(0xce9010)] get { return true; }
        }
        public virtual bool useLevelBgm
        {
            [Rva(0xce96c0)] get { return true; }
        }
        public virtual bool isLowMemoryGameMode
        {
            [Rva(0xce9430)] get { return false; }
        }
        public virtual BattleOutlineConfig outlineConfig
        {
            [Rva(0xce95b0)] get { throw new NoImpl(0xce95b0); }
        }
        public virtual bool enableParticleEffectManager
        {
            [Rva(0xce9190)] get { return false; }
        }
        public virtual Character draggingDummy { get; set; }
        public virtual bool isInCommonGameStage
        {
            [Rva(0xce9370)] get { return true; }
        }
        public virtual bool enableHudSlowTicker
        {
            [Rva(0xce9130)] get { return false; }
        }
        public virtual bool enablePause
        {
            [Rva(0xce91f0)] get { return true; }
        }
        public virtual bool shouldExternallyDriveTileTriggers
        {
            [Rva(0xce9660)] get { return false; }
        }
        public virtual bool enableEnemyRuntimeSnapshot
        {
            [Rva(0xce90d0)] get { return false; }
        }
        public virtual bool enableSpineAnimatorBatchUpdater
        {
            [Rva(0xce9250)] get { return true; }
        }
        public virtual GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xce92b0)] get { return GameModeMeta.GameModeType.DEFAULT; }
        }
        public virtual bool allowPoolManagerUnload
        {
            [Rva(0xce8fb0)] get { return false; }
        }
        public virtual bool allowPoolManagerReleasePolicy
        {
            [Rva(0xce8f50)] get { return true; }
        }
        public virtual bool HookGetNextWave
        {
            [Rva(0xce8e30)] get { return false; }
        }
        public virtual int HookMaxUnits
        {
            [Rva(0xce8e90)] get { return 0x200; }
        }
        [Rva(0xce6160)] public virtual Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler) { throw new NoImpl(0xce6160); }
        [Rva(0xce72e0)] public virtual void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { }
        [Rva(0xce7c50)] public virtual void OnImportantRandomReset(int seed, ref IBattleRandom random) { }
        [Rva(0xce7cd0)] public virtual void OnMapRandomReset(int seed, ref IBattleRandom random) { }
        [Rva(0xce7e60)] public virtual void OnPostInit() { }
        [Rva(0xce89e0)] public virtual void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xce89e0); }
        [Rva(0xce7bf0)] public virtual void OnGameOver(ref BattleController.GameResult result) { }
        [Rva(0xce8a70)] public virtual void Tick(System.Action doDefaultTick) { if (!m_allowManualTick) doDefaultTick(); }
        [Rva(0xce7d50)] public virtual void OnModifyLifePoint(ref Modifier modifier) { }
        [Rva(0xce6970)] public virtual float GetCompleteProgress() { throw new NoImpl(0xce6970); }
        [Rva(0xce6f60)] public virtual bool HookPlayerOp_Withdraw(Character character) { return false; }
        [Rva(0xce6e60)] public virtual bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { return false; }
        [Rva(0xce6ef0)] public virtual bool HookPlayerOp_TrigSkill(Character character) { return false; }
        [Rva(0xce7120)] public virtual Tile Hook_MapGetTileFromScreenPos(Vector2 screenPos, out Vector2 mapPos) { throw new NoImpl(0xce7120); }
        [Rva(0xce7380)] public virtual bool IsHook_MapGetTileFromScreenPos() { return false; }
        [Rva(0xce82f0)] public virtual LevelData.Options PostprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xce82f0); }
        [Rva(0xce8560)] public virtual void PreprocessLevelData(LevelData levelData) { }
        [Rva(0xce8760)] public virtual void PreprocessRuneInput(IRuneDataHolder runeInput) { }
        [Rva(0xce8700)] public virtual void PreprocessRuneData(Torappu.Battle.Runes.RuneManager manager) { }
        [Rva(0xce83c0)] public virtual void PostprocessRuneExtraData(Torappu.Battle.Runes.Rune.RuneLevelExtraOutput extraData) { }
        [Rva(0xce8360)] public virtual void PostprocessMap(Map map) { }
        [Rva(0xce8640)] public virtual void PreprocessPlayerData(List<BattlePlayerData> dataList) { }
        [Rva(0xce86a0)] public virtual void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList) { }
        [Rva(0xce8480)] public virtual void PreprocessCharacterCard(BattleCharacterData data, Character character) { }
        [Rva(0xce8420)] public virtual void PreProcessDeckCards(IList<Deck.Card> cards) { }
        [Rva(0xce8880)] public virtual void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xce8880); }
        [Rva(0xce8820)] public virtual void SortDeckRuntime(Deck.Card[] cards) { }
        [Rva(0xce8500)] public virtual void PreprocessEnemy(LevelData.EnemyData data) { }
        [Rva(0xce81f0)] public virtual void OnWaveWillStart(LevelData.WaveData waveData) { }
        [Rva(0xce8190)] public virtual void OnWaveWillFinish(LevelData.WaveData waveData) { }
        [Rva(0xce8250)] public virtual void ParseBattleEvents(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0xce8250); }
        [Rva(0xce65c0)] public virtual bool GameNotFinishCondition() { return false; }
        [Rva(0xce5a00)] public virtual bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { return true; }
        [Rva(0xce5990)] public virtual bool AllowNoneBuildableType(BattleCharacterData sourceData) { return false; }
        [Rva(0xce7440)] public virtual bool IsSkillClickable() { return true; }
        [Rva(0xce6b60)] public virtual Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xce6b60); }
        [Rva(0xce6bf0)] public virtual Scheduler.SchedulerPreprocessor GetSubLevelSchedulerPreprocessor(int subIndex) { throw new NoImpl(0xce6bf0); }
        [Rva(0xce85c0)] public virtual void PreprocessLevelWithScheduler(LevelData levelData, int subIndex) { }
        [Rva(0xce6680)] public virtual List<LevelData.GlobalBuffData> GatherGlobalBuffs() { return null; }
        [Rva(0xce74a0)] public virtual bool NeedPreprocessPredefinedCharacter() { return false; }
        [Rva(0xce6fd0)] public virtual SpeedLevel HookSpeedLevel(SpeedLevel originSpeedLevel) { return originSpeedLevel; }
        [Rva(0xce7500)] public virtual void OnApplyingGlobalModifier(ref Modifier modifier) { }
        [Rva(0xce8060)] public virtual void OnUnitRegistered(Unit unit) { CreateTDynamicTreeProxyForUnit(unit); }
        [Rva(0xce5de0)] public void CreateTDynamicTreeProxyForUnit(Unit unit) {
            Vector2 center = MapUtil.MapToWorldPos(unit.mapPosition);
            TPhysic2D.TAABB bounds;
            if (unit is Enemy)
                bounds = TPhysic2D.TAABB.ENEMY_COMMON_AABB;
            else if (unit is Character)
                bounds = TPhysic2D.TAABB.CHAR_COMMON_AABB;
            else
            {
                Debug.LogError(string.Format("GameMode.OnUnitRegistered: Unsupported unit type {0}", unit.GetType()));
                return;
            }
            bounds.lowerBound = center + bounds.lowerBound;
            bounds.upperBound = center + bounds.upperBound;
            BattleController.instance.physicManager.CreateProxy(bounds, unit);
        }
        [Rva(0xce80e0)] public virtual void OnUnitUnregistered(Unit unit) { BattleController.instance.physicManager.DestroyProxy(unit); }
        [Rva(0xce76a0)] public virtual void OnCharacterFinished(Character character, Entity.FinishReason reason) { }
        [Rva(0xce7980)] public virtual void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { }
        [Rva(0xce5ce0)] public virtual bool CheckTileValid(int row, int col) { return true; }
        [Rva(0xce70b0)] public virtual string HookTileEffect(string originEffectKey) { throw new NoImpl(0xce70b0); }
        [Rva(0xce6a30)] public virtual string GetModeTileEffect(Tile tile) { throw new NoImpl(0xce6a30); }
        [Rva(0xce7040)] public virtual string HookTileAppendInfoKey(string originTileKey) { throw new NoImpl(0xce7040); }
        [Rva(0xce5b10)] public virtual bool CheckCardReadyToSpawn(Deck.Card card) { return !card.occupiedRemainingCharacterCnt || BattleController.instance.GetRemainingAvailableCharacterCnt(card.playerSide)>0; }
        [Rva(0xce75c0)] public virtual void OnCardRecycle(Deck.Card card) { }
        [Rva(0xce7620)] public virtual void OnCardSpawned(Deck.Card card, bool spawnManually) { }
        [Rva(0xce7560)] public virtual void OnCardListChanged(Deck.Card card) { }
        [Rva(0xce6cf0)] public virtual bool HookBattleFinishAudio(BattleController.GameResult result) { return false; }
        [Rva(0xce6dd0)] public virtual bool HookPlayAudioSignal(string ev, Unit unit, bool ignorePredefined) { return false; }
        [Rva(0xce6d60)] public virtual bool HookEnemyReachedExitAudio(Enemy enemy) { return false; }
        [Rva(0xce62f0)] public virtual bool EnableGlobalBuffExtraData(GlobalBuff buff, LevelData.GlobalBuffData data) { throw new NoImpl(0xce62f0); }
        [Rva(0xce8c10)] public virtual bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { result = true; return false; }
        [Rva(0xce7f80)] public virtual void OnSpawnSummonedEnemy() { }
        [Rva(0xce7f20)] public virtual void OnSpawnSummonedEnemyFinished() { }
        [Rva(0xce7fe0)] public virtual void OnSummonedEnemySpawned(Entity host, Enemy spawned) { }
        [Rva(0xce5c50)] public virtual bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { return true; }
        [Rva(0xce6470)] public virtual IEnumerator FinalSchedule(int subIndex) { return new _FinalSchedule_d__113(0); }
        [Rva(0xce6510)] public virtual void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent) { gameFinishCallback?.Invoke(result, silent); }
        [Rva(0xce66e0)] public virtual object GetActMeta() { return null; }
        [Rva(0xce6740)] public virtual PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xce6740); }
        [Rva(0xce8ba0)] public virtual bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xce8ba0); }
        [Rva(0xce78e0)] public virtual void OnDummyTouchedToTile(Character character, Tile tile, Vector3 dummyPos) { }
        [Rva(0xce71f0)] public virtual bool Hook_OnDummyDragging() { return false; }
        [Rva(0xce7860)] public virtual void OnDummySetBodyAndFaceDirection(Character character, SharedConsts.Direction direction) { }
        [Rva(0xce7ae0)] public virtual bool OnEntityApplyModifier(Entity entity, ref Modifier modifier) { return true; }
        [Rva(0xce7b70)] public virtual void OnFinalizeEntityDamage(Entity entity, ref Modifier modifier) { }
        [Rva(0xce6200)] public virtual void DestroyEntity(Entity entity, Entity.FinishReason reason) { if (Entity.IfReasonIsDeath(reason) || reason == Entity.FinishReason.REACH_EXIT) entity.RecycleSelfWithDelay(); else entity.RecycleSelfImmediately(); }
        [Rva(0xce7db0)] public virtual void OnPlayerLifeToZero(PlayerSide side) { BattleController.instance.FinishGame(BattleController.GameResult.LOSE, false, null); }
        [Rva(0xce7a00)] public virtual void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { BattleController.instance.ModifyLifePoint(-enemy.lifePointReduce, enemy, PlayerSide.DEFAULT, true); }
        [Rva(0xce8d30)] public virtual bool TryShowTileInfoToast(Tile tile, out int id) { throw new NoImpl(0xce8d30); }
        [Rva(0xce8ca0)] public virtual bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { return false; }
        [Rva(0xce8b00)] public virtual bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor) { throw new NoImpl(0xce8b00); }
        [Rva(0xce7720)] public virtual void OnCharacterRespawnFailed(Character character, Deck.Card card, PlayerSide playerSide) { throw new NoImpl(0xce7720); }
        [Rva(0xce7800)] public virtual void OnDestroy() { }
        [Rva(0xce6c90)] public virtual IEnumerable<SchedulerPreInitInfo> GetSubSchedulers() { return null; }
        [Rva(0xce7250)] public virtual bool IgnoreFixedPlayTimeStatistics() { return !string.IsNullOrEmpty(BattleController.instance.dialogController.m_currentSignal); }
        [Rva(0xce5be0)] public virtual bool CheckEnemyCanExit(Enemy enemy) { return true; }
        [Rva(0xce87c0)] public virtual void ShowSubLevelScene(int index) { }
        [Rva(0xce6400)] public virtual HashSet<GridPosition> FetchValidMapGrids(MapLayer mapLayer) { return null; }
        [Rva(0xce73e0)] public virtual bool IsMultiplayerLocal() { return false; }
        [Rva(0xce5d70)] public virtual bool CheckUnitValidHudPlugin(Unit unit) { return true; }
        [Rva(0xce6620)] public virtual List<GlobalEnvSystemData> GatherEnvSystems() { return null; }
        [Rva(0xce6390)] public virtual object FetchEnvSystemMetaData(GlobalEnvSystem.EnvManager envManager) { return null; }
        [Rva(0xce7ec0)] public virtual void OnPredefinedCharacterLocated(Character character) { }
        [Rva(0xce6ac0)] public virtual PlayerSide GetPlayerSideOnMap(Entity target, Tile locateTile) { return (PlayerSide)target.mapLayer; }
        [Rva(0xce8dc0)] public DefaultGameMode(ref GameModeMeta meta) { throw new NoImpl(0xce8dc0); }
        protected DefaultGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class SandboxGameMode : DefaultGameMode, IViewRangeFogCtrl, ISandboxGameMode
    {
        public Torappu.Battle.Sandbox.SandboxInput m_input;
        public Torappu.Battle.Sandbox.SandboxOutput m_output;
        public Torappu.Battle.Sandbox.SandboxBattleManager m_battleManager;
        public string m_topicId;
        public SandboxV2Data m_configData;
        public LevelData m_levelData;
        public bool m_gameHasFinished;
        public FP m_maxPlayTime;
        public bool m_isInBuildType;
        public bool m_isTimingNode;
        public bool m_isRushEnemyMode;
        public bool m_isRacerCatchMode;
        public Dictionary<string, string> m_materialKeywordData;

        public BattleRenderInvisibleMask renderInvisibleMask
        {
            [Rva(0xd2c330)] get { throw new NoImpl(0xd2c330); }
        }
        public BattleRenderInvisibleMask renderCameraVisibleMask
        {
            [Rva(0xd2c2d0)] get { throw new NoImpl(0xd2c2d0); }
        }
        public bool isInMonthlyBattle
        {
            [Rva(0xd2bd30)] get { throw new NoImpl(0xd2bd30); }
        }
        public bool isRushEnemyMode
        {
            [Rva(0xd2bff0)] get { return m_isRushEnemyMode; }
        }
        public bool isRacerCatchMode
        {
            [Rva(0xd2bf90)] get { return m_isRacerCatchMode; }
        }
        public bool isTimingMode
        {
            [Rva(0xd2c050)] get { throw new NoImpl(0xd2c050); }
        }
        public bool isInfiniteTimeLevel
        {
            [Rva(0xd2be40)] get { throw new NoImpl(0xd2be40); }
        }
        public bool isInMarketType
        {
            [Rva(0xd2bcc0)] get { throw new NoImpl(0xd2bcc0); }
        }
        public SandboxV2Data configData
        {
            [Rva(0xd2b9c0)] get { return m_configData; }
        }
        public Dictionary<string, string> materialKeywordData
        {
            [Rva(0xd2c170)] get { throw new NoImpl(0xd2c170); }
        }
        public Torappu.Battle.Sandbox.SandboxBattleManager battleManager
        {
            [Rva(0xd2b960)] get { return m_battleManager; }
        }
        public string topicId
        {
            [Rva(0xd2c390)] get { return m_topicId; }
        }
        public Torappu.Battle.Sandbox.SandboxInput input
        {
            [Rva(0xd2bc00)] get { return m_input; }
        }
        public Torappu.Battle.Sandbox.SandboxOutput output
        {
            [Rva(0xd2c270)] get { return m_output; }
        }
        public LevelData levelData
        {
            [Rva(0xd2c110)] get { return m_levelData; }
        }
        public SandboxV2NodeType currentNodeType
        {
            [Rva(0xd2ba20)] get { throw new NoImpl(0xd2ba20); }
        }
        public SandboxV2SeasonType currentSeasonType
        {
            [Rva(0xd2baa0)] get { throw new NoImpl(0xd2baa0); }
        }
        public string currentWeatherId
        {
            [Rva(0xd2bb20)] get { throw new NoImpl(0xd2bb20); }
        }
        public bool isInBuildType
        {
            [Rva(0xd2bc60)] get { return m_isInBuildType; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd2bba0)] get { throw new NoImpl(0xd2bba0); }
        }
        public override bool isLargeMap
        {
            [Rva(0xd2bf30)] get { return true; }
        }
        [Rva(0xd2b770)] public SandboxGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd2b770); }
        [Rva(0xd28f90)] public Torappu.Battle.Sandbox.SandboxOutput FetchGameOverOutput() { throw new NoImpl(0xd28f90); }
        [Rva(0xd29e80)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd29e80); }
        [Rva(0xd299d0)] public bool HaveRemainAp() { throw new NoImpl(0xd299d0); }
        [Rva(0xd29960)] public bool HaveEscapeTrap() { throw new NoImpl(0xd29960); }
        [Rva(0xd297f0)] public int GetFarmRemainingTime() { throw new NoImpl(0xd297f0); }
        [Rva(0xd29690)] public int GetFarmMaxTime() { throw new NoImpl(0xd29690); }
        [Rva(0xd29720)] public float GetFarmProgress() { throw new NoImpl(0xd29720); }
        [Rva(0xd2b010)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd2b010); }
        [Rva(0xd2b5e0)] public void _CheckGameFinish() { throw new NoImpl(0xd2b5e0); }
        [Rva(0xd29b70)] public override string HookTileEffect(string originEffectKey) { throw new NoImpl(0xd29b70); }
        [Rva(0xd29a40)] public override string HookTileAppendInfoKey(string originTileKey) { throw new NoImpl(0xd29a40); }
        [Rva(0xd28e20)] public override bool CheckTileValid(int row, int col) { throw new NoImpl(0xd28e20); }
        [Rva(0xd2a4d0)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xd2a4d0); }
        [Rva(0xd2aa10)] public override void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList) { throw new NoImpl(0xd2aa10); }
        [Rva(0xd2a810)] public override void PreprocessCharacterCard(BattleCharacterData data, Character character) { throw new NoImpl(0xd2a810); }
        [Rva(0xd2a8d0)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xd2a8d0); }
        [Rva(0xd2aaa0)] public override void PreprocessRuneData(Torappu.Battle.Runes.RuneManager manager) { throw new NoImpl(0xd2aaa0); }
        [Rva(0xd2ae90)] public override void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xd2ae90); }
        [Rva(0xd298f0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xd298f0); }
        [Rva(0xd294a0)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xd294a0); }
        [Rva(0xd287f0)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xd287f0); }
        [Rva(0xd2a370)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xd2a370); }
        [Rva(0xd2a420)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xd2a420); }
        [Rva(0xd2a6c0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xd2a6c0); }
        [Rva(0xd2a2e0)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd2a2e0); }
        [Rva(0xd2af70)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xd2af70); }
        [Rva(0xd29000)] public override IEnumerator FinalSchedule(int subIndex) { throw new NoImpl(0xd29000); }
        [Rva(0xd2a960)] public override void PreprocessLevelWithScheduler(LevelData levelData, int subIndex) { throw new NoImpl(0xd2a960); }
        [Rva(0xd29270)] public override bool GameNotFinishCondition() { throw new NoImpl(0xd29270); }
        [Rva(0xd29510)] public override object GetActMeta() { throw new NoImpl(0xd29510); }
        [Rva(0xd290c0)] public override void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xd290c0); }
        [Rva(0xd295d0)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xd295d0); }
        [Rva(0xd28bd0)] public override bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { throw new NoImpl(0xd28bd0); }
        [Rva(0xd2a560)] public override void OnPostInit() { throw new NoImpl(0xd2a560); }
        [Rva(0xd293f0)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xd293f0); }
        [Rva(0xd29cb0)] public void InitExploreBitArray(out byte[] bytes) { throw new NoImpl(0xd29cb0); }
        [Rva(0xd2ab30)] public void SaveExplored() { throw new NoImpl(0xd2ab30); }
        [Rva(0xd28890)] public override bool CheckEnemyCanExit(Enemy enemy) { throw new NoImpl(0xd28890); }
        [Rva(0xd28ec0)] public override object FetchEnvSystemMetaData(GlobalEnvSystem.EnvManager envManager) { throw new NoImpl(0xd28ec0); }
        [Rva(0xd28a60)] public bool CheckHasResource(Entity target, bool checkIsFull) { throw new NoImpl(0xd28a60); }
        [Rva(0xd28960)] public bool CheckHasFoodBuff(Entity target) { throw new NoImpl(0xd28960); }
        [Rva(0xd2b210)] public int _SortDeck_b__73_0(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd2b210); }
        protected SandboxGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class SandboxV3BuildGameMode : DefaultGameMode
    {
        public Torappu.Battle.SandboxV3.SandboxV3BuildInput m_input;
        public Torappu.Battle.SandboxV3.SandboxV3BuildManager m_buildManager;
        public string m_topicId;
        public SandboxV3Data m_configData;
        public Color m_customTileHighlightColor;
        public Color m_customTileEmissionHighlightColor;

        public Torappu.Battle.SandboxV3.SandboxV3BuildInput input
        {
            [Rva(0xd2da00)] get { return m_input; }
        }
        public Torappu.Battle.SandboxV3.SandboxV3BuildManager buildManager
        {
            [Rva(0xd2d8e0)] get { return m_buildManager; }
        }
        public string topicId
        {
            [Rva(0xd2dbe0)] get { return m_topicId; }
        }
        public LevelData levelData { get; set; }
        public BattleRenderInvisibleMask renderInvisibleMask
        {
            [Rva(0xd2db80)] get { throw new NoImpl(0xd2db80); }
        }
        public BattleRenderInvisibleMask renderCameraVisibleMask
        {
            [Rva(0xd2db20)] get { throw new NoImpl(0xd2db20); }
        }
        public override bool enableHudSlowTicker
        {
            [Rva(0xd2d940)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd2d9a0)] get { throw new NoImpl(0xd2d9a0); }
        }
        public override bool isLargeMap
        {
            [Rva(0xd2da60)] get { return true; }
        }
        public override int HookMaxUnits
        {
            [Rva(0xd2d880)] get { return 0x400; }
        }
        [Rva(0xd2d6d0)] public SandboxV3BuildGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd2d6d0); }
        [Rva(0xd2c820)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd2c820); }
        [Rva(0xd2c750)] public override bool GameNotFinishCondition() { return true; }
        [Rva(0xd2cd20)] public override void PreprocessRuneData(Torappu.Battle.Runes.RuneManager manager) { throw new NoImpl(0xd2cd20); }
        [Rva(0xd2d000)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xd2d000); }
        [Rva(0xd2cc20)] public override void OnPostInit() { throw new NoImpl(0xd2cc20); }
        [Rva(0xd2c3f0)] public override bool CheckEnemyCanExit(Enemy enemy) { throw new NoImpl(0xd2c3f0); }
        [Rva(0xd2c7b0)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xd2c7b0); }
        [Rva(0xd2cf20)] public override void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xd2cf20); }
        [Rva(0xd2d500)] public int _CompareCardForBuild(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd2d500); }
        [Rva(0xd2ce80)] public override void SortDeckRuntime(Deck.Card[] cards) { throw new NoImpl(0xd2ce80); }
        [Rva(0xd2c6c0)] public override object FetchEnvSystemMetaData(GlobalEnvSystem.EnvManager envManager) { throw new NoImpl(0xd2c6c0); }
        [Rva(0xd2cc90)] public override void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList) { throw new NoImpl(0xd2cc90); }
        [Rva(0xd2ca30)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xd2ca30); }
        [Rva(0xd2cae0)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xd2cae0); }
        [Rva(0xd2c9b0)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd2c9b0); }
        [Rva(0xd2cb90)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xd2cb90); }
        [Rva(0xd2d130)] public override bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { throw new NoImpl(0xd2d130); }
        [Rva(0xd2d090)] public override bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor) { throw new NoImpl(0xd2d090); }
        [Rva(0xd2ce10)] public void Save() { throw new NoImpl(0xd2ce10); }
        [Rva(0xd2cda0)] public void Reset() { throw new NoImpl(0xd2cda0); }
        [Rva(0xd2c470)] public override bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { throw new NoImpl(0xd2c470); }
        [Rva(0xd2d200)] public int _SortDeck_b__30_0(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd2d200); }
        protected SandboxV3BuildGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class SandboxV3GameMode : DefaultGameMode, IGameMode, ISandboxGameMode
    {
        public Torappu.Battle.SandboxV3.SandboxV3Input m_input;
        public bool m_isTimingMode;
        public Torappu.Battle.SandboxV3.SandboxV3BattleManager m_battleManager;

        public Torappu.Battle.SandboxV3.SandboxV3BattleManager battleManager
        {
            [Rva(0xd30800)] get { return m_battleManager; }
        }
        public Torappu.Battle.SandboxV3.SandboxV3Input input
        {
            [Rva(0xd30920)] get { return m_input; }
        }
        public bool levelTesterMode
        {
            [Rva(0xd30aa0)] get { throw new NoImpl(0xd30aa0); }
        }
        public LevelData levelData { get; set; }
        public override bool isLowMemoryGameMode
        {
            [Rva(0xd309e0)] get { return true; }
        }
        public override bool isLargeMap
        {
            [Rva(0xd30980)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd30860)] get { throw new NoImpl(0xd30860); }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xd308c0)] get { return true; }
        }
        public BattleRenderInvisibleMask renderInvisibleMask
        {
            [Rva(0xd30c00)] get { throw new NoImpl(0xd30c00); }
        }
        public BattleRenderInvisibleMask renderCameraVisibleMask
        {
            [Rva(0xd30ba0)] get { throw new NoImpl(0xd30ba0); }
        }
        [Rva(0xd30650)] public SandboxV3GameMode(ref GameModeMeta meta) { throw new NoImpl(0xd30650); }
        [Rva(0xd2f280)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd2f280); }
        [Rva(0xd2fe40)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xd2fe40); }
        [Rva(0xd2f630)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xd2f630); }
        [Rva(0xd2fed0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd2fed0); }
        [Rva(0xd2dcc0)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xd2dcc0); }
        [Rva(0xd2faa0)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xd2faa0); }
        [Rva(0xd2f210)] public override bool IgnoreFixedPlayTimeStatistics() { throw new NoImpl(0xd2f210); }
        [Rva(0xd2eb70)] public override IEnumerable<SchedulerPreInitInfo> GetSubSchedulers() { throw new NoImpl(0xd2eb70); }
        [Rva(0xd2e100)] public override bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { throw new NoImpl(0xd2e100); }
        [Rva(0xd2fb20)] public override void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList) { throw new NoImpl(0xd2fb20); }
        [Rva(0xd2e840)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xd2e840); }
        [Rva(0xd2e8b0)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xd2e8b0); }
        [Rva(0xd2df00)] public override bool CheckEnemyCanExit(Enemy enemy) { throw new NoImpl(0xd2df00); }
        [Rva(0xd2e350)] public override bool CheckTileValid(int row, int col) { throw new NoImpl(0xd2e350); }
        [Rva(0xd2fc40)] public override void ShowSubLevelScene(int index) { throw new NoImpl(0xd2fc40); }
        [Rva(0xd2f7f0)] public override void OnPostInit() { throw new NoImpl(0xd2f7f0); }
        [Rva(0xd2e7d0)] public override bool GameNotFinishCondition() { throw new NoImpl(0xd2e7d0); }
        [Rva(0xd2e710)] public override void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xd2e710); }
        [Rva(0xd2f730)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xd2f730); }
        [Rva(0xd2f5c0)] public override void OnDestroy() { throw new NoImpl(0xd2f5c0); }
        [Rva(0xd2f950)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xd2f950); }
        [Rva(0xd2f450)] public override void OnCardSpawned(Deck.Card card, bool spawnManually) { throw new NoImpl(0xd2f450); }
        [Rva(0xd2e4b0)] public override bool EnableGlobalBuffExtraData(GlobalBuff buff, LevelData.GlobalBuffData data) { return true; }
        [Rva(0xd30000)] public override bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { throw new NoImpl(0xd30000); }
        [Rva(0xd2ff60)] public override bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor) { throw new NoImpl(0xd2ff60); }
        [Rva(0xd2fd60)] public override void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xd2fd60); }
        [Rva(0xd2fcc0)] public override void SortDeckRuntime(Deck.Card[] cards) { throw new NoImpl(0xd2fcc0); }
        [Rva(0xd2de60)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xd2de60); }
        [Rva(0xd2eaf0)] public override Scheduler.SchedulerPreprocessor GetSubLevelSchedulerPreprocessor(int subIndex) { throw new NoImpl(0xd2eaf0); }
        [Rva(0xd2f510)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xd2f510); }
        [Rva(0xd2f3d0)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd2f3d0); }
        [Rva(0xd2e540)] public override object FetchEnvSystemMetaData(GlobalEnvSystem.EnvManager envManager) { throw new NoImpl(0xd2e540); }
        [Rva(0xd2fbb0)] public override void PreprocessRuneData(Torappu.Battle.Runes.RuneManager manager) { throw new NoImpl(0xd2fbb0); }
        [Rva(0xd2e9a0)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xd2e9a0); }
        [Rva(0xd2f860)] public override void OnPredefinedCharacterLocated(Character character) { throw new NoImpl(0xd2f860); }
        [Rva(0xd2f9f0)] public override void ParseBattleEvents(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0xd2f9f0); }
        [Rva(0xd2e650)] public override IEnumerator FinalSchedule(int subIndex) { throw new NoImpl(0xd2e650); }
        [Rva(0xd2e920)] public override object GetActMeta() { throw new NoImpl(0xd2e920); }
        [Rva(0xd2e5d0)] public override HashSet<GridPosition> FetchValidMapGrids(MapLayer mapLayer) { throw new NoImpl(0xd2e5d0); }
        [Rva(0xd2e3f0)] public override void DestroyEntity(Entity entity, Entity.FinishReason reason) { throw new NoImpl(0xd2e3f0); }
        [Rva(0xd2ea80)] public int GetDefaultLevelRemainTime() { throw new NoImpl(0xd2ea80); }
        [Rva(0xd2ea10)] public int GetDefaultLevelMaxTime() { throw new NoImpl(0xd2ea10); }
        [Rva(0xd2e050)] public bool CheckHasResource(Entity entity, bool checkIsFull) { throw new NoImpl(0xd2e050); }
        [Rva(0xd2df90)] public bool CheckHasFoodBuff(Entity target) { throw new NoImpl(0xd2df90); }
        [Rva(0xd300b0)] public int _SortDeck_b__51_0(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd300b0); }
        protected SandboxV3GameMode() { } // Placeholder: for subclasses and for loading snapshots
    }
}
