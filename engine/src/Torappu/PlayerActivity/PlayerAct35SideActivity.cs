using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct35SideActivity
    {
        public PlayerAct35SideCarving carving;
        public Dictionary<string, int> unlock;
        public Dictionary<string, int> record;
        public MilestoneState milestone;
        public int coin;
        public int campaignCnt;
        public List<string> favorList;

        [Rva(0x224e2b0)] public PlayerAct35SideActivity() { throw new NoImpl(0x224e2b0); }

        public enum GameState
        {
            NONE = 0,
            BUY = 1,
            PROCESS = 2,
            NEXT = 3,
            SETTLE = 4,
            INFO = 5,
        }

        public partial class PlayerAct35SideCarving
        {
            public string id;
            public int round;
            public int score;
            public GameState state;
            public int roundCoinAdd;
            public Dictionary<string, int> material;
            public Dictionary<string, int> card;
            public int slotCnt;
            public PlayerAct35SideCarvingShop shop;
            public CarvingTask mission;

            [Rva(0x224e400)] public PlayerAct35SideCarving() { throw new NoImpl(0x224e400); }
        }

        public partial class PlayerAct35SideCarvingShop
        {
            public int coin;
            public List<ShopGood> good;
            public int freeCardCnt;
            public int refreshPrice;
            public int slotPrice;

            [Rva(0x224e370)] public PlayerAct35SideCarvingShop() { throw new NoImpl(0x224e370); }
        }

        public partial class ShopGood
        {
            public string id;
            public int price;

            [Rva(0x52acc0)] public ShopGood() { }
        }

        public partial class CarvingTask
        {
            public string id;
            public List<int> progress;

            [Rva(0x2246f30)] public CarvingTask() { throw new NoImpl(0x2246f30); }
        }

        public partial class MilestoneState
        {
            public int point;
            public List<string> got;

            [Rva(0x224af40)] public MilestoneState() { throw new NoImpl(0x224af40); }
        }
    }
}
