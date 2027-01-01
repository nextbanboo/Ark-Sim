using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerEnemyDuelActivity
    {
        public MilestoneInfo milestone;
        public DailyMission dailyMission;
        public Dictionary<string, ModeInfo> modeInfo;
        public bool globalBan;

        [Rva(0x52acc0)] public PlayerEnemyDuelActivity() { }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public MilestoneInfo() { }
        }

        public enum DailyMissionState
        {
            NOT_CLAIM = 0,
            CLAIMED = 1,
        }

        public partial class DailyMission
        {
            public int process;
            public DailyMissionState state;

            [Rva(0x52acc0)] public DailyMission() { }
        }

        public partial class ModeInfo
        {
            public int highScore;
            public string curStage;
            public bool isUnlock;

            [Rva(0x52acc0)] public ModeInfo() { }
        }
    }
}
