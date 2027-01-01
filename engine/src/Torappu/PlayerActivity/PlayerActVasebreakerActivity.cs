using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerActVasebreakerActivity
    {
        public MilestoneInfo milestone;
        public Dictionary<string, int> stickers;

        [Rva(0x224f5d0)] public PlayerActVasebreakerActivity() { throw new NoImpl(0x224f5d0); }

        public partial class MilestoneInfo
        {
            public int point;
            public string[] got;

            [Rva(0x52acc0)] public MilestoneInfo() { }
        }
    }
}
