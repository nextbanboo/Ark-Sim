using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerCommonDailyMission
    {
        public int process;
        public DailyMissionState state;

        [Rva(0x52acc0)] public PlayerCommonDailyMission() { }

        public enum DailyMissionState
        {
            NOT_CLAIM = 0,
            CLAIMED = 1,
        }
    }
}
