using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct42SideActivity
    {
        public int coin;
        public List<string> favorList;
        public bool outerPlayerOpen;
        public Dictionary<string, PlayerAct42sideTask> taskMap;
        public Dictionary<string, int> gunMap;
        public Dictionary<string, int> fileMap;
        public PlayerAct42sideTrustedItem trustedItem;
        public RewardState dailyRewardState;

        [Rva(0x224e9e0)] public PlayerAct42SideActivity() { throw new NoImpl(0x224e9e0); }

        public enum TaskState
        {
            LOCKED = 0,
            UNLOCK = 1,
            ACCEPTED = 2,
            CAN_SUBMIT = 3,
            COMPLETE = 4,
        }

        public enum RewardState
        {
            UNAVAILABLE = 0,
            AVAILABLE = 1,
        }

        public partial class PlayerAct42sideTask
        {
            public TaskState state;

            [Rva(0x52acc0)] public PlayerAct42sideTask() { }
        }

        public partial class PlayerAct42sideTrustedItem
        {
            public int has;
            public int got;
            public int dailyState;

            [Rva(0x52acc0)] public PlayerAct42sideTrustedItem() { }
        }
    }
}
