using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Scheduler : MonoBehaviour
{
    public const int PREVIEW_CURSOR_COUNT = 2;
    public const float PREVIEW_CURSOR_PRE_DELAY = 3f;
    public const float PREVIEW_CURSOR_INTERVAL = 0.300000012f;
    public const uint SUBSCHEDULER_SPAWN_COUNT_FACTOR = 65536;
    public Dictionary<string, int> m_dictGameFinishBlocker;
    public int m_blockCounter;
    public uint m_spawnedEnemiesCnt;
    public int m_spawnedWavesCnt;
    public FP m_waveStartTime;
    public FP m_fragmentStartTime;
    public LevelData.WaveData[] m_waves;
    public Dictionary<string, EnemyItem> m_enemyMap;
    public Func<LevelData.WaveData.FragmentData.ActionData, Action<LevelData.WaveData.FragmentData.ActionData>, IEnumerator>[] m_actionExecutors;
    public List<ActionItem> m_actionQueue;
    public List<Enemy> m_managedWaveEnemies;
    public List<Enemy> m_managedFinalEnemies;
    public ListDict<string, BranchRuntime> m_brancheMap;
    public ListSet<string> m_enabledHiddenGroups;
    public ListSet<Enemy> m_cachedEnemies;
    public int m_cachedEnemiesWaveToAdd;
    public Dictionary<int, ListSet<Enemy>> m_waveCachedEnemies;
    public bool m_inWavePostDelay;
    public bool m_skipCurrentWave;
    public CoroutineId m_mainCoroutine;
    public bool m_allowSummonSpawnEnemy;
    public DefaultWaveHandler m_waveHandler;
    public List<IWavePlugin> m_wavePlugin;

    public MapLayer mapLayer { get; set; }
    public int totalEnemiesCnt { get; set; }
    public int totalWavesCnt
    {
        [Rva(0x9af280)] get { throw new NoImpl(0x9af280); }
    }
    public LevelData.WaveData[] waves
    {
        [Rva(0x9af530)] get { return m_waves; }
    }
    public int remainingEnemiesCnt
    {
        [Rva(0x9af000)] get { throw new NoImpl(0x9af000); }
    }
    public int finishedEnemiesCnt
    {
        [Rva(0x9aed40)] get { throw new NoImpl(0x9aed40); }
    }
    public uint spawnedEnemiesCnt
    {
        [Rva(0x9af100)] get { return m_spawnedEnemiesCnt; }
    }
    public int spawnedWavesCnt
    {
        [Rva(0x9af160)] get { return m_spawnedWavesCnt; }
    }
    public List<Enemy> managedWaveEnemies
    {
        [Rva(0x9aef40)] get { return m_managedWaveEnemies; }
    }
    public int killedEnemiesCnt
    {
        [Rva(0x9aee40)] get { throw new NoImpl(0x9aee40); }
    }
    public int validKilledEnemiesCnt
    {
        [Rva(0x9af390)] get { throw new NoImpl(0x9af390); }
    }
    public int validFinishedEnemiesCnt
    {
        [Rva(0x9af2f0)] get { throw new NoImpl(0x9af2f0); }
    }
    public int validMissedEnemiesCnt
    {
        [Rva(0x9af430)] get { throw new NoImpl(0x9af430); }
    }
    public float completeProgress
    {
        [Rva(0x9aeb50)] get { throw new NoImpl(0x9aeb50); }
    }
    public bool inWavePostDelay
    {
        [Rva(0x9aede0)] get { return m_inWavePostDelay; }
    }
    public List<Enemy> managedFinalEnemies
    {
        [Rva(0x9aeee0)] get { return m_managedFinalEnemies; }
    }
    public BattleController battleController { get; set; }
    public bool allowSummonSpawnEnemy
    {
        [Rva(0x9aea90)] get { return m_allowSummonSpawnEnemy; }
        [Rva(0x9af590)] set { m_allowSummonSpawnEnemy = value; }
    }
    public SchedulerDriver driver { get; set; }
    public int subIndex { get; set; }
    public DefaultWaveHandler waveHandler
    {
        [Rva(0x9af4d0)] get { return m_waveHandler; }
    }
    [Rva(0x9a4240)] public void AddTotalEnemiesCnt(int count) { throw new NoImpl(0x9a4240); }
    [Rva(0x9a52d0)] public void Init(SchedulerDriver driver, int subIndex, LevelData levelData, DefaultWaveHandler waveHandler, IList<string> enabledHiddenGroups, IList<string> disabledHiddenGroups) { throw new NoImpl(0x9a52d0); }
    [Rva(0x9a4320)] public void CalculateStates(LevelData levelData) { throw new NoImpl(0x9a4320); }
    [Rva(0x9a6500)] public void Reset() { throw new NoImpl(0x9a6500); }
    [Rva(0x9aae90)] public void UpdateWaves(LevelData.WaveData[] newWaves) { throw new NoImpl(0x9aae90); }
    [Rva(0x9ad330)] public bool _NotCountInTotal(LevelData.WaveData.FragmentData.ActionData actionData) { if (string.IsNullOrEmpty(actionData.key)) return false; return (m_enemyMap.TryGetValue(actionData.key, out var item) && item.data.notCountInTotal) | actionData.notCountInTotal; }
    [Rva(0x9a6110)] public void RegisterPlugin(IWavePlugin wavePlugin) { throw new NoImpl(0x9a6110); }
    [Rva(0x9a5040)] public void InitOrNot(BattleController controller) { throw new NoImpl(0x9a5040); }
    [Rva(0x9a4720)] public bool CheckBranchIsReadyToMoveNext(string branchId) { return m_brancheMap.TryGetValue(branchId, out var b) && b.hasNext; }
    [Rva(0x9a4630)] public bool CheckBranchIsNotEmpty(string branchId) { return m_brancheMap.TryGetValue(branchId, out var b) && Torappu.CollectionExtensions.SafeCount(b.data.phases) > 0; }
    [Rva(0x9a4110)] public void AddBlockGameKey(string key) { if (string.IsNullOrEmpty(key)) return; if (m_dictGameFinishBlocker.ContainsKey(key)) m_dictGameFinishBlocker[key] = m_dictGameFinishBlocker[key] + 1; else m_dictGameFinishBlocker.Add(key, 1); }
    [Rva(0x9a63c0)] public void RemoveBlockGameKey(string key) { if (string.IsNullOrEmpty(key) || !m_dictGameFinishBlocker.ContainsKey(key)) return; int n = m_dictGameFinishBlocker[key] - 1; m_dictGameFinishBlocker[key] = n; if (n <= 0) m_dictGameFinishBlocker.Remove(key); }
    [Rva(0x9aa860)] public bool TryMoveNextBranch(string branchId, bool isLoop) { if (!m_allowSummonSpawnEnemy || !m_brancheMap.TryGetValue(branchId, out var b) || !b.TryPickNextPhase(out var phase, isLoop)) return false; BattleController.StartBattleCoroutine(this, _DealBranchPhase(this, phase, m_waveHandler, m_enemyMap, m_actionExecutors, CheckActionEnabled, null, false, null)); return true; }
    [Rva(0x9aac80)] public bool TryPickRandomBranch(string branchId, bool blockGameFinish) { throw new NoImpl(0x9aac80); }
    [Rva(0x9aaa80)] public bool TryPickRandomBranchNotRepeat(string branchId, bool blockGameFinish) { throw new NoImpl(0x9aaa80); }
    [Rva(0x9a6770)] public Enemy SpawmEnemyRouteFromRandomBranchPhase(string branchId, int actionIndex, bool dontBlockWave, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, string overrideEnemyKey) { throw new NoImpl(0x9a6770); }
    [Rva(0x9aa510)] public bool TryGetEnemyRouteFromBranch(string branchId, int actionIndex, out Route route, out string enemyKey) { throw new NoImpl(0x9aa510); }
    [Rva(0x9aa650)] public bool TryGetEnemyRouteFromBranch(string branchId, int actionIndex, out int routeIndex, out string enemyKey) { throw new NoImpl(0x9aa650); }
    [Rva(0x9aa180)] public bool TryGetAllEnemyRoutFromBranch(string branchId, List<Route> routeIndexs, List<string> enemyKeys, string overrideEnemyKey) { throw new NoImpl(0x9aa180); }
    [Rva(0x9aa400)] public bool TryGetBranch(string branchId, out LevelData.BranchData branchData) { throw new NoImpl(0x9aa400); }
    [Rva(0x9a9960)] public SchedulerSnapshot TakeSnapshot() { return new SchedulerSnapshot { waveStartTime = m_waveStartTime, fragmentStartTime = m_fragmentStartTime, actionStartTime = 0f, mapLayer = mapLayer }; }
    [Rva(0x9a4bf0)] public void FinishCurrentWave(bool alsoFinishFinalEnemies) { { m_managedWaveEnemies.Clear(); if (alsoFinishFinalEnemies) m_managedFinalEnemies.Clear(); } }
    [Rva(0x9a6690)] public void SkipCurrentWave() { { m_skipCurrentWave = true; m_managedWaveEnemies.Clear(); m_actionQueue.Clear(); m_blockCounter = 0; } }
    [Rva(0x9a61b0)] public void ReleaseEnemyFromCurrentWave(Enemy enemy, bool removeWaveCache) { throw new NoImpl(0x9a61b0); }
    [Rva(0x9a9b10)] public void TrackEnemyAtNextWave(Enemy enemy, int waveDelta) { { m_cachedEnemies.Add(enemy); m_cachedEnemiesWaveToAdd = m_spawnedWavesCnt + waveDelta; } }
    [Rva(0x9a9bd0)] public void TrackEnemyAtSpecificWave(Enemy enemy, int waveDelta) { throw new NoImpl(0x9a9bd0); }
    [Rva(0x9a9a60)] public void TrackAllManagedEnemiesAtNextWave(int waveDelta) { { m_cachedEnemies.AddRange(m_managedWaveEnemies); m_cachedEnemiesWaveToAdd = m_spawnedWavesCnt + waveDelta; } }
    [Rva(0x9a4a60)] public void DoSchedule(MapLayer layer) { throw new NoImpl(0x9a4a60); }
    [Rva(0x9ac870)] public IEnumerator _DoSchedule() { throw new NoImpl(0x9ac870); }
    [Rva(0x9a48c0)] public void DoFinishGame(System.Action callback) { throw new NoImpl(0x9a48c0); }
    [Rva(0x9a47f0)] public IEnumerator DealWithAfterBattleWaveFromPluginIfValid(System.Action callback) { throw new NoImpl(0x9a47f0); }
    [Rva(0x9abd90)] public IEnumerator _DealAfterBattleWaveFromPlugin() { throw new NoImpl(0x9abd90); }
    [Rva(0x9ac0d0)] public IEnumerator _DealWave(LevelData.WaveData wave, LevelData.WaveData nextWave) { return new __DealWave_d__123(0) { __4__this = this, wave = wave, nextWave = nextWave }; }
    [Rva(0x9ac000)] public IEnumerator _DealFragment(LevelData.WaveData.FragmentData fragment) { return new __DealFragment_d__124(0) { __4__this = this, fragment = fragment }; }
    [Rva(0x9abe40)] public static IEnumerator _DealBranchPhase(Scheduler scheduler, LevelData.BranchData.PhaseData phase, DefaultWaveHandler handler, Dictionary<string, EnemyItem> enemyMap, Func<LevelData.WaveData.FragmentData.ActionData, Action<LevelData.WaveData.FragmentData.ActionData>, IEnumerator>[] actionExecutors, Func<LevelData.WaveData.FragmentData.ActionData, bool> actionValidator, string branchId, bool blockGameFinish, Func<float> actionBlockTimer) { return new __DealBranchPhase_d__125(0) { scheduler = scheduler, phase = phase, handler = handler, enemyMap = enemyMap, actionExecutors = actionExecutors, actionValidator = actionValidator, branchId = branchId, blockGameFinish = blockGameFinish, actionBlockTimer = actionBlockTimer }; }
    [Rva(0x9ab920)] public static void _DealAction(LevelData.WaveData.FragmentData.ActionData action, float fragmentPreDelay, Dictionary<string, EnemyItem> enemyMap, List<ActionItem> actionQueue, ref int blockCounter, bool fromBranch) { float start=fragmentPreDelay+action.preDelay;var type=(int)action.actionType;if(type!=0 && type!=1){actionQueue.Add(new ActionItem{data=action,timeOffset=start});if(action.blockFragment)++blockCounter;return;}action.useExtraRoute=fromBranch;if((int)action.actionType==1){action.count=2;action.interval=0.3f;}if((int)action.actionType==0 && enemyMap.TryGetValue(action.key,out var info)){start-=info.delayToBorn;if(start<0f)start=0f;}for(int i=0;i<action.count;++i)actionQueue.Add(new ActionItem{data=action,timeOffset=i*action.interval+start});if((int)action.actionType==0){if(action.autoPreviewRoute){var x=new LevelData.WaveData.FragmentData.ActionData();x.actionType=(LevelData.WaveData.FragmentData.ActionData.ActionType)1;x.count=2;x.interval=0.3f;x.useExtraRoute=fromBranch;x.preDelay=start-3f;x.routeIndex=action.routeIndex;x.blockFragment=false;x.autoPreviewRoute=false;_DealAction(x,0f,enemyMap,actionQueue,ref blockCounter,fromBranch);}if((int)action.actionType==0){if(action.autoDisplayEnemyInfo){var x=new LevelData.WaveData.FragmentData.ActionData();x.key=action.key;x.preDelay=start;x.actionType=(LevelData.WaveData.FragmentData.ActionData.ActionType)5;x.autoDisplayEnemyInfo=false;_DealAction(x,0f,enemyMap,actionQueue,ref blockCounter,fromBranch);}if((int)action.actionType==0)action.useExtraRoute=fromBranch;}}if(action.blockFragment)blockCounter+=action.count; }
    [Rva(0x9aa080)] public IEnumerator TryDealDynamicPhase(LevelData.BranchData.PhaseData phaseData, Func<float> actionBlockTimer, bool includeInTotalEnemy) { throw new NoImpl(0x9aa080); }
    [Rva(0x9aceb0)] public IEnumerator _DoSpawn(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { return new __DoSpawn_d__128(0) { __4__this = this, data = data, cb = cb }; }
    [Rva(0x9a79f0)] public IEnumerator SpawnSummonedEnemyTrackedInGameMode(string enemyKey, Enemy host, bool managedByScheduler, bool dontBlockWave, Vector2 summonPos, FP randomOffset, FP delayTime, bool ignoreOffset, bool unharmful, bool stopSummonIfHostDead, bool addBuffToEnemy, Blackboard blackboard, BuffData buffData, MotionMask _checkMotionMode) { throw new NoImpl(0x9a79f0); }
    [Rva(0x9a77b0)] public IEnumerator SpawnSummonedEnemyTrackedInGameModeWithRuntimeRoute(string enemyKey, Enemy host, GridPosition sourcePos, GridPosition targetPos, bool managedByScheduler, bool dontBlockWave, FP delayTime, float waitTime, bool unharmful, MotionMode motionMode, bool stopSummonIfHostDead, bool addBuffToEnemy, Blackboard blackboard, BuffData buffData) { throw new NoImpl(0x9a77b0); }
    [Rva(0x9a7c40)] public IEnumerator SpawnSummonedEnemyTrackedInGameMode(SpawnSummonedEnemyTrackedInGameModeParams param) { throw new NoImpl(0x9a7c40); }
    [Rva(0x9a8ee0)] public Enemy SpawnSummonedEnemyWithRuntimeRoute(string enemyKey, Entity host, GridPosition sourcePos, GridPosition targetPos, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, float waitTime, float offset, bool managedByScheduler, bool avoidHighland, bool addBuffToEnemy, Blackboard blackboard, BuffData buffData, bool withOutHost, RouteData.CheckpointData[] customCheckPoint, bool isSummon) { throw new NoImpl(0x9a8ee0); }
    [Rva(0x9a7db0)] public List<Enemy> SpawnSummonedEnemyWithBranchPhase(string branchId, bool dontBlockWave, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, string overrideEnemyKey) { throw new NoImpl(0x9a7db0); }
    [Rva(0x9a8250)] public Enemy SpawnSummonedEnemyWithBranchRoute(string branchId, int actionIndex, bool dontBlockWave, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, string overrideEnemyKey) { throw new NoImpl(0x9a8250); }
    [Rva(0x9a8bb0)] public Enemy SpawnSummonedEnemyWithRandomBranchRoute(string branchId, int actionIndex, bool dontBlockWave, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor, string overrideEnemyKey) { throw new NoImpl(0x9a8bb0); }
    [Rva(0x9a74f0)] public Enemy SpawnEnemyWithRoute(string enemyKey, Route followedRoute, bool dontBlockWave, bool unharmful, bool alwaysCountAsKilled, bool isSummon, bool managedByScheduler, bool disableBornTweenColor) { throw new NoImpl(0x9a74f0); }
    [Rva(0x9a7210)] public Enemy SpawnEnemyWithRoute(string enemyKey, Entity host, Route route, bool unharmful, bool alwaysCountAsKilled, bool managedByScheduler, bool addBuffToEnemy, Blackboard blackboard, BuffData buffData) { throw new NoImpl(0x9a7210); }
    [Rva(0x9a95c0)] public void SpawnSummonedEnemyWithRuntimeRoute(string enemyKey, Entity host, GridPosition startGridPos, GridPosition endGridPos, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, RouteData.CheckpointData[] checkPointDataArray, bool addBuffToEnemy, Blackboard blackboard, BuffData buffData) { throw new NoImpl(0x9a95c0); }
    [Rva(0x9a8520)] public void SpawnSummonedEnemyWithFixedDirection(string enemyKey, Enemy host, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, float offset, float startAngle, float endAngle, int summonCnt) { throw new NoImpl(0x9a8520); }
    [Rva(0x9a6a10)] public Enemy SpawnEnemyNpc(string enemyKey, GridPosition targetPos, GridPosition endPos, MotionMode motionMode, bool unharmful, bool alwaysCountAsKilled, string alias, bool randomOffset) { throw new NoImpl(0x9a6a10); }
    [Rva(0x9aca00)] public Enemy _DoSpawnEnemyInternal(string enemyKey, int routeIndex, Enemy.Options options, bool isExtraRoute) { if (!m_allowSummonSpawnEnemy && options.isSummon) return null; Enemy e = null; if (m_enemyMap.TryGetValue(enemyKey,out var item)) e = BattleController.instance.CreateEnemy(item.data,item.handbook,TakeSnapshot(),routeIndex,options,isExtraRoute); if (e == null) _AlertSpawnError(enemyKey); return e; }
    [Rva(0x9acc60)] public Enemy _DoSpawnEnemyInternal(string enemyKey, Route route, Enemy.Options options) { { if (!m_allowSummonSpawnEnemy && options.isSummon) return null; Enemy e = null; if (m_enemyMap.TryGetValue(enemyKey, out var item)) e = BattleController.instance.CreateEnemy(item.data, item.handbook, TakeSnapshot(), route, options); if (e == null) _AlertSpawnError(enemyKey); return e; } }
    [Rva(0x9aaf30)] public void _AlertSpawnError(string enemyKey) { throw new NoImpl(0x9aaf30); }
    [Rva(0x9a4cd0)] public Route GenerateRuntimeRoute(RouteData data) { return Map.instance.GenerateRuntimeRoute(data); }
    [Rva(0x9a4f70)] public Route GenerateRuntimeTraceRoute(GridPosition tracePosition, MotionMode motionMode) { throw new NoImpl(0x9a4f70); }
    [Rva(0x9a4d70)] public Route GenerateRuntimeTraceAndWaitRoute(GridPosition tracePosition, MotionMode motionMode) { throw new NoImpl(0x9a4d70); }
    [Rva(0x9ac770)] public IEnumerator _DoPreviewCursor(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { return new __DoPreviewCursor_d__147(0) { __4__this = this, data = data, cb = cb }; }
    [Rva(0x9acfb0)] public IEnumerator _DoStory(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { return new __DoStory_d__148(0) { data = data, cb = cb }; }
    [Rva(0x9ac2d0)] public IEnumerator _DoDialog(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac2d0); }
    [Rva(0x9ad170)] public IEnumerator _DoTutorial(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ad170); }
    [Rva(0x9ac5b0)] public IEnumerator _DoPlayBGM(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac5b0); }
    [Rva(0x9ac4b0)] public IEnumerator _DoParseBattleEvents(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac4b0); }
    [Rva(0x9ac3b0)] public IEnumerator _DoDisplayEnemyInfo(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { return new __DoDisplayEnemyInfo_d__153(0) { __4__this = this, data = data, cb = cb }; }
    [Rva(0x9ac1d0)] public IEnumerator _DoActivatePredefined(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac1d0); }
    [Rva(0x9ad250)] public IEnumerator _DoWithdrawPredefined(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ad250); }
    [Rva(0x9ac920)] public IEnumerator _DoShowAllHiddenCards(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac920); }
    [Rva(0x9ac690)] public IEnumerator _DoPlayOpera(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ac690); }
    [Rva(0x9ad090)] public IEnumerator _DoTriggerPredefined(LevelData.WaveData.FragmentData.ActionData data, Action<LevelData.WaveData.FragmentData.ActionData> cb) { throw new NoImpl(0x9ad090); }
    [Rva(0x9ab390)] public EnemyItem _CreateEnemyItem(LevelData.EnemyData enemyData) { throw new NoImpl(0x9ab390); }
    [Rva(0x9ad430)] public void _OnActionExecuted(LevelData.WaveData.FragmentData.ActionData data) { if (data.blockFragment) --m_blockCounter; }
    [Rva(0x9ab270)] public bool _CheckWaveNotFinish() { bool result = m_managedWaveEnemies.Count > 0; return battleController.gameMode.TryHookCheckWaveNotFinish(result, out bool overridden) ? overridden : result; }
    [Rva(0x9ab060)] public bool _CheckFinalNotFinish() { if (m_managedFinalEnemies.Count != 0) return true; if (battleController.gameMode.GameNotFinishCondition()) return true; return m_dictGameFinishBlocker != null && m_dictGameFinishBlocker.Count != 0; }
    [Rva(0x9ad5d0)] public void _OnUnitDestroyed(object arg) { throw new NoImpl(0x9ad5d0); }
    [Rva(0x9a5d90)] public void MarkEnemyKilled(Enemy enemy, bool markAsNotManaged) { throw new NoImpl(0x9a5d90); }
    [Rva(0x9ad4b0)] public void _OnEnemyRecycled(object arg) { var enemy = arg as Enemy; if (_VerifyEnemy(enemy)) m_managedFinalEnemies.Remove(enemy); }
    [Rva(0x9a9ea0)] public bool TryActivePredefined(string alias, string hiddenCardKey) { throw new NoImpl(0x9a9ea0); }
    [Rva(0x9a4580)] public bool CheckActionEnabled(LevelData.WaveData.FragmentData.ActionData actionData) { return actionData.hiddenGroup == null || m_enabledHiddenGroups.Contains(actionData.hiddenGroup); }
    [Rva(0x9ae450)] public bool _VerifyEnemy(Enemy enemy) { if (enemy == null) return false; return !BattleController.instance.gameMode.isMultiLayerMap || mapLayer == enemy.mapLayer; }
    [Rva(0x9adec0)] public void _RegisterActionExecutors() { throw new NoImpl(0x9adec0); }
    [Rva(0x9ae600)] public Scheduler() { throw new NoImpl(0x9ae600); }
    [Rva(0x9aae80)] public bool __DealFragment_b__124_1() { return m_blockCounter > 0; }

    public partial interface IWavePlugin
    {
        bool HasWaveBeforeBattle(int subIndex);
        bool GetHasWaveAfterBattle(int subIndex);
        IEnumerator WaveBeforeBattle(int subIndex);
        IEnumerator WaveAfterBattle(int subIndex);
    }

    public partial struct SchedulerSnapshot
    {
        public FP waveStartTime;
        public FP fragmentStartTime;
        public float actionStartTime;
        public MapLayer mapLayer;

    }

    public partial struct SpawnSummonedEnemyTrackedInGameModeParams
    {
        public string enemyKey;
        public Enemy host;
        public bool managedByScheduler;
        public bool dontBlockWave;
        public Vector2 summonPos;
        public FP randomOffset;
        public FP delayTime;
        public bool ignoreOffset;
        public bool unharmful;
        public bool stopSummonIfHostDead;
        public bool addNoSourceBuffImmediately;
        public Blackboard blackboard;
        public BuffData noSourceBuff;
        public MotionMask checkMotionMode;
        public Action<Enemy> spawnCallback;
        public bool skipCheckPoints;
        public int? cursorIndex;

    }

    public partial struct ActionItem
    {
        public LevelData.WaveData.FragmentData.ActionData data;
        public float timeOffset;

    }

    public partial struct EnemyItem
    {
        public LevelData.EnemyData data;
        public EnemyHandBookData handbook;
        public float delayToBorn;

    }

    public partial class BranchRuntime
    {
        public LevelData.BranchData data;
        public int cursor;
        public List<LevelData.BranchData.PhaseData> playList;

        public bool hasNext
        {
            [Rva(0x9b09b0)] get { return cursor < Torappu.CollectionExtensions.SafeCount(data.phases); }
        }
        [Rva(0x9b0970)] public BranchRuntime(LevelData.BranchData branchData) { throw new NoImpl(0x9b0970); }
        [Rva(0x9b05a0)] public bool TryPickNextPhase(out LevelData.BranchData.PhaseData result, bool isLoop) { if (isLoop && Torappu.CollectionExtensions.SafeCount(data.phases) > 0 && !hasNext) cursor = 0; if (cursor >= Torappu.CollectionExtensions.SafeCount(data.phases)) { result = null; return false; } result = data.phases[cursor++]; return true; }
        [Rva(0x9b0870)] public bool TryPickRandomPhase(out LevelData.BranchData.PhaseData result) { throw new NoImpl(0x9b0870); }
        [Rva(0x9b06c0)] public bool TryPickRandomPhaseNotRepeat(out LevelData.BranchData.PhaseData result) { throw new NoImpl(0x9b06c0); }
        protected BranchRuntime() { } // Placeholder: for subclasses and for loading snapshots
    }

    public abstract partial class SchedulerPreprocessor : IDisposable
    {
        public abstract void DoPreprocess(LevelData levelData, int? subIndex);
        public abstract void Dispose();
        [Rva(0x9bbcf0)] public SchedulerPreprocessor() { }
    }

    public partial class DefaultWaveHandler
    {
        public bool m_skipBranchWave;
        public Func<bool> m_checkNotSkippingCurrentWave;
        public Scheduler m_scheduler;

        public bool skipCurrentWaveTakesEffectImmediately { get; set; }
        public Scheduler scheduler
        {
            [Rva(0x9b5920)] get { return m_scheduler; }
        }
        public SchedulerDriver schedulerDriver
        {
            [Rva(0x9b58b0)] get { throw new NoImpl(0x9b58b0); }
        }
        public bool skipBranchWave
        {
            [Rva(0x9b5980)] get { return m_skipBranchWave; }
            [Rva(0x9b5a40)] set { m_skipBranchWave = value; }
        }
        public Func<LevelData.WaveData.FragmentData.ActionData, Action<LevelData.WaveData.FragmentData.ActionData>, IEnumerator>[] actionExecutors
        {
            [Rva(0x9b56a0)] get { throw new NoImpl(0x9b56a0); }
        }
        public List<ActionItem> actionQueue
        {
            [Rva(0x9b5750)] get { throw new NoImpl(0x9b5750); }
        }
        public virtual bool skipCurWave
        {
            [Rva(0x9b0d30)] get { return m_skipBranchWave; }
        }
        public bool isSkippingCurrentWave
        {
            [Rva(0x9b5800)] get { throw new NoImpl(0x9b5800); }
        }
        [Rva(0x9b55c0)] public DefaultWaveHandler(Scheduler scheduler) { throw new NoImpl(0x9b55c0); }
        [Rva(0x9b5310)] public void OnActionExecuted(LevelData.WaveData.FragmentData.ActionData data) { m_scheduler._OnActionExecuted(data); }
        [Rva(0x9b5510)] public virtual IEnumerator WaitForPredelay(LevelData.WaveData wave) { return new _WaitForPredelay_d__24(0) { wave = wave }; }
        [Rva(0x9b5460)] public virtual IEnumerator WaitForPostDelay(LevelData.WaveData wave) { return new _WaitForPostDelay_d__25(0) { wave = wave }; }
        [Rva(0x9b5260)] public virtual IEnumerator ExecuteActionQueue() { return new _ExecuteActionQueue_d__26(0) { __4__this = this }; }
        [Rva(0x9b53e0)] public bool __ctor_b__6_0() { return !skipCurrentWaveTakesEffectImmediately || !m_scheduler.m_skipCurrentWave; }
        protected DefaultWaveHandler() { } // Placeholder: for subclasses and for loading snapshots

        public sealed partial class _WaitForPredelay_d__24 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state;
            public object __2__current;
            public LevelData.WaveData wave;

            object IEnumerator<object>.Current
            {
                get => __2__current;
            }
            object IEnumerator.Current
            {
                get => __2__current;
            }
            [Rva(0x552860)] public _WaitForPredelay_d__24(int __1__state) { this.__1__state = __1__state; }
            [Rva(0x527f60)] void IDisposable.Dispose() { }
            [Rva(0x9bec00)] public bool MoveNext() { if (__1__state != 0) { if (__1__state == 1) __1__state = -1; return false; } __1__state = -1; __2__current = AsyncUtil.WaitForFixedSeconds(wave.preDelay); __1__state = 1; return true; }
            [Rva(0x9bec70)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
            protected _WaitForPredelay_d__24() { } // Placeholder: for subclasses and for loading snapshots
        }

        public sealed partial class _WaitForPostDelay_d__25 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state;
            public object __2__current;
            public LevelData.WaveData wave;

            object IEnumerator<object>.Current
            {
                get => __2__current;
            }
            object IEnumerator.Current
            {
                get => __2__current;
            }
            [Rva(0x552860)] public _WaitForPostDelay_d__25(int __1__state) { this.__1__state = __1__state; }
            [Rva(0x527f60)] void IDisposable.Dispose() { }
            [Rva(0x9be860)] public bool MoveNext() { if (__1__state != 0) { if (__1__state == 1) __1__state = -1; return false; } __1__state = -1; __2__current = AsyncUtil.WaitForFixedSeconds(wave.postDelay); __1__state = 1; return true; }
            [Rva(0x9be8d0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
            protected _WaitForPostDelay_d__25() { } // Placeholder: for subclasses and for loading snapshots
        }

        public sealed partial class _ExecuteActionQueue_d__26 : IEnumerator<object>, IEnumerator, IDisposable
        {
            public int __1__state;
            public object __2__current;
            public DefaultWaveHandler __4__this;
            public int _i_5__2;
            public ActionItem _item_5__3;

            object IEnumerator<object>.Current
            {
                get => __2__current;
            }
            object IEnumerator.Current
            {
                get => __2__current;
            }
            [Rva(0x552860)] public _ExecuteActionQueue_d__26(int __1__state) { this.__1__state = __1__state; }
            [Rva(0x527f60)] void IDisposable.Dispose() { }
            [Rva(0x9bc300)] public bool MoveNext() { float prev; switch(__1__state){case 0:__1__state=-1;prev=0f;_i_5__2=0;break;case 1:__1__state=-1;goto Fire;case 2:__1__state=-1;prev=_item_5__3.timeOffset;_item_5__3=default;++_i_5__2;break;default:return false;} Again: if(_i_5__2>=__4__this.m_scheduler.m_actionQueue.Count)return false;_item_5__3=__4__this.m_scheduler.m_actionQueue[_i_5__2];if(prev<_item_5__3.timeOffset){__2__current=AsyncUtil.WaitWhileForFixedSeconds(__4__this.m_checkNotSkippingCurrentWave,_item_5__3.timeOffset-prev);__1__state=1;return true;}Fire:if(__4__this.m_scheduler.m_skipCurrentWave)return false;BattleController.instance.eventPool.Emit(BattleEvent.ON_BEFORE_LEVEL_ACTION_EXECUTE,_item_5__3.data);if(_item_5__3.data.isValid){var scheduler=__4__this.scheduler;var action=_item_5__3.data;var exec=scheduler.m_actionExecutors[(int)action.actionType];__2__current=exec(action,__4__this.scheduler._OnActionExecuted);__1__state=2;return true;}prev=_item_5__3.timeOffset;_item_5__3=default;++_i_5__2;goto Again; }
            [Rva(0x9bc6b0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
            protected _ExecuteActionQueue_d__26() { } // Placeholder: for subclasses and for loading snapshots
        }
    }

    public sealed partial class __DoSchedule_d__119 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Scheduler __4__this;
        public List<IWavePlugin>.Enumerator __7__wrap1;
        public int _i_5__3;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoSchedule_d__119(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x9c1f70)] void IDisposable.Dispose() { throw new NoImpl(0x9c1f70); }
        [Rva(0x9c13d0)] public bool MoveNext() {
            var scheduler = __4__this;
            switch (__1__state)
            {
                case 0:
                    __1__state = -1;
                    scheduler.m_managedWaveEnemies.Clear();
                    scheduler.m_managedFinalEnemies.Clear();
                    if (Torappu.CollectionExtensions.SafeCount(scheduler.m_wavePlugin) < 1)
                        goto StartWaves;
                    __7__wrap1 = scheduler.m_wavePlugin.GetEnumerator();
                    goto case 1;
                case 1:
                    __1__state = -3;
                    while (__7__wrap1.MoveNext())
                    {
                        var plugin = __7__wrap1.Current;
                        if (!plugin.HasWaveBeforeBattle(scheduler.subIndex))
                            continue;
                        __2__current = plugin.WaveBeforeBattle(scheduler.subIndex);
                        __1__state = 1;
                        return true;
                    }
                    __m__Finally1();
                    __7__wrap1 = default;
                StartWaves:
                    if (BattleController.instance.gameMode.HookGetNextWave)
                        goto HookedWave;
                    _i_5__3 = 0;
                    goto DefaultWave;
                case 2:
                    __1__state = -1;
                HookedWave:
                    if (!BattleController.instance.gameMode.TryGetNextWaveIndexInGameMode(out int index))
                        goto Final;
                    __2__current = scheduler._DealWave(scheduler.m_waves[index], null);
                    __1__state = 2;
                    return true;
                case 3:
                    __1__state = -1;
                    ++_i_5__3;
                DefaultWave:
                    if (_i_5__3 < scheduler.m_waves.Length)
                    {
                        var next = _i_5__3 + 1 < scheduler.m_waves.Length ? scheduler.m_waves[_i_5__3 + 1] : null;
                        __2__current = scheduler._DealWave(scheduler.m_waves[_i_5__3], next);
                        __1__state = 3;
                        return true;
                    }
                Final:
                    __2__current = BattleController.instance.gameMode.FinalSchedule(scheduler.subIndex);
                    __1__state = 4;
                    return true;
                case 4:
                    __1__state = -1;
                    __2__current = AsyncUtil.WaitWhileFixed(scheduler._CheckFinalNotFinish);
                    __1__state = 5;
                    return true;
                case 5:
                    __1__state = -1;
                    if (Torappu.CollectionExtensions.SafeCount(scheduler.m_wavePlugin) < 1)
                        goto Done;
                    __7__wrap1 = scheduler.m_wavePlugin.GetEnumerator();
                    goto case 6;
                case 6:
                    __1__state = -4;
                    while (__7__wrap1.MoveNext())
                    {
                        var plugin = __7__wrap1.Current;
                        if (!plugin.GetHasWaveAfterBattle(scheduler.subIndex))
                            continue;
                        __2__current = plugin.WaveAfterBattle(scheduler.subIndex);
                        __1__state = 6;
                        return true;
                    }
                    __m__Finally2();
                    __7__wrap1 = default;
                Done:
                    scheduler.m_mainCoroutine.MarkInvalid();
                    scheduler.driver.OnSchedulerFinish(scheduler);
                    return false;
                default:
                    return false;
            }
        }
        [Rva(0x9c2080)] public void __m__Finally1() { __1__state = -1; __7__wrap1.Dispose(); }
        [Rva(0x9c20d0)] public void __m__Finally2() { __1__state = -1; }
        [Rva(0x9c1f20)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoSchedule_d__119() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DealWave_d__123 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Scheduler __4__this;
        public LevelData.WaveData wave;
        public LevelData.WaveData nextWave;
        public int _i_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DealWave_d__123(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9bfb80)] public bool MoveNext() {
            var scheduler = __4__this;
            switch (__1__state)
            {
                case 0:
                    __1__state = -1;
                    scheduler.m_skipCurrentWave = false;
                    scheduler.m_waveStartTime = BattleController.userFixedPlayTime;
                    if (scheduler.m_cachedEnemiesWaveToAdd == scheduler.m_spawnedWavesCnt && scheduler.m_cachedEnemies.count > 0)
                    {
                        foreach (var enemy in scheduler.m_cachedEnemies)
                            if (enemy != null && enemy.isValid && enemy.isStateRunning)
                                scheduler.m_managedWaveEnemies.Add(enemy);
                        scheduler.m_cachedEnemies.Clear();
                    }
                    if (scheduler.m_waveCachedEnemies.ContainsKey(scheduler.m_spawnedWavesCnt))
                    {
                        foreach (var enemy in scheduler.m_waveCachedEnemies[scheduler.m_spawnedWavesCnt])
                            if (enemy != null && enemy.isValid && enemy.isStateRunning)
                                scheduler.m_managedWaveEnemies.Add(enemy);
                        scheduler.m_waveCachedEnemies[scheduler.m_spawnedWavesCnt].Clear();
                        scheduler.m_waveCachedEnemies.Remove(scheduler.m_spawnedWavesCnt);
                    }
                    scheduler.battleController.OnWaveWillStart(wave);
                    __2__current = scheduler.m_waveHandler.WaitForPredelay(wave);
                    __1__state = 1;
                    return true;
                case 1:
                    _i_5__2 = 0;
                    break;
                case 2:
                    ++_i_5__2;
                    break;
                case 3:
                case 4:
                    __1__state = -1;
                    scheduler.m_managedWaveEnemies.Clear();
                    scheduler.m_inWavePostDelay = true;
                    scheduler.battleController.OnWaveWillFinish(wave);
                    __2__current = scheduler.m_waveHandler.WaitForPostDelay(wave);
                    __1__state = 5;
                    return true;
                case 5:
                    __1__state = -1;
                    scheduler.m_inWavePostDelay = false;
                    ++scheduler.m_spawnedWavesCnt;
                    return false;
                default:
                    return false;
            }
            __1__state = -1;
            if (_i_5__2 < wave.fragments.Length && !scheduler.m_skipCurrentWave)
            {
                __2__current = scheduler._DealFragment(wave.fragments[_i_5__2]);
                __1__state = 2;
            }
            else if (nextWave != null && MathUtil.GE(wave.maxTimeWaitingForNextWave, 0f))
            {
                __2__current = AsyncUtil.WaitWhileForFixedSeconds(scheduler._CheckWaveNotFinish, wave.maxTimeWaitingForNextWave);
                __1__state = 3;
            }
            else
            {
                __2__current = AsyncUtil.WaitWhileFixed(scheduler._CheckWaveNotFinish);
                __1__state = 4;
            }
            return true;
        }
        [Rva(0x9c03d0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DealWave_d__123() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<ActionItem> __9__124_0;
        public static Comparison<ActionItem> __9__125_0;
        public static Action<Deck> __9__156_0;

        static __c() { } // .cctor 0x9be7e0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x9be6b0)] public int __DealFragment_b__124_0(ActionItem lhs, ActionItem rhs) { return lhs.timeOffset.CompareTo(rhs.timeOffset); }
        [Rva(0x9be6b0)] public int __DealBranchPhase_b__125_0(ActionItem lhs, ActionItem rhs) { return lhs.timeOffset.CompareTo(rhs.timeOffset); }
        [Rva(0x9be6d0)] public void __DoShowAllHiddenCards_b__156_0(Deck deck) { throw new NoImpl(0x9be6d0); }
    }

    public sealed partial class __DealFragment_d__124 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Scheduler __4__this;
        public LevelData.WaveData.FragmentData fragment;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DealFragment_d__124(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9bf720)] public bool MoveNext() {
            var scheduler = __4__this;
            switch (__1__state)
            {
                case 0:
                    __1__state = -1;
                    scheduler.m_fragmentStartTime = BattleController.userFixedPlayTime + (FP)fragment.preDelay;
                    scheduler.m_blockCounter = 0;
                    scheduler.m_actionQueue.Clear();
                    for (int i = 0; i < fragment.actions.Length; ++i)
                    {
                        var action = fragment.actions[i];
                        if (scheduler.CheckActionEnabled(action))
                            _DealAction(action, fragment.preDelay, scheduler.m_enemyMap,
                                scheduler.m_actionQueue, ref scheduler.m_blockCounter, false);
                    }
                    __c.__9__124_0 ??= new Comparison<ActionItem>(__c.__9.__DealFragment_b__124_0);
                    LegacySortUtil.LegacySort(scheduler.m_actionQueue, __c.__9__124_0);
                    if (Torappu.CollectionExtensions.SafeCount(scheduler.m_actionQueue) > 0)
                    {
                        __2__current = scheduler.m_waveHandler.ExecuteActionQueue();
                        __1__state = 1;
                        return true;
                    }
                    break;
                case 1:
                    __1__state = -1;
                    break;
                case 2:
                    __1__state = -1;
                    return false;
                default:
                    return false;
            }
            __2__current = AsyncUtil.WaitWhileFixed(scheduler.__DealFragment_b__124_1);
            __1__state = 2;
            return true;
        }
        [Rva(0x9bfb30)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DealFragment_d__124() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DealBranchPhase_d__125 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public LevelData.BranchData.PhaseData phase;
        public bool blockGameFinish;
        public Scheduler scheduler;
        public string branchId;
        public Func<LevelData.WaveData.FragmentData.ActionData, bool> actionValidator;
        public Dictionary<string, EnemyItem> enemyMap;
        public Func<float> actionBlockTimer;
        public DefaultWaveHandler handler;
        public Func<LevelData.WaveData.FragmentData.ActionData, Action<LevelData.WaveData.FragmentData.ActionData>, IEnumerator>[] actionExecutors;
        public List<ActionItem> _actionQueue_5__2;
        public float _currentTime_5__3;
        public int _i_5__4;
        public ActionItem _item_5__5;
        public float _w_5__6;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DealBranchPhase_d__125(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9bf100)] public bool MoveNext() {
            switch (__1__state)
            {
                case 0: __1__state = -1; break;
                case 1: __1__state = -1; return false;
                case 2: __1__state = -1; goto Block;
                case 3: __1__state = -1; _currentTime_5__3 = _w_5__6 + _currentTime_5__3; goto Wait;
                case 4: __1__state = -1; goto Done;
                default: return false;
            }
            if (phase == null || phase.actions == null || phase.actions.Length == 0) { __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; }
            if (blockGameFinish) scheduler.AddBlockGameKey(branchId);
            _actionQueue_5__2 = new List<ActionItem>();
            int blockCounter = 0;
            var list = phase.FetchActionsWithRandomSpawn(true);
            for (int i = 0; i < list.Count; ++i)
                if (actionValidator(list[i])) _DealAction(list[i], phase.preDelay, enemyMap, _actionQueue_5__2, ref blockCounter, true);
            __c.__9__125_0 ??= new Comparison<ActionItem>(__c.__9.__DealBranchPhase_b__125_0);
            LegacySortUtil.LegacySort(_actionQueue_5__2, __c.__9__125_0);
            _currentTime_5__3 = 0f; _i_5__4 = 0;
        Next:
            if (_i_5__4 >= _actionQueue_5__2.Count) { if (blockGameFinish) scheduler.RemoveBlockGameKey(branchId); return false; }
            _item_5__5 = _actionQueue_5__2[_i_5__4];
            if (actionBlockTimer == null) goto Wait;
        Block:
            float t = actionBlockTimer();
            if (t > 0f) { __2__current = AsyncUtil.WaitForFixedSeconds(t); __1__state = 2; return true; }
        Wait:
            if (_item_5__5.timeOffset > _currentTime_5__3)
            {
                float w = _item_5__5.timeOffset - _currentTime_5__3; _w_5__6 = 0f > w ? 0f : w > 0.5f ? 0.5f : w;
                if (handler.skipCurWave) { _currentTime_5__3 = _item_5__5.timeOffset; _w_5__6 = 0f; }
                __2__current = AsyncUtil.WaitForFixedSeconds(_w_5__6); __1__state = 3; return true;
            }
            if (!handler.skipCurWave) { __2__current = actionExecutors[(int)_item_5__5.data.actionType](_item_5__5.data, null); __1__state = 4; return true; }
            handler.OnActionExecuted(_item_5__5.data);
        Done:
            _currentTime_5__3 = _item_5__5.timeOffset; _item_5__5 = default; ++_i_5__4;
            goto Next;
        }
        [Rva(0x9bf6d0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DealBranchPhase_d__125() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DoSpawn_d__128 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public LevelData.WaveData.FragmentData.ActionData data;
        public Scheduler __4__this;
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoSpawn_d__128(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9c2340)] public bool MoveNext() {
            if (__1__state != 0)
            {
                if (__1__state == 1 || __1__state == 2)
                    __1__state = -1;
                return false;
            }
            __1__state = -1;
            var scheduler = __4__this;
            bool dontBlock = data.dontBlockWave || (data.useExtraRoute && !data.forceBlockWaveInBranch);
            var meta = data.extraMeta;
            var options = new Enemy.Options
            {
                unharmful = data.isUnharmfulAndAlwaysCountAsKilled,
                alwaysCountAsKilled = !data.useExtraRoute && data.isUnharmfulAndAlwaysCountAsKilled,
                dontCountAsFinished = (data.useExtraRoute && meta == null) || scheduler._NotCountInTotal(data),
                spawnedCnt = ++scheduler.m_spawnedEnemiesCnt,
                isSummon = data.useExtraRoute && meta == null,
                hiddenGroupKey = data.hiddenGroup,
                actionExtraMeta = data.extraMeta,
                actionData = data
            };
            var enemy = scheduler._DoSpawnEnemyInternal(data.key, data.routeIndex, options, data.useExtraRoute);
            bool failed = enemy == null;
            if (!failed && data.managedByScheduler && !scheduler._NotCountInTotal(data) && enemy.alive)
            {
                if (!dontBlock)
                    scheduler.m_managedWaveEnemies.Add(enemy);
                scheduler.m_managedFinalEnemies.Add(enemy);
            }
            cb?.Invoke(data);
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = failed ? 1 : 2;
            return true;
        }
        [Rva(0x9c2700)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoSpawn_d__128() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DoPreviewCursor_d__147 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;
        public LevelData.WaveData.FragmentData.ActionData data;
        public Scheduler __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoPreviewCursor_d__147(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9c0fe0)] public bool MoveNext() {
            if (__1__state != 0)
            {
                if (__1__state == 1 || __1__state == 2)
                    __1__state = -1;
                return false;
            }
            __1__state = -1;
            var closure = new __c__DisplayClass147_0 { cb = cb, data = data };
            var cursor = BattleController.instance.CreatePreviewCursor(closure.data.routeIndex, closure.data.useExtraRoute,
                __4__this.TakeSnapshot(), closure.__DoPreviewCursor_b__0, null);
            bool failed = cursor == null;
            if (failed)
            {
                DLog.LogError(string.Format("[Scheduler] Failed to spawn cursor: {0}{1}",
                    closure.data.routeIndex, closure.data.useExtraRoute ? "[extra]" : string.Empty));
                closure.cb?.Invoke(closure.data);
            }
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = failed ? 1 : 2;
            return true;
        }
        [Rva(0x9c1380)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoPreviewCursor_d__147() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DoStory_d__148 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;
        public LevelData.WaveData.FragmentData.ActionData data;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoStory_d__148(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9c2750)] public bool MoveNext() {
            if (__1__state != 0)
            {
                if (__1__state == 1)
                    __1__state = -1;
                return false;
            }
            __1__state = -1;
            var closure = new __c__DisplayClass148_0 { cb = cb, data = data };
            if (!StoryDB.instance.CheckStoryWithoutConsiderTrigger(closure.data.key, true))
                closure.cb?.Invoke(closure.data);
            else
                Torappu.AVG.AVG.instance.StartStory(closure.data.key, closure.__DoStory_b__0);
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = 1;
            return true;
        }
        [Rva(0x9c2950)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoStory_d__148() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __DoDisplayEnemyInfo_d__153 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Scheduler __4__this;
        public LevelData.WaveData.FragmentData.ActionData data;
        public Action<LevelData.WaveData.FragmentData.ActionData> cb;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoDisplayEnemyInfo_d__153(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x9c0800)] public bool MoveNext() {
            if (__1__state != 0)
            {
                if (__1__state == 1 || __1__state == 2)
                    __1__state = -1;
                return false;
            }
            __1__state = -1;
            bool found = __4__this.m_enemyMap.TryGetValue(data.key, out var item);
            if (found)
                BattleController.instance.eventPool.Emit(BattleEvent.ON_DISPLAY_ENEMY_INFO, item.data);
            else
                DLog.LogError(string.Concat("[Scheduler] Failed to find enemy: ", data.key));
            cb?.Invoke(data);
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = found ? 2 : 1;
            return true;
        }
        [Rva(0x9c0a40)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoDisplayEnemyInfo_d__153() { } // Placeholder: for subclasses and for loading snapshots
    }
}
