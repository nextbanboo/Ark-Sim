using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerBlessOnlyActivity
    {
        public List<int> history;
        public List<BlessOnlyFestival> festivalHistory;
        public long lastTs;

        [Rva(0x22510c0)] public PlayerBlessOnlyActivity() { throw new NoImpl(0x22510c0); }

        public partial class BlessOnlyFestival
        {
            public int state;
            public string charId;

            [Rva(0x52acc0)] public BlessOnlyFestival() { }
        }
    }
}
