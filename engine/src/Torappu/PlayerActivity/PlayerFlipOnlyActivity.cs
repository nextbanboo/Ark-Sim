using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerFlipOnlyActivity
    {
        public int raffleCount;
        public int todayRaffleCount;
        public int remainingRaffleCount;
        public bool luckyToday;
        public Dictionary<int, ActFlipItemBundle> normalRewards;
        public int grandStatus;

        [Rva(0x52acc0)] public PlayerFlipOnlyActivity() { }

        public partial class ActFlipItemBundle
        {
            public string id;
            public string type;
            public int count;
            public long ts;
            public string prizeId;

            [Rva(0x52acc0)] public ActFlipItemBundle() { }
        }
    }
}
