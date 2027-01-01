using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct12sideActivity
    {
        public int coin;
        public int campaignCnt;
        public List<string> favorList;
        public MilestoneInfo milestone;
        public CharmInfo charm;

        [Rva(0x224d520)] public PlayerAct12sideActivity() { throw new NoImpl(0x224d520); }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x224ad00)] public MilestoneInfo() { throw new NoImpl(0x224ad00); }
        }

        public partial class CharmInfo
        {
            public int recycleStack;
            public List<string> firstGotReward;

            [Rva(0x2247510)] public CharmInfo() { throw new NoImpl(0x2247510); }
        }
    }
}
