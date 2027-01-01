using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCampaign
{
    public int campaignCurrentFee;
    public int campaignTotalFee;
    public string activeGroupId;
    public StageOpenInfo open;
    public Dictionary<string, MissionState> missions;
    public Dictionary<string, Stage> instances;
    public Dictionary<string, int> sweepMaxKills;

    [Rva(0x2252960)] public PlayerCampaign() { throw new NoImpl(0x2252960); }

    public partial class StageOpenInfo
    {
        public List<string> permanent;
        public List<string> training;
        public string rotate;
        public string rotateGroup;
        public string trainingGroup;
        public string trainingAllOpenGroup;

        [Rva(0x2264400)] public StageOpenInfo() { throw new NoImpl(0x2264400); }
    }

    public partial class Stage
    {
        public int maxKills;
        public int[] rewardStatus;

        [Rva(0x52acc0)] public Stage() { }
    }

    public enum MissionState
    {
        UNCOMPLETE = 0,
        COMPLETE = 1,
        FINISHED = 2,
    }
}
