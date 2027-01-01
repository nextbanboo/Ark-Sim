using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act1VaseManager : GlobalEnvSystem.EnvManager, Scheduler.IWavePlugin
{
    public List<string> _vaseIds;
    public BuffData _enabledBuff;
    public BuffData _disabledBuff;
    public BuffData _enabledVaseBuff;
    public BuffData _allyVaseBuff;
    public string _actionRandomKey;
    public string _actionFixedKey;
    public string _actionSequenceKey;
    public string _costEffect;
    public string _selectCharacterStatus;
    public string _selectCharacterNoPauseStatus;
    public VaseSummonConfig _summonConfig;
    public static BattleFunctionDisableMask SELECT_MODE_MASK;
    public const string VASE_HP_RATIO_BUFF_KEY = "vase_hp_ratio";
    public const string VASE_WIN_CONDITION_BLOCKER_KEY = "vase_win_condition_blocker";
    public const string VASE_TIMEOUT_WITHDRAW_ENEMY_MARK_KEY = "vase_timeout_withdraw_enemy";
    public const string ALL_VASE_UNLOCK_TIME_LOG_KEY = "all_vase_unlock_time_sec";
    public const string TUTORIAL_COMMAND_LOCK_VASE = "Battle.LockVase";
    public bool m_winConditionBlockerAdded;
    public List<Tile> m_charTileList;
    public List<ObjectPtr<Character>> m_playerContentVases;
    public Act1VaseBattleFinishTracker m_battleFinishTracker;
    public Dictionary<uint, ObjectPtr<Character>> m_activeVasesByUid;
    public bool m_hasPreparedBattleFinishOutput;
    public bool m_isVaseUnlockTimeTracking;
    public bool m_hasLoggedAllVaseUnlockTime;
    public bool m_isVaseClickLocked;
    public bool m_isVaseCountDownLocked;
    public Act1VaseBattleData m_act1VaseBattleData;
    public bool m_isFinishExecuted;
    public int m_pendingSummonCount;
    public Action<MountPoint, float> onAppendTime;
    public Action<Tile> onVaseSelectedTargetChanged;
    public System.Action onOpenAllVasesEffectPlayed;

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x7aa890)] get { throw new NoImpl(0x7aa890); }
    }
    public Act1VaseBattleData act1VaseBattleData
    {
        [Rva(0x7aa810)] get { return m_act1VaseBattleData; }
    }
    [Rva(0x79f170)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x79f170); }
    [Rva(0x79f520)] public override void OnPostInit() { throw new NoImpl(0x79f520); }
    [Rva(0x79f390)] public bool HasWaveBeforeBattle(int subIndex) { return false; }
    [Rva(0x79f270)] public bool GetHasWaveAfterBattle(int subIndex) { return false; }
    [Rva(0x7a14c0)] public IEnumerator WaveBeforeBattle(int subIndex) { throw new NoImpl(0x7a14c0); }
    [Rva(0x7a1400)] public IEnumerator WaveAfterBattle(int subIndex) { throw new NoImpl(0x7a1400); }
    [Rva(0x7a4fd0)] public void _OnGameStart(object obj) { throw new NoImpl(0x7a4fd0); }
    [Rva(0x7a4d10)] public void _OnCharacterLocate(object obj) { throw new NoImpl(0x7a4d10); }
    [Rva(0x7a51e0)] public void _OnUnitBorn(object obj) { throw new NoImpl(0x7a51e0); }
    [Rva(0x7a5380)] public void _OnUnitFinish(object obj) { throw new NoImpl(0x7a5380); }
    [Rva(0x7a4f40)] public void _OnGameOver(object obj) { throw new NoImpl(0x7a4f40); }
    [Rva(0x7a0280)] public void PrepareBattleFinishOutput() { throw new NoImpl(0x7a0280); }
    [Rva(0x79fce0)] public override void OnTrigger(object param) { throw new NoImpl(0x79fce0); }
    [Rva(0x79fc30)] public void OnTileClicked(Tile tile) { throw new NoImpl(0x79fc30); }
    [Rva(0x79f410)] public bool IsVaseTile(Tile tile) { throw new NoImpl(0x79f410); }
    [Rva(0x7aa0e0)] public void _TutorialOnly_BreakVaseDoubleConfirmClicked() { throw new NoImpl(0x7aa0e0); }
    [Rva(0x79eda0)] public void ConfirmSelect(HashSet<uint> selected) { throw new NoImpl(0x79eda0); }
    [Rva(0x79efa0)] public void ConfirmTimeReachedEnd() { throw new NoImpl(0x79efa0); }
    [Rva(0x79ec50)] public void AddOperationVaseTime(Character character, FP value) { throw new NoImpl(0x79ec50); }
    [Rva(0x7a0060)] public override void OnTutorialCommand(Torappu.AVG.Command command) { throw new NoImpl(0x7a0060); }
    [Rva(0x7a0190)] public override void OnTutorialStoryEnd() { throw new NoImpl(0x7a0190); }
    [Rva(0x7a7790)] public void _SetVaseClickLocked(bool locked) { throw new NoImpl(0x7a7790); }
    [Rva(0x7a7850)] public void _SetVaseCountDownLocked(bool locked) { m_isVaseCountDownLocked = locked; }
    [Rva(0x79f8c0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x79f8c0); }
    [Rva(0x7a9690)] public void _TickLockVaseCountDown(FP deltaTime) { throw new NoImpl(0x7a9690); }
    [Rva(0x7a8670)] public void _SwitchCardSelectMode(bool isOn) { throw new NoImpl(0x7a8670); }
    [Rva(0x7a0800)] public void TickCheckCharacterSelect() { throw new NoImpl(0x7a0800); }
    [Rva(0x7a8900)] public void _TickCheckVaseClick() { throw new NoImpl(0x7a8900); }
    [Rva(0x7a78e0)] public void _SetVaseSelectedState(Character vase, bool isSelected) { throw new NoImpl(0x7a78e0); }
    [Rva(0x7a8dd0)] public void _TickCheckVaseModeFinish() { throw new NoImpl(0x7a8dd0); }
    [Rva(0x79f2f0)] public bool HasAliveVase() { throw new NoImpl(0x79f2f0); }
    [Rva(0x7a9f70)] public void _TryRemoveWinConditionBlocker() { throw new NoImpl(0x7a9f70); }
    [Rva(0x7a58a0)] public void _PrepareVaseRandomAndSelectPart1(List<string> vaseIds, BuffData vaseBuff) { throw new NoImpl(0x7a58a0); }
    [Rva(0x7a3e50)] public static int _CountCharacterCards(Deck deck) { throw new NoImpl(0x7a3e50); }
    [Rva(0x7a3960)] public void _CollectVaseTiles(List<string> vaseIds, List<Tile> tiles) { throw new NoImpl(0x7a3960); }
    [Rva(0x7a3640)] public static void _ClassifyVaseTiles(List<Tile> tiles, List<Tile> charTiles, List<Tile> trapTiles, List<Tile> enemyTiles, List<Tile> unassignedTiles) { throw new NoImpl(0x7a3640); }
    [Rva(0x7a7500)] public void _ResolveCharacterVaseAllocation(Deck deck, LevelData levelData, int charCardCount, out int charVaseCount, out int fallbackTrapCount, out Deck.Card fallbackCard) { throw new NoImpl(0x7a7500); }
    [Rva(0x7a4440)] public static void _FillCharacterVaseTiles(List<Tile> charTiles, List<Tile> unassignedTiles, int requiredCount) { throw new NoImpl(0x7a4440); }
    [Rva(0x7a3cd0)] public void _CollectWeightedBranchEntries(LevelData levelData, Deck deck, string branchKey, List<ValueTuple<string, int, bool, Deck.Card>> entries) { throw new NoImpl(0x7a3cd0); }
    [Rva(0x7a1fa0)] public int _AssignBranchEntriesToTiles(List<Tile> tiles, List<ValueTuple<string, int, bool, Deck.Card>> entries, bool useRandomBranch, BuffData vaseBuff, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a1fa0); }
    [Rva(0x7a2970)] public int _AssignExplicitBranchEntries(List<Tile> tiles, List<ValueTuple<string, int, bool, Deck.Card>> entries, string idKey, BuffData vaseBuff, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a2970); }
    [Rva(0x7a2cd0)] public int _AssignRemainingBranchEntries(List<Tile> tiles, List<ValueTuple<string, int, bool, Deck.Card>> entries, bool useRandomBranch, BuffData vaseBuff, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a2cd0); }
    [Rva(0x7a7d20)] public void _StoreCharacterVaseTiles(List<Tile> charTiles, int charVaseCount) { throw new NoImpl(0x7a7d20); }
    [Rva(0x7a1690)] public void _AddCharacterVaseBuffs(List<Tile> charTiles, int charVaseCount, BuffData vaseBuff) { throw new NoImpl(0x7a1690); }
    [Rva(0x7a1870)] public void _AddFallbackTrapVaseBuffs(List<Tile> charTiles, int charVaseCount, int fallbackTrapCount, Deck.Card fallbackCard, BuffData vaseBuff, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a1870); }
    [Rva(0x7a9b60)] public void _TrackFixedTrapUsage(LevelData levelData, Deck deck, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a9b60); }
    [Rva(0x7a72f0)] public static void _ResetTrackedTrapCards(Deck deck, Dictionary<uint, int> trapCardUsageCount, Act1VaseInUseData inUseData) { throw new NoImpl(0x7a72f0); }
    [Rva(0x7a4a30)] public static bool _IsCharacterProfession(ProfessionCategory profession) { throw new NoImpl(0x7a4a30); }
    [Rva(0x7a4860)] public static bool _HasBranch(LevelData levelData, string key) { throw new NoImpl(0x7a4860); }
    [Rva(0x7a45b0)] public static void _ForEachBranchAction(LevelData levelData, string key, bool exactMatch, Action<LevelData.WaveData.FragmentData.ActionData> actionHandler) { throw new NoImpl(0x7a45b0); }
    [Rva(0x7a57b0)] public static Tile _PopTile(List<Tile> tiles) { throw new NoImpl(0x7a57b0); }
    [Rva(0x7a9e40)] public static void _TrackTrapUsage(Dictionary<uint, int> tracker, uint cardUid, int count) { throw new NoImpl(0x7a9e40); }
    [Rva(0x7a2730)] public void _AssignCommonVaseData(Blackboard buffBlackboard, Tile tile, bool includeUnknownCharacter) { throw new NoImpl(0x7a2730); }
    [Rva(0x7a2120)] public void _AssignBranchEntryToTile(Tile tile, ValueTuple<string, int, bool, Deck.Card> entry, BuffData vaseBuff, Dictionary<uint, int> trapCardUsageCount) { throw new NoImpl(0x7a2120); }
    [Rva(0x7a9cf0)] public void _TrackPlayerContentVase(Character vase) { throw new NoImpl(0x7a9cf0); }
    [Rva(0x7a7c70)] public void _StartVaseUnlockTimeTracking() { throw new NoImpl(0x7a7c70); }
    [Rva(0x7a7010)] public void _RefreshActiveVases() { throw new NoImpl(0x7a7010); }
    [Rva(0x7a4ab0)] public bool _IsVaseCharacter(Character character) { throw new NoImpl(0x7a4ab0); }
    [Rva(0x7a9ab0)] public static int _ToSecond(FP value) { throw new NoImpl(0x7a9ab0); }
    [Rva(0x7a97d0)] public void _TickUpdateAllyVaseBuffs() { throw new NoImpl(0x7a97d0); }
    [Rva(0x7a7a40)] public bool _ShouldShowPlayerContentIcon(Character vase) { throw new NoImpl(0x7a7a40); }
    [Rva(0x7a24e0)] public void _AssignCharactersToVases(Act1VaseInUseData inUseData, BuffData vaseBuff) { throw new NoImpl(0x7a24e0); }
    [Rva(0x7a0510)] public void SummonEntityWithDataBuffBlackboard(Character vase, Entity openSource, Blackboard blackboard) { throw new NoImpl(0x7a0510); }
    [Rva(0x7a1b60)] public void _ApplyVaseFinishRewards(Character character, Blackboard blackboard) { throw new NoImpl(0x7a1b60); }
    [Rva(0x7a8550)] public IEnumerator _SummonEntityWithDataBuffBlackboardCoroutine(Tile vaseTile, Blackboard blackboard) { throw new NoImpl(0x7a8550); }
    [Rva(0x7a4340)] public void _DoSummonImmediate(Tile vaseTile, Blackboard blackboard, bool isTimeEnd) { throw new NoImpl(0x7a4340); }
    [Rva(0x7aa1b0)] public bool _VaseNeedRollWhenSelect() { throw new NoImpl(0x7aa1b0); }
    [Rva(0x7a3ff0)] public void _DoSummonImmediateInternal(Tile vaseTile, Blackboard blackboard, bool isTimeEnd) { throw new NoImpl(0x7a3ff0); }
    [Rva(0x7a1580)] public void _ActivateLinkedTokenCard(Deck deck, Deck.Card card) { throw new NoImpl(0x7a1580); }
    [Rva(0x7a3550)] public IEnumerator _BatchWithdrawAndSummonCoroutine(List<ObjectPtr<Character>> list) { throw new NoImpl(0x7a3550); }
    [Rva(0x7a4bb0)] public void _MarkTimeoutWithdrawEnemyIfNeeded(Character vase) { throw new NoImpl(0x7a4bb0); }
    [Rva(0x7a7e80)] public void _SummonEnemyFromVase(Tile vaseTile, string enemyKey, Blackboard blackboard) { throw new NoImpl(0x7a7e80); }
    [Rva(0x7aa350)] public Act1VaseManager() { throw new NoImpl(0x7aa350); }
    static Act1VaseManager() { } // .cctor 0x7aa310: static data is imported from original memory

    public sealed partial class Act1VaseBattleFinishTracker
    {
        public const string VASE_HP_RATIO_BUFF_KEY = "vase_hp_ratio";
        public const string VASE_HP_RATIO_CHARACTER_KEY = "hp_ratio_character";
        public List<string> m_vaseIds;
        public BuffData m_vaseDataBuff;
        public List<string> m_startingSquad;
        public Dictionary<uint, VaseTrackRecord> m_vaseTrackRecords;
        public Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.OneClickActivation m_oneClickActivation;
        public bool m_hasDeployedSquad;
        public uint m_selectedVaseUid;
        public FP m_selectedVaseStartTime;

        public bool isActivationTracked
        {
            [Rva(0x79eaf0)] get { throw new NoImpl(0x79eaf0); }
        }
        [Rva(0x79e960)] public Act1VaseBattleFinishTracker(List<string> vaseIds, BuffData vaseDataBuff) { throw new NoImpl(0x79e960); }
        [Rva(0x79c340)] public static string GetVaseTrapId(Character vase) { throw new NoImpl(0x79c340); }
        [Rva(0x79ce50)] public void TrackStartingSquad(HashSet<uint> selected) { throw new NoImpl(0x79ce50); }
        [Rva(0x79c460)] public void InitializeVases() { throw new NoImpl(0x79c460); }
        [Rva(0x79d460)] public void TrackVase(Character vase) { throw new NoImpl(0x79d460); }
        [Rva(0x79c960)] public void TrackCharacterLocate(Character character) { throw new NoImpl(0x79c960); }
        [Rva(0x79d310)] public void TrackVaseSelected(Character vase, FP selectFinishTime) { throw new NoImpl(0x79d310); }
        [Rva(0x79be30)] public void CloseVaseSelection(Character vase, FP selectFinishTime) { throw new NoImpl(0x79be30); }
        [Rva(0x79bcb0)] public void CloseCurrentVaseSelection(FP selectFinishTime) { throw new NoImpl(0x79bcb0); }
        [Rva(0x79d070)] public void TrackVaseOpened(Character vase, Entity openSource, FP selectFinishTime) { throw new NoImpl(0x79d070); }
        [Rva(0x79c6c0)] public void TickVaseExposure() { throw new NoImpl(0x79c6c0); }
        [Rva(0x79cab0)] public void TrackOneClickActivation(bool isProactive, FP selectFinishTime, FP restOfTime) { throw new NoImpl(0x79cab0); }
        [Rva(0x79bf10)] public Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.BattleOutMeta FetchGameOverOutput(FP selectFinishTime) { throw new NoImpl(0x79bf10); }
        [Rva(0x79e4a0)] public bool _TryBuildVaseTrackRecord(Character vase, Blackboard data, out VaseTrackRecord record) { throw new NoImpl(0x79e4a0); }
        [Rva(0x79da00)] public static Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.TrapType _GetTrapContentType(Deck.Card card) { throw new NoImpl(0x79da00); }
        [Rva(0x79e3f0)] public void _TrackVaseExposure(Character vase, VaseTrackRecord record) { throw new NoImpl(0x79e3f0); }
        [Rva(0x79dcb0)] public static void _InitializeVaseExposureState(Character vase, Blackboard data, VaseTrackRecord record) { throw new NoImpl(0x79dcb0); }
        [Rva(0x79e050)] public static bool _IsVaseContentExposed(Character vase, VaseTrackRecord record) { throw new NoImpl(0x79e050); }
        [Rva(0x79e1f0)] public static bool _ShouldShowVaseIcon(Character vase, VaseTrackRecord record) { throw new NoImpl(0x79e1f0); }
        [Rva(0x79d830)] public static Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.OpenType _GetOpenType(Entity source) { throw new NoImpl(0x79d830); }
        [Rva(0x79dff0)] public static bool _IsCharacterProfession(ProfessionCategory profession) { throw new NoImpl(0x79dff0); }
        [Rva(0x79dbb0)] public static FP _GetVasePlayTime(FP selectFinishTime) { throw new NoImpl(0x79dbb0); }
        [Rva(0x79db40)] public static int _GetVasePlayTimeMilliseconds(FP selectFinishTime) { throw new NoImpl(0x79db40); }
        [Rva(0x79e320)] public static int _ToMilliseconds(FP time) { throw new NoImpl(0x79e320); }
        protected Act1VaseBattleFinishTracker() { } // Placeholder: for subclasses and for loading snapshots

        public partial class VaseTrackRecord
        {
            public ObjectPtr<Character> character;
            public string trapId;
            public Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.TrapType trapType;
            public string trapItemId;
            public int openTime;
            public Torappu.Activity.CommonVasebreaker.ActVasebreakerBattleFinishTrack.OpenType openType;
            public int chosenTimes;
            public FP chosenTime;
            public bool autoExposed;
            public bool isExposed;
            public bool alwaysShowIcon;
            public bool showUnknownCharacter;
            public bool hasActualIcon;
            public FP hpRatioToDisplayIcon;
            public FP hpRatioToRevealCharacter;

            [Rva(0x7b5330)] public VaseTrackRecord() { throw new NoImpl(0x7b5330); }
        }
    }

    public partial class VaseSummonConfig
    {
        public bool unharmful;
        public bool alwaysCountAsKilled;
        public bool managedByScheduler;
        public bool ignoreMissEndPoint;
        public float summonDelay;
        public string cameraEffectOnTimeReached;
        public float cameraEffectKeepTime;
        public float defaultVaseEnemyWaitTime;
        public BuffData _summonEnemyBuff;
        public float batchSummonThreshold;
        public float batchSummonTimeLimit;

        [Rva(0x7b52b0)] public VaseSummonConfig() { throw new NoImpl(0x7b52b0); }
    }

    public partial class Act1VaseBattleData
    {
        public GameState m_gameState;
        public FP selectFinishTime;
        public HashSet<uint> selectedCard;
        public FP levelTime;
        public Act1VaseInUseData inUseData;
        public bool mannuallySetTimeReachEnd;
        public FP appendOperationTime;
        public FP countDownLockedTime;
        public bool isVaseBroken;
        public Tile clickedTile;
        public Tile vaseEnabledTile;

        public bool allowTileClick
        {
            [Rva(0x79b5e0)] get { throw new NoImpl(0x79b5e0); }
        }
        public bool isInVaseTime
        {
            [Rva(0x79b860)] get { return m_gameState == Act1VaseManager.Act1VaseBattleData.GameState.VASE_TIME; }
        }
        public bool naturallyReachedTimeEnd { get; set; }
        public bool timeReachedEnd
        {
            [Rva(0x79bb50)] get { throw new NoImpl(0x79bb50); }
        }
        public FP restOfTime
        {
            [Rva(0x79b9b0)] get { throw new NoImpl(0x79b9b0); }
        }
        public int restOfTimeInt
        {
            [Rva(0x79b920)] get { throw new NoImpl(0x79b920); }
        }
        public GameState gameState
        {
            [Rva(0x79b650)] get { throw new NoImpl(0x79b650); }
        }
        [Rva(0x79b3a0)] public void SwitchGameState(GameState state) { m_gameState = state; }
        [Rva(0x79b410)] public Act1VaseBattleData() { throw new NoImpl(0x79b410); }

        public enum GameState
        {
            SELECT_CHARACTER = 0,
            VASE_TIME = 1,
            VASE_END_TIME = 2,
            EARLY_SELECT_CHARACTER = 3,
            SELECT_CHARACTER_CONFIRMED = 4,
        }
    }

    public partial class Act1VaseInUseData
    {
        public List<uint> inUsedCharacter;
        public List<uint> inUsedTrap;

        [Rva(0x79eb60)] public Act1VaseInUseData() { throw new NoImpl(0x79eb60); }
    }
}
