using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class LevelData
{
    public Options options;
    public string levelId;
    public string mapId;
    public string bgmEvent;
    public string environmentSe;
    public MapData mapData;
    public List<GridPosition> tilesDisallowToLocate;
    public LegacyInLevelRuneData[] runes;
    public Dictionary<string, List<LegacyInLevelRuneData>> optionalRunes;
    public GlobalBuffData[] globalBuffs;
    public RouteData[] routes;
    public RouteData[] extraRoutes;
    public EnemyData[] enemies;
    public EnemyDataDbReference[] enemyDbRefs;
    public WaveData[] waves;
    public ListDict<string, BranchData> branches;
    public PredefinedData predefines;
    public PredefinedData hardPredefines;
    public string[] excludeCharIdList;
    public int randomSeed;
    public string operaConfig;
    public string cameraPlugin;
    public RuntimeData runtimeData;

    [Rva(0x246efd0)] public string GetSceneName() { throw new NoImpl(0x246efd0); }
    [Rva(0x246f000)] public LevelData() { throw new NoImpl(0x246f000); }

    public enum Difficulty
    {
        NONE = 0,
        NORMAL = 1,
        FOUR_STAR = 2,
        EASY = 4,
        SIX_STAR = 8,
        ALL = 15,
    }

    public partial struct ActionID
    {
        public int subSchedulerI;
        public int waveI;
        public int fragI;
        public int actionI;

    }

    public partial class Options
    {
        public int characterLimit;
        public int maxLifePoint;
        public int initialCost;
        public int maxCost;
        public float costIncreaseTime;
        public float moveMultiplier;
        public bool steeringEnabled;
        public bool reachableCheckIgnoreStartTile;
        public bool isTrainingLevel;
        public bool isHardTrainingLevel;
        public bool isPredefinedCardsSelectable;
        public bool displayRestTime;
        public float maxPlayTime;
        public BattleFunctionDisableMask functionDisableMask;
        public Blackboard configBlackBoard;
        public int enemyTauntLevelPow;
        public int deployCostPostDelta;
        public int deployCostPostDeltaMinCost;

        [Rva(0x2472470)] public Options() { throw new NoImpl(0x2472470); }
    }

    public partial class EnemyData
    {
        public string name;
        public string description;
        public string key;
        public AttributesData attributes;
        public SourceApplyWay applyWay;
        public MotionMode motion;
        public string[] enemyTags;
        public bool notCountInTotal;
        public string alias;
        public int lifePointReduce;
        public float rangeRadius;
        public int numOfExtraDrops;
        public float viewRadius;
        public EnemyLevelType levelType;
        public Blackboard talentBlackboard;
        public ESkillData[] skills;
        public ESpData spData;
        public RuntimeData m_runtimeData;

        public string keyInLevel
        {
            [Rva(0x246a000)] get { return string.IsNullOrEmpty(alias) ? key : alias; }
        }
        public bool isBoss
        {
            [Rva(0x2469ff0)] get { return levelType == EnemyLevelType.BOSS; }
        }
        public RuntimeData runtimeData
        {
            [Rva(0x155be70)] get { return m_runtimeData; }
        }
        [Rva(0x2469e60)] public EnemyData() { throw new NoImpl(0x2469e60); }

        public partial class ESkillData
        {
            public string prefabKey;
            public int priority;
            public float cooldown;
            public float initCooldown;
            public int spCost;
            public Blackboard blackboard;

            [Rva(0x52acc0)] public ESkillData() { }
        }

        public partial class ESpData
        {
            public SpType spType;
            public int maxSp;
            public int initSp;
            public float increment;

            [Rva(0x2469c30)] public ESpData() { throw new NoImpl(0x2469c30); }
        }

        public partial class RuntimeData
        {
            public List<DynamicAbilityData> dynamicAbilities;
            public List<string> skinData;

            [Rva(0x2479b00)] public RuntimeData() { throw new NoImpl(0x2479b00); }
        }
    }

    public partial class EnemyDataDbReference
    {
        public bool useDb;
        public string id;
        public int level;
        public EnemyDatabase.EnemyData overwrittenData;

        [Rva(0x52acc0)] public EnemyDataDbReference() { }
    }

    public partial class WaveData
    {
        public float preDelay;
        public float postDelay;
        public float maxTimeWaitingForNextWave;
        public FragmentData[] fragments;
        public string advancedWaveTag;

        [Rva(0x247cf80)] public WaveData Duplicate() { throw new NoImpl(0x247cf80); }
        [Rva(0x247d180)] public WaveData() { throw new NoImpl(0x247d180); }

        public partial class FragmentData
        {
            public float preDelay;
            public ActionData[] actions;

            [Rva(0x246d010)] public FragmentData Duplicate() { throw new NoImpl(0x246d010); }
            [Rva(0x246d1f0)] public FragmentData() { throw new NoImpl(0x246d1f0); }

            public partial class ActionData : IItemWithWeight, Torappu.ObjectPool.IReusable
            {
                public ActionType actionType;
                public bool managedByScheduler;
                public string key;
                public int count;
                public float preDelay;
                public float interval;
                public bool useExtraRoute;
                public int routeIndex;
                public bool blockFragment;
                public bool autoPreviewRoute;
                public bool autoDisplayEnemyInfo;
                public bool isUnharmfulAndAlwaysCountAsKilled;
                public string hiddenGroup;
                public string randomSpawnGroupKey;
                public string randomSpawnGroupPackKey;
                public RandomType randomType;
                public RefreshType refreshType;
                public int weight;
                public bool dontBlockWave;
                public bool forceBlockWaveInBranch;
                public bool isValid;
                public bool notCountInTotal;
                public object extraMeta;
                public ActionID actionId;

                public float weightValue
                {
                    [Rva(0x24634a0)] get { throw new NoImpl(0x24634a0); }
                }
                [Rva(0x527f60)] public void OnAllocate() { }
                [Rva(0x527f60)] public void OnRecycle() { }
                [Rva(0x24633d0)] public ActionData Duplicate() { throw new NoImpl(0x24633d0); }
                [Rva(0x2463480)] public ActionData() { managedByScheduler = true; count = 1; isValid = true; }

                public enum ActionType
                {
                    SPAWN = 0,
                    PREVIEW_CURSOR = 1,
                    STORY = 2,
                    TUTORIAL = 3,
                    PLAY_BGM = 4,
                    DISPLAY_ENEMY_INFO = 5,
                    ACTIVATE_PREDEFINED = 6,
                    PLAY_OPERA = 7,
                    TRIGGER_PREDEFINED = 8,
                    BATTLE_EVENTS = 9,
                    WITHDRAW_PREDEFINED = 10,
                    DIALOG = 11,
                    SHOW_ALL_HIDDEN_CARDS = 12,
                    EMPTY = 13,
                    E_NUM = 14,
                }

                public enum RandomType
                {
                    ALWAYS = 0,
                    PER_DAY = 1,
                    NEVER = 2,
                    PER_SETTLE_DAY = 3,
                    PER_SEASON = 4,
                }

                public enum RefreshType
                {
                    ALWAYS = 0,
                    PER_DAY = 1,
                    NEVER = 2,
                    PER_SETTLE_DAY = 3,
                    PER_SEASON = 4,
                }
            }
        }
    }

    public partial class BranchData
    {
        public PhaseData[] phases;

        [Rva(0x24645b0)] public BranchData Duplicate() { throw new NoImpl(0x24645b0); }
        [Rva(0x2464780)] public BranchData() { throw new NoImpl(0x2464780); }

        public partial class PhaseData
        {
            public float preDelay;
            public WaveData.FragmentData.ActionData[] actions;
            public Dictionary<string, List<WaveData.FragmentData.ActionData>> m_randomActionGroups;
            public List<WaveData.FragmentData.ActionData> m_actionWithRandomSpawn;
            public HashSet<string> m_validActionPackKeys;

            public Dictionary<string, List<WaveData.FragmentData.ActionData>> randomActionGroups
            {
                [Rva(0x2472e70)] get {
                    if ((m_randomActionGroups == null || m_randomActionGroups.Count == 0) && actions != null)
                        foreach (var a in actions)
                        {
                            if (string.IsNullOrEmpty(a.randomSpawnGroupKey)) continue;
                            if (m_randomActionGroups.ContainsKey(a.randomSpawnGroupKey)) m_randomActionGroups[a.randomSpawnGroupKey].Add(a);
                            else m_randomActionGroups[a.randomSpawnGroupKey] = new List<WaveData.FragmentData.ActionData> { a };
                        }
                    return m_randomActionGroups;
                }
            }
            [Rva(0x2472940)] public List<WaveData.FragmentData.ActionData> FetchActionsWithRandomSpawn(bool refreshResult) {
                if (!refreshResult) return m_actionWithRandomSpawn;
                foreach (var a in actions) a.isValid = string.IsNullOrEmpty(a.randomSpawnGroupKey) && string.IsNullOrEmpty(a.randomSpawnGroupPackKey);
                m_validActionPackKeys.Clear();
                foreach (var kv in randomActionGroups)
                {
                    if (kv.Value == null || kv.Value.Count == 0) continue;
                    var pick = RandomUtil.UniformWithWeight(kv.Value); pick.isValid = true;
                    if (!string.IsNullOrEmpty(pick.randomSpawnGroupPackKey)) m_validActionPackKeys.Add(pick.randomSpawnGroupPackKey);
                }
                m_actionWithRandomSpawn.Clear();
                foreach (var a in actions)
                {
                    if (!a.isValid && !string.IsNullOrEmpty(a.randomSpawnGroupPackKey)) a.isValid = m_validActionPackKeys.Contains(a.randomSpawnGroupPackKey);
                    if (a.isValid) m_actionWithRandomSpawn.Add(a);
                }
                return m_actionWithRandomSpawn;
            }
            [Rva(0x2472cb0)] public int GetEnemiesCnt() { throw new NoImpl(0x2472cb0); }
            [Rva(0x2472680)] public PhaseData Duplicate() { throw new NoImpl(0x2472680); }
            [Rva(0x2472d20)] public PhaseData() { throw new NoImpl(0x2472d20); }
        }
    }

    public partial class GlobalBuffData
    {
        public string prefabKey;
        public Blackboard blackboard;
        public string overrideCameraEffect;
        public bool passProfessionMaskFlag;
        public ProfessionCategory professionMask;
        public PlayerSideMask playerSideMask;
        public bool useExtraData;
        public ExtraRuntimeData extraRuntimeData;
        public IGlobalBuffSource source;

        [Rva(0x52acc0)] public GlobalBuffData() { }

        public partial class ExtraRuntimeData
        {
            public Torappu.Battle.SideType sideType;
            public Torappu.Battle.GlobalBuff.GlobalBuffExtraValidatorDelegate extraValidator;
            public bool checkExtraProfession;

            [Rva(0x52acc0)] public ExtraRuntimeData() { }
        }
    }

    public partial class PredefinedData
    {
        public PredefinedCharacter[] characterInsts;
        public PredefinedCharacter[] tokenInsts;
        public PredefinedCard[] characterCards;
        public PredefinedTokenCard[] tokenCards;

        [Rva(0x52acc0)] public PredefinedData() { }

        public partial class PredefinedInst : AdvancedCharacterInst
        {
            public bool hidden;
            public string alias;

            public override bool isPredefined
            {
                [Rva(0x5477a0)] get { return true; }
            }
            public override bool isHidden
            {
                [Rva(0x13a6de0)] get { return hidden; }
            }
            [Rva(0x2473420)] public override string GetAliasId() { throw new NoImpl(0x2473420); }
            public override void DuplicateRef<T>(ref T newInst) { throw new NoImpl(0x0); }
            [Rva(0x2463680)] public PredefinedInst() { throw new NoImpl(0x2463680); }
        }

        public partial class PredefinedCharacter : PredefinedInst
        {
            public GridPosition position;
            public SharedConsts.Direction direction;

            public override void DuplicateRef<T>(ref T newInst) { throw new NoImpl(0x0); }
            [Rva(0x2473400)] public PredefinedCharacter() { throw new NoImpl(0x2473400); }
        }

        public partial class PredefinedCard : PredefinedInst
        {
            [Rva(0x2463680)] public PredefinedCard() { throw new NoImpl(0x2463680); }
        }

        public partial class PredefinedTokenCard : PredefinedCard
        {
            public int initialCnt;

            public override void DuplicateRef<T>(ref T newInst) { throw new NoImpl(0x0); }
            [Rva(0x2463680)] public PredefinedTokenCard() { throw new NoImpl(0x2463680); }
        }
    }

    public partial class RuntimeData
    {
        public List<EnemyDataDbReference> extraLoadEnemies;

        [Rva(0x2479a70)] public RuntimeData() { throw new NoImpl(0x2479a70); }
    }
}
