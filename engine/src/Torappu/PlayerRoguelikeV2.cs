using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeV2
{
    public CurrentData current;
    public Dictionary<string, OuterData> outer;
    public string pinned;

    [Rva(0x225dba0)] public PlayerRoguelikeV2() { throw new NoImpl(0x225dba0); }

    public partial class CurrentData
    {
        public PlayerStatus player;
        public PlayerRoguelikeV2Dungeon map;
        public Inventory inventory;
        public Game game;
        public Troop troop;
        public Buff buff;
        public Module module;

        [Rva(0x2248050)] public CurrentData() { throw new NoImpl(0x2248050); }

        public partial class PlayerStatus
        {
            public PlayerRoguelikePlayerState state;
            public Properties property;
            public NodePosition cursor;
            public List<PlayerRoguelikePendingEvent> pending;
            public List<NodePosition> trace;
            public Status status;
            public string toEnding;
            public bool chgEnding;
            public List<InnerMission> innerMission;
            public NodeMission nodeMission;
            public Dictionary<string, List<ZoneRewardItem>> zoneReward;
            public Dictionary<string, List<ZoneRewardItem>> traderReturn;

            [Rva(0x22606e0)] public PlayerStatus() { throw new NoImpl(0x22606e0); }

            public partial class Properties
            {
                public int exp;
                public int level;
                public int maxLevel;
                public Hp hp;
                public int shield;
                public int gold;
                public int capacity;
                public Population population;
                public int conPerfectBattle;
                public const string HP_SHOW_STATE_NORMAL = "NORMAL";
                public const string HP_SHOW_STATE_HIDDEN = "HIDDEN";
                public string m_hpShowState;

                [Rva(0x22611c0)] public RewardHpShowStatus GetHpShowState() { throw new NoImpl(0x22611c0); }
                [Rva(0x52acc0)] public Properties() { }

                public partial struct Hp
                {
                    public int current;
                    public int max;

                }

                public partial struct Population
                {
                    public int cost;
                    public int max;

                }

                public enum RewardHpShowStatus
                {
                    NONE = 0,
                    NORMAL = 1,
                    HIDDEN = 2,
                }
            }

            public partial class NodePosition
            {
                public int zone;
                public RoguelikeNodePosition position;

                [Rva(0x224bc90)] public NodePosition() { throw new NoImpl(0x224bc90); }
            }

            public partial class Status
            {
                public int bankPut;

                [Rva(0x52acc0)] public Status() { }
            }

            public partial class InnerMission
            {
                public string tmpl;
                public string id;
                public int[] progress;

                [Rva(0x52acc0)] public InnerMission() { }
            }

            public partial class NodeMission
            {
                public string id;
                public NodeMissionState state;
                public bool tip;
                public int[] progress;

                [Rva(0x52acc0)] public NodeMission() { }

                public enum NodeMissionState
                {
                    NOT_COMPLETED = 0,
                    COMPLETED = 1,
                    ALL_FINISHED = 2,
                }
            }

            public partial class ZoneRewardItem
            {
                public string id;
                public int count;
                public string instId;

                [Rva(0x52acc0)] public ZoneRewardItem() { }
            }
        }

        public partial class Char : PlayerCharacter
        {
            public int upgradePhase;
            public bool upgradeLimited;
            public RoguelikeCharState type;
            public List<string> charBuff;

            [Rva(0x2247400)] public Char() { throw new NoImpl(0x2247400); }
        }

        public partial class RecruitChar : PlayerCharacter
        {
            public RoguelikeCharState type;
            public int upgradePhase;
            public bool upgradeLimited;
            public int population;
            public bool isUpgrade;
            public int troopInstId;
            public List<string> charBuff;

            [Rva(0x22617c0)] public RecruitChar() { throw new NoImpl(0x22617c0); }
        }

        public partial class ExpeditionReturn
        {
            public List<Char> charList;
            public Reward[] rewards;

            [Rva(0x52acc0)] public ExpeditionReturn() { }

            public partial class Char
            {
                public string instId;
                public bool isUpgrade;
                public bool isCure;
                public bool isCandle;

                [Rva(0x52acc0)] public Char() { }
            }

            public partial class Reward
            {
                public string id;
                public int count;
                public string instId;

                [Rva(0x52acc0)] public Reward() { }
            }
        }

        public partial class Troop
        {
            public Dictionary<string, Char> chars;
            public List<string> expedition;
            public Dictionary<string, ExpedType> expeditionDetails;
            public ExpeditionReturn expeditionReturn;
            public bool hasExpeditionReturn;

            [Rva(0x2265fe0)] public Troop() { throw new NoImpl(0x2265fe0); }

            public enum ExpedType
            {
                EXPED = 0,
                TRAVEL = 1,
                CANDLE = 2,
                NO_UPGRADE = 3,
                GUIDED = 4,
                NON_GUIDED = 5,
                ENDING_RELIC = 6,
            }
        }

        public partial class Relic
        {
            public string index;
            public string id;
            public int count;
            public int layer;
            public long ts;
            public bool used;

            [Rva(0x52acc0)] public Relic() { }
        }

        public partial class Trap
        {
            public string id;
            public long ts;

            [Rva(0x52acc0)] public Trap() { }
        }

        public partial class ExploreTool
        {
            public string id;
            public long ts;

            [Rva(0x52acc0)] public ExploreTool() { }
        }

        public partial class Recruit
        {
            public string index;
            public string id;
            public State state;
            public RecruitChar[] list;
            public RecruitChar result;
            public long ts;
            public bool needAssist;
            public Dictionary<string, List<FriendAssistData>> assistList;
            public Dictionary<string, List<FriendAssistData>> starFriendAssistList;

            [Rva(0x22618d0)] public Recruit() { throw new NoImpl(0x22618d0); }

            public enum State
            {
                CREATE = 0,
                ACTIVE = 1,
                DONE = 2,
            }

            public partial class OrigChar : FriendCommonData
            {
                public int assistSlotIndex;
                public string aliasName;
                public SharedCharData[] assistCharList;
                public bool isFriend;
                public bool canRequestFriend;
                public bool isStarFriend;

                [Rva(0x224c320)] public OrigChar() { throw new NoImpl(0x224c320); }
            }

            public partial class FriendAssistData
            {
                public OrigChar orig;
                public RecruitChar recruit;

                [Rva(0x52acc0)] public FriendAssistData() { }
            }
        }

        public partial class Inventory
        {
            public Dictionary<string, Relic> relic;
            public Dictionary<string, Recruit> recruit;
            public List<string> stashedRecruit;
            public int stashedRecruitLimit;
            public Trap trap;
            public Dictionary<string, ExploreTool> exploreTool;
            public Dictionary<string, int> consumable;

            [Rva(0x52acc0)] public Inventory() { }
        }

        public partial class Buff
        {
            public int tmpHP;
            public Capsule capsule;
            public List<string> squadBuff;

            [Rva(0x2246dd0)] public Buff() { throw new NoImpl(0x2246dd0); }
        }

        public partial class Capsule
        {
            public string id;
            public long ts;
            public bool active;

            [Rva(0x52acc0)] public Capsule() { }
        }

        public partial class Game
        {
            public string uid;
            public string theme;
            public RoguelikeTopicMode mode;
            public int modeGrade;
            public int equivalentGrade;
            public string predefined;
            public int difficult;
            public OuterBuff outerBuff;
            public long start;
            public string activity;

            [Rva(0x2249d20)] public Game() { throw new NoImpl(0x2249d20); }

            public partial class OuterBuff
            {
                [Rva(0x52acc0)] public OuterBuff() { }
            }
        }

        public partial class Module
        {
            public San san;
            public Dice dice;
            public Totem totem;
            public Vision vision;
            public Chaos chaos;
            public Fragment fragment;
            public Disaster disaster;
            public NodeUpgrade nodeUpgrade;
            public Copper copper;
            public Wrath wrath;
            public Sky sky;
            public GridMapData gridZone;
            public GridZoneScrapInfo scrap;
            public Weather weather;

            [Rva(0x52acc0)] public Module() { }

            public partial class San
            {
                public int sanity;

                [Rva(0x52acc0)] public San() { }
            }

            public partial class Dice
            {
                public string id;
                public int count;

                [Rva(0x52acc0)] public Dice() { }
            }

            public partial class InventoryTotem
            {
                public string id;
                public string instId;
                public bool used;
                public string affix;
                public long ts;

                [Rva(0x52acc0)] public InventoryTotem() { }
            }

            public partial class Totem
            {
                public List<InventoryTotem> totemPiece;
                public string predictTotemId;

                [Rva(0x52acc0)] public Totem() { }
            }

            public partial class Vision
            {
                public int value;
                public bool isMax;

                [Rva(0x52acc0)] public Vision() { }
            }

            public partial class ChaosZoneDelta
            {
                public int dValue;
                public int preLevel;
                public int afterLevel;
                public List<string> dChaos;

                [Rva(0x52acc0)] public ChaosZoneDelta() { }
            }

            public partial class Chaos
            {
                public int value;
                public int level;
                public int curMaxValue;
                public List<string> chaosList;
                public string predict;
                public ChaosZoneDelta deltaChaos;
                public int lastBattleGain;

                [Rva(0x52acc0)] public Chaos() { }
            }

            public partial class Fragment
            {
                public int totalWeight;
                public int limitWeight;
                public int overWeight;
                public Dictionary<string, InventoryFragment> fragments;
                public Dictionary<int, int> troopWeights;
                public List<int> troopCarry;
                public int sellCount;
                public InventoryInspiration currInspiration;

                [Rva(0x52acc0)] public Fragment() { }
            }

            public partial class InventoryFragment
            {
                public string id;
                public string index;
                public bool used;
                public long ts;
                public int weight;
                public int value;
                public int price;

                [Rva(0x52acc0)] public InventoryFragment() { }
            }

            public partial class InventoryInspiration
            {
                public string instId;
                public string id;

                [Rva(0x52acc0)] public InventoryInspiration() { }
            }

            public partial class Disaster
            {
                public string curDisasterId;
                public int disperseStep;

                [Rva(0x52acc0)] public Disaster() { }
            }

            public partial class NodeUpgrade
            {
                public Dictionary<string, NodeUpgradeInfo> nodeTypeInfoMap;

                [Rva(0x52acc0)] public NodeUpgrade() { }
            }

            public partial class NodeUpgradeInfo
            {
                public string tempUpgrade;
                public List<string> upgradeList;

                [Rva(0x52acc0)] public NodeUpgradeInfo() { }
            }

            public partial class Copper
            {
                public Dictionary<string, InventoryCopper> bag;
                public int redrawCost;
                public bool redrawFreeze;
                public int redrawFreezeCnt;

                [Rva(0x52acc0)] public Copper() { }
            }

            public partial class InventoryCopper
            {
                public string id;
                public bool isDrawn;
                public int layer;
                public int countDown;
                public long ts;

                [Rva(0x52acc0)] public InventoryCopper() { }
            }

            public partial class Wrath
            {
                public string[] wraths;
                public int newWrath;

                [Rva(0x52acc0)] public Wrath() { }
            }

            public partial class Sky
            {
                public Dictionary<int, SkyZoneInfo> zones;

                [Rva(0x2263cb0)] public Sky() { throw new NoImpl(0x2263cb0); }
            }

            public partial class SkyZoneInfo
            {
                public string id;
                public int ap;
                public Dictionary<int, SkyZoneNodeInfo> nodes;
                public SkyZoneExPadInfo mapExPad;

                [Rva(0x2263c20)] public SkyZoneInfo() { throw new NoImpl(0x2263c20); }
            }

            public partial class SkyZoneExPadInfo
            {
                public int left;
                public int right;

                [Rva(0x52acc0)] public SkyZoneExPadInfo() { }
            }

            public enum SkyZoneNodeState
            {
                LOCK = 0,
                UNLOCK = 1,
                FINISH = 2,
                CLOSE = 3,
            }

            public partial class SkyZoneNodeInfo
            {
                public SkyZoneNodeState state;
                public int type;
                public int sceneSubType;
                public int[] battleProgress;
                public bool shopIsEmpty;
                public List<string> shopGoodIds;
                public bool shopRefreshShow;
                public int shopRefreshCnt;
                public int shopRefreshCost;

                [Rva(0x52acc0)] public SkyZoneNodeInfo() { }
            }

            public partial class GridMapData
            {
                public Dictionary<string, GridMapZoneData> zones;
                public int stepRemain;
                public bool needConfirmStepZero;

                [Rva(0x52acc0)] public GridMapData() { }
            }

            public partial class GridMapZoneData
            {
                public Dictionary<string, GridMapZoneNodeData> nodes;

                [Rva(0x52acc0)] public GridMapZoneData() { }
            }

            public partial class GridMapZoneNodeContentData
            {
                public GridMapNodeSavageData savage;
                public GridMapNodeShopData shop;

                [Rva(0x52acc0)] public GridMapZoneNodeContentData() { }
            }

            public enum GridMapZoneNodeStatus
            {
                NOT_REACHED = 0,
                RECURSIVE = 1,
                FINISHED = 2,
            }

            public partial class GridMapZoneNodeData
            {
                public GridMapZoneNodeContentData content;
                public GridMapZoneNodeStatus state;
                public bool show;

                [Rva(0x52acc0)] public GridMapZoneNodeData() { }
            }

            public partial class GridMapNodeSavageData
            {
                public string stageId;

                [Rva(0x52acc0)] public GridMapNodeSavageData() { }
            }

            public partial class GridMapNodeShopData
            {
                public string[] goods;

                [Rva(0x52acc0)] public GridMapNodeShopData() { }
            }

            public partial class ScrapInventoryInfo
            {
                public string instId;
                public string id;
                public int value;
                public int useCnt;
                public long ts;

                [Rva(0x52acc0)] public ScrapInventoryInfo() { }
            }

            public partial class GridZoneCurrMoveTypeInfo
            {
                public string instId;
                public bool isWalk;

                [Rva(0x52acc0)] public GridZoneCurrMoveTypeInfo() { }
            }

            public partial class GridZoneScrapInfo
            {
                public GridZoneCurrMoveTypeInfo activeVehicle;
                public Dictionary<string, ScrapInventoryInfo> inventory;
                public int limit;

                [Rva(0x224a5f0)] public GridZoneScrapInfo() { throw new NoImpl(0x224a5f0); }
            }

            public partial class Weather
            {
                public string currentMain;
                public string currentSub;
                public string eye;
                public Dictionary<string, int> effectArea;
                public int weatherStep;

                [Rva(0x52acc0)] public Weather() { }
            }
        }
    }

    public partial class OuterData
    {
        public BattlePass bp;
        public Buff buff;
        public Mission mission;
        public Collection collect;
        public Bank bank;
        public Record record;
        public MonthTeam monthTeam;
        public Challenge challenge;
        public PlayerRogueActivity activity;

        [Rva(0x224c380)] public OuterData() { throw new NoImpl(0x224c380); }

        public partial class Record
        {
            public long last;
            public Dictionary<string, int> stageCnt;
            public Dictionary<string, Dictionary<string, int>> bandCnt;
            public Dictionary<string, Dictionary<string, int>> bandGrade;
            public List<History> history;
            public List<string> legacy;

            [Rva(0x2261730)] public Record() { throw new NoImpl(0x2261730); }

            public partial class History
            {
                public string seed;
                public string bandId;
                public RoguelikeTopicMode mode;
                public int modeGrade;
                public string ending;
                public string failEnding;
                public int result;
                public long endTs;

                [Rva(0x52acc0)] public History() { }
            }
        }

        public partial class BattlePass
        {
            public int point;
            public Dictionary<string, int> reward;

            [Rva(0x52acc0)] public BattlePass() { }
        }

        public partial class Mission
        {
            public string updateId;
            public int refresh;
            public List<MissionSlot> list;

            [Rva(0x52acc0)] public Mission() { }

            public partial class MissionSlot
            {
                public RoguelikeGameMonthTaskClass type;
                public MissionItem mission;

                [Rva(0x52acc0)] public MissionSlot() { }
            }

            public partial class MissionItem
            {
                public RoguelikeGameMonthTaskClass type;
                public string id;
                public int state;
                public int target;
                public int value;

                [Rva(0x52acc0)] public MissionItem() { }
            }
        }

        public partial class TotemCollection
        {
            public Dictionary<string, Collection.ItemUnlockInfo> totem;
            public Dictionary<string, Collection.ItemUnlockInfo> affix;

            [Rva(0x2265870)] public TotemCollection() { throw new NoImpl(0x2265870); }
        }

        public partial class Collection
        {
            public Dictionary<string, ItemUnlockInfo> band;
            public Dictionary<string, ItemUnlockInfo> relic;
            public Dictionary<string, ItemUnlockInfo> capsule;
            public Dictionary<string, ItemUnlockInfo> activeTool;
            public Dictionary<RoguelikeTopicMode, ItemUnlockInfo> mode;
            public Dictionary<RoguelikeTopicMode, Dictionary<int, DifficultyUnlockInfo>> modeGrade;
            public Dictionary<string, ItemUnlockInfo> recruitSet;
            public Dictionary<string, int> bgm;
            public Dictionary<string, int> pic;
            public Dictionary<string, List<string>> chatV2;
            public Dictionary<string, ItemUnlockInfo> endbook;
            public Dictionary<string, ItemUnlockInfo> buff;
            public TotemCollection totem;
            public Dictionary<string, ItemUnlockInfo> chaos;
            public Dictionary<string, ItemUnlockInfo> fragment;
            public Dictionary<string, ItemUnlockInfo> disaster;
            public Dictionary<string, NodeUpgradeInfo> nodeUpgrade;
            public Dictionary<string, ItemUnlockInfo> copper;
            public Dictionary<string, ItemUnlockInfo> wrath;
            public Dictionary<string, ItemUnlockInfo> scrap;
            public WeatherCollection weather;

            [Rva(0x2247a30)] public Collection() { throw new NoImpl(0x2247a30); }

            public partial class ItemUnlockInfo
            {
                public RoguelikeArchiveItemUnlockStatus state;
                public List<int> progress;

                [Rva(0x224a900)] public ItemUnlockInfo() { throw new NoImpl(0x224a900); }
            }

            public partial class WeatherCollection
            {
                public Dictionary<string, ItemUnlockInfo> main;
                public Dictionary<string, ItemUnlockInfo> sub;

                [Rva(0x52acc0)] public WeatherCollection() { }
            }

            public partial class DifficultyUnlockInfo
            {
                public PlayerRoguelikeDifficultyStatus state;

                [Rva(0x52acc0)] public DifficultyUnlockInfo() { }
            }
        }

        public partial class Bank
        {
            public bool show;
            public int current;
            public int record;
            public int totalPut;
            public Dictionary<string, int> reward;

            [Rva(0x2246560)] public Bank() { throw new NoImpl(0x2246560); }
        }

        public partial class Buff
        {
            public int pointOwned;
            public int pointCost;
            public Dictionary<string, int> unlocked;

            [Rva(0x2246d40)] public Buff() { throw new NoImpl(0x2246d40); }
        }

        public partial class MonthTeam
        {
            public Dictionary<string, int> reward;
            public Dictionary<string, List<int>> mission;

            [Rva(0x224bb30)] public MonthTeam() { throw new NoImpl(0x224bb30); }
        }

        public partial class ChallengeCollection
        {
            public Dictionary<string, Collection.ItemUnlockInfo> exploreTool;

            [Rva(0x2246fc0)] public ChallengeCollection() { throw new NoImpl(0x2246fc0); }
        }

        public partial class Challenge
        {
            public Dictionary<string, int> reward;
            public Dictionary<string, PlayerRoguelikeChallengeStatus> grade;
            public ChallengeCollection collect;

            [Rva(0x22470e0)] public Challenge() { throw new NoImpl(0x22470e0); }
        }

        public partial class NodeUpgradeInfo
        {
            public List<string> unlockList;

            [Rva(0x52acc0)] public NodeUpgradeInfo() { }
        }

        public partial class PlayerRogueActivity
        {
            public ListDict<string, PlayerRoguelikeActivitySeedModeData> roguelikeActivitySeedModeDatas;

            [Rva(0x225d0f0)] public PlayerRogueActivity() { throw new NoImpl(0x225d0f0); }

            public partial class PlayerRoguelikeActivitySeedModeData
            {
                public PlayerRogueActivityUnlockInfo unlockState;
                public string seed;

                [Rva(0x52acc0)] public PlayerRoguelikeActivitySeedModeData() { }
            }

            public partial class PlayerRogueActivityUnlockInfo
            {
                public PlayerRogueActivityUnlockState state;
                public List<int> progress;

                [Rva(0x52acc0)] public PlayerRogueActivityUnlockInfo() { }

                public enum PlayerRogueActivityUnlockState
                {
                    LOCKED = 0,
                    UNLOCKED_UNPLAYED = 1,
                    UNLOCKED_PLAYED = 2,
                }
            }
        }
    }
}
