using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerVecBreakV2
    {
        public MilestoneInfo milestone;
        public List<string> activatedBuff;
        public Dictionary<string, DefendStageInfo> defendStages;

        [Rva(0x52acc0)] public PlayerVecBreakV2() { }

        public partial class DefendCharInfo
        {
            public int charInstId;
            public string currentTmpl;

            [Rva(0x52acc0)] public DefendCharInfo() { }
        }

        public partial class DefendStageInfo
        {
            public string stageId;
            public List<DefendCharInfo> defendSquad;
            public bool recvTimeLimited;
            public bool recvNormal;

            [Rva(0x52acc0)] public DefendStageInfo() { }
        }
    }
}
