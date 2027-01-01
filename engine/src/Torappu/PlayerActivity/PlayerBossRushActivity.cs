using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerBossRushActivity
    {
        public MilestoneInfo milestone;
        public RelicInfo relic;
        public Dictionary<string, int> bestWaveDic;

        [Rva(0x2251220)] public PlayerBossRushActivity() { throw new NoImpl(0x2251220); }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x224aeb0)] public MilestoneInfo() { throw new NoImpl(0x224aeb0); }
        }

        public partial class TokenInfo
        {
            public int current;
            public int total;

            [Rva(0x52acc0)] public TokenInfo() { }
        }

        public partial class RelicInfo
        {
            public TokenInfo token;
            public Dictionary<string, int> unlockedRelicLevelDic;
            public string selectingRelicId;

            [Rva(0x2261990)] public RelicInfo() { throw new NoImpl(0x2261990); }
        }
    }
}
