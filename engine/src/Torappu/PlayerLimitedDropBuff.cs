using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerLimitedDropBuff
{
    public Dictionary<string, DailyUsage> dailyUsage;
    public Dictionary<string, LimitedBuffGroup> inventory;

    [Rva(0x225b480)] public PlayerLimitedDropBuff() { throw new NoImpl(0x225b480); }

    public partial class DailyUsage
    {
        public int times;
        public long ts;

        [Rva(0x52acc0)] public DailyUsage() { }
    }

    public partial class LimitedBuffGroup
    {
        public long ts;
        public int count;

        [Rva(0x52acc0)] public LimitedBuffGroup() { }
    }
}
