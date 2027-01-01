using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV2
{
    public Status status;
    public BaseInfo baseInfo;
    public Dungeon main;
    public Dungeon rift;
    public QuestGroup quest;
    public Expedition expedition;
    public Troop troop;
    public Cook cook;
    public Build build;
    public Bag bag;
    public Bank bank;
    public Shop shop;
    public RiftInfo riftInfo;
    public Supply supply;
    public Tech tech;
    public Month month;
    public Archive record;
    public Collect archive;
    public Buff buff;
    public Racing racing;
    public Challenge challenge;

    [Rva(0x225e160)] public PlayerSandboxV2() { throw new NoImpl(0x225e160); }

    public enum GameState
    {
        INACTIVE = 0,
        ACTIVE = 1,
        SETTLE_DATE = 2,
        READING_ARCHIVE = 3,
    }

    public enum NodeState
    {
        LOCKED = 0,
        UNLOCKED = 1,
        COMPLETED = 2,
    }

    public enum StageState
    {
        UNEXPLORED = 0,
        EXPLORED = 1,
        COMPLETED = 2,
    }

    public partial class Status
    {
        public GameState state;
        public long ts;
        public bool isRift;
        public bool isGuide;
        public bool isChallenge;
        public int mode;

        [Rva(0x52acc0)] public Status() { }
    }

    public partial class BaseInfo
    {
        public int baseLv;
        public bool portableUnlock;
        public bool outpostUnlock;
        public Dictionary<string, int> trapLimit;
        public List<List<int>> upgradeProgress;
        public int repairDiscount;
        public List<string> bossKill;

        [Rva(0x22465f0)] public BaseInfo() { throw new NoImpl(0x22465f0); }
    }

    public partial class Dungeon
    {
        public Game game;
        public Map map;
        public Stage stage;
        public Enemy enemy;
        public NpcGroup npc;
        public EventGroup events;
        public Report report;

        [Rva(0x22495e0)] public Dungeon() { throw new NoImpl(0x22495e0); }

        public partial class Game
        {
            public string mapId;
            public int day;
            public int maxDay;
            public int ap;
            public int maxAp;

            [Rva(0x52acc0)] public Game() { }
        }

        public partial class Zone
        {
            public bool unlocked;
            public SandboxV2WeatherType weather;

            [Rva(0x52acc0)] public Zone() { }
        }

        public partial class NodeRelate
        {
            public List<float> pos;
            public List<string> adj;
            public int depth;

            [Rva(0x52acc0)] public NodeRelate() { }
        }

        public partial class Node
        {
            public string zone;
            public SandboxV2NodeType type;
            public NodeState state;
            public NodeRelate relate;
            public string stageId;
            public int weatherLv;

            [Rva(0x52acc0)] public Node() { }
        }

        public partial class Season
        {
            public SandboxV2SeasonType type;
            public int remain;
            public int total;

            [Rva(0x52acc0)] public Season() { }
        }

        public partial class Map
        {
            public Season season;
            public Dictionary<string, Zone> zone;
            public Dictionary<string, Node> node;

            [Rva(0x52acc0)] public Map() { }
        }

        public partial class Stage
        {
            public Dictionary<string, NodeStage> node;

            [Rva(0x22644c0)] public Stage() { throw new NoImpl(0x22644c0); }
        }

        public partial class Report
        {
            public ReportSettle settle;
            public ReportDaily daily;

            [Rva(0x52acc0)] public Report() { }
        }

        public partial class ReportDetail
        {
            public int dayScore;
            public bool hasRift;
            public int riftScore;
            public int apScore;
            public int exploreScore;
            public Dictionary<int, int[]> enemyRushInfo;
            public Dictionary<string, int> homeInfo;
            public ReportMake make;

            [Rva(0x52acc0)] public ReportDetail() { }
        }

        public partial class ReportMake
        {
            public int tacticalScore;
            public int foodScore;

            [Rva(0x52acc0)] public ReportMake() { }
        }

        public partial class ReportDaily
        {
            public bool isLoad;
            public int fromDay;
            public bool seasonChange;
            public ReportMission mission;
            public List<ReportGainItem> baseProduct;

            [Rva(0x52acc0)] public ReportDaily() { }
        }

        public partial class ReportMission
        {
            public List<List<int>> squad;
            public List<ReportGainItem> reward;

            [Rva(0x52acc0)] public ReportMission() { }
        }

        public partial class ReportGainItem
        {
            public string itemId;
            public int count;

            [Rva(0x52acc0)] public ReportGainItem() { }
        }

        public partial class ReportSettle
        {
            public int scoreTotal;
            public string scoreRatio;
            public int techToken;
            public int techCent;
            public int shopCoin;
            public bool shopCoinMax;
            public ReportDetail detail;

            [Rva(0x52acc0)] public ReportSettle() { }
        }

        public partial class EntityStatus
        {
            public string key;
            public List<int> pos;
            public bool isDead;
            public int hpRatio;

            [Rva(0x52acc0)] public EntityStatus() { }
        }

        public partial class BaseInfo : EntityStatus
        {
            [Rva(0x52acc0)] public BaseInfo() { }
        }

        public partial class Portable : EntityStatus
        {
            [Rva(0x52acc0)] public Portable() { }
        }

        public partial class Nest : EntityStatus
        {
            [Rva(0x52acc0)] public Nest() { }
        }

        public partial class Cave : EntityStatus
        {
            public int extraParam;

            [Rva(0x52acc0)] public Cave() { }
        }

        public partial class Gate : EntityStatus
        {
            [Rva(0x52acc0)] public Gate() { }
        }

        public partial class Mine : EntityStatus
        {
            [Rva(0x52acc0)] public Mine() { }
        }

        public partial class Selection : EntityStatus
        {
            public List<int> count;

            [Rva(0x52acc0)] public Selection() { }
        }

        public partial class Collect : EntityStatus
        {
            public List<int> count;
            public int extraParam;

            [Rva(0x52acc0)] public Collect() { }
        }

        public partial class Hunt
        {
            public string key;
            public List<int> count;

            [Rva(0x52acc0)] public Hunt() { }
        }

        public partial class Trap : EntityStatus
        {
            [Rva(0x52acc0)] public Trap() { }
        }

        public partial class Building
        {
            public string key;
            public List<int> pos;
            public int hpRatio;
            public int dir;

            [Rva(0x52acc0)] public Building() { }
        }

        public partial class CatchAnimal
        {
            public int room;
            public List<CatchAnimalInfo> enemy;

            [Rva(0x52acc0)] public CatchAnimal() { }

            public partial class CatchAnimalInfo
            {
                public string id;
                public int count;

                [Rva(0x52acc0)] public CatchAnimalInfo() { }
            }
        }

        public partial class NodeStage
        {
            public string id;
            public StageState state;
            public string view;
            public List<BaseInfo> baseInfo;
            public List<Portable> port;
            public List<Nest> nest;
            public List<Cave> cave;
            public List<Gate> gate;
            public List<Mine> mine;
            public List<Selection> insect;
            public List<Collect> collect;
            public List<Hunt> hunt;
            public List<Trap> trap;
            public List<Building> building;
            public List<List<int>> action;
            public List<List<int>> actionKill;
            public List<CatchAnimal> animal;

            [Rva(0x224bd10)] public NodeStage() { throw new NoImpl(0x224bd10); }
        }

        public enum FloatSourceType
        {
            NONE = 0,
            SRC_QUEST = 1,
            SRC_MARKET = 2,
            SRC_RIFT_MAIN = 3,
        }

        public partial class FloatSource
        {
            public FloatSourceType type;
            public string id;

            [Rva(0x52acc0)] public FloatSource() { }
        }

        public partial class EnemyRushBossStatus
        {
            public int hpRatio;
            public int modeIndex;

            [Rva(0x52acc0)] public EnemyRushBossStatus() { }
        }

        public partial class EnemyRush
        {
            public SandboxV2EnemyRushType enemyRushType;
            public string groupKey;
            public int state;
            public int day;
            public List<string> path;
            public List<List<int>> enemy;
            public Dictionary<string, EnemyRushBossStatus> boss;
            public SandboxV2QuestLineBadgeType badge;
            public FloatSource src;

            [Rva(0x22499d0)] public EnemyRush() { throw new NoImpl(0x22499d0); }
        }

        public partial class RareAnimal
        {
            public SandboxV2RareAnimalType rareAnimalType;
            public string enemyId;
            public string enemyGroupKey;
            public int day;
            public List<string> path;
            public SandboxV2QuestLineBadgeType badge;
            public FloatSource src;
            public RareAnimalExtraInfo extra;

            [Rva(0x2261460)] public RareAnimal() { throw new NoImpl(0x2261460); }
        }

        public partial class RareAnimalExtraInfo
        {
            public int hpRatio;
            public bool found;

            [Rva(0x52acc0)] public RareAnimalExtraInfo() { }
        }

        public partial class Enemy
        {
            public Dictionary<string, EnemyRush> enemyRush;
            public Dictionary<string, RareAnimal> rareAnimal;

            [Rva(0x2249a50)] public Enemy() { throw new NoImpl(0x2249a50); }
        }

        public partial class NpcGroup
        {
            public Dictionary<string, List<Npc>> node;
            public Dictionary<string, int> favor;

            [Rva(0x224c140)] public NpcGroup() { throw new NoImpl(0x224c140); }

            public partial class Npc
            {
                public string id;
                public int instId;
                public bool isBlackMarketNpc;
                public bool enable;
                public Dictionary<int, NpcMeta> dialog;
                public SandboxV2QuestLineBadgeType badge;
                public FloatSource src;

                [Rva(0x224c1d0)] public Npc() { throw new NoImpl(0x224c1d0); }

                public partial class NpcMeta
                {
                    public List<GachaItemPair> gacha;

                    [Rva(0x52acc0)] public NpcMeta() { }

                    public partial class GachaItemPair
                    {
                        public string id;
                        public int count;

                        [Rva(0x52acc0)] public GachaItemPair() { }
                    }
                }
            }
        }

        public partial class Effect
        {
            public int instId;
            public string id;
            public int day;

            [Rva(0x52acc0)] public Effect() { }
        }

        public partial class EventGroup
        {
            public Dictionary<string, List<Event>> node;
            public List<Effect> effect;

            [Rva(0x52acc0)] public EventGroup() { }

            public partial class Event
            {
                public string id;
                public int instId;
                public string scene;
                public int state;
                public SandboxV2QuestLineBadgeType badge;
                public FloatSource src;

                [Rva(0x2249b20)] public Event() { throw new NoImpl(0x2249b20); }
            }
        }
    }

    public partial class Troop
    {
        public Dictionary<int, CharFood> food;
        public List<Squad> squad;
        public List<int> usedChar;

        [Rva(0x52acc0)] public Troop() { }

        public partial class CharFood
        {
            public string id;
            public List<string> sub;
            public int day;

            [Rva(0x52acc0)] public CharFood() { }
        }

        public partial class Squad
        {
            public List<PlayerSquadItem> slots;
            public List<string> tools;

            [Rva(0x52acc0)] public Squad() { }
        }
    }

    public partial class Cook
    {
        public int drink;
        public int extraDrink;
        public Dictionary<string, int> book;
        public Dictionary<string, Food> food;

        [Rva(0x52acc0)] public Cook() { }

        public partial class Food
        {
            public string id;
            public List<string> sub;
            public int count;

            [Rva(0x52acc0)] public Food() { }
        }
    }

    public partial class Build
    {
        public Dictionary<string, int> book;
        public Dictionary<string, int> building;
        public Dictionary<string, int> tactical;
        public Dictionary<string, int> animal;

        [Rva(0x52acc0)] public Build() { }
    }

    public partial class Bag
    {
        public Dictionary<string, int> material;
        public string[] craft;

        [Rva(0x52acc0)] public Bag() { }
    }

    public partial class Bank
    {
        public List<string> book;
        public Dictionary<string, int> coin;

        [Rva(0x52acc0)] public Bank() { }
    }

    public partial class Tech
    {
        public int token;
        public int cent;
        public string[] unlock;

        [Rva(0x52acc0)] public Tech() { }
    }

    public partial class QuestGroup
    {
        public List<Quest> quests;
        public List<string> complete;

        [Rva(0x52acc0)] public QuestGroup() { }

        public partial class Quest
        {
            public string id;
            public bool completed;
            public List<List<string>> progress;

            [Rva(0x52acc0)] public Quest() { }
        }
    }

    public partial class Shop
    {
        public bool unlock;
        public int day;
        public List<ShopSlotData> slots;

        [Rva(0x2263a40)] public Shop() { throw new NoImpl(0x2263a40); }

        public partial class ShopSlotData
        {
            public string goodId;
            public int count;
            public int price;

            [Rva(0x2263a30)] public ShopSlotData() { throw new NoImpl(0x2263a30); }
        }
    }

    public partial class Month
    {
        public List<string> rushPass;

        [Rva(0x224bc00)] public Month() { throw new NoImpl(0x224bc00); }
    }

    public partial class RiftInfo
    {
        public bool isUnlocked;
        public int randomRemain;
        public Dictionary<string, int> reservedRifts;
        public Dictionary<string, int> completedDifficultyLevel;
        public int teamLv;
        public List<string> fixFinish;
        public Reservation reservation;
        public GameInfo gameInfo;
        public SettleInfo settleInfo;

        [Rva(0x2262270)] public RiftInfo() { throw new NoImpl(0x2262270); }

        public partial class RewardItem
        {
            public string id;
            public int count;

            [Rva(0x52acc0)] public RewardItem() { }
        }

        public partial class Reservation
        {
            public int instId;
            public string rift;
            public string mainTarget;
            public string subTarget;
            public string climate;
            public string terrain;
            public string map;
            public string enemy;
            public string effect;
            public string difficulty;
            public string team;

            [Rva(0x52acc0)] public Reservation() { }
        }

        public enum RiftGameStatus
        {
            ACTIVE = 0,
            SETTLE = 1,
            INVALID = 99,
        }

        public partial class GameInfo
        {
            public RiftGameStatus status;
            public List<int> mainProgress;
            public List<int> subProgress;
            public bool mainFail;
            public RiftFloat pin;

            [Rva(0x52acc0)] public GameInfo() { }

            public partial class RiftFloat
            {
                public string nodeId;
                public SandboxV2QuestLineBadgeType badge;
                public Dungeon.FloatSource src;

                [Rva(0x22621f0)] public RiftFloat() { throw new NoImpl(0x22621f0); }
            }
        }

        public partial class SettleReward
        {
            public List<RewardItem> main;
            public List<RewardItem> sub;

            [Rva(0x52acc0)] public SettleReward() { }
        }

        public partial class SettleInfo
        {
            public SettleReward reward;
            public int portHp;

            [Rva(0x52acc0)] public SettleInfo() { }
        }
    }

    public partial class Supply
    {
        public bool unlock;
        public bool enable;
        public int slotCnt;
        public List<int> charInstList;

        [Rva(0x2265510)] public Supply() { throw new NoImpl(0x2265510); }
    }

    public partial class Expedition
    {
        public List<Squad> squad;

        [Rva(0x52acc0)] public Expedition() { }

        public partial class Squad
        {
            public string id;
            public int day;
            public List<int> charInstList;

            [Rva(0x52acc0)] public Squad() { }
        }
    }

    public partial class Save
    {
        public int day;
        public int maxAp;
        public Dungeon.Season season;
        public long ts;

        [Rva(0x52acc0)] public Save() { }
    }

    public partial class Archive
    {
        public List<Save> save;
        public long nextLoadTs;
        public long loadTs;
        public Save daily;

        [Rva(0x52acc0)] public Archive() { }
    }

    public partial class Collect
    {
        public Pending pending;
        public Complete complete;

        [Rva(0x52acc0)] public Collect() { }

        public partial class Pending
        {
            public Dictionary<string, List<int>> achievement;

            [Rva(0x52acc0)] public Pending() { }
        }

        public partial class Complete
        {
            public List<string> achievement;
            public List<string> quest;
            public List<string> music;

            [Rva(0x52acc0)] public Complete() { }
        }
    }

    public partial class Buff
    {
        public Runes rune;

        [Rva(0x52acc0)] public Buff() { }

        public partial class Runes
        {
            public List<string> global;
            public Dictionary<string, List<string>> node;
            public Dictionary<string, List<string>> characters;

            [Rva(0x52acc0)] public Runes() { }
        }
    }

    public partial class Racing
    {
        public bool unlock;
        public RacerBag bag;
        public TempRacerBag bagTmp;
        public int token;

        [Rva(0x22612e0)] public Racing() { throw new NoImpl(0x22612e0); }

        public partial struct RacerName
        {
            public string prefix;
            public string suffix;

        }

        public partial struct RacerTalent
        {
            public string born;
            public string learned;

        }

        public partial class RacerBaseInfo
        {
            public string racerId;
            public int inst;
            public int level;
            public List<int> attribute;
            public RacerTalent talent;

            [Rva(0x52acc0)] public RacerBaseInfo() { }
        }

        public partial class TempRacerInfo : RacerBaseInfo
        {
            [Rva(0x52acc0)] public TempRacerInfo() { }
        }

        public partial class RacerInfo : RacerBaseInfo
        {
            public RacerName name;
            public bool mark;
            public List<string> medal;

            [Rva(0x52acc0)] public RacerInfo() { }
        }

        public partial class RacerBagBase
        {
            public int capacity;

            [Rva(0x52acc0)] public RacerBagBase() { }
        }

        public partial class TempRacerBag : RacerBagBase
        {
            public Dictionary<string, TempRacerInfo> racer;

            [Rva(0x2265720)] public TempRacerBag() { throw new NoImpl(0x2265720); }
        }

        public partial class RacerBag : RacerBagBase
        {
            public Dictionary<string, RacerInfo> racer;

            [Rva(0x2261250)] public RacerBag() { throw new NoImpl(0x2261250); }
        }
    }

    public partial class Challenge
    {
        public Dictionary<string, List<int>> unlock;
        public ChallengeStatus status;
        public Current cur;
        public History best;
        public History last;
        public Dictionary<string, int> reward;
        public bool challengeModeActivated;
        public bool hasEnteredOnce;

        [Rva(0x2247260)] public Challenge() { throw new NoImpl(0x2247260); }

        public enum ChallengeStatus
        {
            NOT_IN_CHALLENGE = 0,
            IN_CHALLENGE = 1,
            CHALLENGE_SETTLE = 2,
            UNDEFINED = 99,
        }

        public partial class Current
        {
            public int startDay;
            public int startLoadTimes;
            public int hardRatio;
            public int enemyKill;

            [Rva(0x52acc0)] public Current() { }
        }

        public partial class History
        {
            public int startDay;
            public int startLoadTimes;
            public long ts;
            public int day;

            [Rva(0x52acc0)] public History() { }
        }
    }
}
