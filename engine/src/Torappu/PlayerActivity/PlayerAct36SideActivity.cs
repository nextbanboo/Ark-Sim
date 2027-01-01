using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct36SideActivity
    {
        public FoodHandbookInfo foodHandbookInfo;
        public int coin;
        public List<string> favorList;

        [Rva(0x224e4c0)] public PlayerAct36SideActivity() { throw new NoImpl(0x224e4c0); }

        public enum RewardState
        {
            UNFINISH = 0,
            FINISHED = 1,
            CLAIMED = 2,
        }

        public partial class FoodHandbookInfo
        {
            public Dictionary<string, bool> enemySlot;
            public Dictionary<string, bool> food;
            public RewardState rewardState;

            [Rva(0x2249ba0)] public FoodHandbookInfo() { throw new NoImpl(0x2249ba0); }
        }
    }
}
