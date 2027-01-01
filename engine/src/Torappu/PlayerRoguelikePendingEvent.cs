using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikePendingEvent
{
    public string index;
    public PlayerRoguelikePlayerEventType type;
    public Content content;

    [Rva(0x225d830)] public PlayerRoguelikePendingEvent() { throw new NoImpl(0x225d830); }

    public partial class BattleRewardContent
    {
        public List<RoguelikeReward> rewards;
        public RoguelikeStageEarn earn;
        public string show;
        public int state;
        public int isPerfect;

        [Rva(0x52acc0)] public BattleRewardContent() { }
    }

    public partial class BattleContent
    {
        public int state;
        public int chestCnt;
        public int goldTrapCnt;
        public List<PlayerRoguelikeV2.CurrentData.Char> tmpChar;
        public List<RoguelikeBuff> unKeepBuff;
        public List<int> diceRoll;
        public int sanity;
        public Dictionary<string, int> boxInfo;
        public bool isFailProtect;
        public int seed;
        public Dictionary<string, float> enemyHpInfo;
        public string battleSnapshot;
        public RoguelikeBattleFailDisplay battleFailDisplay;

        [Rva(0x52acc0)] public BattleContent() { }
    }

    public partial class InitRecruitContent
    {
        public int[] step;
        public string[] tickets;
        public ShowChar[] showChar;
        public string team;

        [Rva(0x52acc0)] public InitRecruitContent() { }

        public partial class ShowChar
        {
            public string charId;
            public string tmplId;
            public string uniEquipIdOfChar;
            public RoguelikeCharState type;

            [Rva(0x52acc0)] public ShowChar() { }
        }
    }

    public partial class InitRecruitSetContent
    {
        public int[] step;
        public string[] option;

        [Rva(0x52acc0)] public InitRecruitSetContent() { }
    }

    public partial class InitRelicContent
    {
        public int[] step;
        public Dictionary<string, RoguelikeItemBundle> items;

        [Rva(0x52acc0)] public InitRelicContent() { }
    }

    public partial class InitGift
    {
        public int[] step;
        public List<RoguelikeItemBundle> items;

        [Rva(0x52acc0)] public InitGift() { }
    }

    public partial class InitModeRelic
    {
        public int[] step;
        public List<string> items;

        [Rva(0x224a680)] public InitModeRelic() { throw new NoImpl(0x224a680); }
    }

    public partial class InitTeam
    {
        public int[] step;
        public List<Char> chars;
        public string team;

        [Rva(0x224a870)] public InitTeam() { throw new NoImpl(0x224a870); }

        public partial class Char
        {
            public string charId;
            public string tmplId;
            public string uniEquipIdOfChar;
            public RoguelikeCharState type;

            [Rva(0x52acc0)] public Char() { }
        }
    }

    public partial class InitSupport
    {
        public int[] step;
        public SceneContent scene;

        [Rva(0x224a7f0)] public InitSupport() { throw new NoImpl(0x224a7f0); }
    }

    public partial class InitSupportMulti
    {
        public int[] step;
        public SceneMultiChoiceContent scene;

        [Rva(0x224a710)] public InitSupportMulti() { throw new NoImpl(0x224a710); }
    }

    public partial class InitExploreTool
    {
        public int[] step;
        public Dictionary<string, RoguelikeItemBundle> items;

        [Rva(0x52acc0)] public InitExploreTool() { }
    }

    public enum PlayerRoguelikeChoiceRewardType
    {
        NONE = 0,
        ITEM = 1,
        MISSION = 2,
    }

    public partial class ChoiceAddition
    {
        public List<Reward> rewards;
        public List<Cost> costs;

        [Rva(0x2247700)] public ChoiceAddition() { throw new NoImpl(0x2247700); }

        public partial class Reward
        {
            public string id;
            public PlayerRoguelikeChoiceRewardType type;

            [Rva(0x52acc0)] public Reward() { }
        }

        public partial class Cost
        {
            public string id;
            public string instId;
            public RoguelikeGameItemType type;

            [Rva(0x52acc0)] public Cost() { }
        }
    }

    public partial class SceneContent
    {
        public string id;
        public Dictionary<string, bool> choices;
        public Dictionary<string, ChoiceAddition> choiceAdditional;

        [Rva(0x2263320)] public SceneContent() { throw new NoImpl(0x2263320); }
    }

    public partial class SceneMultiChoiceContent
    {
        public string id;
        public Dictionary<string, bool> choices;
        public int chance;

        [Rva(0x22633f0)] public SceneMultiChoiceContent() { throw new NoImpl(0x22633f0); }
    }

    public partial class Recruit
    {
        public string ticket;

        [Rva(0x52acc0)] public Recruit() { }
    }

    public partial class Dice
    {
        public Result result;
        public int rerollCount;

        [Rva(0x52acc0)] public Dice() { }

        public partial class Result
        {
            public string diceEventId;
            public int diceRoll;
            public MutationResult mutation;
            public string[] virtue;

            [Rva(0x52acc0)] public Result() { }
        }

        public partial class MutationResult
        {
            public string id;
            public string[] chars;

            [Rva(0x52acc0)] public MutationResult() { }
        }
    }

    public partial class ShopContent
    {
        public Bank bank;
        public string id;
        public List<Goods> goods;
        public bool canBattle;
        public bool hasBoss;
        public bool showRefresh;
        public int refreshCnt;
        public int refreshCost;
        public List<Goods> recycleGoods;
        public int recycleCount;
        public int buyLimit;
        public bool hasBuyLimit;

        [Rva(0x22636e0)] public ShopContent() { throw new NoImpl(0x22636e0); }

        public partial class Bank
        {
            public int cost;
            public bool open;
            public bool canPut;
            public bool canWithdraw;
            public int withdraw;
            public int withdrawLimit;

            [Rva(0x52acc0)] public Bank() { }
        }

        public partial class Goods
        {
            public string index;
            public string itemId;
            public int count;
            public string priceId;
            public int priceCount;
            public int origCost;
            public bool displayPriceChg;
            public int ban;

            [Rva(0x52acc0)] public Goods() { }
        }
    }

    public partial class SacrificeContent
    {
        public RoguelikeSacrificeType type;
        public string priceId;
        public int cost;
        public string _choiceId;

        [Rva(0x52acc0)] public SacrificeContent() { }
    }

    public partial class ExpeditionContent
    {
        public RoguelikeExpeditionType type;
        public string priceId;
        public int cost;
        public string _choiceId;

        [Rva(0x52acc0)] public ExpeditionContent() { }
    }

    public partial class EndingResult
    {
        public EndingBrief brief;
        public EndingRecord record;

        [Rva(0x52acc0)] public EndingResult() { }
    }

    public partial class EndingBrief
    {
        public int level;
        public int success;
        public string ending;
        public string failEnding;
        public string theme;
        public RoguelikeTopicMode mode;
        public string predefined;
        public string band;
        public long startTs;
        public long endTs;
        public string endZoneId;
        public int modeGrade;
        public string seed;
        public string activity;

        [Rva(0x52acc0)] public EndingBrief() { }
    }

    public partial class EndingRecord
    {
        public int cntZone;
        public List<string> relicList;
        public List<string> capsuleList;
        public List<string> activeToolList;
        public List<string> charBuff;
        public List<string> squadBuff;
        public List<string> totemList;
        public List<string> exploreToolList;
        public List<string> fragmentList;
        public Dictionary<string, int> copperCounter;
        public Dictionary<string, int> scrapCounter;
        public List<string> legacyList;

        [Rva(0x52acc0)] public EndingRecord() { }
    }

    public partial class AlchemyContent
    {
        public bool canAlchemy;

        [Rva(0x52acc0)] public AlchemyContent() { }
    }

    public partial class UseStashedTicketContent
    {
        public int count;
        public int recruitCostAdd;

        [Rva(0x52acc0)] public UseStashedTicketContent() { }
    }

    public partial class GildCopperContent
    {
        public string type;
        public int cost;
        public string priceId;

        [Rva(0x52acc0)] public GildCopperContent() { }
    }

    public partial class AlchemyRewardContent
    {
        public List<RoguelikeItemBundle> items;
        public bool isSSR;
        public bool isFail;

        [Rva(0x52acc0)] public AlchemyRewardContent() { }
    }

    public partial class SwapCopper
    {
        public string newCopper;

        [Rva(0x52acc0)] public SwapCopper() { }
    }

    public partial class DrawCopper
    {
        public List<string> copper;
        public string divineEventId;
        public Dictionary<string, int> hitReason;
        public List<CopperExchangeInfo> exchangeInfo;

        [Rva(0x2249510)] public DrawCopper() { throw new NoImpl(0x2249510); }
    }

    public partial class CopperExchangeInfo
    {
        public string cost;
        public string gain;

        [Rva(0x52acc0)] public CopperExchangeInfo() { }
    }

    public partial class Content
    {
        public SceneContent scene;
        public InitRecruitContent initRecruit;
        public BattleContent battle;
        public InitRelicContent initRelic;
        public InitGift initGift;
        public InitRecruitSetContent initRecruitSet;
        public InitModeRelic initModeRelic;
        public InitTeam initTeam;
        public InitSupport initSupport;
        public InitSupportMulti initSupportMulti;
        public InitExploreTool initExploreTool;
        public BattleRewardContent battleReward;
        public Recruit recruit;
        public Dice dice;
        public ShopContent shop;
        public EndingResult result;
        public ShopContent battleShop;
        public SacrificeContent sacrifice;
        public ExpeditionContent expedition;
        public string detailStr;
        public bool popReport;
        public AlchemyContent alchemy;
        public AlchemyRewardContent alchemyReward;
        public SwapCopper changeCopper;
        public DrawCopper drawCopper;
        public UseStashedTicketContent useStashedTicket;
        public GildCopperContent gildCopper;
        public bool done;

        [Rva(0x52acc0)] public Content() { }
    }
}
