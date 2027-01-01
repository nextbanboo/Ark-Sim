using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle.GameMode;

// Nested class added in the second skeleton revision

partial class GameModeFactory
{
    public partial class Act6FunGameMode : DefaultGameMode
    {
        public const string ACT6FUN_UI_PLUGIN_PATH = "UI/Activity/ActFun/Actfun6/Battle/act6fun_battle_ui_plugin.prefab";
        public const string ACT6FUN_CAMERA_PLUGIN_PATH = "UI/Activity/ActFun/Actfun6/Battle/act6fun_battle_camera_plugin.prefab";
        public const string ACT6FUN_PUZZLE_CONFIG_PATH = "Config/[UC]Act6funBattleConfigs";
        public const string ACT6FUN_MAIN_ENEMY_WAVE_NAME = "act6fun_main_enemy_wave";
        public static Dictionary<string, string> HOOKED_TILE_APPEND_INFO;
        public const int ENEMY_GAIN_COIN_CNT = 1;
        public const float MIN_CAMERA_ASPECT = 1.34000003f;
        public const float MAX_CAMERA_ASPECT = 2.22000003f;
        public const float MIN_CAMERA_FOV = 35f;
        public const float MAX_CAMERA_FOV = 50f;
        public ObjectPtr<ControllableEnemy> m_mainEnemy;
        public bool m_isMainEnemyFinished;
        public Act6FunPuzzleConfig.LevelPuzzlePack m_puzzlePack;
        public List<Act6FunPuzzleConfig.CharacterAction> m_pendingCharacterActions;
        public List<Act6FunPuzzleConfig.CharacterAction> m_readyCharacterActions;
        public GridPosition m_lastMainEnemyGridPos;
        public int m_coinCnt;
        public int m_feverCoinCnt;
        public bool m_isCoinFever;

        public int coinCnt
        {
            [Rva(0xc7b360)] get { return m_coinCnt; }
        }
        public bool isCoinFever
        {
            [Rva(0xc7b440)] get { return m_isCoinFever; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc7b3d0)] get { throw new NoImpl(0xc7b3d0); }
        }
        [Rva(0xc78010)] public void GainCoin() { throw new NoImpl(0xc78010); }
        [Rva(0xc78c20)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xc78c20); }
        [Rva(0xc78630)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc78630); }
        [Rva(0xc78530)] public override string HookTileAppendInfoKey(string originTileKey) { throw new NoImpl(0xc78530); }
        [Rva(0xc78e00)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xc78e00); }
        [Rva(0xc789d0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xc789d0); }
        [Rva(0xc78770)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xc78770); }
        [Rva(0xc780e0)] public override bool GameNotFinishCondition() { return m_isMainEnemyFinished == false; }
        [Rva(0xc78950)] public override void OnPlayerLifeToZero(PlayerSide side) { }
        [Rva(0xc790c0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xc790c0); }
        [Rva(0xc78250)] public override bool HookEnemyReachedExitAudio(Enemy enemy) { throw new NoImpl(0xc78250); }
        [Rva(0xc78310)] public override bool HookPlayAudioSignal(string ev, Unit unit, bool ignorePredefined) { throw new NoImpl(0xc78310); }
        [Rva(0xc78150)] public override bool HookBattleFinishAudio(BattleController.GameResult result) { throw new NoImpl(0xc78150); }
        [Rva(0xc7a200)] public void _ProcessActions() { throw new NoImpl(0xc7a200); }
        [Rva(0xc7a740)] public bool _TryExecuteOperation(Act6FunPuzzleConfig.CharacterAction characterAction, ref int indexInReadyList) { throw new NoImpl(0xc7a740); }
        [Rva(0xc7b0a0)] public bool _WithdrawInternal(Character character) { throw new NoImpl(0xc7b0a0); }
        [Rva(0xc7a4d0)] public bool _TrigSkillInternal(Character character) { throw new NoImpl(0xc7a4d0); }
        [Rva(0xc7ae50)] public bool _TryTriggerActions(GridPosition pos) { throw new NoImpl(0xc7ae50); }
        [Rva(0xc792a0)] public void _AddCharacterActions(List<Act6FunPuzzleConfig.CharacterAction> actions) { throw new NoImpl(0xc792a0); }
        [Rva(0xc7ad70)] public bool _TrySummonEnemyBranch(string branchId) { throw new NoImpl(0xc7ad70); }
        [Rva(0xc79640)] public Act6FunPuzzleConfig.LevelPuzzlePack _GetLevelCharacterActionPack(string levelId, ref List<Act6FunPuzzleConfig.LevelPuzzlePack> characterActionPacks) { throw new NoImpl(0xc79640); }
        [Rva(0xc7a030)] public void _ParseCameraFOV() { throw new NoImpl(0xc7a030); }
        [Rva(0xc797d0)] public void _LoadPuzzleConfig() { throw new NoImpl(0xc797d0); }
        [Rva(0xc79430)] public void _GetFeverCoinCnt() { throw new NoImpl(0xc79430); }
        [Rva(0xc79d40)] public void _LogEnemyReachExit(Enemy enemy) { throw new NoImpl(0xc79d40); }
        [Rva(0xc7b2d0)] public Act6FunGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc7b2d0); }
        static Act6FunGameMode() { } // .cctor 0xc7b1c0: static data is imported from original memory
        protected Act6FunGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class Act7FunGameMode : DefaultGameMode
    {
        public const string ACT7FUN_TARGET_TRAP_ID = "trap_308_izcamp";
        public const string ACT7FUN_ID_SPECIAL_BUFF = "act7fun_special_card_buff";
        public const string ACT7FUN_BATTLE_UI_PLUGIN_PATH = "UI/Activity/Actfun/ActFun7/Battle/act7fun_battle_ui_plugin.prefab";
        public int m_enemyUseCnt;
        public int m_characterKill;
        public List<string> easterEggIds;

        public int maxTrapCnt { get; set; }
        public int passTrapCnt { get; set; }
        public int curTrapCnt { get; set; }
        public Act7FunStageAdditionData stageAdditionData { get; set; }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc7cb30)] get { throw new NoImpl(0xc7cb30); }
        }
        [Rva(0xc7ca00)] public Act7FunGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc7ca00); }
        [Rva(0xc7bc80)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc7bc80); }
        [Rva(0xc7c810)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xc7c810); }
        [Rva(0xc7bc10)] public override bool HookPlayerOp_Withdraw(Character character) { return true; }
        [Rva(0xc7bba0)] public override bool HookPlayerOp_TrigSkill(Character character) { return true; }
        [Rva(0xc7bb00)] public override bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { throw new NoImpl(0xc7bb00); }
        [Rva(0xc7c540)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xc7c540); }
        [Rva(0xc7c0c0)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xc7c0c0); }
        [Rva(0xc7c460)] public override bool OnEntityApplyModifier(Entity entity, ref Modifier modifier) { throw new NoImpl(0xc7c460); }
        [Rva(0xc7c3e0)] public override void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { }
        [Rva(0xc7c310)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xc7c310); }
        [Rva(0xc7b660)] public override bool GameNotFinishCondition() { throw new NoImpl(0xc7b660); }
        [Rva(0xc7b960)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xc7b960); }
        [Rva(0xc7b860)] public override object GetActMeta() { throw new NoImpl(0xc7b860); }
        [Rva(0xc7c6a0)] public override void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xc7c6a0); }
        [Rva(0xc7b550)] public void AddTrapCnt() { throw new NoImpl(0xc7b550); }
        [Rva(0xc7b4b0)] public void AddEasterEggId(string id) { throw new NoImpl(0xc7b4b0); }
        protected Act7FunGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class ArkDexCaptureGameMode : DefaultGameMode
    {
        public const string LOG_CAPTURE_GAMEMODE_START = "[ArkDex][Capture][GameMode][Start]";
        public const string LOG_CAPTURE_GAMEMODE_FLOW = "[ArkDex][Capture][GameMode][Flow]";
        public const float DEFAULT_CAPTURE_SPAWN_INTERVAL = 0f;
        public const float CAPTURE_FINISH_DELAY = 1.5f;
        public Torappu.Battle.ArkDex.ArkDexCaptureInput m_inputData;
        public ArkdexModuleData m_actData;
        public Dictionary<int, BuffData> m_traitBuffCache;
        public LevelData m_levelData;
        public float m_spawnInterval;
        public List<CaptureTargetRuntime> m_targets;
        public List<int> m_capturedIndexes;
        public Dictionary<string, HashSet<int>> m_usedRoutesByBranch;
        public bool m_isGameEnding;
        public bool m_isFallbackNormal;
        public bool m_forceDisconnectFail;

        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc868a0)] get { throw new NoImpl(0xc868a0); }
        }
        public IReadOnlyList<int> capturedTargetIndexes
        {
            [Rva(0xc86840)] get { return m_capturedIndexes; }
        }
        public bool isGameEnding
        {
            [Rva(0xc86900)] get { return m_isGameEnding; }
        }
        [Rva(0xc865e0)] public ArkDexCaptureGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc865e0); }
        [Rva(0xc82240)] public void ForceFailOnDisconnect() { throw new NoImpl(0xc82240); }
        [Rva(0xc823a0)] public void GiveUpGame() { throw new NoImpl(0xc823a0); }
        [Rva(0xc846b0)] public void _FinishImmediatelyByCaptureCount() { throw new NoImpl(0xc846b0); }
        [Rva(0xc82400)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc82400); }
        [Rva(0xc82b70)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xc82b70); }
        [Rva(0xc822a0)] public override bool GameNotFinishCondition() { throw new NoImpl(0xc822a0); }
        [Rva(0xc828c0)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xc828c0); }
        [Rva(0xc82310)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xc82310); }
        [Rva(0xc82ae0)] public override void OnPlayerLifeToZero(PlayerSide side) { throw new NoImpl(0xc82ae0); }
        [Rva(0xc827f0)] public override void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { throw new NoImpl(0xc827f0); }
        [Rva(0xc82680)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xc82680); }
        [Rva(0xc84aa0)] public void _LoadCaptureConfig(LevelData levelData) { throw new NoImpl(0xc84aa0); }
        [Rva(0xc83720)] public bool _BuildRuntimeTargets() { throw new NoImpl(0xc83720); }
        [Rva(0xc84770)] public List<Torappu.Battle.ArkDex.ArkDexCaptureTargetInput> _GetCaptureTargetInputs() { throw new NoImpl(0xc84770); }
        [Rva(0xc86490)] public bool _TryResolveBranchId(CaptureTargetRuntime target, out string branchId) { throw new NoImpl(0xc86490); }
        [Rva(0xc83e10)] public bool _CheckBranchIsConfigured(string branchId) { throw new NoImpl(0xc83e10); }
        [Rva(0xc847e0)] public int _GetSpawnableTargetCount() { throw new NoImpl(0xc847e0); }
        [Rva(0xc83550)] public void _ActivateRarityTrapBranches() { throw new NoImpl(0xc83550); }
        [Rva(0xc85800)] public void _TryActivateRarityTrapBranch(int rarity) { throw new NoImpl(0xc85800); }
        [Rva(0xc83490)] public IEnumerator _ActivateRarityTrapBranchCoroutine(LevelData.BranchData branch) { throw new NoImpl(0xc83490); }
        [Rva(0xc85680)] public void _ScheduleNextTarget(float delay) { throw new NoImpl(0xc85680); }
        [Rva(0xc833c0)] public IEnumerator _ActivateNextTargetCoroutine(float delay) { throw new NoImpl(0xc833c0); }
        [Rva(0xc82eb0)] public void _ActivateNextPendingTarget() { throw new NoImpl(0xc82eb0); }
        [Rva(0xc84940)] public bool _HasPendingTarget() { throw new NoImpl(0xc84940); }
        [Rva(0xc85ed0)] public bool _TryGetNextPendingTarget(out CaptureTargetRuntime target) { throw new NoImpl(0xc85ed0); }
        [Rva(0xc85a10)] public bool _TryBuildTargetPhase(CaptureTargetRuntime target, out LevelData.BranchData.PhaseData phaseData) { throw new NoImpl(0xc85a10); }
        [Rva(0xc83f10)] public static List<CaptureActionCandidate> _CollectRouteCandidates(LevelData.BranchData branch) { throw new NoImpl(0xc83f10); }
        [Rva(0xc84f70)] public CaptureActionCandidate _PickRouteCandidate(string branchId, List<CaptureActionCandidate> candidates) { throw new NoImpl(0xc84f70); }
        [Rva(0xc84210)] public static List<CaptureActionCandidate> _FilterUnusedRouteCandidates(List<CaptureActionCandidate> candidates, HashSet<int> usedRoutes) { throw new NoImpl(0xc84210); }
        [Rva(0xc851e0)] public static CaptureActionCandidate _PickWeightedCandidate(List<CaptureActionCandidate> candidates) { throw new NoImpl(0xc851e0); }
        [Rva(0xc84d70)] public void _OnUnitBorn(object arg) { throw new NoImpl(0xc84d70); }
        [Rva(0xc860f0)] public bool _TryGetTargetByEnemy(Enemy enemy, out CaptureTargetRuntime target) { throw new NoImpl(0xc860f0); }
        [Rva(0xc84be0)] public void _MarkTargetEnded(CaptureTargetRuntime target, CaptureTargetState state) { throw new NoImpl(0xc84be0); }
        [Rva(0xc85cb0)] public bool _TryFinishIfAllTargetsEnded() { throw new NoImpl(0xc85cb0); }
        [Rva(0xc84520)] public void _FinishCapture(bool hasCaptured) { throw new NoImpl(0xc84520); }
        [Rva(0xc84470)] public IEnumerator _FinishCaptureCoroutine(bool hasCaptured) { throw new NoImpl(0xc84470); }
        protected ArkDexCaptureGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public enum CaptureTargetState
        {
            PENDING = 0,
            ACTIVE = 1,
            CAPTURED = 2,
            MISSED = 3,
            SKIPPED = 4,
        }

        public partial class CaptureTargetRuntime
        {
            public Torappu.Battle.ArkDex.ArkDexCaptureTargetInput input;
            public string enemyId;
            public string spawnEnemyId;
            public int rarity;
            public string branchId;
            public CaptureTargetState state;

            public bool isEnded
            {
                [Rva(0xc8f700)] get { throw new NoImpl(0xc8f700); }
            }
            [Rva(0xc8f6a0)] public CaptureTargetRuntime() { }
        }

        public partial class CaptureActionCandidate
        {
            public LevelData.BranchData.PhaseData phase;
            public LevelData.WaveData.FragmentData.ActionData action;
            public int routeIndex;

            [Rva(0x52acc0)] public CaptureActionCandidate() { }
        }
    }

    public partial class ArkDexGameMode : DefaultGameMode, IArkDexNpcHost
    {
        public const string LOG_INIT = "[ArkDex][Duel][GameMode][Init]";
        public const string LOG_START = "[ArkDex][Duel][GameMode][Start]";
        public bool m_initAborted;

        public static ArkDexGameMode gameMode
        {
            [Rva(0xc8c5a0)] get { throw new NoImpl(0xc8c5a0); }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc8c540)] get { throw new NoImpl(0xc8c540); }
        }
        public override bool allowManualTick
        {
            [Rva(0xc8c480)] get { return true; }
        }
        public override bool shouldExternallyDriveTileTriggers
        {
            [Rva(0xc8c730)] get { return true; }
        }
        public override bool enableEnemyRuntimeSnapshot
        {
            [Rva(0xc8c4e0)] get { return true; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xc8c6d0)] get { return true; }
        }
        [Rva(0xc8c410)] public ArkDexGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc8c410); }
        [Rva(0xc88010)] public override bool GameNotFinishCondition() { return true; }
        [Rva(0xc883d0)] public override float GetCompleteProgress() { return 1f; }
        [Rva(0xc884e0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xc884e0); }
        [Rva(0xc8a9a0)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xc8a9a0); }
        [Rva(0xc88570)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc88570); }
        [Rva(0xc89d40)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xc89d40); }
        [Rva(0xc8b250)] public static void _RegisterPhaseHandlers(Torappu.Battle.ArkDex.ArkDexGameManager gm, Torappu.Battle.ArkDex.ArkDexPhaseManager psm, Torappu.Battle.ArkDex.ArkDexPlayerManager pm) { throw new NoImpl(0xc8b250); }
        [Rva(0xc8a8e0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xc8a8e0); }
        [Rva(0xc87ec0)] public override void FinishGame(Action<BattleController.GameResult, bool> gameOverCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xc87ec0); }
        [Rva(0xc89370)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xc89370); }
        [Rva(0xc88ca0)] public override void OnDestroy() { throw new NoImpl(0xc88ca0); }
        [Rva(0xc878b0)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xc878b0); }
        [Rva(0xc87d80)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xc87d80); }
        [Rva(0xc896c0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xc896c0); }
        [Rva(0xc88a30)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xc88a30); }
        [Rva(0xc88d50)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xc88d50); }
        [Rva(0xc89500)] public override void OnSummonedEnemySpawned(Entity host, Enemy spawned) { throw new NoImpl(0xc89500); }
        [Rva(0xc88f10)] public override bool OnEntityApplyModifier(Entity entity, ref Modifier modifier) { return true; }
        [Rva(0xc88fb0)] public override void OnFinalizeEntityDamage(Entity entity, ref Modifier modifier) { throw new NoImpl(0xc88fb0); }
        [Rva(0xc89a10)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xc89a10); }
        [Rva(0xc89b70)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xc89b70); }
        [Rva(0xc88430)] public ArkDexQuadrantManager GetQuadrantManager() { throw new NoImpl(0xc88430); }
        [Rva(0xc873e0)] public List<NpcDeploySlot> BuildNpcSlotsFromPlayer(Torappu.Battle.ArkDex.ArkDexParticipantData participant, LevelData levelData) { throw new NoImpl(0xc873e0); }
        [Rva(0xc89c90)] public void SendLoadingFinishRequest() { throw new NoImpl(0xc89c90); }
        [Rva(0xc88070)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xc88070); }
        [Rva(0xc8ac70)] public void _Abort(string reason) { throw new NoImpl(0xc8ac70); }
        [Rva(0xc8ab80)] public void _AbortStart(System.Action doDefaultStart) { throw new NoImpl(0xc8ab80); }
        [Rva(0xc8bda0)] public void _WireGameManager(ArkdexModuleData actData, ArkdexModeData modeData, Torappu.Battle.ArkDex.ArkDexInput inputData, Torappu.DataCenter.IArkDexDataCenter dc, BattlePlayerData playerData, int randomSeed) { throw new NoImpl(0xc8bda0); }
        public static ListDict<int, Torappu.Battle.ArkDex.ArkDexParticipantData> _Merge<TA, TB>(List<TA> a, List<TB> b) where TA : Torappu.Battle.ArkDex.ArkDexParticipantData where TB : Torappu.Battle.ArkDex.ArkDexParticipantData { throw new NoImpl(0x0); }
        [Rva(0xc8ad30)] public static int _DeployLimit(ArkdexModeData md) { throw new NoImpl(0xc8ad30); }
        [Rva(0xc8b140)] public static int _NormalizeSeed(int seed, string context) { throw new NoImpl(0xc8b140); }
        [Rva(0xc8adc0)] public static bool _HasNpc(Torappu.DataCenter.IArkDexDataCenter dc) { throw new NoImpl(0xc8adc0); }
        [Rva(0xc8afc0)] public static bool _IsNpc(Torappu.DataCenter.IArkDexDataCenter dc, Torappu.Battle.ArkDex.ArkDexPlayerSide s) { throw new NoImpl(0xc8afc0); }
        protected ArkDexGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class AutoChessGameMode : DefaultGameMode
    {
        public static BattleOutlineConfig OUTLINE_CONFIG;
        public static string AUTOCHESS_VALID_HANDTILE_CUSTOM_HIGHLIGHT;
        public static string AUTOCHESS_VALID_HANDTILE_CUSTOM_EMISSION;

        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc97480)] get { throw new NoImpl(0xc97480); }
        }
        public override bool allowPoolManagerUnload
        {
            [Rva(0xc972c0)] get { return true; }
        }
        public override bool allowPoolManagerReleasePolicy
        {
            [Rva(0xc97200)] get { throw new NoImpl(0xc97200); }
        }
        public override bool isLargeMap
        {
            [Rva(0xc97560)] get { return true; }
        }
        public override bool isMultiLayerMap
        {
            [Rva(0xc97640)] get { throw new NoImpl(0xc97640); }
        }
        public override bool isLowMemoryGameMode
        {
            [Rva(0xc975d0)] get { return true; }
        }
        public override BattleOutlineConfig outlineConfig
        {
            [Rva(0xc97770)] get { throw new NoImpl(0xc97770); }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xc974f0)] get { return true; }
        }
        public override bool useLevelBgm
        {
            [Rva(0xc97820)] get { return false; }
        }
        public override bool doDefaultSchedule
        {
            [Rva(0xc97330)] get { return false; }
        }
        public override bool isSupportSlowMotion
        {
            [Rva(0xc97700)] get { return false; }
        }
        public override bool allowManualTick
        {
            [Rva(0xc97190)] get { return true; }
        }
        public override bool enablePause
        {
            [Rva(0xc97410)] get { return false; }
        }
        public override bool enableParticleEffectManager
        {
            [Rva(0xc973a0)] get { return true; }
        }
        [Rva(0xc97100)] public AutoChessGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc97100); }
        [Rva(0xc943f0)] public override void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xc943f0); }
        [Rva(0xc94800)] public override float GetCompleteProgress() { throw new NoImpl(0xc94800); }
        [Rva(0xc95790)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xc95790); }
        [Rva(0xc93cb0)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xc93cb0); }
        [Rva(0xc95eb0)] public bool _CheckBuildableInPrepare(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData) { throw new NoImpl(0xc95eb0); }
        [Rva(0xc95c00)] public bool _CheckBuildableInBattle(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData) { throw new NoImpl(0xc95c00); }
        [Rva(0xc94ca0)] public override bool IsSkillClickable() { return false; }
        [Rva(0xc949d0)] public override bool HookEnemyReachedExitAudio(Enemy enemy) { throw new NoImpl(0xc949d0); }
        [Rva(0xc95080)] public override void OnPostInit() { throw new NoImpl(0xc95080); }
        [Rva(0xc955f0)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xc955f0); }
        [Rva(0xc96410)] public void _RegisterBattleTasks() { throw new NoImpl(0xc96410); }
        [Rva(0xc944f0)] public override bool GameNotFinishCondition() { throw new NoImpl(0xc944f0); }
        [Rva(0xc945b0)] public override object GetActMeta() { throw new NoImpl(0xc945b0); }
        [Rva(0xc94730)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xc94730); }
        [Rva(0xc95530)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xc95530); }
        [Rva(0xc95450)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xc95450); }
        [Rva(0xc941c0)] public override bool EnableGlobalBuffExtraData(GlobalBuff buff, LevelData.GlobalBuffData data) { throw new NoImpl(0xc941c0); }
        [Rva(0xc940b0)] public override void DestroyEntity(Entity entity, Entity.FinishReason reason) { throw new NoImpl(0xc940b0); }
        [Rva(0xc94f00)] public override bool OnEntityApplyModifier(Entity entity, ref Modifier modifier) { throw new NoImpl(0xc94f00); }
        [Rva(0xc94d10)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xc94d10); }
        [Rva(0xc94e10)] public override void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { throw new NoImpl(0xc94e10); }
        [Rva(0xc95370)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xc95370); }
        [Rva(0xc94bd0)] public override SpeedLevel HookSpeedLevel(SpeedLevel originSpeedLevel) { throw new NoImpl(0xc94bd0); }
        [Rva(0xc95000)] public override void OnPlayerLifeToZero(PlayerSide side) { }
        [Rva(0xc95990)] public override bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { throw new NoImpl(0xc95990); }
        [Rva(0xc95870)] public override bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor) { throw new NoImpl(0xc95870); }
        [Rva(0xc942f0)] public override HashSet<GridPosition> FetchValidMapGrids(MapLayer mapLayer) { throw new NoImpl(0xc942f0); }
        [Rva(0xc948a0)] public override PlayerSide GetPlayerSideOnMap(Entity target, Tile locateTile) { throw new NoImpl(0xc948a0); }
        [Rva(0xc96250)] public PlayerSide _GetPlayerSideOnMap(Entity target, Tile locateTile) { throw new NoImpl(0xc96250); }
        [Rva(0xc93fa0)] public override bool CheckRenderInvisible(Entity entity, BattleRenderInvisibleMask mask) { throw new NoImpl(0xc93fa0); }
        static AutoChessGameMode() { } // .cctor 0xc96fd0: static data is imported from original memory
        protected AutoChessGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class BossRushGameMode : DefaultGameMode
    {
        public List<int> enemyCntStats;
        public List<int> bossWaveCount;
        public const string BOSSRUSH_BOSSWAVE_TAG = "bosswave";
        public const string BOSSRUSH_BONUSWAVE_TAG = "bonuswave";
        public const string BOSSRUSH_UI_PLUGIN_PATH = "UI/BossRush/Battle/act1bossrush_battle_ui_plugin.prefab";
        public const string BOSSRUSH_CAMERA_PLUGIN_PATH = "UI/BossRush/Battle/act1bossrush_battle_camera_plugin.prefab";
        public const string BOSS_WAVE_FINISHED_LOG = "SIMPLE,trap_091_brctrl,bossrush_finished_wave";
        public const string WITHDRAW_ABILITY_KEY = "Withdraw";
        public const string DANGER_AREA_ABILITY_KEY = "danger_area";
        public const string MOVE_CAMERA_ABILITY_KEY = "MoveCamera";
        public const string DISABLE_RECODR_ABILITY_KEY = "Disable";
        public int currBossWaveCnt;
        public int prevBossWavesEnemiesCnt;
        public int m_battleAreaBegin;
        public int m_battleAreaEnd;
        public int m_dangerAreaEnd;
        public Dictionary<int, List<ObjectPtr<Enemy>>> m_cachedRecycleEnemies;
        public int m_currentWaveIndex;
        public int m_activatedControllerCount;
        public BossRushSchedulerPreprocessor m_schedulerPreprocessor;
        public ObjectPtr<Entity> m_bossRushCtroller;
        public ObjectPtr<Entity> m_bossRushRecodr;
        public int m_willSummonedEnemiesCount;
        public bool m_isInBossWave;
        public bool m_isInBonusWave;
        public bool m_hasFinishedDangerArea;

        public int maxBossWaveCnt
        {
            [Rva(0xc9a5c0)] get { throw new NoImpl(0xc9a5c0); }
        }
        public int currBossWaveKillCnt
        {
            [Rva(0xc9a260)] get { throw new NoImpl(0xc9a260); }
        }
        public int currBossWaveTotalCnt
        {
            [Rva(0xc9a300)] get { throw new NoImpl(0xc9a300); }
        }
        public List<LevelData.WaveData> waveDatas
        {
            [Rva(0xc9a630)] get { throw new NoImpl(0xc9a630); }
        }
        public int battleAreaBegin
        {
            [Rva(0xc9a1a0)] get { return m_battleAreaBegin; }
        }
        public int battleAreaEnd
        {
            [Rva(0xc9a200)] get { return m_battleAreaEnd; }
        }
        public bool isInBossWave
        {
            [Rva(0xc9a500)] get { return m_isInBossWave; }
        }
        public bool isInBonusWave
        {
            [Rva(0xc9a4a0)] get { return m_isInBonusWave; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xc9a3e0)] get { return true; }
        }
        public override bool isLargeMap
        {
            [Rva(0xc9a560)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xc9a380)] get { throw new NoImpl(0xc9a380); }
        }
        public bool hasFinishedDangerArea
        {
            [Rva(0xc9a440)] get { return m_hasFinishedDangerArea; }
            [Rva(0xc9a6a0)] set { m_hasFinishedDangerArea = value; }
        }
        [Rva(0xc9a010)] public BossRushGameMode(ref GameModeMeta meta) { throw new NoImpl(0xc9a010); }
        [Rva(0xc98840)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xc98840); }
        [Rva(0xc98570)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { return m_schedulerPreprocessor; }
        [Rva(0xc99f50)] public void _OnInitNextBossWave() { throw new NoImpl(0xc99f50); }
        [Rva(0xc985d0)] public void InitBossRushController(Entity entity) { throw new NoImpl(0xc985d0); }
        [Rva(0xc987a0)] public void InitBossRushRecodr(Entity entity) { throw new NoImpl(0xc987a0); }
        [Rva(0xc989c0)] public void ModifyBattleAreaData(Blackboard blackboard) { throw new NoImpl(0xc989c0); }
        [Rva(0xc98420)] public Vector3 GetDangerAreaEffectPosition(Vector3 trapLocalPosition) { throw new NoImpl(0xc98420); }
        [Rva(0xc98180)] public Vector3 GetBattleAreaBeginEffectPosition(Vector3 trapLocalPosition) { throw new NoImpl(0xc98180); }
        [Rva(0xc982d0)] public Vector3 GetBattleAreaEndEffectPosition(Vector3 trapLocalPosition) { throw new NoImpl(0xc982d0); }
        [Rva(0xc990f0)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xc990f0); }
        [Rva(0xc98df0)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xc98df0); }
        [Rva(0xc98c30)] public void OnBossWaveWillStart(object args) { throw new NoImpl(0xc98c30); }
        [Rva(0xc97e90)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xc97e90); }
        [Rva(0xc99a40)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xc99a40); }
        [Rva(0xc99dd0)] public bool _CheckCanMoveToBonusWave() { throw new NoImpl(0xc99dd0); }
        [Rva(0xc98d90)] public override void OnSpawnSummonedEnemy() { throw new NoImpl(0xc98d90); }
        [Rva(0xc98d30)] public override void OnSpawnSummonedEnemyFinished() { throw new NoImpl(0xc98d30); }
        [Rva(0xc98ac0)] public bool NextWaveIsBonusWave() { throw new NoImpl(0xc98ac0); }
        [Rva(0xc99810)] public void TrackRecycleEnemyAtWave(Enemy enemy, int waveDelta) { throw new NoImpl(0xc99810); }
        [Rva(0xc98090)] public override Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler) { throw new NoImpl(0xc98090); }
        protected BossRushGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class DouququGameMode : DefaultGameMode
    {
        public FP m_roundTime;
        public int m_roundIndex;
        public bool m_isBetMode;
        public Coroutine m_finalCoroutine;
        public Act5FunData.BattleData m_battleData;
        public Torappu.Battle.Douququ.RoundResult m_roundResult;
        public List<uint> m_teamRight;
        public List<uint> m_teamLeft;
        public Torappu.Battle.Douququ.DouququWaveManager m_waveManager;
        public Torappu.Battle.Douququ.DouququMoneyManager m_moneyManager;
        public Torappu.Battle.Douququ.DouququNpcManager m_npcManager;
        public const string NORMAL_MODE_LEVEL_ID = "Activities/act5fun/level_act5fun_01";
        public const int NORMAL_MODE_INIT_INDEX = -1;
        public const int BET_MODE_INIT_INDEX = -2;
        public const float WIN_WAIT_TIME = 2f;
        public const string CHOICE_ID_PREFIX = "act5fun_choice_0";
        public const string ENEMY_DETAILS_FORMAT = "<color=#000000>{0}</color>：{1}\n";

        public Act5FunData.BattleData battleData
        {
            [Rva(0xcdf230)] get { throw new NoImpl(0xcdf230); }
        }
        public int roundIndex
        {
            [Rva(0xcdf620)] get { return m_roundIndex; }
        }
        public Torappu.Battle.Douququ.RoundResult roundResult
        {
            [Rva(0xcdf680)] get { return m_roundResult; }
        }
        public bool isBetMode
        {
            [Rva(0xcdf500)] get { return m_isBetMode; }
        }
        public string currentRoundId
        {
            [Rva(0xcdf2f0)] get { throw new NoImpl(0xcdf2f0); }
        }
        public Torappu.Battle.Douququ.DouququMoneyManager moneyManager
        {
            [Rva(0xcdf560)] get { return m_moneyManager; }
        }
        public Torappu.Battle.Douququ.DouququNpcManager npcManager
        {
            [Rva(0xcdf5c0)] get { return m_npcManager; }
        }
        public Torappu.Battle.Douququ.DouququWaveManager waveManager
        {
            [Rva(0xcdf6e0)] get { return m_waveManager; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xcdf4a0)] get { throw new NoImpl(0xcdf4a0); }
        }
        [Rva(0xcdf070)] public DouququGameMode(ref GameModeMeta meta) { throw new NoImpl(0xcdf070); }
        [Rva(0xcddec0)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xcddec0); }
        [Rva(0xcde500)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xcde500); }
        [Rva(0xcde220)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xcde220); }
        [Rva(0xcde420)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcde420); }
        [Rva(0xcde2a0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xcde2a0); }
        [Rva(0xcde080)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xcde080); }
        [Rva(0xcddb90)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xcddb90); }
        [Rva(0xcdd760)] public string GetAct5FunLevelId() { throw new NoImpl(0xcdd760); }
        [Rva(0xcdda30)] public Act5FunNpcData GetNpcItemData(bool isLeft, int position) { throw new NoImpl(0xcdda30); }
        [Rva(0xcdd870)] public void GetNpcDataByListPosition(bool isLeft, int position, out string originId, out int cnt) { throw new NoImpl(0xcdd870); }
        [Rva(0xcde770)] public bool TryGetChoiceRewardData(int selection, out Act5FunChoiceRewardData data) { throw new NoImpl(0xcde770); }
        [Rva(0xcddc20)] public string GetTeamDetailsBySide(bool isLeft) { throw new NoImpl(0xcddc20); }
        [Rva(0xcdd500)] public float CalculateTeamScoreBySide(bool isLeft, Act5FunNpcData npcInfoData) { throw new NoImpl(0xcdd500); }
        [Rva(0xcdec20)] public static Unit _GetHostEnemyByUid(uint hostUid) { throw new NoImpl(0xcdec20); }
        [Rva(0xcdee10)] public List<Torappu.Battle.Douququ.EnemyGenerationData> _GetTeamData(bool isLeft) { throw new NoImpl(0xcdee10); }
        [Rva(0xcdeef0)] public void _ProcessDouququMode(LevelData levelData) { throw new NoImpl(0xcdeef0); }
        [Rva(0xcdef90)] public void _UnregisterEnemy(uint uid) { throw new NoImpl(0xcdef90); }
        [Rva(0xcde890)] public void _CheckRoundFinish() { throw new NoImpl(0xcde890); }
        [Rva(0xcdea40)] public void _FinishRound(Torappu.Battle.Douququ.RoundResult result) { throw new NoImpl(0xcdea40); }
        [Rva(0xcde990)] public IEnumerator _CleanMapForNextRound() { throw new NoImpl(0xcde990); }
        protected DouququGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class EnemyDuelGameMode : DefaultGameMode, IEnemyDuelGameMode, IGameMode
    {
        public InternalState m_state;
        public int m_roundIndex;
        public bool m_isRoundFinish;
        public Torappu.Battle.EnemyDuel.EnemyDuelInput m_inputData;
        public ActivityEnemyDuelData m_actData;
        public ActivityEnemyDuelModeData m_modeData;
        public string m_subModeID;
        public bool m_isMultiPlayer;
        public List<uint> m_teamOnSceneRight;
        public List<uint> m_teamOnSceneLeft;
        public List<Torappu.Battle.EnemyDuel.EnemyDuelRoundSurviveUnit> m_roundSurviveUnits;
        public List<Torappu.Battle.EnemyDuel.EnemyDuelRoundBornUnit> m_roundBornUnits;
        public Torappu.Battle.EnemyDuel.EnemyDuelRoundBornUnit m_curRoundBornUnit;
        public string m_actId;
        public string m_sceneId;
        public bool m_isGiveUp;
        public bool m_canWaveFinish;
        public EnemyDuelWaveManager m_waveManager;
        public EnemyDuelPlayerManager m_playerManager;
        public BattleController.FrameData m_frameData;
        public CoroutineId m_coroutine;
        public Dictionary<string, int> m_teamOnRoundLeft;
        public Dictionary<string, int> m_teamOnRoundRight;
        public const int MULTI_PLAYER_MODE_INIT_INDEX = -2;
        public const float WIN_WAIT_TIME = 2f;
        public Torappu.UI.EnemyDuel.Service.EnemyDuelServiceGameState m_roundState;
        public bool m_isInPause;
        public int m_curRoundSeed;
        public const string BRANCH_KEY_LEFT = "branch_key_left";
        public const string BRANCH_KEY_RIGHT = "branch_key_right";

        public bool isMultiplayer
        {
            [Rva(0xce45b0)] get { return m_isMultiPlayer; }
        }
        public static EnemyDuelGameMode instance
        {
            [Rva(0xce4420)] get { throw new NoImpl(0xce4420); }
        }
        public string actId
        {
            [Rva(0xce42a0)] get { return m_actId; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xce43c0)] get { throw new NoImpl(0xce43c0); }
        }
        public int teamOnSceneLeftCount
        {
            [Rva(0xce4730)] get { throw new NoImpl(0xce4730); }
        }
        public int teamOnSceneRightCount
        {
            [Rva(0xce47a0)] get { throw new NoImpl(0xce47a0); }
        }
        public override bool allowManualTick
        {
            [Rva(0xce4300)] get { return true; }
        }
        public override bool HookGetNextWave
        {
            [Rva(0xce4240)] get { return true; }
        }
        public override bool allowPoolManagerUnload
        {
            [Rva(0xce4360)] get { return true; }
        }
        public bool isInPause
        {
            [Rva(0xce4550)] get { return m_isInPause; }
        }
        public bool isPrepared
        {
            [Rva(0xce4610)] get { return m_state == GameModeFactory.EnemyDuelGameMode.InternalState.PREPARED; }
        }
        public bool isRunning
        {
            [Rva(0xce46d0)] get { return m_state == GameModeFactory.EnemyDuelGameMode.InternalState.PLAYING; }
        }
        public bool isReady
        {
            [Rva(0xce4670)] get { return m_state == GameModeFactory.EnemyDuelGameMode.InternalState.READY; }
        }
        [Rva(0xce3e80)] public EnemyDuelGameMode(ref GameModeMeta meta) { throw new NoImpl(0xce3e80); }
        [Rva(0xcdfc50)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xcdfc50); }
        [Rva(0xce0df0)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xce0df0); }
        [Rva(0xce13f0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xce13f0); }
        [Rva(0xce1560)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xce1560); }
        [Rva(0xce1490)] public override bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xce1490); }
        [Rva(0xce0bf0)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xce0bf0); }
        [Rva(0xce0b70)] public override void OnWaveWillFinish(LevelData.WaveData waveData) { throw new NoImpl(0xce0b70); }
        [Rva(0xce09c0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xce09c0); }
        [Rva(0xce00f0)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xce00f0); }
        [Rva(0xcdf880)] public override void FinishGame(Action<BattleController.GameResult, bool> gameOverCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xcdf880); }
        [Rva(0xcdf980)] public override object GetActMeta() { throw new NoImpl(0xcdf980); }
        [Rva(0xcdfa80)] public override float GetCompleteProgress() { return 1f; }
        [Rva(0xcdfae0)] public void GetRoundSurviveUnits(List<Torappu.Battle.EnemyDuel.EnemyDuelRoundSurviveUnit> surviveUnits, List<Torappu.Battle.EnemyDuel.EnemyDuelRoundBornUnit> bornUnits) { throw new NoImpl(0xcdfae0); }
        [Rva(0xcdf7f0)] public List<GridPosition> CollectSummonPositionByTeamSide(SideTypeIndex teamSide) { throw new NoImpl(0xcdf7f0); }
        [Rva(0xcdfbc0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xcdfbc0); }
        [Rva(0xce02a0)] public void OnGameQuit() { throw new NoImpl(0xce02a0); }
        [Rva(0xce1760)] public bool _CheckGameRealStart() { throw new NoImpl(0xce1760); }
        [Rva(0xce2910)] public static Unit _GetHostEnemyByUid(uint hostUid) { throw new NoImpl(0xce2910); }
        [Rva(0xce3da0)] public void _UnregisterEnemyOnScene(uint uid) { throw new NoImpl(0xce3da0); }
        [Rva(0xce3aa0)] public void _UnregisterEnemyInLevel(IUseTeamSide teamSideEnemy) { throw new NoImpl(0xce3aa0); }
        [Rva(0xce1820)] public void _CheckRoundFinish() { throw new NoImpl(0xce1820); }
        [Rva(0xce26d0)] public void _FinishRound(Torappu.Battle.EnemyDuel.EnemyDuelRoundResult result) { throw new NoImpl(0xce26d0); }
        [Rva(0xce19d0)] public IEnumerator _CleanMapForNextRound(Torappu.Battle.EnemyDuel.EnemyDuelRoundResult result) { throw new NoImpl(0xce19d0); }
        [Rva(0xce2ba0)] public void _OnReceiveRoundBet() { throw new NoImpl(0xce2ba0); }
        [Rva(0xce2c30)] public void _OnReceiveRoundSettle() { throw new NoImpl(0xce2c30); }
        [Rva(0xce23e0)] public void _FinishAllUnitsOnRoundEnd() { throw new NoImpl(0xce23e0); }
        [Rva(0xce2f70)] public void _PreprocessOnWaveWillStart() { throw new NoImpl(0xce2f70); }
        [Rva(0xce2d80)] public void _PreprocessLevelTeam(bool isLeft) { throw new NoImpl(0xce2d80); }
        [Rva(0xce1f90)] public void _DoResetTrapOnWaveWillFinish() { throw new NoImpl(0xce1f90); }
        [Rva(0xce1a90)] public void _DoClearOnWaveWillStart() { throw new NoImpl(0xce1a90); }
        [Rva(0xce3910)] public void _TriggerNpcFastForward() { throw new NoImpl(0xce3910); }
        [Rva(0xce3050)] public void _RecordRoundFinishUnit() { throw new NoImpl(0xce3050); }
        [Rva(0xce39f0)] public void _UnloadPool() { throw new NoImpl(0xce39f0); }
        [Rva(0xce1190)] public void SetPaused(bool isPaused) { throw new NoImpl(0xce1190); }
        [Rva(0xce12a0)] public void SetPrepared() { throw new NoImpl(0xce12a0); }
        [Rva(0xce1300)] public void SetReady() { throw new NoImpl(0xce1300); }
        [Rva(0xce1240)] public void SetPlaying() { throw new NoImpl(0xce1240); }
        [Rva(0xce1360)] public void SetUnstable() { throw new NoImpl(0xce1360); }
        [Rva(0xcdfff0)] public bool NextFrame(bool additional) { throw new NoImpl(0xcdfff0); }
        [Rva(0xcdf740)] public void ApplyAction(Torappu.UI.EnemyDuel.Service.EnemyDuelServiceAction action) { throw new NoImpl(0xcdf740); }
        [Rva(0xce16f0)] public void _ApplyOprt_Character(Torappu.UI.EnemyDuel.Service.EnemyDuelServiceAction oprt) { }
        [Rva(0xce0360)] public void OnRoundChanged(Torappu.UI.EnemyDuel.Service.EnemyDuelBattleStatus status) { throw new NoImpl(0xce0360); }
        [Rva(0xce0540)] public void OnStateChanged(Torappu.UI.EnemyDuel.Service.EnemyDuelBattleStatus status) { throw new NoImpl(0xce0540); }
        [Rva(0xce34e0)] public void _ResetRandomSeed(Torappu.UI.EnemyDuel.Service.EnemyDuelBattleStatus status) { throw new NoImpl(0xce34e0); }
        [Rva(0xce0f30)] public void SendBetRequest(string playerId, Torappu.Battle.EnemyDuel.EnemyDuelChoiceSide side, bool isPlayer, bool isAllIn) { throw new NoImpl(0xce0f30); }
        [Rva(0xce1020)] public void SendEmojiRequest(string emojiGroup, string emojiId) { throw new NoImpl(0xce1020); }
        [Rva(0xce1100)] public void SendQuitRequest() { throw new NoImpl(0xce1100); }
        [Rva(0xce3670)] public void _SendRoundSettleRequest(Torappu.Battle.EnemyDuel.EnemyDuelRoundResult result) { throw new NoImpl(0xce3670); }
        [Rva(0xce2b00)] public void _OnReceiveGameFinish() { throw new NoImpl(0xce2b00); }
        protected EnemyDuelGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public enum InternalState
        {
            NONE = 0,
            PREPARED = 1,
            READY = 2,
            PLAYING = 3,
        }

        public partial class EnemyDuelPlayerManager
        {
            public int m_curRoundIndex;
            public List<Torappu.Battle.EnemyDuel.EnemyDuelNpcSortData> m_npcSortList;
            public Dictionary<Torappu.Battle.EnemyDuel.EnemyDuelNpcSelector, float> m_npcSelectorData;
            public Torappu.Battle.EnemyDuel.EnemyDuelPlayerData m_selfPlayerData;
            public ActivityEnemyDuelModeData m_subModeData;
            public ActivityEnemyDuelData m_actData;
            public System.Random m_playerRandom;
            public bool m_hasNpcPlayer;

            [Rva(0xce99b0)] public void InitPlayers(LevelData levelData, ActivityEnemyDuelData actData, ActivityEnemyDuelModeData subModeData, Torappu.Battle.EnemyDuel.EnemyDuelInput inputData) { throw new NoImpl(0xce99b0); }
            [Rva(0xce9b40)] public void ResetSeed(int seed) { throw new NoImpl(0xce9b40); }
            [Rva(0xce9ad0)] public void PreparePlayerDataBeforeWaveStart(int curRoundIndex) { throw new NoImpl(0xce9ad0); }
            [Rva(0xce97a0)] public void CalculateNpcChoiceOnBet(EnemyDuelGameMode gameMode, ActivityEnemyDuelRoundData roundData) { throw new NoImpl(0xce97a0); }
            [Rva(0xce9840)] public void CalculateNpcFinalScore(int remainingRoundCnt, int roundIndex, List<ActivityEnemyDuelRoundData> roundDataList) { throw new NoImpl(0xce9840); }
            [Rva(0xcebed0)] public void _ProcessPlayerData(ActivityEnemyDuelData battleData, Torappu.Battle.EnemyDuel.EnemyDuelInput inputData) { throw new NoImpl(0xcebed0); }
            [Rva(0xceba30)] public void _ProcessNpcData(ActivityEnemyDuelData battleData, Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelPlayerData> playerDataDict, List<string> npcIds) { throw new NoImpl(0xceba30); }
            [Rva(0xceb360)] public void _ProcessNpcData(ActivityEnemyDuelData battleData, int npcCnt, Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelPlayerData> playerDataDict) { throw new NoImpl(0xceb360); }
            [Rva(0xceb1c0)] public int _GetNpcSurviveCnt(Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelPlayerData> playerDataDict) { throw new NoImpl(0xceb1c0); }
            [Rva(0xceaa60)] public void _CalculateRestNpcResult(List<ActivityEnemyDuelRoundData> roundDataList, int fakeRound, Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelPlayerData> playerDataDic) { throw new NoImpl(0xceaa60); }
            [Rva(0xcea680)] public void _CalculateNpcChoice(EnemyDuelGameMode gameMode, ActivityEnemyDuelRoundData roundData) { throw new NoImpl(0xcea680); }
            [Rva(0xce9fe0)] public void _CalculateDefaultStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc, ActivityEnemyDuelNpcData data) { throw new NoImpl(0xce9fe0); }
            [Rva(0xcead40)] public float _CalculateTeamScoreBySide(bool isLeft, ActivityEnemyDuelNpcData npcInfoData) { throw new NoImpl(0xcead40); }
            [Rva(0xce9e50)] public void _CalculateChooseWinStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc) { throw new NoImpl(0xce9e50); }
            [Rva(0xce9d20)] public void _CalculateChooseOddStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc) { throw new NoImpl(0xce9d20); }
            [Rva(0xcea260)] public void _CalculateFollowStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc, bool isFollowMore, Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelPlayerData> playerDataDict) { throw new NoImpl(0xcea260); }
            [Rva(0xce9bc0)] public void _CalculateChooseByEnemyCountParityStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc, bool chooseOdd) { throw new NoImpl(0xce9bc0); }
            [Rva(0xceaff0)] public int _GetEnemyCountParityBySide(bool isLeft) { throw new NoImpl(0xceaff0); }
            [Rva(0xcea120)] public void _CalculateFixedChoiceStrategy(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc, bool alwaysLeft) { throw new NoImpl(0xcea120); }
            [Rva(0xcec4e0)] public void _RefreshNpcChoice(Torappu.Battle.EnemyDuel.EnemyDuelPlayerData npc, float scoreLeft, float scoreRight) { throw new NoImpl(0xcec4e0); }
            [Rva(0xcec590)] public EnemyDuelPlayerManager() { throw new NoImpl(0xcec590); }
        }

        public partial class EnemyDuelWaveManager
        {
            public LevelData m_levelData;
            public Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData> m_allEnemyExtraData;
            public List<ActivityEnemyDuelRoundData> m_roundDataList;
            public Dictionary<string, List<Torappu.Battle.EnemyDuel.EnemyDuelPoolDataWithWeight>> m_poolDataDict;
            public Dictionary<string, List<GridPosition>> m_startPos;
            public List<List<GridPosition>> m_startPosForLeftSurpriseAttacker;
            public List<List<GridPosition>> m_startPosForRightSurpriseAttacker;
            public int m_maxRoundCnt;
            public int m_hasGenerateRound;
            public RouteData.CheckpointData m_checkpointData;
            public Vector2 m_spawnRandomRange;
            public const float ROUND_END_WAIT_TIME = 2f;
            public const float ENEMY_WAVE_INTERVAL = 1.5f;
            public const float MAX_ENEMY_COST = 999999f;
            public const float MAX_WAIT_TIME = 10000f;
            public const float MIN_LAST_ENEMY_PROB = 0.0199999996f;
            public const string TILE_START = "tile_start_dqq";
            public const string TILE_END = "tile_end_dqq";
            public const string SURPRISE_ATTACKER_SPAWN_POSITION = "surprise_attacker_spawn_position";
            public const int ENEMY_SPAWN_POSITION_COUNT = 1;
            public const float ENEMY_SPAWN_INTERVAL = 0.100000001f;
            public GridPosition m_giantEnemySpawnPosition;

            [Rva(0xcecb30)] public void Init(LevelData levelData, ActivityEnemyDuelData actData, ActivityEnemyDuelModeData modeData) { throw new NoImpl(0xcecb30); }
            [Rva(0xcec750)] public void GenerateNextWaves(int roundIndex) { throw new NoImpl(0xcec750); }
            [Rva(0xceca60)] public int GetRemainingRoundCnt(int roundIndex) { throw new NoImpl(0xceca60); }
            [Rva(0xcec9b0)] public ActivityEnemyDuelRoundData GetCurRoundData(int roundIndex) { throw new NoImpl(0xcec9b0); }
            [Rva(0xcecad0)] public List<ActivityEnemyDuelRoundData> GetRoundData() { throw new NoImpl(0xcecad0); }
            [Rva(0xcec6a0)] public List<GridPosition> CollectSummonPositionByTeamSide(SideTypeIndex teamSide) { throw new NoImpl(0xcec6a0); }
            [Rva(0xcf05a0)] public void _ProcessRoundData(ActivityEnemyDuelData actData, ActivityEnemyDuelModeData modeData) { throw new NoImpl(0xcf05a0); }
            [Rva(0xcf00d0)] public void _ProcessPoolData(ActivityEnemyDuelData actData, string poolKey) { throw new NoImpl(0xcf00d0); }
            [Rva(0xcefb50)] public float _GetWeightByPoolTypeString(Torappu.Battle.EnemyDuel.EnemyDuelRoundPoolType poolType, ActivityEnemyDuelPoolData poolData) { throw new NoImpl(0xcefb50); }
            [Rva(0xcefd90)] public void _ProcessEnemyData() { throw new NoImpl(0xcefd90); }
            [Rva(0xcef160)] public LevelData.WaveData _GenerateRound(int round) { throw new NoImpl(0xcef160); }
            [Rva(0xceeba0)] public void _GenerateDefaultBranch() { throw new NoImpl(0xceeba0); }
            [Rva(0xcf0910)] public void _SelectEnemyForEachTeam(List<Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData> selected, Dictionary<string, Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData> enemyForTheRound, int typeCnt, string enemyPoolKey) { throw new NoImpl(0xcf0910); }
            [Rva(0xced250)] public bool _AvailableEnemy(string enemyId) { throw new NoImpl(0xced250); }
            [Rva(0xcef640)] public int _GetActionCnt() { throw new NoImpl(0xcef640); }
            [Rva(0xcef740)] public int _GetBranchActionCnt() { throw new NoImpl(0xcef740); }
            [Rva(0xcefcf0)] public bool _NeedRoute(LevelData.WaveData.FragmentData.ActionData action) { throw new NoImpl(0xcefcf0); }
            [Rva(0xcf1170)] public void _UpdateRoutes() { throw new NoImpl(0xcf1170); }
            [Rva(0xcf0d10)] public void _UpdateExtraRoutes() { throw new NoImpl(0xcf0d10); }
            [Rva(0xceefe0)] public LevelData.WaveData _GenerateDefaultWave() { throw new NoImpl(0xceefe0); }
            [Rva(0xcecca0)] public void _AssignPointsToEachEnemy(float score, string tileKey, List<Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData> enemyList, bool unharmful, LevelData.WaveData outWave) { throw new NoImpl(0xcecca0); }
            [Rva(0xcee0e0)] public void _GenerateActionsByPriority(string tileKey, List<Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData> enemyList, bool unharmful, LevelData.WaveData outWave) { throw new NoImpl(0xcee0e0); }
            [Rva(0xcef990)] public int _GetDifferentActionCountById(List<LevelData.WaveData.FragmentData.ActionData> actions, bool unharmful, string enemyId) { throw new NoImpl(0xcef990); }
            [Rva(0xced8d0)] public List<GridPosition> _CollectSpawnPositions(string tileKey) { throw new NoImpl(0xced8d0); }
            [Rva(0xced330)] public List<GridPosition> _CollectSpawnPositionsForSurpriseAttacker(bool isLeft) { throw new NoImpl(0xced330); }
            [Rva(0xcede00)] public void _GenerateAction(Torappu.Battle.EnemyDuel.EnemyDuelEnemyGenerationData enemy, GridPosition position, float spawnDelay, bool unharmful, List<RouteData> routes, List<LevelData.WaveData.FragmentData.ActionData> actions) { throw new NoImpl(0xcede00); }
            [Rva(0xcedb80)] public void _GenerateActionForBranch(string enemyId, GridPosition position, float spawnDelay, bool unharmful, List<RouteData> extraRoutes, List<LevelData.WaveData.FragmentData.ActionData> actions) { throw new NoImpl(0xcedb80); }
            [Rva(0xcf1580)] public EnemyDuelWaveManager() { throw new NoImpl(0xcf1580); }
        }
    }

    public partial class FootballCupGameMode : DefaultGameMode, IFootballMode
    {
        public const int LAND_FOOTBALL_PREDELAY = 2;
        public const int FOOTBALL_RESPAWN_COST_MULTI_CNT = 0;
        public const int FOOTBALL_RESPAWN_COST_MULTIPLIER = 1;
        public const int FOOTBALL_RESPAWN_COST_MAX_MULTIPLIER = 1;
        public const int FOOTBALL_PENALTY_ROUND_CNT = 6;
        public bool blockWaveFinished;
        public FootballCupPreProcessor m_processor;
        public Scheduler.DefaultWaveHandler m_waveHandler;
        public string m_actId;
        public bool skipRestStage;
        public ObjectPtr<FootballEnemy> m_football;
        public FP m_footballMaxPlayTime;
        public FP m_holdingFootballRemainTime;
        public bool m_isTrainingLevel;
        public SideTypeIndex m_cachedScoreSideTypeIndex;
        public PeriodicTimer m_maxPlayTimer;
        public PeriodicTimer m_landingFootballTimer;
        public bool m_waitingForWaveStart;
        public PeriodicTimer m_waveStartWaitTimer;
        public Vector2 m_targetLandPosition;
        public Vector2 m_defaultLandPosition;
        public bool m_isAllyHoldingFootball;
        public bool m_isLandingFootball;
        public bool m_hasScored;
        public int m_curWave;
        public Torappu.Battle.Effects.Effect m_cachedLandBallEffect;
        public bool m_checkRoundFinish;
        public bool m_pendingFinishByGoalDifference;
        public bool m_blockOperatorDeployUntilNextWave;
        public bool m_isInPenaltyShootout;
        public bool m_isPenaltyFirstWave;
        public int m_curPenaltyRoundCnt;
        public bool m_isAllyRoundInPenalty;
        public bool m_isFootballKickedInPenalty;
        public bool m_allyPenaltyImmuneEverInRound;
        public int m_curWaveLevel;
        public bool m_isWarmUpMatch;
        public int m_deltaBuildableCharCntInPenalty;
        public Torappu.Battle.FootballCup.FootballStadiumType m_stadiumType;
        public int m_winGoalDifference;
        public List<string> m_enabledHiddenGroups;
        public GridPosition m_landBallOffset;
        public Blackboard m_enemyScoreBlackboard;
        public int[] _scoreStatus;
        public int[] _penaltyScoreStatus;
        public int[] _penaltyScoreParam;

        public FootballCupPreProcessor footballCupProcessor
        {
            [Rva(0xcf5740)] get { throw new NoImpl(0xcf5740); }
        }
        public bool checkRoundFinish
        {
            [Rva(0xcf5620)] get { return m_checkRoundFinish; }
        }
        public FP footballRemainTime
        {
            [Rva(0xcf57f0)] get { throw new NoImpl(0xcf57f0); }
        }
        public Torappu.Battle.FootballCup.FootballStadiumType stadiumType
        {
            [Rva(0xcf59e0)] get { return m_stadiumType; }
        }
        public int curWaveLevel
        {
            [Rva(0xcf5680)] get { return m_curWaveLevel; }
        }
        public string actId
        {
            [Rva(0xcf5560)] get { return m_actId; }
        }
        public override bool enableHudSlowTicker
        {
            [Rva(0xcf56e0)] get { return true; }
        }
        public override bool allowPoolManagerUnload
        {
            [Rva(0xcf55c0)] get { return true; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xcf58c0)] get { return m_isInPenaltyShootout; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xcf5860)] get { throw new NoImpl(0xcf5860); }
        }
        public override bool HookGetNextWave
        {
            [Rva(0xcf5500)] get { return m_isTrainingLevel == false; }
        }
        public bool isInPenaltyShootout
        {
            [Rva(0xcf5980)] get { return m_isInPenaltyShootout; }
        }
        public bool isAllyRoundInPenalty
        {
            [Rva(0xcf5920)] get { return m_isAllyRoundInPenalty; }
        }
        public Scheduler.DefaultWaveHandler waveHandler
        {
            [Rva(0xcf5a40)] get { throw new NoImpl(0xcf5a40); }
        }
        [Rva(0xcf52a0)] public FootballCupGameMode(ref GameModeMeta meta) { throw new NoImpl(0xcf52a0); }
        [Rva(0xcf2050)] public override bool HookEnemyReachedExitAudio(Enemy enemy) { return true; }
        [Rva(0xcf2220)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xcf2220); }
        [Rva(0xcf40e0)] public override void PostprocessRuneExtraData(Torappu.Battle.Runes.Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xcf40e0); }
        [Rva(0xcf1840)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xcf1840); }
        [Rva(0xcf20c0)] public override bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { return m_blockOperatorDeployUntilNextWave; }
        [Rva(0xcf1fa0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xcf1fa0); }
        [Rva(0xcf2c30)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xcf2c30); }
        [Rva(0xcf41d0)] public override bool TryGetNextWaveIndexInGameMode(out int index) { throw new NoImpl(0xcf41d0); }
        [Rva(0xcf3ef0)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcf3ef0); }
        [Rva(0xcf31d0)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xcf31d0); }
        [Rva(0xcf2150)] public void InitFootball(Vector2 position, FootballEnemy enemy) { throw new NoImpl(0xcf2150); }
        [Rva(0xcf2870)] public void LandFootball(Vector2 position, bool force) { throw new NoImpl(0xcf2870); }
        [Rva(0xcf2ae0)] public void OnAllyHoldFootball(FP holdingFootballRemainTime, Tile tile, PlayerSide playerSide) { throw new NoImpl(0xcf2ae0); }
        [Rva(0xcf3450)] public void OnHoldFootball(Tile tile, PlayerSide playerSide) { throw new NoImpl(0xcf3450); }
        [Rva(0xcf3bd0)] public void OnScoreAGoal(SideTypeIndex sideTypeIndex, int value) { throw new NoImpl(0xcf3bd0); }
        [Rva(0xcf1f10)] public int GetGoal(SideTypeIndex side) { throw new NoImpl(0xcf1f10); }
        [Rva(0xcf1ca0)] public bool CheckInWaitingForWaveStart() { throw new NoImpl(0xcf1ca0); }
        [Rva(0xcf2cf0)] public IEnumerator OnBeforeWaveStart() { throw new NoImpl(0xcf2cf0); }
        [Rva(0xcf2da0)] public void OnFootballManualTick(FP deltaTime) { throw new NoImpl(0xcf2da0); }
        [Rva(0xcf3500)] public void OnPenaltyShootoutManualTick(FP deltaTime) { throw new NoImpl(0xcf3500); }
        [Rva(0xcf4f90)] public bool _PenaltyShouldSkipJudgment(FootballEnemy football) { throw new NoImpl(0xcf4f90); }
        [Rva(0xcf4ec0)] public bool _PenaltyShouldFinishRoundWithoutGoal(FootballEnemy football) { throw new NoImpl(0xcf4ec0); }
        [Rva(0xcf49e0)] public void _EmitPenaltyRoundNoGoalFinish() { throw new NoImpl(0xcf49e0); }
        [Rva(0xcf3760)] public void OnRoundFinished() { throw new NoImpl(0xcf3760); }
        [Rva(0xcf47e0)] public void _DoLandFootball() { throw new NoImpl(0xcf47e0); }
        [Rva(0xcf4b10)] public void _InitLandFootballPosition(GridPosition holdFootballGridPos, bool needEffect) { throw new NoImpl(0xcf4b10); }
        [Rva(0xcf5050)] public void _ProcessDeckOnRoundFinished(Deck deck) { throw new NoImpl(0xcf5050); }
        [Rva(0xcf46a0)] public void _CheckFinishOrPenaltyShootout() { throw new NoImpl(0xcf46a0); }
        [Rva(0xcf51b0)] public bool _ShouldFinishByGoalDifference() { throw new NoImpl(0xcf51b0); }
        [Rva(0xcf4d00)] public void _LogGameResult() { throw new NoImpl(0xcf4d00); }
        [Rva(0xcf1db0)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xcf1db0); }
        [Rva(0xcf1d10)] public override Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler) { throw new NoImpl(0xcf1d10); }
        protected FootballCupGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class GameCityGameMode : DefaultGameMode
    {
        public const string BATTLE_UI_PLUGIN_PATH = "Activity/[UC]ActArcadeV2/Battle/gamecity_battle_ui_plugin.prefab";
        public const string STAGE_LEVEL_FORMAT = "level_";
        public const SlowMotionReason CONFIRMING_MINER_SKILL = (SlowMotionReason)(5);
        public static string[] BATTLE_LOG_FINISH_GAME_ENV_KEYS;
        public static string[] ARCBANK_SCORE_SOURCE_IDS;
        public FP m_score;
        public int m_curWave;
        public int m_maxWave;
        public int m_curArcgachaStartCnt;
        public string m_actId;
        public string m_levelId;
        public ActArcadeData.Rank m_curRank;
        public Torappu.Battle.GameCity.GameCityModeBattleData.GameCityInput m_input;
        public ActArcadeData.SubModeType m_subMode;
        public int m_rainbowScore;
        public FP m_waveDuration;
        public FP m_restDuration;
        public bool m_skipCurWave;
        public List<string> m_arcgachaObjectStart;
        public List<Torappu.Battle.GameCity.GameCityModeBattleData.GameCityArcgachaObjectData> m_arcgachaObject;
        public List<LegacyInLevelRuneData> m_extraLevelRunes;
        public List<string> m_branchMarked;
        public List<int> m_branchRoutes;
        public List<string> m_enemyHudScoreIds;
        public List<string> m_trapNotBuildableInRestIds;
        public Dictionary<ActArcadeData.Rank, float> m_rankData;
        public PeriodicTimer m_restingTimer;
        public PeriodicTimer m_waveTimer;
        public Dictionary<uint, int> m_enemyTriggerLineCount;
        public Dictionary<string, int> m_enemyScoreCount;
        public Dictionary<string, int> m_enemyTotalScore;
        public HashSet<string> m_waveClearExemptEnemyIds;
        public Torappu.Activity.GameCity.Battle.UI.GamecityBattleUIPlugin m_plugin;
        public List<LevelData.GlobalBuffData> m_globalBuffs;
        public List<GlobalEnvSystemData> m_globalEnvSystem;

        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xcfd4b0)] get { throw new NoImpl(0xcfd4b0); }
        }
        public ActArcadeData.SubModeType SubModeType
        {
            [Rva(0xcfd2e0)] get { return m_subMode; }
        }
        public int maxWave
        {
            [Rva(0xcfd5b0)] get { return m_maxWave; }
        }
        public int curWave
        {
            [Rva(0xcfd440)] get { return m_curWave; }
        }
        public bool isResting
        {
            [Rva(0xcfd520)] get { throw new NoImpl(0xcfd520); }
        }
        public bool skipCurWave
        {
            [Rva(0xcfd760)] get { return m_skipCurWave; }
            [Rva(0xcfda10)] set { throw new NoImpl(0xcfda10); }
        }
        public FP waveRestTime
        {
            [Rva(0xcfd8b0)] get { throw new NoImpl(0xcfd8b0); }
        }
        public FP waveRestTimeProgress
        {
            [Rva(0xcfd7e0)] get { throw new NoImpl(0xcfd7e0); }
        }
        public FP restingTime
        {
            [Rva(0xcfd690)] get { throw new NoImpl(0xcfd690); }
        }
        public ActArcadeData.Rank curRank
        {
            [Rva(0xcfd3d0)] get { return m_curRank; }
        }
        public string actId
        {
            [Rva(0xcfd350)] get { return m_actId; }
        }
        public int rainbowScore
        {
            [Rva(0xcfd620)] get { return m_rainbowScore; }
            [Rva(0xcfd980)] set { m_rainbowScore = value; }
        }
        [Rva(0xcfcdc0)] public GameCityGameMode(ref GameModeMeta meta) { throw new NoImpl(0xcfcdc0); }
        [Rva(0xcf95f0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xcf95f0); }
        [Rva(0xcf9bc0)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xcf9bc0); }
        [Rva(0xcf92f0)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xcf92f0); }
        [Rva(0xcf94c0)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xcf94c0); }
        [Rva(0xcfa8f0)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xcfa8f0); }
        [Rva(0xcf8780)] public override bool CheckUnitValidHudPlugin(Unit unit) { throw new NoImpl(0xcf8780); }
        [Rva(0xcfa820)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xcfa820); }
        [Rva(0xcf9af0)] public override string HookTileEffect(string originEffectKey) { throw new NoImpl(0xcf9af0); }
        [Rva(0xcfab40)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xcfab40); }
        [Rva(0xcf8db0)] public override void FinishGame(Action<BattleController.GameResult, bool> gameFinishCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xcf8db0); }
        [Rva(0xcfca60)] public static void _TriggerFinishGameBattleLogOnEnvs() { throw new NoImpl(0xcfca60); }
        [Rva(0xcf9580)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xcf9580); }
        [Rva(0xcf8610)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xcf8610); }
        [Rva(0xcf99d0)] public override bool HookBattleFinishAudio(BattleController.GameResult result) { throw new NoImpl(0xcf99d0); }
        [Rva(0xcfb2f0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xcfb2f0); }
        [Rva(0xcf89c0)] public override void DestroyEntity(Entity entity, Entity.FinishReason reason) { throw new NoImpl(0xcf89c0); }
        [Rva(0xcfb1a0)] public void SetWaveAndRestTime(FP wave, FP rest) { throw new NoImpl(0xcfb1a0); }
        [Rva(0xcf9690)] public float GetScoreMaxValue(ActArcadeData.Rank rank) { throw new NoImpl(0xcf9690); }
        [Rva(0xcf7fe0)] public void AddArcgachaObjects(List<Torappu.Battle.GameCity.GameCityModeBattleData.GameCityArcgachaObjectData> data) { throw new NoImpl(0xcf7fe0); }
        [Rva(0xcf7f00)] public void AddArcgachaObjectsStart(List<string> data) { throw new NoImpl(0xcf7f00); }
        [Rva(0xcfad00)] public string RandomGetArcgachaObject() { throw new NoImpl(0xcfad00); }
        [Rva(0xcfa630)] public void MarkBranch(string dataKey, LevelData.BranchData data) { throw new NoImpl(0xcfa630); }
        [Rva(0xcf9740)] public int GetScore() { throw new NoImpl(0xcf9740); }
        [Rva(0xcf80d0)] public void AddScore(FP value, Entity target) { throw new NoImpl(0xcf80d0); }
        [Rva(0xcf97e0)] public void GetTileScoreAdd(FP value) { throw new NoImpl(0xcf97e0); }
        [Rva(0xcfaf80)] public void RegisterWaveClearExemptEnemyId(string enemyId) { throw new NoImpl(0xcfaf80); }
        [Rva(0xcf8b10)] public void FinishCurWaveBecauseTimeUp() { throw new NoImpl(0xcf8b10); }
        [Rva(0xcfb040)] public void SetRestingTimerOnWaveFinish() { throw new NoImpl(0xcfb040); }
        [Rva(0xcfb250)] public void SetWaveTimerOnWaveStart(FP restTime) { throw new NoImpl(0xcfb250); }
        [Rva(0xcfb860)] public void UpdateRestingTimer(FP deltaTime) { throw new NoImpl(0xcfb860); }
        [Rva(0xcfb960)] public void UpdateWaveTimer(FP deltaTime) { throw new NoImpl(0xcfb960); }
        [Rva(0xcfc290)] public void _ParseMinerGlobalBuffs() { throw new NoImpl(0xcfc290); }
        [Rva(0xcfbc30)] public Dictionary<uint, int> _GetEnemyTriggerCountDict() { throw new NoImpl(0xcfbc30); }
        [Rva(0xcfba70)] public Dictionary<string, int> _GetEnemyScoreCountDict() { throw new NoImpl(0xcfba70); }
        [Rva(0xcfbb50)] public Dictionary<string, int> _GetEnemyTotalScoreDict() { throw new NoImpl(0xcfbb50); }
        [Rva(0xcfbd10)] public static bool _IsArcbankScoreSource(string enemyId) { throw new NoImpl(0xcfbd10); }
        [Rva(0xcfc4f0)] public void _TrackEnemyScoreTriggerIfNeeded(FP value, Entity target) { throw new NoImpl(0xcfc4f0); }
        [Rva(0xcfc000)] public void _LogEnemyScoreBattleInfo(BattleLogger logger) { throw new NoImpl(0xcfc000); }
        [Rva(0xcfbdc0)] public void _LogArcbankBattleInfo(BattleLogger logger) { throw new NoImpl(0xcfbdc0); }
        [Rva(0xcfc0c0)] public void _LogLinePassMaxBattleInfo(BattleLogger logger) { throw new NoImpl(0xcfc0c0); }
        [Rva(0xcf8900)] public override Scheduler.DefaultWaveHandler CreateWaveHandler(Scheduler scheduler) { throw new NoImpl(0xcf8900); }
        static GameCityGameMode() { } // .cctor 0xcfcc50: static data is imported from original memory
        protected GameCityGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class HalfIdleGameMode : DefaultGameMode
    {
        public const SlowMotionReason OPEN_EQUIP_PANEL = (SlowMotionReason)(5);
        public const string LHMINE_TAG = "lhmine";
        public const string LHUKMI_TAG = "LHUKMI";
        public int m_maxEnemyCapacity;
        public int m_occupiedEnemyCapacity;
        public PeriodicTimer m_enemyOverloadAlertTimer;
        public FP m_bossBranchTriggerTime;
        public bool m_hasTriggeredBossBranch;
        public FP m_maxPlayTime;
        public ObjectPtr<Enemy> m_boss;
        public bool m_bossKilled;
        public Torappu.Battle.HalfIdle.HalfIdleInput m_input;
        public Torappu.Battle.HalfIdle.HalfIdleOutput m_output;
        public bool m_hasCharacterLevelUp;
        public ListDict<string, int[]> m_resourceCountDict;
        public Dictionary<uint, HalfIdleCharacterExpData> m_characterExpDict;
        public HalfIdleBattleEquipManager m_equipManager;
        public EventPool<HalfIdleBattleData.HalfIdleBattleEvent> m_eventPool;
        public int m_curDeckPageIndex;
        public int m_maxDeckPageNum;
        public Act1VHalfIdleConstData m_constData;
        public Color m_customTileHighlightColor;
        public Color m_customTileEmissionHighlightColor;
        public List<Color> m_equipLevelColors;
        public Dictionary<ObjectPtr<Entity>, int> m_levelCapacityDict;
        public List<Entity> m_enemyCapacityWhiteList;
        public bool m_isLevelCapacityDictDirty;
        public Dictionary<string, List<HalfIdleWeightedBattleTrap>> m_trapItemPoolDict;
        public ListDict<uint, FP> m_trapCardGainTimeDict;
        public List<uint> m_trapCardNewAdded;
        public bool m_isEnemyOverloadWarning;
        public bool m_isEnemyOverloading;
        public List<FP> m_enemyRushTimeList;
        public FP m_battleFinishWarningTime;
        public int m_enemyOverloadWarningCnt;
        public bool m_isResourcePanelShowManually;
        public bool m_isResourcePanelShow;
        public bool m_isEquipPanelUnfolded;
        public bool m_isBattlePanelInteractable;
        public Act1VHalfIdleEquipType m_selectedEquipType;
        public List<NumericInfectFactor> m_infectFactorList;
        public const int MAX_DISTANCE = 1000000;
        public const string TILE_MARK_NOT_SUMMON = "tile_not_summon";
        public const float DEFAULT_WAIT_TIME = 1f;
        public const float DEFAULT_OFFSET = 0.100000001f;
        public static List<Tile> s_sharedTiles;
        public const string SUMMONABLE_BRANCH_PREFIX = "Circle_";
        public Dictionary<GridPosition, HalfIdleRouteInfo> m_mapPosToRouteInfoDict;
        public const string HALF_IDLE_TRAP_TAG = "HalfIdleTrap";
        public bool m_needCheckTrapUpgrade;

        public static HalfIdleGameMode instance
        {
            [Rva(0xd0e3a0)] get { throw new NoImpl(0xd0e3a0); }
        }
        public Act1VHalfIdleConstData constData
        {
            [Rva(0xd0dd50)] get { throw new NoImpl(0xd0dd50); }
        }
        public EventPool<HalfIdleBattleData.HalfIdleBattleEvent> eventPool
        {
            [Rva(0xd0e1c0)] get { return m_eventPool; }
        }
        public FP bossBranchTriggerTime
        {
            [Rva(0xd0dce0)] get { return m_bossBranchTriggerTime; }
        }
        public FP maxPlayTime
        {
            [Rva(0xd0ec70)] get { return m_maxPlayTime; }
        }
        public FP playTime
        {
            [Rva(0xd0ed50)] get { throw new NoImpl(0xd0ed50); }
        }
        public int occupiedEnemyCapacity
        {
            [Rva(0xd0ece0)] get { return m_occupiedEnemyCapacity; }
        }
        public int maxEnemyCapacity
        {
            [Rva(0xd0ec00)] get { return m_maxEnemyCapacity; }
        }
        public int currentLifePoint
        {
            [Rva(0xd0df40)] get { throw new NoImpl(0xd0df40); }
        }
        public int lostLifePointByEnemyOverload
        {
            [Rva(0xd0ea40)] get { throw new NoImpl(0xd0ea40); }
        }
        public int lostLifePointByOthers
        {
            [Rva(0xd0eae0)] get { throw new NoImpl(0xd0eae0); }
        }
        public List<FP> enemyRushTimeList
        {
            [Rva(0xd0e0c0)] get { return m_enemyRushTimeList; }
        }
        public bool isEnemyOverload
        {
            [Rva(0xd0e730)] get { return m_isEnemyOverloading; }
        }
        public bool isEnemyOverloadWarning
        {
            [Rva(0xd0e6b0)] get { return m_isEnemyOverloadWarning; }
        }
        public bool isBattleCountdown
        {
            [Rva(0xd0e4f0)] get { throw new NoImpl(0xd0e4f0); }
        }
        public FP lossLifeCountdown
        {
            [Rva(0xd0e9c0)] get { throw new NoImpl(0xd0e9c0); }
        }
        public bool hasCharacterLevelUp
        {
            [Rva(0xd0e2b0)] get { return m_hasCharacterLevelUp; }
        }
        public ListDict<string, int[]> resourceCountDict
        {
            [Rva(0xd0edf0)] get { return m_resourceCountDict; }
        }
        public bool isResourcePanelShow
        {
            [Rva(0xd0e940)] get { return m_isResourcePanelShow; }
        }
        public bool isResourcePanelShowManually
        {
            [Rva(0xd0e8c0)] get { return m_isResourcePanelShowManually; }
        }
        public bool isEquipPanelUnfolded
        {
            [Rva(0xd0e840)] get { return m_isEquipPanelUnfolded; }
        }
        public bool isBattlePanelInteractable
        {
            [Rva(0xd0e5b0)] get { return m_isBattlePanelInteractable; }
        }
        public bool isEquipAutoUpgradeOn
        {
            [Rva(0xd0e7b0)] get { throw new NoImpl(0xd0e7b0); }
        }
        public Act1VHalfIdleEquipType selectedEquipType
        {
            [Rva(0xd0ee70)] get { return m_selectedEquipType; }
        }
        public bool isBossKilled
        {
            [Rva(0xd0e630)] get { return m_bossKilled; }
        }
        public HalfIdleBattleEquipManager equipManager
        {
            [Rva(0xd0e140)] get { return m_equipManager; }
        }
        public string actId
        {
            [Rva(0xd0db80)] get { throw new NoImpl(0xd0db80); }
        }
        public int curDeckPageIndex
        {
            [Rva(0xd0dec0)] get { return m_curDeckPageIndex; }
        }
        public int maxDeckPageNum
        {
            [Rva(0xd0eb80)] get { return m_maxDeckPageNum; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd0e240)] get { throw new NoImpl(0xd0e240); }
        }
        public override bool enableParticleEffectManager
        {
            [Rva(0xd0e050)] get { return true; }
        }
        public override bool enableHudSlowTicker
        {
            [Rva(0xd0dfe0)] get { return true; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xd0e330)] get { return true; }
        }
        [Rva(0xd0d910)] public HalfIdleGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd0d910); }
        [Rva(0xd00f60)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xd00f60); }
        [Rva(0xd02690)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd02690); }
        [Rva(0xd04200)] public override void OnPostInit() { throw new NoImpl(0xd04200); }
        [Rva(0xd04040)] public override void OnEnemyReachExit(Enemy enemy, Tile cacheTile) { }
        [Rva(0xd04f30)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd04f30); }
        [Rva(0xd00d60)] public override bool GameNotFinishCondition() { throw new NoImpl(0xd00d60); }
        [Rva(0xd01870)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xd01870); }
        [Rva(0xd04170)] public override void OnPlayerLifeToZero(PlayerSide side) { throw new NoImpl(0xd04170); }
        [Rva(0xd037e0)] public override void OnCardSpawned(Deck.Card card, bool spawnManually) { throw new NoImpl(0xd037e0); }
        [Rva(0xd04320)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xd04320); }
        [Rva(0xd03be0)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xd03be0); }
        [Rva(0xd00de0)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xd00de0); }
        [Rva(0xcfea70)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xcfea70); }
        [Rva(0xcfe9a0)] public override bool AllowNoneBuildableType(BattleCharacterData sourceData) { throw new NoImpl(0xcfe9a0); }
        [Rva(0xcff970)] public override bool EnableGlobalBuffExtraData(GlobalBuff buff, LevelData.GlobalBuffData data) { return true; }
        [Rva(0xd01420)] public override object GetActMeta() { throw new NoImpl(0xd01420); }
        [Rva(0xd03550)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd03550); }
        [Rva(0xd04ab0)] public override void SortDeckRuntime(Deck.Card[] cards) { throw new NoImpl(0xd04ab0); }
        [Rva(0xd04da0)] public override void SortDeck(Deck.Card[] cards) { throw new NoImpl(0xd04da0); }
        [Rva(0xd039d0)] public override void OnDestroy() { throw new NoImpl(0xd039d0); }
        [Rva(0xd056f0)] public override bool TrySetTileHighlightType(Tile tile, bool isBuildable, BattleCharacterData sourceData) { throw new NoImpl(0xd056f0); }
        [Rva(0xd05630)] public override bool TryGetCustomTileHighlightColor(out Color customColor, out Color emissionColor) { throw new NoImpl(0xd05630); }
        [Rva(0xd040d0)] public override void OnModifyLifePoint(ref Modifier modifier) { throw new NoImpl(0xd040d0); }
        [Rva(0xd018f0)] public Color GetEquipLevelColor(int level) { throw new NoImpl(0xd018f0); }
        [Rva(0xcffa10)] public void FinishGame(bool isGiveUp) { throw new NoImpl(0xcffa10); }
        [Rva(0xd04920)] public void SetBattlePanelInteractable(bool value) { throw new NoImpl(0xd04920); }
        [Rva(0xd04a10)] public void SetResPanelShow(bool isShow) { throw new NoImpl(0xd04a10); }
        [Rva(0xd04e60)] public void SwitchCardListPage() { throw new NoImpl(0xd04e60); }
        [Rva(0xcffef0)] public List<Character> GainExp(Enemy enemy, List<Character> characters) { throw new NoImpl(0xcffef0); }
        [Rva(0xcff650)] public void DropItemOnEnemyDead(string enemyDropPool, Entity source) { throw new NoImpl(0xcff650); }
        [Rva(0xcffd10)] public void GainEquip(string equipPool, Entity source) { throw new NoImpl(0xcffd10); }
        [Rva(0xcffaf0)] public void GainEquipByAlias(string equipId, int level, string alias, Entity source) { throw new NoImpl(0xcffaf0); }
        [Rva(0xd00c80)] public void GainTrap(string trapPool, Entity source) { throw new NoImpl(0xd00c80); }
        [Rva(0xd00830)] public void GainTrapById(string trapKey, Entity source, int cnt) { throw new NoImpl(0xd00830); }
        [Rva(0xd052e0)] public bool TryGainResourcesFromPool(string poolKey, int num, Entity source) { throw new NoImpl(0xd052e0); }
        [Rva(0xd05520)] public bool TryGetCurResourceNum(string resourceId, out int num) { throw new NoImpl(0xd05520); }
        [Rva(0xd03350)] public void ModifyEnemyCapacity(Entity entity, int levelCapacity, bool isAdd) { throw new NoImpl(0xd03350); }
        [Rva(0xcfe880)] public void AddEnemyCapacityWhiteList(Enemy enemy) { throw new NoImpl(0xcfe880); }
        [Rva(0xd04800)] public void RemoveEnemyCapacityWhiteList(Enemy enemy) { throw new NoImpl(0xd04800); }
        [Rva(0xd053a0)] public void TryGetBattleItem(string poolKey, Entity source) { throw new NoImpl(0xd053a0); }
        [Rva(0xd03090)] public bool InsertNumericFactor(NumericInfectFactor.NumericInfectFactorCreateInfo nfci) { throw new NoImpl(0xd03090); }
        [Rva(0xd024a0)] public bool InactiveNumericFactor(NumericInfectFactor.NumericInfectFactorCreateInfo nfci) { throw new NoImpl(0xd024a0); }
        [Rva(0xd05d20)] public void UpgradeRandomEquip() { throw new NoImpl(0xd05d20); }
        [Rva(0xd0aa80)] public void _ResumeLevelBgm() { throw new NoImpl(0xd0aa80); }
        [Rva(0xd0cae0)] public void _UpdateLevelCapacity() { throw new NoImpl(0xd0cae0); }
        [Rva(0xd0d160)] public void _UpdateOverloadWarning() { throw new NoImpl(0xd0d160); }
        [Rva(0xd0a870)] public void _RefreshTrapCardGainDict(Deck deck) { throw new NoImpl(0xd0a870); }
        [Rva(0xd0a4f0)] public void _RefreshCurrentCardPage(Deck deck) { throw new NoImpl(0xd0a4f0); }
        [Rva(0xd0a690)] public void _RefreshMaxCardNum(Deck deck) { throw new NoImpl(0xd0a690); }
        [Rva(0xd06b70)] public bool _CheckCardInCurrentPage(int cardIndex, int pageIndex) { throw new NoImpl(0xd06b70); }
        [Rva(0xd0a1c0)] public void _ParsePreloadEnemy(LevelData levelData) { throw new NoImpl(0xd0a1c0); }
        [Rva(0xd066d0)] public void _BindBattleEvents() { throw new NoImpl(0xd066d0); }
        [Rva(0xd0c980)] public void _UnbindBattleEvents() { throw new NoImpl(0xd0c980); }
        [Rva(0xd09750)] public void _InitEquipLevelColors() { throw new NoImpl(0xd09750); }
        [Rva(0xd0a3a0)] public void _ParsePreloadTraps(BattlePlayerData playerData) { throw new NoImpl(0xd0a3a0); }
        [Rva(0xd07420)] public bool _CheckTileExcludedBuildable(Tile tile) { throw new NoImpl(0xd07420); }
        [Rva(0xd06f00)] public bool _CheckSpecialBuildCondition(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, Act1VHalfIdleTrapMeta trapMeta, PlayerSide operationSide) { throw new NoImpl(0xd06f00); }
        [Rva(0xd094a0)] public void _InitCharacterExpDict() { throw new NoImpl(0xd094a0); }
        [Rva(0xd08f10)] public void _InitByLevelConfig(Blackboard blackboard) { throw new NoImpl(0xd08f10); }
        [Rva(0xd09930)] public void _InitResourceNumDict() { throw new NoImpl(0xd09930); }
        [Rva(0xd09b00)] public void _InitTrapItemPool() { throw new NoImpl(0xd09b00); }
        [Rva(0xd0bc20)] public bool _TryGetItemPool(Act1VBattleItemDropSlot slot, out Act1VWeightedBattleItemPool itemPool) { throw new NoImpl(0xd0bc20); }
        [Rva(0xd0c280)] public bool _TryGetTrapFromPool(string poolKey, out string trapKey) { throw new NoImpl(0xd0c280); }
        [Rva(0xd0d310)] public void _UpdateTrapDropWeight(List<HalfIdleWeightedBattleTrap> trapPool, string trapKey) { throw new NoImpl(0xd0d310); }
        [Rva(0xd0c040)] public bool _TryGetResourcesFromPool(string poolKey, Entity source) { throw new NoImpl(0xd0c040); }
        [Rva(0xd0bf50)] public void _TryGetMileStone(int cnt, Entity source) { throw new NoImpl(0xd0bf50); }
        [Rva(0xd07c70)] public NumericInfectFactor.ValidSourceType _ConvertEntityToFactorSourceType(Entity source) { throw new NoImpl(0xd07c70); }
        [Rva(0xd0b5c0)] public bool _TryGainResource(string resourceId, int num, Entity source) { throw new NoImpl(0xd0b5c0); }
        [Rva(0xd06ca0)] public bool _CheckMlyssWtrmanNeedAttributeUpdate(Character character) { throw new NoImpl(0xd06ca0); }
        [Rva(0xd087b0)] public int _GetEnemyExpValue(string enemyId) { throw new NoImpl(0xd087b0); }
        [Rva(0xd0a9d0)] public NumericInfectFactor.AffectType _ResourceIdToAffectType(string resourceId) { throw new NoImpl(0xd0a9d0); }
        [Rva(0xd06e50)] public bool _CheckNumericInfectFactorValidSourceType(NumericInfectFactor.ValidSourceType targetType, NumericInfectFactor.ValidSourceType validType) { throw new NoImpl(0xd06e50); }
        [Rva(0xd06880)] public int _CalculateFinalValue(float rawValue, NumericInfectFactor.AffectType affectType, NumericInfectFactor.ValidSourceType validSourceType) { throw new NoImpl(0xd06880); }
        [Rva(0xd05fb0)] public bool _AddExpToCharacter(Character character, int addExp) { throw new NoImpl(0xd05fb0); }
        [Rva(0xd0a000)] public void _LevelUpCharacter(Deck.Card card) { throw new NoImpl(0xd0a000); }
        [Rva(0xd0af30)] public bool _TimeIsUp() { throw new NoImpl(0xd0af30); }
        [Rva(0xd08880)] public int _GetEnemyLevelCapacity(EnemyLevelType enemyLevelType) { throw new NoImpl(0xd08880); }
        [Rva(0xd06540)] public void _AdvanceBossBranchTriggerTime(Deck.Card card, bool spawnManually) { throw new NoImpl(0xd06540); }
        [Rva(0xd0c510)] public void _TryTriggerBossBranch() { throw new NoImpl(0xd0c510); }
        [Rva(0xd0b190)] public void _TriggerBossBranchPreview() { throw new NoImpl(0xd0b190); }
        [Rva(0xd0c7c0)] public void _TryWarningEnemyRush() { throw new NoImpl(0xd0c7c0); }
        [Rva(0xd0cee0)] public void _UpdateLifePointTimer(FP deltaTime) { throw new NoImpl(0xd0cee0); }
        [Rva(0xd0b9b0)] public static void _TryGatherTempCharacters(List<BattleCharacterData> tokenList) { throw new NoImpl(0xd0b9b0); }
        [Rva(0xd07e20)] public static void _GatherExBattleTraps() { throw new NoImpl(0xd07e20); }
        [Rva(0xd0abb0)] public void _SetEquipPanelUnfolded(object arg) { throw new NoImpl(0xd0abb0); }
        [Rva(0xd0b0e0)] public void _ToggleEquipAutoUpgradeOn(object arg) { throw new NoImpl(0xd0b0e0); }
        [Rva(0xd0ad20)] public void _SetResPanelShowManually(object arg) { throw new NoImpl(0xd0ad20); }
        [Rva(0xd0d700)] public void _WearEquip(object arg) { throw new NoImpl(0xd0d700); }
        [Rva(0xd019f0)] public HalfIdleRouteInfo HalfIdleGetRouteInfo(GridPosition gridPosition) { throw new NoImpl(0xd019f0); }
        [Rva(0xd023b0)] public static HalfIdleRangeIdType HalfIdleStringToRangeType(string rangeId) { throw new NoImpl(0xd023b0); }
        [Rva(0xd01ff0)] public bool HalfIdleSpawnEnemyInRange(string rangeId, string overrideEnemyKey, GridPosition anchorPos, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, BuffData buffToEnemy, Blackboard buffBlackboard, Entity buffSource, Ability sourceAbility) { throw new NoImpl(0xd01ff0); }
        [Rva(0xd08980)] public bool _HalfIdleCheckTileAbleToSummonEnemy(Tile tile, MotionMode motionMode) { throw new NoImpl(0xd08980); }
        [Rva(0xd01b60)] public Enemy HalfIdleSpawnEnemyAtCertainPosition(string overrideEnemyKey, GridPosition startPos, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, BuffData buffToEnemy, Blackboard buffBlackboard, Entity buffSource, Ability sourceAbility) { throw new NoImpl(0xd01b60); }
        [Rva(0xd079a0)] public void _ConstructMapPosToRouteInfoDict() { throw new NoImpl(0xd079a0); }
        [Rva(0xd0d5f0)] public bool _ValidateTileBeingAddedToMapPosDict(Tile tile) { throw new NoImpl(0xd0d5f0); }
        [Rva(0xd07510)] public bool _ComputeRouteInfo(GridPosition gridPosition, HalfIdleRouteInfo routeCheckPointInfo) { throw new NoImpl(0xd07510); }
        [Rva(0xcff3e0)] public bool CheckNearByRoad(string rangeId, GridPosition anchorPos) { throw new NoImpl(0xcff3e0); }
        [Rva(0xd08a60)] public void _HalfIdleUpdateSTilesByRangeId(string rangeId, GridPosition anchorPos) { throw new NoImpl(0xd08a60); }
        [Rva(0xd05db0)] public bool UpgradeTrap(Trap trapHadle, HalfIdleTrapUpgradeMsg msg) { throw new NoImpl(0xd05db0); }
        [Rva(0xd01ae0)] public void HalfIdleNotifyTrapUpgrade() { throw new NoImpl(0xd01ae0); }
        [Rva(0xd0b390)] public void _TriggerTrapUpgradeCheck() { throw new NoImpl(0xd0b390); }
        static HalfIdleGameMode() { } // .cctor 0xd0d870: static data is imported from original memory
        [Rva(0xd05b70)] public int _SortDeckRuntime_b__126_0(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd05b70); }
        protected HalfIdleGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public partial class NumericInfectFactor
        {
            public bool m_valide;
            public float m_value;
            public AffectType m_affectType;
            public CalcType m_calcType;
            public string m_key;
            public ValidSourceType m_validSource;

            public bool valide
            {
                [Rva(0x5244c0)] get { return m_valide; }
                [Rva(0x5245a0)] set { throw new NoImpl(0x5245a0); }
            }
            public float value
            {
                [Rva(0x533e30)] get { return m_value; }
                [Rva(0x533e40)] set { throw new NoImpl(0x533e40); }
            }
            public AffectType affectType
            {
                [Rva(0x52cd30)] get { return m_affectType; }
                [Rva(0x52ce50)] set { throw new NoImpl(0x52ce50); }
            }
            public CalcType calcType
            {
                [Rva(0x52cd50)] get { return m_calcType; }
                [Rva(0x52d070)] set { throw new NoImpl(0x52d070); }
            }
            public string key
            {
                [Rva(0x523c40)] get { return m_key; }
                [Rva(0x525050)] set { m_key = value; }
            }
            public ValidSourceType validSource
            {
                [Rva(0x531460)] get { return m_validSource; }
            }
            [Rva(0xd1a510)] public NumericInfectFactor() { throw new NoImpl(0xd1a510); }
            [Rva(0xd1a520)] public NumericInfectFactor(NumericInfectFactorCreateInfo ci) { throw new NoImpl(0xd1a520); }

            public enum AffectType
            {
                None = 0,
                Exp = 1,
                ExpBook = 2,
            }

            public enum CalcType
            {
                NONE = 0,
                ADD = 1,
                MUL = 2,
                FINAL_ADD = 3,
            }

            public enum ValidSourceType
            {
                NONE = 0,
                NONE_ENTITY = 1,
                ENEMY = 2,
                CHARACTER = 4,
                ALL = 7,
            }

            public partial struct NumericInfectFactorCreateInfo
            {
                public bool valide;
                public float value;
                public AffectType affectType;
                public CalcType calcType;
                public string key;
                public ValidSourceType validSource;

                [Rva(0xd1a4a0)] public bool Match(NumericInfectFactor factor) { throw new NoImpl(0xd1a4a0); }
            }
        }

        public enum HalfIdleRangeIdType
        {
            None = 0,
            R_x_4 = 1,
            R_x_5 = 2,
            R_lhtown = 3,
        }

        public partial class HalfIdleRouteInfo
        {
            public string branchId;
            public float minDistance;
            public int checkPointIndex;

            [Rva(0xd0eef0)] public HalfIdleRouteInfo() { throw new NoImpl(0xd0eef0); }
        }

        public partial struct HalfIdleTrapUpgradeMsg
        {
            public string originTrapId;
            public string targetTrapId;
            public GridPosition originTrapPos;
            public GridPosition targetTrapPos;
            public SharedConsts.Direction direction;
            public bool force;

            [Rva(0xd0ef50)] public HalfIdleTrapUpgradeMsg(Entity source, Entity target, HalfIdleTrapUpgradeMap upgradeKV, bool force) : this() { throw new NoImpl(0xd0ef50); }
        }

        public partial class HalfIdleTrapUpgradeMap
        {
            public string trapTag;
            public string direvedTrapID;

            [Rva(0x52acc0)] public HalfIdleTrapUpgradeMap() { }
        }
    }

    public partial class LegionGameMode : DefaultGameMode
    {
        public Torappu.Battle.Legion.LegionInput m_input;
        public List<BattleCharacterData> m_preLocatedCharacterCardList;
        public List<Deck.Card> m_usingCharacterCardList;
        public List<Deck.Card> m_pendingCharacterCardList;
        public List<Deck.Card> m_usedCharacterCardList;
        public int m_currentCardPrice;
        public int m_drawCardFromLibLogIndex;
        public int m_currentDangerLevel;
        public int m_addPriceWhenReShuffle;
        public bool m_hasReshuffled;
        public bool m_needShowAddPrice;
        public int m_allCharacterCardCnt;
        public Deck.Card m_cachedCardLastDraw;
        public List<Deck.Card> m_redrawToHandCharacterCardList;
        public List<Deck.TokenCard> m_refreshedTokenCardList;
        public List<Deck.Card> m_cachedBlastCardList;
        public List<Deck.Card> m_rewardCardList;
        public List<Deck.Card> m_discardCardCardList;
        public List<Deck.Card> m_lastSelectCharacterCardList;
        public List<uint> m_useOnlyOnceCardUIDList;
        public List<BattleCharacterData> m_characterDataOrderList;
        public List<BattleCharacterData> m_preGivenTokenList;
        public LegionModeSettings gameSettings;
        public Action<Torappu.Battle.Legion.LegionModeOnCardFullParam> onCardFullPutToUsed;
        public System.Action onWaveWillStart;
        public List<LevelData.GlobalBuffData> m_globalBuffs;
        public LegionCharacterStatusManager m_charStatusManager;
        public List<Character> m_bannedOverlapList;
        public List<Deck.Card> m_getCardLibraryByTypeResult;

        public int maxProfessionBuffCount
        {
            [Rva(0xd19f60)] get { throw new NoImpl(0xd19f60); }
        }
        public int professionLevelAdd
        {
            [Rva(0xd1a030)] get { throw new NoImpl(0xd1a030); }
        }
        public int usedCardCount
        {
            [Rva(0xd1a170)] get { throw new NoImpl(0xd1a170); }
        }
        public int remainingCardCount
        {
            [Rva(0xd1a0a0)] get { throw new NoImpl(0xd1a0a0); }
        }
        public bool needPlayReshuffle
        {
            [Rva(0xd19fd0)] get { return m_hasReshuffled; }
            [Rva(0xd1a430)] set { m_hasReshuffled = value; }
        }
        public int goldForEndPrepare
        {
            [Rva(0xd19af0)] get { throw new NoImpl(0xd19af0); }
        }
        public int goldForWaveEnd
        {
            [Rva(0xd19b60)] get { throw new NoImpl(0xd19b60); }
        }
        public int initRedrawCount
        {
            [Rva(0xd19e80)] get { throw new NoImpl(0xd19e80); }
        }
        public int ingameRedrawCount
        {
            [Rva(0xd19e10)] get { throw new NoImpl(0xd19e10); }
        }
        public int inHandCardCount
        {
            [Rva(0xd19cb0)] get { throw new NoImpl(0xd19cb0); }
        }
        public int maxCardCount
        {
            [Rva(0xd19ef0)] get { throw new NoImpl(0xd19ef0); }
        }
        public bool ableToDrawNextCard
        {
            [Rva(0xd196f0)] get { throw new NoImpl(0xd196f0); }
        }
        public bool handCardNotFull
        {
            [Rva(0xd19bd0)] get { throw new NoImpl(0xd19bd0); }
        }
        public bool currentGoldEnough
        {
            [Rva(0xd198b0)] get { throw new NoImpl(0xd198b0); }
        }
        public int addPriceWhenReshuffle
        {
            [Rva(0xd19780)] get { throw new NoImpl(0xd19780); }
        }
        public bool showAddPriceWhenReshuffle
        {
            [Rva(0xd1a110)] get { return m_needShowAddPrice; }
        }
        public int currentCardPrice
        {
            [Rva(0xd19850)] get { throw new NoImpl(0xd19850); }
            [Rva(0xd1a1e0)] set { throw new NoImpl(0xd1a1e0); }
        }
        public int currentGold
        {
            [Rva(0xd19980)] get { throw new NoImpl(0xd19980); }
            [Rva(0xd1a270)] set { throw new NoImpl(0xd1a270); }
        }
        public Deck.Card cachedCardLastDraw
        {
            [Rva(0xd197f0)] get { return m_cachedCardLastDraw; }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xd19c50)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd19a90)] get { throw new NoImpl(0xd19a90); }
        }
        [Rva(0xd19020)] public LegionGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd19020); }
        [Rva(0xd11fd0)] public List<Deck.Card> GetCardLibraryByType(LegionCardLibraryType cardType) { throw new NoImpl(0xd11fd0); }
        [Rva(0xd159b0)] public void ShuffleAllPendingAndUsedCards() { throw new NoImpl(0xd159b0); }
        [Rva(0xd176f0)] public void _OnCardPutToHand(Deck.Card card) { throw new NoImpl(0xd176f0); }
        [Rva(0xd16c00)] public void _DrawCardToHand(Deck.Card card) { throw new NoImpl(0xd16c00); }
        [Rva(0xd16970)] public void _DrawCardToHandDirectly(Deck.Card card) { throw new NoImpl(0xd16970); }
        [Rva(0xd16ee0)] public void _DrawCardsFromPendingToHand(int count) { throw new NoImpl(0xd16ee0); }
        [Rva(0xd16860)] public void _DrawCardFromPendingToHand() { throw new NoImpl(0xd16860); }
        [Rva(0xd18270)] public void _PickDifferentKindCard(List<Deck.Card> sourceList, List<Deck.Card> resultList) { throw new NoImpl(0xd18270); }
        [Rva(0xd17df0)] public void _PickCardBySpecificKeys(List<string> cardKeys, List<Deck.Card> resultList) { throw new NoImpl(0xd17df0); }
        [Rva(0xd15550)] public void SelectCardToHandFromOtherLibrary(Torappu.Battle.UI.BattleLegionSelectCardParam param) { throw new NoImpl(0xd15550); }
        [Rva(0xd14e90)] public bool RefreshSelectCardList(ref Torappu.Battle.UI.BattleLegionSelectCardParam param) { throw new NoImpl(0xd14e90); }
        [Rva(0xd0fe40)] public void DrawCardFromCardLibrary(List<uint> selectRangeIds, List<uint> selectIds, Torappu.Battle.UI.BattleLegionSelectCardParam selectData) { throw new NoImpl(0xd0fe40); }
        [Rva(0xd0f0a0)] public void AddProfessionLevelFromLastSelectCards(Character character) { throw new NoImpl(0xd0f0a0); }
        [Rva(0xd10ca0)] public void DrawNextCard(bool noCost, bool isManual) { throw new NoImpl(0xd10ca0); }
        [Rva(0xd113e0)] public bool DrawNextProfessionCard(ProfessionCategory professionGroup, bool drawCardFromUsedAndPending) { throw new NoImpl(0xd113e0); }
        [Rva(0xd10ff0)] public bool DrawNextProfessionCard(ProfessionCategory professionGroup, int cnt, out List<Deck.Card> cardList, bool drawCardFromUsedAndPending) { throw new NoImpl(0xd10ff0); }
        [Rva(0xd18b20)] public void _PutCardToUsed(Deck.Card card) { throw new NoImpl(0xd18b20); }
        [Rva(0xd18a10)] public void _PutCardToPending(Deck.Card card) { throw new NoImpl(0xd18a10); }
        [Rva(0xd18f10)] public void _UpdateCharacterCardCnt(Deck.Card card, bool isAdd) { throw new NoImpl(0xd18f10); }
        [Rva(0xd18950)] public void _PutCardToDiscard(Deck.Card card) { throw new NoImpl(0xd18950); }
        [Rva(0xd18d60)] public void _ReleaseFromDiscardLibraryIfNeed(Deck.Card card) { throw new NoImpl(0xd18d60); }
        [Rva(0xd187e0)] public void _PutCardToBlastCardList(Deck.Card card) { throw new NoImpl(0xd187e0); }
        [Rva(0xd18cc0)] public void _RedrawCardToHandNextTick(Deck.Card card) { throw new NoImpl(0xd18cc0); }
        [Rva(0xd11890)] public void ForceRecycleCard(Deck.Card card) { throw new NoImpl(0xd11890); }
        [Rva(0xd0fd20)] public void DiscardCardFromLibrary(LegionCardLibraryType cardType, Deck.Card discardCard) { throw new NoImpl(0xd0fd20); }
        [Rva(0xd11950)] public void GainCardToLibrary(LegionCardLibraryType libraryType, Deck.Card gainCard) { throw new NoImpl(0xd11950); }
        [Rva(0xd10b10)] public void DrawCardFromLibraryViaTag(LegionCardLibraryType cardType, string[] tags, int count) { throw new NoImpl(0xd10b10); }
        [Rva(0xd109a0)] public void DrawCardFromLibraryViaId(LegionCardLibraryType cardType, string id) { throw new NoImpl(0xd109a0); }
        [Rva(0xd149f0)] public void RedrawCards(List<Deck.Card> cardList) { throw new NoImpl(0xd149f0); }
        [Rva(0xd15650)] public void SetCardUseOnlyOnce(uint uid) { throw new NoImpl(0xd15650); }
        [Rva(0xd148e0)] public void PutCardToUsed(Deck.Card card) { throw new NoImpl(0xd148e0); }
        [Rva(0xd130b0)] public void ModifyCharacterOverlapState(Character character, bool noOverlap) { throw new NoImpl(0xd130b0); }
        [Rva(0xd15200)] public bool ReleaseDiscardCardByKey(string cardKey) { throw new NoImpl(0xd15200); }
        [Rva(0xd18e30)] public void _SetCardHidden(Deck.Card card, bool isHide) { throw new NoImpl(0xd18e30); }
        [Rva(0xd13b20)] public override void PreprocessPlayerData(List<BattlePlayerData> dataList) { throw new NoImpl(0xd13b20); }
        [Rva(0xd14540)] public override void PreprocessPlayerDeckList(ListDict<PlayerSide, Deck> deckList) { throw new NoImpl(0xd14540); }
        [Rva(0xd136d0)] public override void OnPostInit() { throw new NoImpl(0xd136d0); }
        [Rva(0xd13a90)] public override LevelData.Options PostprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xd13a90); }
        [Rva(0xd18440)] public void _ProcessLevelConfig(Blackboard blackboard) { throw new NoImpl(0xd18440); }
        [Rva(0xd13860)] public override void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xd13860); }
        [Rva(0xd138f0)] public override void ParseBattleEvents(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0xd138f0); }
        [Rva(0xd0f300)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xd0f300); }
        [Rva(0xd127a0)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xd127a0); }
        [Rva(0xd11af0)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xd11af0); }
        [Rva(0xd12970)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd12970); }
        [Rva(0xd15b60)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd15b60); }
        [Rva(0xd13630)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { }
        [Rva(0xd13360)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd13360); }
        [Rva(0xd13550)] public override void OnCardRecycle(Deck.Card card) { throw new NoImpl(0xd13550); }
        [Rva(0xd17850)] public void _OnCardRecycle(Deck.Card card) { throw new NoImpl(0xd17850); }
        [Rva(0xd0f960)] public override bool CheckCardReadyToSpawn(Deck.Card card) { throw new NoImpl(0xd0f960); }
        [Rva(0xd11d40)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xd11d40); }
        [Rva(0xd171b0)] public static List<BattleCharacterData> _GetPreGivenTokens(Torappu.Battle.Legion.LegionInput input) { throw new NoImpl(0xd171b0); }
        [Rva(0xd15890)] public void ShowStatusMessage(Character character) { throw new NoImpl(0xd15890); }
        [Rva(0xd124f0)] public int GetLegionGold(PlayerSide side) { throw new NoImpl(0xd124f0); }
        [Rva(0xd15710)] public int SetLegionGold(int value, PlayerSide side) { throw new NoImpl(0xd15710); }
        [Rva(0xd0f000)] public void AddLegionGold(int addValue, PlayerSide side) { throw new NoImpl(0xd0f000); }
        [Rva(0xd123d0)] public void GetGoldViaProfessionBuffCount(Character source, int goldPerBuff) { throw new NoImpl(0xd123d0); }
        [Rva(0xd120f0)] public int GetCardsNumByType(LegionCardLibraryType cardType) { throw new NoImpl(0xd120f0); }
        [Rva(0xd12490)] public int GetLegionDangerLevel() { return m_currentDangerLevel; }
        [Rva(0xd14be0)] public void RefreshLegionModeDangerLevel(int level) { throw new NoImpl(0xd14be0); }
        [Rva(0xd125d0)] public LegionCharacterStatusManager.LegionCharacterStatus GetOwnerStatus(Character character, bool initIfNull) { throw new NoImpl(0xd125d0); }
        [Rva(0xd15370)] public bool ReplaceCharacter(Character source, Character target) { throw new NoImpl(0xd15370); }
        [Rva(0xd0fa30)] public bool CheckCharacterNoOverlap(Character character) { throw new NoImpl(0xd0fa30); }
        [Rva(0xd0f250)] public void AddTargetProfessionLevelDirectly(ProfessionCategory profession, Character target, int levelCount) { throw new NoImpl(0xd0f250); }
        [Rva(0xd0fc90)] public void ClearTargetProfessionLevel(Character character) { throw new NoImpl(0xd0fc90); }
        [Rva(0xd15170)] public void RefreshTargetProfessionBuff(Character character) { throw new NoImpl(0xd15170); }
        [Rva(0xd13000)] public void MarkCharReturnToHandAndKeepStatues(Character source, bool isRedrawOnReplace) { throw new NoImpl(0xd13000); }
        [Rva(0xd15ad0)] public void TemporaryAddEachProfessionStatus(Character target) { throw new NoImpl(0xd15ad0); }
        [Rva(0xd11800)] public void FinishTemporaryProfessionStatus(Character target) { throw new NoImpl(0xd11800); }
        [Rva(0xd12f00)] public void MarkCardReturnToHand(Character source, bool needKeepStatus) { throw new NoImpl(0xd12f00); }
        [Rva(0xd12680)] public int GetProfessionBuffMaxCnt(Character character) { throw new NoImpl(0xd12680); }
        [Rva(0xd132a0)] public void ModifyProfessionBuffMaxCnt(Character character, int addValue, bool isReset) { throw new NoImpl(0xd132a0); }
        [Rva(0xd0fad0)] public bool CheckLastSelectCardsContainsProfessionCategory(ProfessionCategory profession) { throw new NoImpl(0xd0fad0); }
        [Rva(0xd131e0)] public void ModifyProfessionBuffDefaultAddCnt(Character character, int addValue, bool isReset) { throw new NoImpl(0xd131e0); }
        [Rva(0xd12340)] public List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> GetCharacterProfessionStatus(uint characterUid) { throw new NoImpl(0xd12340); }
        [Rva(0xd12280)] public List<Torappu.Battle.Legion.LegionModeProfessionBuffStatus> GetCharacterProfessionStatusWithHighLight(Character fromTarget, Character toTarget, List<ProfessionCategory> hlList) { throw new NoImpl(0xd12280); }
        [Rva(0xd12710)] public int GetProfessionBuffNum(Character character) { throw new NoImpl(0xd12710); }
        [Rva(0xd128e0)] public int GetStatusProfessionCnt(Character character) { throw new NoImpl(0xd128e0); }
        [Rva(0xd12830)] public int GetSpecifiedProfessionStatusBuffCnt(Character character, ProfessionCategory queryProfession) { throw new NoImpl(0xd12830); }
        [Rva(0xd11650)] public Deck.Card FindUsingCardByUniqueId(uint uid) { throw new NoImpl(0xd11650); }
        [Rva(0xd16750)] public void _DoAnimForCardFullToHand(Deck.Card card) { throw new NoImpl(0xd16750); }
        [Rva(0xd0f630)] public bool CheckCardIsInAllCardLibrary(Deck.Card card) { throw new NoImpl(0xd0f630); }
        [Rva(0xd0f7c0)] public bool CheckCardIsInSomeCardLibrary(LegionCardLibraryType type, Deck.Card card) { throw new NoImpl(0xd0f7c0); }
        [Rva(0xd0f710)] public bool CheckCardIsInOnlyCardLibrary(Deck.Card card) { throw new NoImpl(0xd0f710); }
        [Rva(0xd0f8d0)] public bool CheckCardIsUsing(Deck.Card card) { throw new NoImpl(0xd0f8d0); }
        [Rva(0xd16530)] public void _CheckRefreshedTokenCardList() { throw new NoImpl(0xd16530); }
        [Rva(0xd16380)] public void _CheckRedrawToHandCardList() { throw new NoImpl(0xd16380); }
        [Rva(0xd15d80)] public void _CheckBlastCardList() { throw new NoImpl(0xd15d80); }
        [Rva(0xd16050)] public void _CheckNeedRefillPendingFromUsed(bool isRedraw) { throw new NoImpl(0xd16050); }
        [Rva(0xd15ed0)] public bool _CheckNeedInitReShuffle(List<BattleCharacterData> dataList) { throw new NoImpl(0xd15ed0); }
        [Rva(0xd17a00)] public void _OnDrawNextCardByManualEvent() { throw new NoImpl(0xd17a00); }
        [Rva(0xd17b50)] public void _OnRefreshCardEvent() { throw new NoImpl(0xd17b50); }
        [Rva(0xd17ca0)] public void _OnRefreshDangerLevelEvent() { throw new NoImpl(0xd17ca0); }
        [Rva(0xd17550)] public void _LogDrawCardFromCardLibrary(Deck.Card rewardCard, string logKey) { throw new NoImpl(0xd17550); }
        [Rva(0xd17440)] public void _LogCurrentDangerLevel(int level) { throw new NoImpl(0xd17440); }
        protected LegionGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public partial class LegionModeSettings
        {
            public Dictionary<ProfessionCategory, int> professionBuffPartDict;
            public HashSet<ProfessionCategory> inheritableBuffProfession;
            public Dictionary<ProfessionCategory, Blackboard> redrawOnReplaceProfession;
            public HashSet<uint> redrawTargetsToHand;

            [Rva(0xd1aa30)] public void Init(Torappu.Battle.Legion.LegionInput input) { throw new NoImpl(0xd1aa30); }
            [Rva(0xd1aec0)] public LegionModeSettings() { throw new NoImpl(0xd1aec0); }
        }
    }

    public partial class MultiplayerGameMode : DefaultGameMode, IMultiplayerGameMode, IGameMode
    {
        public BattleController.FrameData m_frameData;
        public Torappu.Multiplayer.MultiplayerInput m_data;
        public InternalState m_state;

        public InternalState state
        {
            [Rva(0xd1c350)] get { return m_state; }
            [Rva(0xd1c400)] set { m_state = value; }
        }
        public override bool allowManualTick
        {
            [Rva(0xd1bfe0)] get { return true; }
        }
        public override bool isOnline
        {
            [Rva(0xd1c1c0)] get { return true; }
        }
        public override bool isLargeMap
        {
            [Rva(0xd1c0a0)] get { return true; }
        }
        public override bool isMultiLayerMap
        {
            [Rva(0xd1c160)] get { return true; }
        }
        public override bool isLowMemoryGameMode
        {
            [Rva(0xd1c100)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd1c040)] get { throw new NoImpl(0xd1c040); }
        }
        public bool isPrepared
        {
            [Rva(0xd1c280)] get { return m_state == GameModeFactory.MultiplayerGameMode.InternalState.PREPARED; }
        }
        public bool isRunning
        {
            [Rva(0xd1c2e0)] get { throw new NoImpl(0xd1c2e0); }
        }
        public bool isPlaying
        {
            [Rva(0xd1c220)] get { return m_state == GameModeFactory.MultiplayerGameMode.InternalState.PLAYING; }
        }
        [Rva(0xd1bf20)] public MultiplayerGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd1bf20); }
        [Rva(0xd1b7b0)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd1b7b0); }
        [Rva(0xd1bc10)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xd1bc10); }
        [Rva(0xd1b600)] public override bool HookPlayerOp_Withdraw(Character character) { throw new NoImpl(0xd1b600); }
        [Rva(0xd1b2b0)] public override bool HookPlayerOp_Spawn(uint uniqueId, SharedConsts.Direction direction, Tile tile) { throw new NoImpl(0xd1b2b0); }
        [Rva(0xd1b4c0)] public override bool HookPlayerOp_TrigSkill(Character character) { throw new NoImpl(0xd1b4c0); }
        [Rva(0xd1b740)] public override SpeedLevel HookSpeedLevel(SpeedLevel originSpeedLevel) { throw new NoImpl(0xd1b740); }
        [Rva(0xd1bb30)] public void SetReady() { throw new NoImpl(0xd1bb30); }
        [Rva(0xd1bac0)] public void SetPrepared() { throw new NoImpl(0xd1bac0); }
        [Rva(0xd1ba50)] public void SetPlaying() { throw new NoImpl(0xd1ba50); }
        [Rva(0xd1bba0)] public void SetUnstable() { throw new NoImpl(0xd1bba0); }
        [Rva(0xd1b960)] public bool NextFrame(bool additional) { throw new NoImpl(0xd1b960); }
        [Rva(0xd1b080)] public void ApplyOprt(Torappu.Multiplayer.PlayerOprtData oprt) { throw new NoImpl(0xd1b080); }
        [Rva(0xd1bde0)] public void _SendOprt(Torappu.Multiplayer.PlayerOperator oprt, BattleCharacterData.Signiture sig, GridPosition grid, SharedConsts.Direction dir) { throw new NoImpl(0xd1bde0); }
        [Rva(0xd1bca0)] public void _SendOprtCharacter(Torappu.Multiplayer.CharacterAction oprt, BattleCharacterData.Signiture sig, GridPosition grid, SharedConsts.Direction dir) { throw new NoImpl(0xd1bca0); }
        protected MultiplayerGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public enum InternalState
        {
            NONE = 0,
            PREPARED = 1,
            READY = 2,
            PLAYING = 3,
            PAUSE = 4,
            UNSTABLE = 5,
        }
    }

    public partial class RacingGameMode : DefaultGameMode
    {
        public Torappu.Battle.Racing.RacingInput m_input;
        public Torappu.Battle.Racing.RacingBattleManager m_racingManager;
        public List<Torappu.Battle.Racing.InternalRacingFinishRecord> m_internalFinishRecords;
        public int m_circleCnt;
        public int m_circleCheckpointCnt;
        public FP m_realRacingStartTime;
        public bool m_isRacingFinished;
        public Torappu.Battle.Racing.RacingOutput m_output;

        public Torappu.Battle.Racing.RacingInput input
        {
            [Rva(0xd1def0)] get { return m_input; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd1de90)] get { throw new NoImpl(0xd1de90); }
        }
        public int circleCheckpointCnt
        {
            [Rva(0xd1ddd0)] get { return m_circleCheckpointCnt; }
        }
        public int circleCnt
        {
            [Rva(0xd1de30)] get { return m_circleCnt; }
        }
        public FP realRacingStartTime
        {
            [Rva(0xd1e0a0)] get { return m_realRacingStartTime; }
            [Rva(0xd1e100)] set { m_realRacingStartTime = value; }
        }
        public RacingEnemy myRacingEnemy
        {
            [Rva(0xd1df50)] get { throw new NoImpl(0xd1df50); }
        }
        public int myRanking
        {
            [Rva(0xd1dfc0)] get { throw new NoImpl(0xd1dfc0); }
        }
        public List<ObjectPtr<RacingEnemy>> racingEnemies
        {
            [Rva(0xd1e030)] get { throw new NoImpl(0xd1e030); }
        }
        [Rva(0xd1db90)] public RacingGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd1db90); }
        [Rva(0xd1c740)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xd1c740); }
        [Rva(0xd1d0b0)] public void UseCurrentItem() { throw new NoImpl(0xd1d0b0); }
        [Rva(0xd1ca20)] public SandboxV2RacingItemInfo GetCurrentItemInfo() { throw new NoImpl(0xd1ca20); }
        [Rva(0xd1cb30)] public void SetRacingInfo(int circleCheckpointCnt, int circleCnt) { throw new NoImpl(0xd1cb30); }
        [Rva(0xd1cd20)] public void UpdateRacingFinish(RacingEnemy enemy) { throw new NoImpl(0xd1cd20); }
        [Rva(0xd1c4d0)] public Torappu.Battle.Racing.RacingOutput FetchRacingBattleOutput() { return m_output; }
        [Rva(0xd1cbc0)] public override void StartGame(System.Action doDefaultStart) { throw new NoImpl(0xd1cbc0); }
        [Rva(0xd1ca90)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xd1ca90); }
        [Rva(0xd1c650)] public override bool GameNotFinishCondition() { throw new NoImpl(0xd1c650); }
        [Rva(0xd1c530)] public override void FinishGame(Action<BattleController.GameResult, bool> gameOverCallback, BattleController.GameResult result, bool silent) { throw new NoImpl(0xd1c530); }
        [Rva(0xd1cc50)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd1cc50); }
        [Rva(0xd1d120)] public Dictionary<string, Torappu.Battle.Racing.RacingFinishRecord> _AchieveRacingRecords() { throw new NoImpl(0xd1d120); }
        [Rva(0xd1d600)] public static void _TryGatherDynamicAbilities(Torappu.Battle.Racing.RacingInput input, List<object> dynamicAbilities) { throw new NoImpl(0xd1d600); }
        protected RacingGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class RoguelikeDeifyGameMode : RoguelikeGameMode
    {
        public const string COST_ZERO_CARD_BUFF_KEY = "set_cost_zero";
        public const string RESPAWN_ZERO_CARD_BUFF_KEY = "set_respawn_zero";
        public const int COST_DELTA = -999;
        public const float RESPAWN_TIME_DELTA = -999f;
        public const string DEIFY_UI_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/rogue_5/RoguelikeDeify/roguelike_deify_ui_plugin.prefab";
        public GameStage m_gameStage;
        public DeifyBattleResult m_battleResult;
        public FP m_maxPlayTime;
        public FP m_chooseTime;
        public List<Trap> m_deifyTrapList;
        public List<Character> m_chosenCharacterList;

        public GameStage gameStage
        {
            [Rva(0xd203c0)] get { return m_gameStage; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd20360)] get { throw new NoImpl(0xd20360); }
        }
        public override bool isInCommonGameStage
        {
            [Rva(0xd20420)] get { throw new NoImpl(0xd20420); }
        }
        public int deifyTrapCnt
        {
            [Rva(0xd202f0)] get { throw new NoImpl(0xd202f0); }
        }
        public int deifyCharacterCnt
        {
            [Rva(0xd20280)] get { throw new NoImpl(0xd20280); }
        }
        public DeifyBattleResult battleResult
        {
            [Rva(0xd20220)] get { return m_battleResult; }
        }
        [Rva(0xd200e0)] public RoguelikeDeifyGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd200e0); }
        [Rva(0xd1e520)] public int GetRemainingTime() { throw new NoImpl(0xd1e520); }
        [Rva(0xd1e4a0)] public int GetMaxTime() { throw new NoImpl(0xd1e4a0); }
        [Rva(0xd1fb50)] public void SetChooseTime() { throw new NoImpl(0xd1fb50); }
        [Rva(0xd1e6d0)] public virtual void InitGameStartStage() { throw new NoImpl(0xd1e6d0); }
        [Rva(0xd1e630)] public virtual void InitDeifyStartBattleStage() { throw new NoImpl(0xd1e630); }
        [Rva(0xd1e170)] public virtual void CheckGameFinish() { throw new NoImpl(0xd1e170); }
        [Rva(0xd1eb80)] public virtual void ModifyCardsInStageChosen(Deck.Card card) { throw new NoImpl(0xd1eb80); }
        [Rva(0xd1e900)] public virtual void ModifyCardsInStageBattle() { throw new NoImpl(0xd1e900); }
        [Rva(0xd1f980)] public void SetCardCostZero(Deck.Card card) { throw new NoImpl(0xd1f980); }
        [Rva(0xd1fbd0)] public void SetRespawnTimeAndMultCntZero(Deck.Card card) { throw new NoImpl(0xd1fbd0); }
        [Rva(0xd1f840)] public void RemoveCardBuff() { throw new NoImpl(0xd1f840); }
        [Rva(0xd1f5e0)] public void ReceiveUIBtnStartConfirm() { throw new NoImpl(0xd1f5e0); }
        [Rva(0xd1f640)] public bool RegisterChosenCharacter(Character character) { throw new NoImpl(0xd1f640); }
        [Rva(0xd1f740)] public bool RegisterDeifyTrap(Trap deifyTrap) { throw new NoImpl(0xd1f740); }
        [Rva(0xd1ff90)] public void _SwitchDeifyTrapMode() { throw new NoImpl(0xd1ff90); }
        [Rva(0xd1e760)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd1e760); }
        [Rva(0xd1fdb0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd1fdb0); }
        [Rva(0xd1f050)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xd1f050); }
        [Rva(0xd1fe40)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xd1fe40); }
        [Rva(0xd1f3c0)] public override void PreProcessDeckCards(IList<Deck.Card> cards) { throw new NoImpl(0xd1f3c0); }
        [Rva(0xd1ef40)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xd1ef40); }
        [Rva(0xd1f160)] public override void OnGameOver(ref BattleController.GameResult result) { throw new NoImpl(0xd1f160); }
        protected RoguelikeDeifyGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public enum DeifyBattleResult
        {
            Lose = 1,
            Win = 2,
        }

        public enum GameStage
        {
            STAGE_CHOSEN = 0,
            STAGE_BATTLE = 1,
        }
    }

    public partial class RoguelikeDuelGameMode : RoguelikeGameMode
    {
        public static string[] LEGACY_DUEL_TOPIC_IDS;
        public const string DUEL_UI_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/rogue_4/RoguelikeDuel/roguelike_duel_ui_plugin.prefab";
        public const string DUEL_CAMERA_PLUGIN_PATH = "UI/RoguelikeTopic/Topics/rogue_4/RoguelikeDuel/roguelike_duel_camera_plugin.prefab";
        public const string LOG_LOSS = "1";
        public const string LOG_DRAW = "2";
        public const string LOG_WIN = "3";
        public const string SINGLE_ROUTE = "Walk";
        public const string DOUBLE_ROUTE_1 = "Walk_1";
        public const string DOUBLE_ROUTE_2 = "Walk_2";
        public const string GROUP_ID = "group_id";
        public const string REFRESH_LIMIT_TIME = "refresh_limit_time";
        public const string COST_ZERO_CARD_BUFF_KEY = "set_cost_zero";
        public const string RESPAWN_ZERO_CARD_BUFF_KEY = "set_respawn_zero";
        public const int COST_DELTA = -999;
        public const float RESPAWN_TIME_DELTA = -999f;
        public const int GROUP_NUM = 3;
        public int m_battleAreaBegin;
        public int m_battleAreaEnd;
        public FP m_maxPlayTime;
        public FP m_chooseTime;
        public GameStage m_gameStage;
        public DuelMode m_duelMode;
        public DuelBattleResult m_duelBattleResult;
        public List<int> m_chosenTrapCols;
        public int m_chosenGroupId;
        public string m_withdrawCardName;
        public int m_refreshLimitTimes;
        public int m_currentRefreshTimes;
        public bool m_receiveUIBtnStartConfirm;
        public bool m_chosenSync;
        public RoguelikeDuelSchedulerPreprocessor m_schedulerPreprocessor;
        public List<Enemy> m_chosenEnemyList;
        public List<string> m_chosenCharacterList;
        public List<string> m_chosenCharacterLogList;

        public DuelBattleResult duelBattleResult
        {
            [Rva(0xd24b10)] get { return m_duelBattleResult; }
        }
        public int deployedCharacterCount
        {
            [Rva(0xd24a80)] get { throw new NoImpl(0xd24a80); }
        }
        public int chosenEnemyCount
        {
            [Rva(0xd249f0)] get { throw new NoImpl(0xd249f0); }
        }
        public int duelModeToInt
        {
            [Rva(0xd24b80)] get { throw new NoImpl(0xd24b80); }
        }
        public GameStage gameStage
        {
            [Rva(0xd24c70)] get { return m_gameStage; }
        }
        public override bool isInCommonGameStage
        {
            [Rva(0xd24d50)] get { throw new NoImpl(0xd24d50); }
        }
        public override bool hasExtraBuildCondition
        {
            [Rva(0xd24ce0)] get { return true; }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd24c00)] get { throw new NoImpl(0xd24c00); }
        }
        [Rva(0xd21090)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd21090); }
        [Rva(0xd22b70)] public override bool TryHookCheckWaveNotFinish(bool schedulerResult, out bool result) { throw new NoImpl(0xd22b70); }
        [Rva(0xd21010)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { return m_schedulerPreprocessor; }
        [Rva(0xd22ad0)] public override void Tick(System.Action doDefaultTick) { throw new NoImpl(0xd22ad0); }
        [Rva(0xd21ec0)] public override void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xd21ec0); }
        [Rva(0xd22030)] public override void OnUnitRegistered(Unit unit) { throw new NoImpl(0xd22030); }
        [Rva(0xd22310)] public override void PreProcessDeckCards(IList<Deck.Card> cards) { throw new NoImpl(0xd22310); }
        [Rva(0xd21950)] public override void OnCardListChanged(Deck.Card card) { throw new NoImpl(0xd21950); }
        [Rva(0xd21af0)] public override void OnCharacterFinished(Character character, Entity.FinishReason reason) { throw new NoImpl(0xd21af0); }
        [Rva(0xd207c0)] public override bool CheckBuildable(BuildCondition buildCondition, Tile tile, SharedConsts.Direction direction, bool spawnManually, bool overflowOccupiedCnt, BattleCharacterData sourceData, PlayerSide operationSide) { throw new NoImpl(0xd207c0); }
        [Rva(0xd20d80)] public override PlayerBattleRank GetBattleCompleteRank() { throw new NoImpl(0xd20d80); }
        [Rva(0xd21820)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xd21820); }
        [Rva(0xd247e0)] public RoguelikeDuelGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd247e0); }
        [Rva(0xd21d20)] public void OnDuelBattleStart() { throw new NoImpl(0xd21d20); }
        [Rva(0xd22cb0)] public void WithDrawAllCharacters() { throw new NoImpl(0xd22cb0); }
        [Rva(0xd21330)] public void KillAllEnemies() { throw new NoImpl(0xd21330); }
        [Rva(0xd22a40)] public void SetDuelMode(DuelMode duelMode) { m_duelMode = duelMode; }
        [Rva(0xd20650)] public void AddChosenTrapCol(int col) { throw new NoImpl(0xd20650); }
        [Rva(0xd22920)] public void SetChosenGroupId(int groupid) { m_chosenGroupId = groupid; }
        [Rva(0xd229b0)] public void SetChosenSync(bool flag) { m_chosenSync = flag; }
        [Rva(0xd20af0)] public bool CheckConvertBattleStage() { throw new NoImpl(0xd20af0); }
        [Rva(0xd21730)] public void ModifyPlaceAreaData(Blackboard blackboard) { throw new NoImpl(0xd21730); }
        [Rva(0xd20570)] public void AddChosenEnemy(Enemy enemy) { throw new NoImpl(0xd20570); }
        [Rva(0xd20490)] public void AddChosenCharacter(string charId) { throw new NoImpl(0xd20490); }
        [Rva(0xd225d0)] public void ReceiveUIBtnStartConfirm() { throw new NoImpl(0xd225d0); }
        [Rva(0xd237f0)] public void _OnTileClicked(object args) { throw new NoImpl(0xd237f0); }
        [Rva(0xd241c0)] public void _ShowEnemyToast(Enemy enemy, string desc) { throw new NoImpl(0xd241c0); }
        [Rva(0xd23540)] public void _HideCardExceptChosenCharacters() { throw new NoImpl(0xd23540); }
        [Rva(0xd244b0)] public void _SummonChosenEnemies() { throw new NoImpl(0xd244b0); }
        [Rva(0xd243a0)] public void _StartSummonEnemy(string branchId, string enemyId) { throw new NoImpl(0xd243a0); }
        [Rva(0xd23dd0)] public void _SetCardCostZero(Deck.Card card) { throw new NoImpl(0xd23dd0); }
        [Rva(0xd23fc0)] public void _SetRespawnTimeAndMultCntZero(Deck.Card card) { throw new NoImpl(0xd23fc0); }
        [Rva(0xd23c80)] public void _RemoveCardBuff() { throw new NoImpl(0xd23c80); }
        [Rva(0xd23230)] public void _CheckGameFinish() { throw new NoImpl(0xd23230); }
        [Rva(0xd22f10)] public void _AddDuelGameInfoLog(int chosenGroup, string gameResult) { throw new NoImpl(0xd22f10); }
        [Rva(0xd20e40)] public int GetMaxTime() { throw new NoImpl(0xd20e40); }
        [Rva(0xd20ee0)] public int GetRemainingTime() { throw new NoImpl(0xd20ee0); }
        [Rva(0xd22880)] public void SetChooseTime() { throw new NoImpl(0xd22880); }
        [Rva(0xd20a60)] public bool CheckCanRefresh() { throw new NoImpl(0xd20a60); }
        [Rva(0xd22790)] public void RefreshEnemy() { throw new NoImpl(0xd22790); }
        [Rva(0xd20b80)] public bool CheckInRefreshStatus() { throw new NoImpl(0xd20b80); }
        [Rva(0xd20c90)] public bool ExtraStartCheck() { throw new NoImpl(0xd20c90); }
        static RoguelikeDuelGameMode() { } // .cctor 0xd24710: static data is imported from original memory
        protected RoguelikeDuelGameMode() { } // Placeholder: for subclasses and for loading snapshots

        public enum DuelBattleResult
        {
            Lose = 1,
            Draw = 2,
            Win = 3,
        }

        public enum DuelMode
        {
            Single = 0,
            Double = 1,
        }

        public enum GameStage
        {
            STAGE_CHOSEN = 0,
            STAGE_READY = 1,
            STAGE_BATTLE = 2,
        }
    }

    public partial class RoguelikeGameMode : DefaultGameMode
    {
        public Torappu.Battle.Roguelike.RoguelikeInput m_input;
        public Torappu.Battle.Roguelike.RoguelikeOutput m_output;
        public Torappu.Battle.Roguelike.RoguelikeBattleManager m_roguelikeManager;
        public Torappu.Battle.Roguelike.RoguelikeBattleExpManager m_expManager;
        public RoguelikeBattleTopicHolder m_topicHolder;
        public List<int> m_diceRoll;
        public int m_diceIndex;
        public const RandomFactory.AlgorithmType RANDOM_ALGORITHM = (RandomFactory.AlgorithmType)(0);
        public static System.Random s_randomRogueScheduler;
        public static System.Random s_randomRogueRelic;

        public int diceRoll { get; set; }
        public int san
        {
            [Rva(0xd28460)] get { throw new NoImpl(0xd28460); }
        }
        public int gold
        {
            [Rva(0xd28030)] get { throw new NoImpl(0xd28030); }
        }
        public int scrapInventoryCount
        {
            [Rva(0xd284e0)] get { throw new NoImpl(0xd284e0); }
        }
        public int scrapInventoryLimit
        {
            [Rva(0xd28560)] get { throw new NoImpl(0xd28560); }
        }
        public int scrapInventoryValue
        {
            [Rva(0xd285e0)] get { throw new NoImpl(0xd285e0); }
        }
        public bool isFragmentWeightLimit
        {
            [Rva(0xd28230)] get { throw new NoImpl(0xd28230); }
        }
        public bool hasInspiration
        {
            [Rva(0xd280b0)] get { throw new NoImpl(0xd280b0); }
        }
        public int inputHp
        {
            [Rva(0xd28130)] get { throw new NoImpl(0xd28130); }
        }
        public int inputShield
        {
            [Rva(0xd281b0)] get { throw new NoImpl(0xd281b0); }
        }
        public PlayerNodeForesightType foresightType
        {
            [Rva(0xd27f20)] get { throw new NoImpl(0xd27f20); }
        }
        public RoguelikeEventType eventType
        {
            [Rva(0xd27e20)] get { throw new NoImpl(0xd27e20); }
        }
        public string eventTypeString
        {
            [Rva(0xd27da0)] get { throw new NoImpl(0xd27da0); }
        }
        public bool isSpecialExpUIStyle
        {
            [Rva(0xd282b0)] get { throw new NoImpl(0xd282b0); }
        }
        public Torappu.Battle.Roguelike.RoguelikeBattleManager battleManager
        {
            [Rva(0xd27c20)] get { return m_roguelikeManager; }
        }
        public PlayerRoguelikeZoneType zoneType
        {
            [Rva(0xd286e0)] get { throw new NoImpl(0xd286e0); }
        }
        public List<uint> fragmentCarryCharUniqueList
        {
            [Rva(0xd27fa0)] get { throw new NoImpl(0xd27fa0); }
        }
        public Dictionary<string, float> enemyHpInfo
        {
            [Rva(0xd27d10)] get { throw new NoImpl(0xd27d10); }
        }
        public static System.Random randomRogueScheduler
        {
            [Rva(0xd283d0)] get { throw new NoImpl(0xd283d0); }
        }
        public static System.Random randomRogueRelic
        {
            [Rva(0xd28340)] get { throw new NoImpl(0xd28340); }
        }
        public override GameModeMeta.GameModeType gameModeType
        {
            [Rva(0xd1ff10)] get { throw new NoImpl(0xd1ff10); }
        }
        public RoguelikeBattleTopicHolder topicHolder
        {
            [Rva(0xd28660)] get { return m_topicHolder; }
        }
        public Torappu.Battle.Roguelike.RoguelikeBattleExpManager expManager
        {
            [Rva(0xd27ea0)] get { return m_expManager; }
        }
        [Rva(0xd22c20)] public override Scheduler.SchedulerPreprocessor GetSchedulerPreprocessor() { throw new NoImpl(0xd22c20); }
        [Rva(0xd257f0)] public override void Init(ref GameModeMeta meta, ref int randomSeed, BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xd257f0); }
        [Rva(0xd25b60)] public override void OnPostInit() { throw new NoImpl(0xd25b60); }
        [Rva(0xd264e0)] public override void PreprocessPlayerData(List<BattlePlayerData> dataList) { throw new NoImpl(0xd264e0); }
        [Rva(0xd26b10)] public void _ProcessExtraProfession(BattleCharacterData data, Blackboard blackboard) { throw new NoImpl(0xd26b10); }
        [Rva(0xd25c30)] public override LevelData.Options PostprocessLevelOptions(LevelData.Options options) { throw new NoImpl(0xd25c30); }
        [Rva(0xd26420)] public override void PreprocessLevelData(LevelData levelData) { throw new NoImpl(0xd26420); }
        [Rva(0xd25cf0)] public override void PostprocessRuneExtraData(Torappu.Battle.Runes.Rune.RuneLevelExtraOutput extraData) { throw new NoImpl(0xd25cf0); }
        [Rva(0xd26190)] public override void PreprocessCharacterCard(BattleCharacterData data, Character character) { throw new NoImpl(0xd26190); }
        [Rva(0xd25e80)] public override void PreProcessDeckCards(IList<Deck.Card> cards) { throw new NoImpl(0xd25e80); }
        [Rva(0xd262e0)] public override void PreprocessEnemy(LevelData.EnemyData data) { throw new NoImpl(0xd262e0); }
        [Rva(0xd27990)] public RoguelikeGameMode(ref GameModeMeta meta) { throw new NoImpl(0xd27990); }
        [Rva(0xd24fe0)] public override List<LevelData.GlobalBuffData> GatherGlobalBuffs() { throw new NoImpl(0xd24fe0); }
        [Rva(0xd24f50)] public override List<GlobalEnvSystemData> GatherEnvSystems() { throw new NoImpl(0xd24f50); }
        [Rva(0xd25a30)] public override bool NeedPreprocessPredefinedCharacter() { throw new NoImpl(0xd25a30); }
        [Rva(0xd25070)] public static Dictionary<ResourceCollector.PreloadType, object> GatherPreloadAssets() { throw new NoImpl(0xd25070); }
        [Rva(0xd27290)] public static void _TryGatherGlobalbuffIds(RoguelikeBuff buff, HashSet<string> global_buff_ids) { throw new NoImpl(0xd27290); }
        [Rva(0xd270e0)] public static void _TryGatherEnvSystemIds(RoguelikeBuff buff, HashSet<string> env_system_ids) { throw new NoImpl(0xd270e0); }
        [Rva(0xd26c80)] public static void _TryGatherDynamicAbility(RoguelikeBuff buff, List<object> list) { throw new NoImpl(0xd26c80); }
        [Rva(0xd27740)] public static void _TryGatherTempTokens(RoguelikeBuff buff, List<BattleCharacterData> list) { throw new NoImpl(0xd27740); }
        [Rva(0xd27520)] public static void _TryGatherTempCharacters(Torappu.Battle.Roguelike.RoguelikeInput input, List<BattleCharacterData> charList, List<BattleCharacterData> tokenList) { throw new NoImpl(0xd27520); }
        [Rva(0xd26e60)] public static void _TryGatherEnemyDatas(RoguelikeBuff buff, List<LevelData.EnemyData> enemy_datas) { throw new NoImpl(0xd26e60); }
        [Rva(0xd25ac0)] public override void OnApplyingGlobalModifier(ref Modifier modifier) { throw new NoImpl(0xd25ac0); }
        [Rva(0xd268e0)] public bool TryRollDice(out int diceVal) { throw new NoImpl(0xd268e0); }
        [Rva(0xd24de0)] public Torappu.Battle.Roguelike.RoguelikeOutput FetchGameOverBattleSnapshot() { throw new NoImpl(0xd24de0); }
        [Rva(0xd24e70)] public bool FilterCharacterInSpecialHolder(Character target) { throw new NoImpl(0xd24e70); }
        static RoguelikeGameMode() { } // .cctor 0xd27900: static data is imported from original memory
        protected RoguelikeGameMode() { } // Placeholder: for subclasses and for loading snapshots
    }
}

partial class GameModeFactory
{
    partial class DefaultGameMode
    {
        public sealed partial class _FinalSchedule_d__113 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state;
            public object __2__current;

            object IEnumerator<object>.Current
            {
                get => __2__current;
            }
            object IEnumerator.Current
            {
                get => __2__current;
            }
            [Rva(0x552860)] public _FinalSchedule_d__113(int __1__state) { this.__1__state = __1__state; }
            [Rva(0x527f60)] void IDisposable.Dispose() { }
            [Rva(0x7b4c20)] public bool MoveNext() { if (__1__state == 0) __1__state = -1; return false; }
            [Rva(0xd1a580)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
            protected _FinalSchedule_d__113() { } // Placeholder: for subclasses and for loading snapshots
        }
    }
}
