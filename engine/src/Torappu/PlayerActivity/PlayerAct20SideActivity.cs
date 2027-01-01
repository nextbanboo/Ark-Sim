using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct20SideActivity
    {
        public ActBaseInfo actBase;
        public int dailyJudgeTimes;
        public Dictionary<string, EntertainCompBestRecord> entertainmentCompetition;
        public HotValueInfo hotValue;
        public bool hasJoinedExhibition;
        public int campaignCnt;
        public List<string> favorList;

        [Rva(0x224d920)] public PlayerAct20SideActivity() { throw new NoImpl(0x224d920); }

        public partial class ActBaseInfo
        {
            public int actCoin;
            public MilestoneStateInfo milestone;

            [Rva(0x52acc0)] public ActBaseInfo() { }
        }

        public partial class MilestoneStateInfo
        {
            public int point;
            public int claimedCount;

            [Rva(0x52acc0)] public MilestoneStateInfo() { }
        }

        public partial class HotValueInfo
        {
            public int hotVal;
            public int dailyHotVal;

            [Rva(0x52acc0)] public HotValueInfo() { }
        }

        public partial class EntertainCompBestRecord
        {
            public int performance;
            public int expression;
            public int operation;
            public CartCompetitionRank level;

            [Rva(0x52acc0)] public EntertainCompBestRecord() { }
        }
    }
}
