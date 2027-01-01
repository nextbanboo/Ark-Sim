using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct13sideActivity
    {
        public int token;
        public List<string> favorList;
        public MilestoneInfo milestone;
        public int agenda;
        public Flag flag;
        public DailyMissionPoolData mission;

        [Rva(0x224d5b0)] public PlayerAct13sideActivity() { throw new NoImpl(0x224d5b0); }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x224ae20)] public MilestoneInfo() { throw new NoImpl(0x224ae20); }
        }

        public partial class Flag
        {
            public bool agenda;
            public bool mission;

            [Rva(0x52acc0)] public Flag() { }
        }

        public partial class SearchReward
        {
            public string id;
            public ItemType type;

            [Rva(0x52acc0)] public SearchReward() { }
        }

        public partial class SearchCondition
        {
            public string orgId;
            public SearchReward reward;

            [Rva(0x52acc0)] public SearchCondition() { }
        }

        public partial class DailyMissionData
        {
            public string missionId;
            public string orgId;
            public string principalId;
            public int principalDescIdx;
            public string rewardGroupId;

            [Rva(0x52acc0)] public DailyMissionData() { }
        }

        public partial class DailyMissionProgress
        {
            public int target;
            public int value;

            [Rva(0x52acc0)] public DailyMissionProgress() { }
        }

        public partial class DailyMissionWithProgressData
        {
            public DailyMissionData mission;
            public DailyMissionProgress progress;

            [Rva(0x52acc0)] public DailyMissionWithProgressData() { }
        }

        public partial class DailyMissionPoolData
        {
            public int random;
            public SearchCondition condition;
            public List<DailyMissionData> pool;
            public List<DailyMissionWithProgressData> board;

            [Rva(0x2248c40)] public DailyMissionPoolData() { throw new NoImpl(0x2248c40); }
        }
    }
}
