using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerArcadeActivity
    {
        public MilestoneInfo milestone;
        public Dictionary<string, BadgeInfo> badge;
        public Dictionary<string, Dictionary<string, int>> score;

        [Rva(0x52acc0)] public PlayerArcadeActivity() { }

        public partial class MilestoneInfo
        {
            public int point;
            public List<string> got;

            [Rva(0x52acc0)] public MilestoneInfo() { }
        }

        public enum BadgeStatus
        {
            Error = 0,
            InProgress = 1,
            Unlocked = 2,
        }

        public partial class BadgeInfo
        {
            public BadgeStatus status;
            public int[] m_missionProgress;

            public int missionCurProgress
            {
                [Rva(0x22464d0)] get { throw new NoImpl(0x22464d0); }
            }
            public int missionTargetProgress
            {
                [Rva(0x2246510)] get { throw new NoImpl(0x2246510); }
            }
            [Rva(0x52acc0)] public BadgeInfo() { }
        }
    }
}
