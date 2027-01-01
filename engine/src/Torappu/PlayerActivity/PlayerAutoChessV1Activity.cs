using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAutoChessV1Activity
    {
        public Dictionary<string, AutoChessCharCard> chessPool;
        public DailyMission dailyMission;
        public long protectTs;
        public Milestone milestone;
        public AutoChessGame game;
        public Dictionary<string, AutoChessBandUnlockInfo> band;
        public Dictionary<string, ModeRecord> mode;

        [Rva(0x2250f70)] public PlayerAutoChessV1Activity() { throw new NoImpl(0x2250f70); }

        public partial class ModeRecord
        {
            public bool unlock;
            public int completeCnt;

            [Rva(0x52acc0)] public ModeRecord() { }
        }

        public partial class Milestone
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public Milestone() { }
        }

        public enum AutoChessCharType
        {
            OWN = 0,
            BACK_UP = 1,
            ASSIST_BY_FRIEND = 2,
            DIY = 3,
        }

        public partial class AutoChessCharCard
        {
            public string chessId;
            public AutoChessCharType type;
            public string diyChar;
            public int potentialRank;
            public string cultivateEffect;
            public int skillIndex;
            public string currentEquip;
            public string skin;
            public AutoChessAssistInfo assistInfo;
            public string diyOrigChessId;

            [Rva(0x52acc0)] public AutoChessCharCard() { }
        }

        public partial class AutoChessAssistInfo
        {
            public string uid;
            public string nickName;
            public string nickNumber;
            public string alias;

            [Rva(0x52acc0)] public AutoChessAssistInfo() { }
        }

        public partial class AutoChessBandUnlockInfo
        {
            public int state;
            public AutoChessBandUnlockProgress progress;

            [Rva(0x52acc0)] public AutoChessBandUnlockInfo() { }
        }

        public partial class AutoChessBandUnlockProgress
        {
            public int value;
            public int target;

            [Rva(0x52acc0)] public AutoChessBandUnlockProgress() { }
        }

        public partial class DailyMission
        {
            public int process;
            public int state;

            [Rva(0x52acc0)] public DailyMission() { }
        }

        public enum AutoChessGameState
        {
            SELECT_TEAM = 0,
            SHOP = 1,
            BATTLE = 2,
            CHOOSE_BRAND = 3,
            TO_SETTLE = 4,
        }

        public partial class AutoChessGame
        {
            public string startTs;
            public int seed;
            public string mode;
            public AutoChessGameState state;
            public string bandId;
            public Effect[] talent;
            public string[] talentChoices;
            public string currForce;
            public Dictionary<string, AutoChessForce> allForces;
            public int rewardEnemyRound;
            public Health health;
            public int turn;
            public string roundId;
            public string stageId;
            public Store store;
            public Table table;
            public Buff buff;

            [Rva(0x2246440)] public AutoChessGame() { throw new NoImpl(0x2246440); }

            public partial class Effect
            {
                public int instId;
                public string effectId;
                public long ts;
                public int startRound;

                [Rva(0x52acc0)] public Effect() { }
            }

            public partial class Health
            {
                public int hp;
                public int shield;

                [Rva(0x52acc0)] public Health() { }
            }

            public partial class Store
            {
                public int lv;
                public int coin;
                public bool isForzen;
                public int upgradePrice;
                public int refreshPrice;
                public Dictionary<int, AutoChessCharGoods> charGoods;
                public Dictionary<int, AutoChessTrapGoods> trapGoods;

                [Rva(0x52acc0)] public Store() { }
            }

            public partial class Table
            {
                public AutoChessChar[] chars;
                public AutoChessTrap[] trap;
                public RecruitCard recruitCard;
                public Dictionary<int, Spell> spellUsing;
                public AutoChessGameInfo gameInfo;

                [Rva(0x52acc0)] public Table() { }

                public partial class RecruitCard
                {
                    public int instId;
                    public AutoChessCharGoods[] effect;

                    [Rva(0x52acc0)] public RecruitCard() { }
                }

                public partial class Spell
                {
                    public int instId;
                    public string chessId;
                    public int startRound;
                    public bool activated;

                    [Rva(0x52acc0)] public Spell() { }
                }
            }

            public partial class AutoChessGameInfo
            {
                public Dictionary<int, BattleChessInstServer> chessInstMap;

                [Rva(0x22463b0)] public AutoChessGameInfo() { throw new NoImpl(0x22463b0); }

                public partial class BattleChessInstServer
                {
                    public int instId;
                    public bool isToken;
                    public SharedConsts.Direction dir;
                    public int buildSeq;

                    [Rva(0x52acc0)] public BattleChessInstServer() { }
                }
            }

            public partial class AutoChessCharGoods
            {
                public string id;
                public int price;

                [Rva(0x52acc0)] public AutoChessCharGoods() { }
            }

            public partial class AutoChessTrapGoods
            {
                public string id;
                public int price;

                [Rva(0x52acc0)] public AutoChessTrapGoods() { }
            }

            public partial class AutoChessInst
            {
                public int instId;
                public string chessId;
                public string overrideChessId;

                [Rva(0x52acc0)] public AutoChessInst() { }
            }

            public partial class AutoChessTrap : AutoChessInst
            {
                [Rva(0x52acc0)] public AutoChessTrap() { }
            }

            public partial class AutoChessChar : AutoChessInst
            {
                public Dictionary<int, AutoChessTrap> equip;
                public int damage;

                [Rva(0x52acc0)] public AutoChessChar() { }
            }

            public partial class AutoChessForce
            {
                public string forceId;
                public int hp;
                public List<string> extraForce;
                public List<Effect> effect;

                [Rva(0x52acc0)] public AutoChessForce() { }
            }

            public partial class Buff
            {
                public Dictionary<string, GainCoinCounter> gainCoinCounter;
                public Dictionary<string, EnemyCounter> killEnemyCounter;
                public Dictionary<string, int> chessPurchase;
                public SpecialRefresh specialRefresh;
                public Dictionary<string, List<BattleLayerEffect>> battleLayers;
                public Dictionary<int, int> equipCoinJar;
                public int slotAdd;
                public Dictionary<int, EffectShowItem> effectShow;

                [Rva(0x52acc0)] public Buff() { }

                public partial class SpecialRefresh
                {
                    public int cnt;

                    [Rva(0x52acc0)] public SpecialRefresh() { }
                }

                public partial class EnemyCounter
                {
                    public int baseNum;
                    public int process;

                    [Rva(0x52acc0)] public EnemyCounter() { }
                }

                public partial class GainCoinCounter
                {
                    public int baseNum;
                    public int reduce;
                    public int process;

                    [Rva(0x52acc0)] public GainCoinCounter() { }
                }

                public partial class EffectShowItem
                {
                    public int leftCnt;

                    [Rva(0x52acc0)] public EffectShowItem() { }
                }

                public partial class BattleLayerEffect
                {
                    public int effectInst;
                    public int count;

                    [Rva(0x52acc0)] public BattleLayerEffect() { }
                }
            }
        }
    }
}
