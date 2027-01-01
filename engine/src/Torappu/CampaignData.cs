using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class CampaignData
{
    public string stageId;
    public int isSmallScale;
    public List<BreakRewardLadder> breakLadders;
    public bool isCustomized;
    public Dictionary<CampaignStageType, DropGainInfo> dropGains;

    [Rva(0x2465a50)] public GainLadder GetGainDataOrDefault(int killCnt) { throw new NoImpl(0x2465a50); }
    [Rva(0x2465c20)] public GainLadder GetGainDataOrDefault(CampaignStageType stageType, int killCnt) { throw new NoImpl(0x2465c20); }
    [Rva(0x2465d90)] public CampaignData() { throw new NoImpl(0x2465d90); }

    public partial class CampaignDropInfo
    {
        public ItemBundle[] firstPassRewards;
        public WeightItemBundle[][] passRewards;
        public List<StageData.DisplayDetailRewards> displayDetailRewards;

        [Rva(0x52acc0)] public CampaignDropInfo() { }
    }

    public partial class BreakRewardLadder
    {
        public static BreakRewardLadder DEFAULT;
        public int killCnt;
        public int breakFeeAdd;
        public ItemBundle[] rewards;

        [Rva(0x52acc0)] public BreakRewardLadder() { }
        static BreakRewardLadder() { } // .cctor 0x24647e0: static data is imported from original memory
    }

    public partial class DropLadder
    {
        public static DropLadder DEFAULT;
        public int killCnt;
        public CampaignDropInfo dropInfo;

        [Rva(0x52acc0)] public DropLadder() { }
        static DropLadder() { } // .cctor 0x2469b70: static data is imported from original memory
    }

    public partial class GainLadder
    {
        public static GainLadder DEFAULT;
        public int killCnt;
        public int apFailReturn;
        public int favor;
        public int expGain;
        public int goldGain;
        public int displayDiamondShdNum;

        [Rva(0x52acc0)] public GainLadder() { }
        static GainLadder() { } // .cctor 0x246dac0: static data is imported from original memory
    }

    public partial class DropGainInfo
    {
        public List<DropLadder> dropLadders;
        public List<GainLadder> gainLadders;
        public List<StageData.DisplayRewards> displayRewards;
        public List<StageData.DisplayDetailRewards> displayDetailRewards;

        [Rva(0x52acc0)] public DropGainInfo() { }
    }
}
