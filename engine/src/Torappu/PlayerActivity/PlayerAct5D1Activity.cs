using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct5D1Activity
    {
        public int coin;
        public int pt;
        public PlayerAct5D1Shop shop;
        public Dictionary<string, PlayerActRuneStage> runeStage;
        public Dictionary<string, List<string>> stageEnemy;

        [Rva(0x224f120)] public PlayerAct5D1Activity() { throw new NoImpl(0x224f120); }

        public partial class PlayerAct5D1Shop
        {
            public Dictionary<string, int> info;
            public Dictionary<string, ProgressInfo> progressInfo;

            [Rva(0x52acc0)] public PlayerAct5D1Shop() { }

            public partial class ProgressInfo
            {
                public int count;
                public int order;

                [Rva(0x52acc0)] public ProgressInfo() { }
            }
        }

        public partial class PlayerActRuneStage
        {
            public string schedule;
            public int available;
            public int scores;
            public Dictionary<string, int> rune;

            [Rva(0x52acc0)] public PlayerActRuneStage() { }
        }
    }
}
