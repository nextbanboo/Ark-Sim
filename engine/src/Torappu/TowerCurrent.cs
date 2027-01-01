using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TowerCurrent
{
    public Status status;
    public TowerGodCard godCard;
    public List<TowerGameLayer> layer;
    public Dictionary<string, GameCard> cards;
    public List<TowerTrapInfo> trap;
    public HalftimeRecruit halftime;

    [Rva(0x2265930)] public TowerCurrent() { throw new NoImpl(0x2265930); }

    public enum TowerGameState
    {
        NONE = 0,
        INIT_GOD_CARD = 1,
        INIT_BUFF = 2,
        INIT_CARD = 3,
        STANDBY = 4,
        RECRUIT = 5,
        SUB_GOD_CARD_RECRUIT = 6,
        END = 7,
    }

    public enum TowerCardType
    {
        CHAR = 0,
        ASSIST = 1,
        NPC = 2,
    }

    public partial class Status
    {
        public TowerGameState state;
        public string towerId;
        public int coord;
        public TowerTactical tactical;
        public long start;
        public bool isHard;

        [Rva(0x2264680)] public Status() { throw new NoImpl(0x2264680); }
    }

    public partial class TowerGodCard
    {
        public string godCardId;
        public string subGodCardId;

        [Rva(0x52acc0)] public TowerGodCard() { }
    }

    public partial class TowerGameLayer
    {
        public string id;
        public int tryNum;
        public bool pass;

        [Rva(0x52acc0)] public TowerGameLayer() { }
    }

    public partial class GameCard : PlayerCharacter
    {
        public string relation;
        public TowerCardType type;

        [Rva(0x2249c60)] public GameCard() { throw new NoImpl(0x2249c60); }
    }

    public partial class TowerTrapInfo
    {
        public string id;
        public string alias;

        [Rva(0x52acc0)] public TowerTrapInfo() { }
    }

    public partial class HalftimeRecruit
    {
        public int remainCount;
        public List<HalftimeCandidateGroup> candidate;
        public bool canGiveUp;

        [Rva(0x52acc0)] public HalftimeRecruit() { }
    }

    public partial class HalftimeCandidateGroup
    {
        public string groupId;
        public TowerCardType type;
        public List<GameCard> cards;

        [Rva(0x52acc0)] public HalftimeCandidateGroup() { }
    }
}
