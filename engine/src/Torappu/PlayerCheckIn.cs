using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCheckIn
{
    public bool canCheckIn;
    public string checkInGroupId;
    public int checkInRewardIndex;
    public List<bool> checkInHistory;
    public PlayerNewbiePackage newbiePackage;
    public Dictionary<string, PlayerNewbieChoosePackage> newbieChooseGP;
    public int showCount;
    public Dictionary<string, int> longTermRecvRecord;

    [Rva(0x2253c00)] public PlayerCheckIn() { throw new NoImpl(0x2253c00); }

    public partial class PlayerNewbiePackage
    {
        public bool isOpen;
        public string groupId;
        public List<long> checkInHistory;
        public long checkinFinTs;
        public long stopSaleTs;

        [Rva(0x225c5e0)] public PlayerNewbiePackage() { throw new NoImpl(0x225c5e0); }
    }

    public partial class PlayerNewbieChoosePackage
    {
        public long stopSaleTs;

        [Rva(0x52acc0)] public PlayerNewbieChoosePackage() { }
    }
}
