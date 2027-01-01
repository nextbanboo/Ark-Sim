using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BattleLogger
{
    public const int MAX_SNAPSHOTS_FOR_SINGLE_CHARACTER = 1;
    public const int MAX_SNAPSHOTS_FOR_SAME_ENEMY = 1;
    public const int MAX_RUNTIME_SNAPSHOTS_FOR_SAME_ENEMY = 1;
    public int m_randomSeed;
    public BattleController m_controller;
    public List<LogItem> m_logs;
    public List<CharInfo> m_squad;
    public BattleStats m_stats;
    public BattleVerboseRecorder m_verboseRecorder;

    public ListDict<string, BattleStats.EnemyAdvancedStats> enemyAdvancedStats
    {
        [Rva(0x753910)] [Visual] get { return default; }
    }
    [Rva(0x753640)] [Visual] public BattleLogger(BattleController controller, GameModeMeta.GameModeType gameModeType) { }
    [Rva(0x753470)] [Visual] public void _CreateVerboseRecorder(GameModeMeta.GameModeType gameModeType) { }
    [Rva(0x752750)] [Visual] public void LogSquadAndRandomSeed(BattlePlayerData playerData, int randomSeed, PlayerSide playerSide) { }
    [Rva(0x7517b0)] [Visual] public void LogManualSpawn(BattleCharacterData data, SharedConsts.Direction direction, GridPosition pos, bool ignoreCharStats) { }
    [Rva(0x751930)] [Visual] public void LogManualWithdraw(BattleCharacterData data, GridPosition pos) { }
    [Rva(0x74f820)] [Visual] public void LogCharacterAutoWithdraw(BattleCharacterData data) { }
    [Rva(0x751660)] [Visual] public void LogManualSkill(BattleCharacterData data, GridPosition pos, bool isHidden, string extraInfo) { }
    [Rva(0x751aa0)] [Visual] public void LogModifier(ref Modifier modifier) { }
    [Rva(0x750710)] [Visual] public void LogEpModifier(ref Modifier modifier) { }
    [Rva(0x750510)] [Visual] public void LogEpBreakModifier(Character character, ElementType elementType) { }
    [Rva(0x74f8f0)] [Visual] public bool LogCharacterSnapshot(Character character) { return default; }
    [Rva(0x750180)] [Visual] public bool LogEnemySnapshot(LevelData.EnemyData data) { return default; }
    [Rva(0x74fd50)] [Visual] public bool LogEnemyRuntimeSnapshot(Enemy enemy) { return default; }
    [Rva(0x752350)] [Visual] public bool LogRuneSnapshot() { return default; }
    [Rva(0x7512e0)] [Visual] public bool LogExtraBattleInfo(string key, int value, bool overwrite) { return default; }
    [Rva(0x7514a0)] [Visual] public bool LogExtraBattleInfo(string key, int value) { return default; }
    [Rva(0x750d80)] [Visual] public bool LogExtraBattleInfoCharacterNotMannuallySpawn(string key) { return default; }
    [Rva(0x750cc0)] [Visual] public bool LogExtraBattleInfoCharacterKillCount(string key) { return default; }
    [Rva(0x750e40)] [Visual] public bool LogExtraBattleInfoEnemyDieBecauseOfFallDown(string key) { return default; }
    [Rva(0x7511e0)] [Visual] public bool LogExtraBattleInfoTriggerCount(string key, int additionValue) { return default; }
    [Rva(0x752060)] [Visual] public bool LogRoguelikeRelicSnapshot(IEnumerable<Torappu.Battle.Roguelike.BasicRelic> relics) { return default; }
    [Rva(0x750a30)] [Visual] public bool LogExtraBattleInfoAddCount(ExtraLogType logType, List<int> indexs) { return default; }
    [Rva(0x750f00)] [Visual] public bool LogExtraBattleInfoMaxCount(ExtraLogType logType, List<int> indexs, int new_count) { return default; }
    [Rva(0x752b80)] [Visual] public void OnCharacterFinish(BattleCharacterData data, Entity.FinishReason reason) { }
    [Rva(0x752d30)] [Visual] public void OnEnemyBorn(LevelData.EnemyData data) { }
    [Rva(0x752e10)] [Visual] public void OnEnemyFinish(LevelData.EnemyData data, Enemy.Options options, Entity.FinishReason reason) { }
    [Rva(0x753000)] [Visual] public void OnSkillTrig(BattleCharacterData data) { }
    [Rva(0x752cb0)] [Visual] public void OnCostUnnaturalRecovered(int cost) { }
    [Rva(0x752b10)] [Visual] public void OnAutoReplayCancelled() { }
    [Rva(0x74f780)] [Visual] public void ClearAll() { }
    [Rva(0x74f6f0)] [Visual] public BattleStats AchieveStats(BattleController controller) { return default; }
    [Rva(0x74ec00)] [Visual] public Journal AchieveJournal(BattleController controller) { return default; }
    [Rva(0x74f0a0)] [Visual] public List<string> AchievePackedRuneDataList() { return default; }
    [Rva(0x74f3b0)] [Visual] public List<string> AchieveSixStarRuneDataList() { return default; }
    [Rva(0x7531d0)] [Visual] public void _AppendLog(LogItem log) { }
    [Rva(0x7533c0)] [Visual] public bool _CheckPlayerSide(PlayerSide sourceSide) { return default; }
    protected BattleLogger() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct CharInfo
    {
        public int charInstId;
        public string skinId;
        public string tmplId;
        public string skillId;
        public int skillIndex;
        public int skillLvl;
        public int level;
        public EvolvePhase phase;
        public int potentialRank;
        public int favorBattlePhase;
        public bool isAssistChar;
        public string uniequipId;
        public int uniequipLevel;

        [Rva(0x75be40)] [Visual] public List<object> ToListCharInfo() { return default; }
    }

    public partial struct LogItem : IComparable<LogItem>
    {
        public float timestamp;
        public BattleCharacterData.Signiture signiture;
        public PlayerOperationType op;
        public SharedConsts.Direction direction;
        public GridPosition pos;
        public string extraInfo;

        [Rva(0x764ec0)] [Visual] public int CompareTo(LogItem other) { return default; }
        [Rva(0x764ed0)] [Visual] public System.Text.StringBuilder ToStringBuilder() { return default; }
        [Rva(0x765150)] [Visual] public override string ToString() { return default; }
    }

    public partial struct Journal
    {
        public Metadata metadata;
        public List<CharInfo> squad;
        public List<LogItem> logs;
        public int randomSeed;
        public List<string> runeList;

        [Rva(0x760620)] [Visual] public System.Text.StringBuilder ToStringBuilder() { return default; }
        [Rva(0x7608b0)] [Visual] public override string ToString() { return default; }

        public partial struct Metadata
        {
            public float standardPlayTime;
            public BattleController.GameResult gameResult;
            public DateTime saveTime;
            public int remainingCost;
            public int remainingLifePoint;
            public int killedEnemiesCnt;
            public int missedEnemiesCnt;
            public string levelId;
            public string stageId;
            public int validKilledEnemiesCnt;

            [Rva(0x7651a0)] [Visual] public System.Text.StringBuilder ToStringBuilder() { return default; }
            [Rva(0x765460)] [Visual] public override string ToString() { return default; }
        }
    }

    public partial class BattleStats
    {
        public int killedEnemiesCnt;
        public int unnatrualRecoveredCost;
        public ListCounterPool<CharStatKey> charStats;
        public ListCounterPool<EnemyStatKey> enemyStats;
        public ListCounterPool<SkillTrigStatsKey> skillTrigStats;
        public ListDict<string, CharAdvancedStats> charAdvancedStats;
        public ListDict<string, EnemyAdvancedStats> enemyAdvancedStats;
        public List<List<object>> runeAdvancedStats;
        public List<List<object>> rlBuffAdvancedStats;
        public ListDict<string, int> extraBattleInfoStats;
        public List<List<int>> extraBattleInfoSubStats;
        public List<int> m_extraBattleLogTmpIds;
        public ListDict<string, List<object>> charList;
        public ListDict<string, List<object>> enemyList;
        public List<List<object>> runeList;
        public List<List<object>> rlBuffList;
        public long beginTs;
        public long endTs;
        public string access;
        public string hash;
        public string packageName;
        public bool checkKilledCnt;
        public int leftHp;
        public float totalHeal;
        public float totalDamage;
        public long fixedPlayTime;
        public List<int> restartCompleteTimeList;
        public Dictionary<int, string> extraInfo;
        public ListDict<string, int> extraBattleInfo;
        public List<string> idList;
        public List<string> packedRuneDataList;
        public List<string> sixStarRuneList;
        public bool autoReplayCancelled;

        [Rva(0x753d60)] [Visual] public void ClearAll() { }
        [Rva(0x7548a0)] [Visual] public CharAdvancedStats TouchCharAdvancedStats(string charId) { return default; }
        [Rva(0x7549b0)] [Visual] public EnemyAdvancedStats TouchEnemyAdvancedStats(string enemyId) { return default; }
        [Rva(0x7541f0)] [Visual] public BattleStats TakeSnapShot(BattleController controller, BattleLogger logger) { return default; }
        [Rva(0x754bc0)] [Visual] public void _FilterBattleInfoStats(ListDict<string, CharAdvancedStats> advChars) { }
        [Rva(0x7540a0)] [Visual] public void LogExtraBattleInfo(ExtraLogType type, string extraKey, int value, bool useMax) { }
        [Rva(0x755010)] [Visual] public void _GenerateCharList(BattleStats snapShot, BattleLogger logger, ListDict<string, CharAdvancedStats> advChars, List<CharInfo> squad) { }
        [Rva(0x756190)] [Visual] public static List<object> _GetCharCommonLogList(CharAdvancedStats advancedStats, CharInfo squadCharInfo) { return default; }
        [Rva(0x755c80)] [Visual] public void _GenerateLegionCharList(BattleStats snapShot, List<CharInfo> squad, KeyValuePair<string, CharAdvancedStats> advChar) { }
        [Rva(0x7566a0)] [Visual] public BattleStats() { }

        public partial struct EnemyStatKey : IEquatable<EnemyStatKey>
        {
            public string enemyId;
            public CounterType counterType;
            public bool isInvalidKilled;

            [Rva(0x75e910)] [Visual] public bool Equals(EnemyStatKey other) { return default; }

            public enum CounterType
            {
                HP_ZERO = 0,
                FALLDOWN = 1,
                REACH_EXIT = 2,
                ENCOUNTER = 3,
                DEADLIKE_REACH_EXIT = 4,
            }
        }

        public partial struct CharStatKey : IEquatable<CharStatKey>
        {
            public string charId;
            public CounterType counterType;

            [Rva(0x75c010)] [Visual] public bool Equals(CharStatKey other) { return default; }

            public enum CounterType
            {
                SPAWN = 0,
                DEAD = 1,
                WITHDRAW = 2,
            }
        }

        public partial class CharAdvancedStats
        {
            public Vector2 outputDamageRange;
            public Vector2 inputDamageRange;
            public float outputDamageTotal;
            public List<float> outputElementDamageTotal;
            public List<int> outputEpBreakCnt;
            public List<float> outputDamageByTypeTotal;

            [Rva(0x75b9f0)] [Visual] public CharAdvancedStats() { }
            [Rva(0x75b6f0)] [Visual] public List<object> ToListOutputDamageRange() { return default; }
            [Rva(0x75b420)] [Visual] public List<object> ToListElementDamage() { return default; }
            [Rva(0x75b5a0)] [Visual] public List<object> ToListEpBreakCnt() { return default; }
            [Rva(0x75b2d0)] [Visual] public List<object> ToListDamageByTypeTotal() { return default; }
        }

        public partial class EnemyAdvancedStats
        {

            [Rva(0x75e4d0)] [Visual] public List<object> ToList() { return default; }
            [Rva(0x75e800)] [Visual] public EnemyAdvancedStats() { }
        }

        public partial class SkillTrigStatsKey : IEquatable<SkillTrigStatsKey>
        {
            public string charId;
            public string skillId;

            [Rva(0x765b70)] [Visual] public bool Equals(SkillTrigStatsKey other) { return default; }
            [Rva(0x765c10)] [Visual] public SkillTrigStatsKey() { }
        }
    }
}
