using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.SandboxV3;

public partial class SandboxV3BattleSaveManager : IBattleModule
{
    public SandboxV3BattleManager m_battleManager;
    public SandboxV3BattleSaveData m_saveData;
    public Torappu.UI.SandboxPerm.SandboxV3.SandboxV3BattleFinishData m_outputData;
    public List<SandboxV3RelicSave> m_relicSaveData;
    public Dictionary<GridPosition, SandboxV3ProcessorRecipeSave> m_processorSaveMap;
    public Dictionary<int, SandboxV3RoomSave> m_roomSaveMap;
    public Dictionary<GridPosition, SandboxV3ServiceSave> m_serviceSaveMap;
    public Dictionary<int, List<List<int>>> m_levelRandomSave;
    public Dictionary<int, List<List<int>>> m_lastDeathSave;
    public Dictionary<GridPosition, SandboxV3GatherManager.ResourceHolder> m_resMap;
    public Dictionary<GridPosition, SandboxV3SummonEnemiesSave> m_summonEnemiesSaves;
    public HashSet<string> m_showedPredefineInsts;
    public int m_day;
    public int m_initialUnlockRoomCnt;
    public HashSet<LevelData.SubLevelInfo> m_initialRooms;
    public uint FRAME_CNT_PER_SEC;
    public const string TRAP_XB2CMU = "trap_534_xb2cmu";
    public const string ENEMY_XBCHPY = "enemy_7063_xbchpy";
    public List<SandboxV3TaskTaggingInfo> m_taskTagging;

    public int currentDay
    {
        [Rva(0xeca120)] get { return m_day; }
    }
    public int maxDay
    {
        [Rva(0xeca470)] get { throw new NoImpl(0xeca470); }
    }
    public SandboxV3BattleSaveData m_output
    {
        [Rva(0xeca400)] get { throw new NoImpl(0xeca400); }
    }
    public Torappu.Battle.Sandbox.NpcOutput m_npcOutput
    {
        [Rva(0xeca390)] get { throw new NoImpl(0xeca390); }
    }
    public int initialUnlockRoomCnt
    {
        [Rva(0xeca1e0)] get { return m_initialUnlockRoomCnt; }
    }
    public HashSet<LevelData.SubLevelInfo> initialRooms
    {
        [Rva(0xeca180)] get { return m_initialRooms; }
    }
    public int luckyDrop
    {
        [Rva(0xeca320)] get { throw new NoImpl(0xeca320); }
        [Rva(0xeca4f0)] set { throw new NoImpl(0xeca4f0); }
    }
    public bool luckyDropFull
    {
        [Rva(0xeca240)] get { throw new NoImpl(0xeca240); }
    }
    public object actMeta
    {
        [Rva(0xeca0c0)] get { return m_outputData; }
    }
    [Rva(0xec9ab0)] public SandboxV3BattleSaveManager(SandboxV3BattleManager battleManager) { throw new NoImpl(0xec9ab0); }
    [Rva(0xebfec0)] public Dictionary<int, List<List<int>>> _CreatePreprocessorInput(List<SandboxV3LevelRandomSave> randomSaves) { throw new NoImpl(0xebfec0); }
    [Rva(0xebfa00)] public Torappu.UI.SandboxPerm.SandboxV3.SandboxV3BattleFinishData _CreateOutputSaveData(SandboxV3BattleSaveData mSaveData) { throw new NoImpl(0xebfa00); }
    [Rva(0xebf660)] public Dictionary<int, List<List<int>>> _CreateDeathSaveMap(List<SandboxV3EnemyDeathSave> deathSave) { throw new NoImpl(0xebf660); }
    [Rva(0xec2880)] public Dictionary<GridPosition, SandboxV3GatherManager.ResourceHolder> _LoadResSave(List<SandboxV3ResourceSave> resSaves) { throw new NoImpl(0xec2880); }
    [Rva(0xec2b70)] public Dictionary<int, SandboxV3RoomSave> _LoadRoomSave(List<SandboxV3RoomSave> roomSaves) { throw new NoImpl(0xec2b70); }
    [Rva(0xec2640)] public Dictionary<GridPosition, SandboxV3ProcessorRecipeSave> _LoadProcessSave(List<SandboxV3ProcessorRecipeSave> processorSaves) { throw new NoImpl(0xec2640); }
    [Rva(0xec2d80)] public Dictionary<GridPosition, SandboxV3ServiceSave> _LoadServiceSave(List<SandboxV3ServiceSave> serviceSaves) { throw new NoImpl(0xec2d80); }
    [Rva(0xec30a0)] public Dictionary<GridPosition, SandboxV3SummonEnemiesSave> _LoadSummonEnemiesSave(List<SandboxV3SummonEnemiesSave> summonEnemiesSaves) { throw new NoImpl(0xec30a0); }
    [Rva(0xec2fc0)] public HashSet<string> _LoadShowedPredefinedInsts(List<string> save) { throw new NoImpl(0xec2fc0); }
    public List<T> _SafeCopyList<T>(List<T> listToCopy) { throw new NoImpl(0x0); }
    public Dictionary<K, V> _SafeCopyDict<K, V>(Dictionary<K, V> listToCopy) { throw new NoImpl(0x0); }
    [Rva(0xebd660)] public void _AppendPlayerCreatedCharOrTrap(Character character) { throw new NoImpl(0xebd660); }
    [Rva(0xec2420)] public bool _IsNecessaryEnemy(Enemy enemy) { throw new NoImpl(0xec2420); }
    [Rva(0xebe040)] public void _AppendResTrapInfo(Character character) { throw new NoImpl(0xebe040); }
    [Rva(0xebd9c0)] public void _AppendPredefineLikeCharOrTrap(Character character) { throw new NoImpl(0xebd9c0); }
    [Rva(0xebde10)] public void _AppendProcessorInfo(Character character) { throw new NoImpl(0xebde10); }
    [Rva(0xec2020)] public bool _GetProcessorTrapIsEnabled(Character character) { throw new NoImpl(0xec2020); }
    [Rva(0xebe230)] public void _AppendServiceInfo(Character character) { throw new NoImpl(0xebe230); }
    [Rva(0xec2140)] public int _GetTrapRecipeIdx(Character character) { throw new NoImpl(0xec2140); }
    [Rva(0xebcd90)] public bool TryGetRelicSave(string relicId, out Dictionary<int, int> saveContentMap) { throw new NoImpl(0xebcd90); }
    [Rva(0xebe8f0)] public void _CheckAndAppendEnemy(Enemy enemy) { throw new NoImpl(0xebe8f0); }
    [Rva(0xebd4f0)] public void _AppendAnimalInfo(string enemyID, GridPosition gridPosition, FP hpRatio, FP sp) { throw new NoImpl(0xebd4f0); }
    [Rva(0xec51d0)] public void _ProcessCharacterSave(Character character) { throw new NoImpl(0xec51d0); }
    [Rva(0xebc510)] public void TakeSnapshotForSave() { throw new NoImpl(0xebc510); }
    [Rva(0xeb75c0)] public void DoSave() { throw new NoImpl(0xeb75c0); }
    [Rva(0xec95c0)] public void _TakeUnitSnapshot() { throw new NoImpl(0xec95c0); }
    [Rva(0xec8fc0)] public void _TakeRoomSnapshot() { throw new NoImpl(0xec8fc0); }
    [Rva(0xec70d0)] public uint _StageFrameCnt() { throw new NoImpl(0xec70d0); }
    [Rva(0xec1ee0)] public static uint _FrameCountWihtoutIgnoreTime() { throw new NoImpl(0xec1ee0); }
    [Rva(0xec8ee0)] public void _TakeRelicSave() { throw new NoImpl(0xec8ee0); }
    [Rva(0xec71a0)] public void _TakeAnimalSave() { throw new NoImpl(0xec71a0); }
    [Rva(0xeb8ae0)] public void OnEnemyFinished(Enemy enemy, Entity.FinishReason reason) { throw new NoImpl(0xeb8ae0); }
    [Rva(0xec33b0)] public void _MarkLevelActionEnemyDead(LevelData.ActionID actionId) { throw new NoImpl(0xec33b0); }
    [Rva(0xeb9c10)] public void PreInitLevelData(LevelData levelData) { throw new NoImpl(0xeb9c10); }
    [Rva(0xec19c0)] public void _FixSubLevelDataHiddenArea(LevelData levelData, LevelData.SubLevelInfo info) { throw new NoImpl(0xec19c0); }
    [Rva(0xec1790)] public void _FixLevelWaveDelay(LevelData.SubLevelInfo info) { throw new NoImpl(0xec1790); }
    [Rva(0xebd130)] public void _AdjustActionForActivePredefine(LevelData.SubLevelInfo info) { throw new NoImpl(0xebd130); }
    [Rva(0xebec30)] public void _ClearDontRepeatFireActionIfRoomActiveAfterFirstDay(LevelData.SubLevelInfo info) { throw new NoImpl(0xebec30); }
    [Rva(0xebd3b0)] public bool _AnyCardAliasMatches(string actionDataKey) { throw new NoImpl(0xebd3b0); }
    [Rva(0xec15e0)] public void _FixLevelWaveDelayImp(LevelData levelData, SandboxV3RoomSave roomSave) { throw new NoImpl(0xec15e0); }
    [Rva(0xec1c30)] public void _FixWaveDelayImp(LevelData.WaveData wave, float pastTime) { throw new NoImpl(0xec1c30); }
    [Rva(0xebe680)] public float _CalculateFragmentDuration(LevelData.WaveData.FragmentData fragment) { throw new NoImpl(0xebe680); }
    [Rva(0xebe3d0)] public Hypergryph.ToolKits.GenericPool<List<Scheduler.ActionItem>>.Ref _BuildActionQueueForFragment_DISPOSE(LevelData.WaveData.FragmentData fragment) { throw new NoImpl(0xebe3d0); }
    [Rva(0xebe870)] public bool _CheckActionEnabledForFragment(LevelData.WaveData.FragmentData.ActionData action) { throw new NoImpl(0xebe870); }
    [Rva(0xec02c0)] public void _DealActionForQueue(LevelData.WaveData.FragmentData.ActionData action, float fragmentPreDelay, List<Scheduler.ActionItem> actionQueue) { throw new NoImpl(0xec02c0); }
    [Rva(0xebcea0)] public void _AdjustActionDelaysInFragment(LevelData.WaveData.FragmentData fragment, float remainingTime) { throw new NoImpl(0xebcea0); }
    [Rva(0xec1540)] public bool _FindRoomSave(int subIndex) { throw new NoImpl(0xec1540); }
    [Rva(0xeb7bc0)] public Scheduler.SchedulerPreprocessor GetSubLevelSchedulerPreprocessor(int subIndex) { throw new NoImpl(0xeb7bc0); }
    [Rva(0xeb9b50)] public void ParsePredefine(BattlePlayerData playerData, LevelData levelData) { throw new NoImpl(0xeb9b50); }
    [Rva(0xec46b0)] public void _ParseCharacterCardFromRecruit(BattlePlayerData playerData) { throw new NoImpl(0xec46b0); }
    [Rva(0xec4a00)] public void _ParseTokenCardFromTrap(BattlePlayerData playerData) { throw new NoImpl(0xec4a00); }
    [Rva(0xeb8a40)] public bool IsShopEntryTrap(Character character) { throw new NoImpl(0xeb8a40); }
    [Rva(0xec56d0)] public void _ProcessShopEntryNpc(LevelData levelData) { throw new NoImpl(0xec56d0); }
    [Rva(0xec4e60)] public GridPosition _PickRandomShopEntry(LevelData levelData) { throw new NoImpl(0xec4e60); }
    [Rva(0xec5550)] public void _ProcessShopEntryNpcImpl(LevelData levelData, GridPosition position) { throw new NoImpl(0xec5550); }
    [Rva(0xec3af0)] public bool _MatchesShopEntryNpc(LevelData.PredefinedData.PredefinedCharacter tokenInst) { throw new NoImpl(0xec3af0); }
    [Rva(0xebeea0)] public void _ClearInvalidPredefines(LevelData levelData) { throw new NoImpl(0xebeea0); }
    [Rva(0xec2250)] public bool _InUnexploredRoom(GridPosition gridPosition) { throw new NoImpl(0xec2250); }
    [Rva(0xeb7de0)] public bool ImportantEnemyInheritStatus(Enemy enemy) { throw new NoImpl(0xeb7de0); }
    [Rva(0xec5c60)] public void _RestoreEnemyRebornState(Enemy enemy, int respawnCnt) { throw new NoImpl(0xec5c60); }
    [Rva(0xec5f40)] public void _RestoreEntityStatus(Entity entity, FP hpRatio, int sp, bool isUndeadable) { throw new NoImpl(0xec5f40); }
    [Rva(0xeb97d0)] public void OnWaveWillStart(LevelData.WaveData waveData) { throw new NoImpl(0xeb97d0); }
    [Rva(0xec36b0)] public void _MarkWaveStart(int subSchedulerIdx, int waveIdx) { throw new NoImpl(0xec36b0); }
    [Rva(0xeba6d0)] public void RecordEscape(string characterID) { }
    [Rva(0xeb6db0)] public bool AddLuckyDrop(int count) { throw new NoImpl(0xeb6db0); }
    [Rva(0xeba730)] public void RecordIsGiveUp(bool isGiveUp) { throw new NoImpl(0xeba730); }
    [Rva(0xeb88b0)] public bool IsFirstDay() { throw new NoImpl(0xeb88b0); }
    [Rva(0xeb8910)] public bool IsLastDay() { throw new NoImpl(0xeb8910); }
    [Rva(0xec6260)] public void _SaveToDevConfig() { throw new NoImpl(0xec6260); }
    [Rva(0xec7fa0)] public void _TakeOtherSnapshot() { throw new NoImpl(0xec7fa0); }
    [Rva(0xebc760)] public void TakeSummonEnemySnapshot(Enemy enemy) { throw new NoImpl(0xebc760); }
    [Rva(0xec7660)] public List<SandboxV3LevelRandomSave> _TakeLevelRandomSave() { throw new NoImpl(0xec7660); }
    [Rva(0xebf300)] public Dictionary<string, Dictionary<int, int>> _ConvertRelicSave(List<SandboxV3RelicSave> relicSave) { throw new NoImpl(0xebf300); }
    [Rva(0xec97e0)] public List<SandboxV3ItemSave> _TaskItemSnapshot() { throw new NoImpl(0xec97e0); }
    [Rva(0xec7cb0)] public SandboxV3MilestoneSave _TakeMilestoneSnapshot() { throw new NoImpl(0xec7cb0); }
    [Rva(0xec7b10)] public SandboxV3MilestoneCache _TakeMilestoneCacheSnapshot(SandboxV3BattleStatManager.MilestoneCache cache) { throw new NoImpl(0xec7b10); }
    [Rva(0xec8830)] public SandboxV3TaskSave _TakeQuestSnapshot() { throw new NoImpl(0xec8830); }
    [Rva(0xebc280)] public void SavePredefinedAlias(string alias) { throw new NoImpl(0xebc280); }
    [Rva(0xeb80f0)] public bool InheritProcessorStat(Character character) { throw new NoImpl(0xeb80f0); }
    [Rva(0xeb8380)] public bool InheritServiceStat(Character character) { throw new NoImpl(0xeb8380); }
    [Rva(0xeb82c0)] public bool InheritResource(GridPosition position, out SandboxV3GatherManager.ResourceHolder holder) { throw new NoImpl(0xeb82c0); }
    [Rva(0xeb8740)] public bool InheritSummonEnemiesTrap(Character source, Action<SandboxV3SummonEnemiesSave> callback) { throw new NoImpl(0xeb8740); }
    [Rva(0xeb90c0)] public void OnPostInit() { throw new NoImpl(0xeb90c0); }
    [Rva(0xec1050)] public void _DoPreBuildPredefineLikeRuntimeInst() { throw new NoImpl(0xec1050); }
    [Rva(0xec25a0)] public bool _IsTokenId(string characterKey) { throw new NoImpl(0xec25a0); }
    [Rva(0xec0520)] public void _DoPreBuildCharactersAndTrapsInSave() { throw new NoImpl(0xec0520); }
    [Rva(0xeb7380)] public void ClearAllPredefineForCameraShot(LevelData levelData) { throw new NoImpl(0xeb7380); }
    [Rva(0xeb79c0)] public int GetKilledEnemyCount() { throw new NoImpl(0xeb79c0); }
    [Rva(0xeb77e0)] public int GetKilledEnemyCountByLevel(EnemyLevelType levelType) { throw new NoImpl(0xeb77e0); }
    [Rva(0xeb78d0)] public int GetKilledEnemyCountByTag(string tag) { throw new NoImpl(0xeb78d0); }
    [Rva(0xebc320)] public void SetNpcFinish(string npcCfgId, BattleDialogType paramType) { throw new NoImpl(0xebc320); }
    [Rva(0xeb71e0)] public void AddNpcOutput(string npcCfgId, BattleDialogType paramType) { throw new NoImpl(0xeb71e0); }
    [Rva(0xeb6fd0)] public void AddNpcChoice(string npcCfgId, string choice, BattleDialogType paramType) { throw new NoImpl(0xeb6fd0); }
    [Rva(0xec32e0)] public void _LogTraceInfo(string field, object value) { throw new NoImpl(0xec32e0); }
    [Rva(0xeb9000)] public void OnGameReset(BattleController controller) { }
    [Rva(0xeb8c00)] public void OnGameInit(LevelData.Options levelOptions) { }
    [Rva(0xeb8fa0)] public void OnGameReady() { }
    [Rva(0xeb9060)] public void OnGameStart() { }
    [Rva(0xeb8c60)] public void OnGameOver(BattleController.GameResult result) { throw new NoImpl(0xeb8c60); }
    [Rva(0xebbfa0)] public void RegisterWebViewTaggingListener() { throw new NoImpl(0xebbfa0); }
    [Rva(0xebb7c0)] public void RecordProcessOutput(string itemId, int count) { throw new NoImpl(0xebb7c0); }
    [Rva(0xebb460)] public void RecordOppositeEnemyDeath(Enemy enemy) { throw new NoImpl(0xebb460); }
    [Rva(0xebb8c0)] public void RecordShopGoodGen(string goodId) { throw new NoImpl(0xebb8c0); }
    [Rva(0xebb970)] public void RecordShopPurchase(string goodId, int times) { throw new NoImpl(0xebb970); }
    [Rva(0xebae50)] public void RecordNewMilestoneOptions(SandboxV3PowerMilestoneData data, int refreshCnt, List<string> choices) { throw new NoImpl(0xebae50); }
    [Rva(0xeba990)] public void RecordMilestoneRefresh(SandboxV3PowerMilestoneData data, List<string> choices, int refreshCnt) { throw new NoImpl(0xeba990); }
    [Rva(0xebac70)] public void RecordMilestoneSelection(SandboxV3PowerMilestoneData data, string choice) { throw new NoImpl(0xebac70); }
    [Rva(0xeba7b0)] public void RecordMilestoneGiveUp(SandboxV3PowerMilestoneData data, string giveUpItemId) { throw new NoImpl(0xeba7b0); }
    [Rva(0xeba5c0)] public void RecordBattleInfo() { throw new NoImpl(0xeba5c0); }
    [Rva(0xebb1c0)] public void RecordNewTaskOption(List<SandboxV3BattleTaskManager.TaskOption> options) { throw new NoImpl(0xebb1c0); }
    [Rva(0xebbb40)] public void RecordTaskClaim(SandboxV3BattleTaskManager.SandboxV3BattleTaskBase task, bool isLoad) { throw new NoImpl(0xebbb40); }
    [Rva(0xebbe00)] public void RecordTaskFinish(string taskId) { throw new NoImpl(0xebbe00); }
    [Rva(0xeba110)] public void RecordBattleFinishTaskInfo() { throw new NoImpl(0xeba110); }
    [Rva(0xec5b10)] public void _RecordItemObtain(SandboxV3ItemExtraData itemExtraData, int count) { throw new NoImpl(0xec5b10); }
    [Rva(0xec3d50)] public void _OnPurchaseCost(object arg) { throw new NoImpl(0xec3d50); }
    [Rva(0xec3c50)] public void _OnItemSold(object arg) { throw new NoImpl(0xec3c50); }
    [Rva(0xec4010)] public void _OnTrapConstructed(object arg) { throw new NoImpl(0xec4010); }
    [Rva(0xec40e0)] public void _OnTrapDeploy(object arg) { throw new NoImpl(0xec40e0); }
    [Rva(0xec43c0)] public void _OnWebViewTaggingEnemy(Enemy enemy) { throw new NoImpl(0xec43c0); }
    [Rva(0xec42e0)] public void _OnWebViewTaggingBossDeath(string enemyID) { throw new NoImpl(0xec42e0); }
    [Rva(0xec45b0)] public void _OnWebViewTaggingXbchpy() { throw new NoImpl(0xec45b0); }
    [Rva(0xec4620)] public void _OnXbchstDevourChar(object arg) { throw new NoImpl(0xec4620); }
    [Rva(0xec3e50)] public void _OnRecipeChanged(object arg) { throw new NoImpl(0xec3e50); }
    protected SandboxV3BattleSaveManager() { } // Placeholder: for subclasses and for loading snapshots

    public partial class SandboxV3BattleSaveData {
    } // Empty shell: not translated

    public partial class SandboxV3RelicSave {
    } // Empty shell: not translated

    public partial class SandboxV3TaskTaggingInfo {
    } // Empty shell: not translated
}
