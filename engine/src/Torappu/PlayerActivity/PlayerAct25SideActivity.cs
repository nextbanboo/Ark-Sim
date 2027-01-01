using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct25SideActivity
    {
        public int investigativeToken;
        public int actCoin;
        public bool dailyTokenRefresh;
        public Dictionary<string, Area> areas;
        public List<string> favorList;
        public DailyHarvest incremenalGame;
        public int tokenRecvCnt;
        public List<string> buff;

        [Rva(0x224dd10)] public PlayerAct25SideActivity() { throw new NoImpl(0x224dd10); }

        public enum MissionState
        {
            UNFINISH = 0,
            FINISHED = 1,
            OBTAINED = 2,
        }

        public partial class MissionProgress
        {
            public int target;
            public int value;

            [Rva(0x52acc0)] public MissionProgress() { }
        }

        public partial class Mission
        {
            public MissionState state;
            public MissionProgress progress;

            [Rva(0x52acc0)] public Mission() { }
        }

        public partial class Area
        {
            public Dictionary<string, Mission> missions;
            public string missionId;
            public string lastFinMissionId;

            [Rva(0x52acc0)] public Area() { }
        }

        public partial class DailyHarvest
        {
            public long[] harvenessTimeline;
            public int additionalHarvest;
            public int currentRate;
            public int preparedRate;
            public long lastHarvenessTs;

            [Rva(0x52acc0)] public DailyHarvest() { }
        }
    }
}
