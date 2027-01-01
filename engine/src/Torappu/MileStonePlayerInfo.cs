using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class MileStonePlayerInfo
{
    public Dictionary<string, int> points;
    public Dictionary<string, MileStoneRewardTicketItem> rewards;

    [Rva(0x224a9f0)] public MileStonePlayerInfo() { throw new NoImpl(0x224a9f0); }

    public partial class MileStoneRewardTicketItem
    {
        public long ts;
        public int count;

        [Rva(0x52acc0)] public MileStoneRewardTicketItem() { }
    }
}
