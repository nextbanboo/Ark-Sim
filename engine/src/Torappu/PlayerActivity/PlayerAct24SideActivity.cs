using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct24SideActivity
    {
        public Meal meal;
        public Alchemy alchemy;
        public Dictionary<string, ToolState> tool;
        public List<string> favorList;
        public Hunt hunt;
        public Dictionary<string, int> unlockItemMap;
        public bool globalBan;

        [Rva(0x224da80)] public PlayerAct24SideActivity() { throw new NoImpl(0x224da80); }

        public enum ToolState
        {
            LOCK = 0,
            UNSELECT = 1,
            SELECT = 2,
        }

        public partial class Meal
        {
            public int chance;
            public string id;
            public bool digested;

            [Rva(0x52acc0)] public Meal() { }
        }

        public partial class Alchemy
        {
            public int price;
            public Dictionary<string, int> item;
            public Dictionary<string, Dictionary<string, int>> gacha;

            [Rva(0x2246250)] public Alchemy() { throw new NoImpl(0x2246250); }
        }

        public partial class Hunt
        {
            public Dictionary<string, int> infoBook;
            public Dictionary<string, int> enemyKillCntStats;
            public int collectRewards;

            [Rva(0x52acc0)] public Hunt() { }
        }
    }
}
