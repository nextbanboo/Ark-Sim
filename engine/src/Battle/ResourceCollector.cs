using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ResourceCollector : MonoBehaviour
{
    public const int EFFECT_PRELOAD_DEFAULT_CNT = 10;
    public const int ENEMY_PRELOAD_CNT = 10;
    public string[] _extraEffects;
    public BattleAudioLoader _audioLoader;
    public ResourceCollectHandler m_handler;

    public BattleAudioLoader audioLoader
    {
        [Rva(0x989430)] get { return _audioLoader; }
    }
    [Rva(0x988bf0)] public IEnumerator Gather(MonoBehaviour host, BattleAudioLoader customAudioLoader, LevelData levelData, List<BattlePlayerData> playerDataList, Torappu.Resource.AbstractAssetLoader assetLoader, LevelData.Difficulty difficulty) { throw new NoImpl(0x988bf0); }
    [Rva(0x988950)] public IEnumerator GatherMultiLevelData(MonoBehaviour host, BattleAudioLoader customAudioLoader, IEnumerable<LevelData> levels, List<BattlePlayerData> playerDataList, Torappu.Resource.AbstractAssetLoader assetLoader, LevelData.Difficulty difficulty) { throw new NoImpl(0x988950); }
    [Rva(0x988d60)] public IEnumerator Gather(LevelData levelData, List<BattlePlayerData> playerDataList, Torappu.Resource.AbstractAssetLoader assetLoader, LevelData.Difficulty difficulty) { throw new NoImpl(0x988d60); }
    [Rva(0x988ac0)] public IEnumerator GatherMultiLevelData(IEnumerable<LevelData> levels, List<BattlePlayerData> playerDataList, Torappu.Resource.AbstractAssetLoader assetLoader, LevelData.Difficulty difficulty) { throw new NoImpl(0x988ac0); }
    [Rva(0x989270)] public void ResetHandler() { throw new NoImpl(0x989270); }
    [Rva(0x988e90)] public Torappu.ObjectPool.PoolManager.ObjectConfig[] GetPreloadConfigs() { throw new NoImpl(0x988e90); }
    [Rva(0x988f60)] public List<Torappu.ObjectPool.PoolManager.ObjectConfig> GetRuntimeLoadConfigs() { throw new NoImpl(0x988f60); }
    [Rva(0x9888b0)] public static void GatherEffectsFromBuff(List<string> effects, IBuffSource source) { throw new NoImpl(0x9888b0); }
    [Rva(0x988810)] public static void GatherActionNodesFromBuff(List<Torappu.Battle.Action.ActionNode> actions, IBuffSource source) { throw new NoImpl(0x988810); }
    [Rva(0x989010)] public static void PreloadSingleEffect(string effect, bool allowAutoReuse, int preloadCnt) { throw new NoImpl(0x989010); }
    [Rva(0x9892e0)] public static bool TryGetEquipSetting(CharacterData.UniqueEquipPair query, out BattleUniEquipSetting equipSetting) { throw new NoImpl(0x9892e0); }
    [Rva(0x989390)] public ResourceCollector() { throw new NoImpl(0x989390); }

    public enum PreloadType
    {
        CHARACTER = 0,
        TOKEN = 1,
        ENEMY = 2,
        PROJECTILE = 3,
        EFFECT = 4,
        DYNAMIC_ABILITY = 5,
        ENV_SYSTEM = 6,
        GLOBAL_BUFF = 7,
    }

    public partial class ResourceCollectHandler
    {
        public const int PROJECTILE_PRELOAD_CNT = 10;
        public const int EFFECT_AUTO_REUSE_CAPACITY = 10;
        public const int DYNAMIC_ABILITY_CNT = 10;
        public const int ENV_SYSTEM_CNT = 1;
        public const int GLOBAL_BUFF_CNT = 1;
        public const string BUFF_TEMPLATE_EMPTY_KEY = "empty";
        public static List<BuffData> s_sharedBuffList;
        public static List<Torappu.Battle.Action.ActionNode> s_sharedActionList;
        public Torappu.Resource.AbstractAssetLoader m_assetLoader;
        public List<Torappu.ObjectPool.PoolManager.ObjectConfig> m_preloadConfigs;
        public List<Torappu.ObjectPool.PoolManager.ObjectConfig> m_runtimeLoadConfigs;
        public HashSet<string> m_hashSet;
        public Queue<TaskWrapper> m_paddingTasks;
        public List<TaskWrapper> m_runningTasks;
        public List<string> m_effectBlackList;
        public List<string> m_effectBlackListIncludeSkin;
        public BattleAudioLoader m_audioLoader;
        public int m_yieldCnt;
        public bool m_disableGatherEffect;
        public float m_startTime;

        public bool m_isComplete
        {
            [Rva(0x9886a0)] get { throw new NoImpl(0x9886a0); }
        }
        [Rva(0x985750)] public void Reset() { throw new NoImpl(0x985750); }
        [Rva(0x981ab0)] public IEnumerator DoGatherTaskAsync(MonoBehaviour host) { throw new NoImpl(0x981ab0); }
        [Rva(0x985910)] public ResourceCollectHandler Reset(BattleAudioLoader audioLoader, Torappu.Resource.AbstractAssetLoader assetLoader) { throw new NoImpl(0x985910); }
        [Rva(0x984490)] public ResourceCollectHandler GatherFromPlayerDataList(List<BattlePlayerData> playerDataList) { throw new NoImpl(0x984490); }
        [Rva(0x983a70)] public ResourceCollectHandler GatherFromLevelData(LevelData levelData, LevelData.Difficulty difficulty) { throw new NoImpl(0x983a70); }
        [Rva(0x9841d0)] public ResourceCollectHandler GatherFromMultiLevelData(IEnumerable<LevelData> levels, LevelData.Difficulty difficulty) { throw new NoImpl(0x9841d0); }
        [Rva(0x987ea0)] public void _GetOperaPreloadRes(string key, string configPath, List<string> operaAudioList, List<string> operaEffectList) { throw new NoImpl(0x987ea0); }
        [Rva(0x985450)] public Torappu.ObjectPool.PoolManager.ObjectConfig[] GetPreloadConfigs() { throw new NoImpl(0x985450); }
        [Rva(0x9854e0)] public List<Torappu.ObjectPool.PoolManager.ObjectConfig> GetRuntimeLoadConfigs() { return m_runtimeLoadConfigs; }
        [Rva(0x982f60)] public static void GatherEffectsFromBuff(List<string> effects, IBuffSource source) { throw new NoImpl(0x982f60); }
        [Rva(0x986c10)] public static void _GatherEffectsFromBuff(List<string> effects, List<BuffData> buffs) { throw new NoImpl(0x986c10); }
        [Rva(0x9876c0)] public static void _GatherEffectsFromSingleBuff(List<string> effects, BuffData buffData, bool searchInside) { throw new NoImpl(0x9876c0); }
        [Rva(0x9879c0)] public static void _GatherEffectsInsideTemplate(List<string> effects, BuffTemplate template) { throw new NoImpl(0x9879c0); }
        [Rva(0x981d20)] public static void GatherActionNodesFromBuff(List<Torappu.Battle.Action.ActionNode> actions, IBuffSource source) { throw new NoImpl(0x981d20); }
        [Rva(0x981ba0)] public static void GatherActionNodesFromBuff(List<Torappu.Battle.Action.ActionNode> actions, BuffData buff) { throw new NoImpl(0x981ba0); }
        [Rva(0x9830c0)] public IEnumerator GatherEnemy(LevelData.EnemyData enemyData, TaskWrapper task) { throw new NoImpl(0x9830c0); }
        [Rva(0x982c00)] public IEnumerator GatherCharacter(BattleCharacterData characterData, TaskWrapper task) { throw new NoImpl(0x982c00); }
        [Rva(0x985250)] public IEnumerator GatherToken(BattleCharacterData characterData, TaskWrapper task) { throw new NoImpl(0x985250); }
        [Rva(0x985160)] public IEnumerator GatherSkin(CharSkinData skinData) { throw new NoImpl(0x985160); }
        [Rva(0x985370)] public void GatherUniEquip(List<BattleUniEquipSetting> settings) { throw new NoImpl(0x985370); }
        [Rva(0x983430)] public void GatherExtraEnemyFromTalent(List<TalentData> talentDataList, int mainSkillIndex) { throw new NoImpl(0x983430); }
        [Rva(0x985070)] public IEnumerator GatherSkill(SkillData skillData) { throw new NoImpl(0x985070); }
        [Rva(0x984f80)] public IEnumerator GatherSkillRelatedEffectBlacklist(SkillData skillData) { throw new NoImpl(0x984f80); }
        [Rva(0x986010)] public void _CheckDisableGatherEffect() { throw new NoImpl(0x986010); }
        [Rva(0x985f10)] public int _CalcEffectPreloadSize(int cfgSize) { throw new NoImpl(0x985f10); }
        [Rva(0x982e40)] public IEnumerator GatherEffect(string effectKey, TaskWrapper taskWrapper) { throw new NoImpl(0x982e40); }
        [Rva(0x984e60)] public IEnumerator GatherProjectile(string projectileKey, TaskWrapper task) { throw new NoImpl(0x984e60); }
        [Rva(0x982d20)] public IEnumerator GatherDynamicAbility(List<object> abilityName, TaskWrapper task) { throw new NoImpl(0x982d20); }
        [Rva(0x983300)] public ResourceCollectHandler GatherExtraEffects() { throw new NoImpl(0x983300); }
        [Rva(0x987b50)] public void _GatherEpBreakBuffEffects() { throw new NoImpl(0x987b50); }
        [Rva(0x9831e0)] public IEnumerator GatherEnvSystem(string envSystemPrefab, TaskWrapper task) { throw new NoImpl(0x9831e0); }
        [Rva(0x9847f0)] public IEnumerator GatherGlobalBuff(string globalBuffPrefab, TaskWrapper task) { throw new NoImpl(0x9847f0); }
        [Rva(0x981f20)] public ResourceCollectHandler GatherAssetsFromGameMode() { throw new NoImpl(0x981f20); }
        [Rva(0x984910)] public void GatherInputAndLevelRunes(LevelData levelData) { throw new NoImpl(0x984910); }
        public void GatherAssetsInternal<T>(T obj) where T : IEffectSource, IProjectileSource, IActionNodeSource { throw new NoImpl(0x0); }
        [Rva(0x986e70)] public void _GatherEffectsFromBuffsRecursively(int depth, ref List<BuffData> buffList, ref List<string> assetList) { throw new NoImpl(0x986e70); }
        [Rva(0x982ad0)] public void GatherAssetsInsideEffect(Torappu.Battle.Effects.Effect effect) { throw new NoImpl(0x982ad0); }
        [Rva(0x983940)] public void GatherFromEffectSource(IEffectSource source) { throw new NoImpl(0x983940); }
        [Rva(0x9846c0)] public void GatherFromProjectileSource(IProjectileSource source) { throw new NoImpl(0x9846c0); }
        [Rva(0x9818c0)] public bool AppendRes(Torappu.ObjectPool.PoolManager.ObjectConfig config, bool alreadyInHashSet, bool preload) { throw new NoImpl(0x9818c0); }
        [Rva(0x986500)] public void _CreateTask(PreloadType type, object arg) { throw new NoImpl(0x986500); }
        [Rva(0x9863c0)] public static Torappu.ObjectPool.PoolManager.ObjectConfig _CreateConfig(string path, Torappu.ObjectPool.GameObjectPool.Options options) { throw new NoImpl(0x9863c0); }
        [Rva(0x985550)] public static void PreloadSingleEffect(string effect, bool allowAutoReuse, int preloadCnt) { throw new NoImpl(0x985550); }
        [Rva(0x985a00)] public static bool TryGetEquipSetting(CharacterData.UniqueEquipPair query, out BattleUniEquipSetting equipSetting) { throw new NoImpl(0x985a00); }
        [Rva(0x9881c0)] public void _StartPreloadTask(MonoBehaviour host) { throw new NoImpl(0x9881c0); }
        [Rva(0x988410)] public ResourceCollectHandler() { throw new NoImpl(0x988410); }
        static ResourceCollectHandler() { } // .cctor 0x988310: static data is imported from original memory
        [Rva(0x985c30)] public void _GatherInputAndLevelRunes_b__55_0(RuneData rune) { throw new NoImpl(0x985c30); }
        [Rva(0x985de0)] public void _GatherInputAndLevelRunes_b__55_1(RuneData rune) { throw new NoImpl(0x985de0); }

        public partial class TaskWrapper
        {
            public bool m_isRunning;
            public bool m_isComplete;
            public IEnumerator m_task;

            public bool isComplete
            {
                [Rva(0x5244d0)] get { return m_isComplete; }
            }
            public bool isRunning
            {
                [Rva(0x5244c0)] get { return m_isRunning; }
            }
            [Rva(0x9909a0)] public TaskWrapper() { throw new NoImpl(0x9909a0); }
            [Rva(0x990940)] public void CompleteTask() { throw new NoImpl(0x990940); }
            [Rva(0x52e730)] public void HoldTask(IEnumerator task) { m_task=task; }
            [Rva(0x990950)] public Coroutine StartTask(MonoBehaviour mono) { throw new NoImpl(0x990950); }
        }
    }
}
