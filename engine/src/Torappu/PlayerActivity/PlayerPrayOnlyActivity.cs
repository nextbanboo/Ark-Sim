using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerPrayOnlyActivity
    {
        public long lastTs;
        public int extraCount;
        public int prayDaily;
        public int prayMaxIndex;
        public bool praying;
        public List<RewardInfo> prayArray;

        [Rva(0x225cb10)] public PlayerPrayOnlyActivity() { throw new NoImpl(0x225cb10); }

        public partial class RewardInfo
        {
            public int index;
            public int count;

            [Rva(0x52acc0)] public RewardInfo() { }
        }
    }
}
