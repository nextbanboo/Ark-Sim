using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerReturnData
{
    public bool open;
    public CurrentV2Data currentV2;
    public Version version;

    [Rva(0x52acc0)] public PlayerReturnData() { }

    public enum Version
    {
        OLD = 0,
        NEW = 1,
    }

    public partial class CurrentV2Data
    {
        public long start;
        public long finishTs;
        public long lastOnlineTs;
        public string groupId;
        public CheckInV2 checkIn;
        public FullOpen fullOpen;
        public CampaignFullOpen campaignFullOpen;
        public Gacha gacha;
        public MissionV2 mission;
        public bool hasOnceRewardGot;
        public GiftPackData backGiftPack;
        public LoginPackData loginPack;

        [Rva(0x2248870)] public CurrentV2Data() { throw new NoImpl(0x2248870); }
    }

    public partial class GiftPackData
    {
        public Dictionary<string, GiftPackItemData> packs;

        [Rva(0x224a560)] public GiftPackData() { throw new NoImpl(0x224a560); }
    }

    public partial class GiftPackItemData
    {
        public int boughtCount;
        public long saleEndAt;

        [Rva(0x52acc0)] public GiftPackItemData() { }
    }

    public partial class LoginPackData
    {
        public bool hasBought;
        public string groupId;
        public int loginRecord;
        public int recvStage;
        public long checkinFinTs;
        public long gpSaleEndAt;

        [Rva(0x52acc0)] public LoginPackData() { }
    }

    public partial class MissionV2
    {
        public int point;
        public List<int> stageAward;
        public List<int> dailySupply;
        public Dictionary<string, List<MissionV2Data>> longMission;
        public Dictionary<string, List<MissionV2Data>> dailyMission;

        [Rva(0x224b9f0)] public MissionV2() { throw new NoImpl(0x224b9f0); }
    }

    public partial class MissionV2Data
    {
        public string missionId;
        public int current;
        public int target;
        public int status;

        [Rva(0x52acc0)] public MissionV2Data() { }
    }

    public partial class CheckInV2
    {
        public string groupId;
        public List<int> history;

        [Rva(0x2247670)] public CheckInV2() { throw new NoImpl(0x2247670); }
    }

    public partial class FullOpen
    {
        public int last;
        public bool today;
        public int remain;

        [Rva(0x52acc0)] public FullOpen() { }
    }

    public partial class CampaignFullOpen
    {
        public bool today;
        public int remain;

        [Rva(0x52acc0)] public CampaignFullOpen() { }
    }

    public partial class Gacha
    {
        public string poolId;
        public long endTs;

        [Rva(0x52acc0)] public Gacha() { }
    }
}
