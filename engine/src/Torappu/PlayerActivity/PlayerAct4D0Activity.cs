using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct4D0Activity
    {
        public Dictionary<string, int> story;
        public MileStone milestone;

        [Rva(0x224ece0)] public PlayerAct4D0Activity() { throw new NoImpl(0x224ece0); }

        public partial class MileStone
        {
            public int point;
            public Dictionary<string, int> rewards;

            [Rva(0x224aac0)] public MileStone() { throw new NoImpl(0x224aac0); }
        }
    }
}
