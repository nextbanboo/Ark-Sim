using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct54SideActivity
    {
        public Dictionary<string, CardState> cardMap;
        public Dictionary<string, CardSpreadInfo> spreads;
        public int coin;
        public List<string> favorList;
        public bool outerOpen;
        public int rewardState;

        [Rva(0x224ee50)] public PlayerAct54SideActivity() { throw new NoImpl(0x224ee50); }

        public enum CardState
        {
            LOCK = 0,
            UNLOCK = 1,
            GAIN = 2,
        }

        public enum SpreadState
        {
            LOCK = 0,
            GAINABLE = 1,
            UNLOCK = 2,
            COMPLETE = 3,
        }

        public partial class CardInSpread
        {
            public string id;
            public bool isUpright;

            [Rva(0x52acc0)] public CardInSpread() { }
        }

        public partial class CardSpreadInfo
        {
            public SpreadState state;
            public List<CardInSpread> cards;

            [Rva(0x2246e60)] public CardSpreadInfo() { throw new NoImpl(0x2246e60); }
        }
    }
}
