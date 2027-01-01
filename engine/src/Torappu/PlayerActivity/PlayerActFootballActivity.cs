using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerActFootballActivity
    {
        public Dictionary<string, ScoreInfo> stage;
        public MilestoneInfo milestone;
        public bool isBuffUnlocked;

        [Rva(0x224f3f0)] public PlayerActFootballActivity() { throw new NoImpl(0x224f3f0); }

        public partial class ScoreInfo
        {
            public int self;
            public int enemy;

            [Rva(0x52acc0)] public ScoreInfo() { }
        }

        public partial class MilestoneInfo
        {
            public int point;
            public string[] got;

            [Rva(0x52acc0)] public MilestoneInfo() { }
        }
    }
}
