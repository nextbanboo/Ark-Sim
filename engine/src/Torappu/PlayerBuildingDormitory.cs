using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingDormitory
{
    public Buff buff;
    public int comfort;
    public PlayerBuildingDIYSolution diySolution;
    public int[] lockQueue;

    [Rva(0x52acc0)] public PlayerBuildingDormitory() { }

    public partial class Buff
    {
        public APCost apCost;

        [Rva(0x52acc0)] public Buff() { }

        public partial class APCost
        {
            public int all;
            public SingleTarget single;

            [Rva(0x52acc0)] public APCost() { }

            public partial class SingleTarget
            {
                public string target;
                public int value;

                [Rva(0x52acc0)] public SingleTarget() { }
            }
        }
    }
}
