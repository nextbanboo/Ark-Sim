using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerMultiplayV2Activity
    {
        public Squads squads;
        public DailyMission dailyMission;
        public MilestoneInfo milestone;
        public Dictionary<string, StageInfo> stageInfoDict;
        public Match match;
        public bool globalBan;

        [Rva(0x225c020)] public PlayerMultiplayV2Activity() { throw new NoImpl(0x225c020); }

        public partial class PlayerMultiplayV2SquadItem : PlayerSquadMemberProto
        {
            public int instId;

            [Rva(0x225c2a0)] public PlayerMultiplayV2SquadItem() { throw new NoImpl(0x225c2a0); }
        }

        public partial class Squads
        {
            public List<PlayerMultiplayV2SquadItem> prefer;
            public List<PlayerMultiplayV2SquadItem> backup;

            [Rva(0x2264030)] public Squads() { throw new NoImpl(0x2264030); }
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

        public enum StageState
        {
            LOCK = 0,
            UNLOCKED = 1,
        }

        public partial class StageInfo
        {
            public string stageId;
            public int score;
            public StageState state;
            public int startTimes;
            public int completeTimes;

            [Rva(0x52acc0)] public StageInfo() { }
        }

        public partial class Match
        {
            public int beMentorCnt;
            public bool lockMentor;
            public long bannedUntilTs;

            [Rva(0x52acc0)] public Match() { }
        }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x224ad90)] public MilestoneInfo() { throw new NoImpl(0x224ad90); }
        }
    }
}
