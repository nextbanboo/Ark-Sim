using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerOpenServerV3
{
    public PlayerCheckIn checkIn;
    public PlayerMission mission;
    public PlayerFullOpen fullOpen;

    [Rva(0x225c6f0)] public PlayerOpenServerV3() { throw new NoImpl(0x225c6f0); }

    public partial class PlayerCheckIn
    {
        public string groupId;
        public List<int> history;

        [Rva(0x2253dd0)] public PlayerCheckIn() { throw new NoImpl(0x2253dd0); }
    }

    public partial class PlayerMission
    {
        public PlayerMilestone milestone;

        [Rva(0x225bc10)] public PlayerMission() { throw new NoImpl(0x225bc10); }
    }

    public partial class PlayerMilestone
    {
        public string groupId;
        public int point;
        public List<int> got;

        [Rva(0x225ba60)] public PlayerMilestone() { throw new NoImpl(0x225ba60); }
    }

    public partial class PlayerFullOpen
    {
        public bool today;
        public int remain;

        [Rva(0x52acc0)] public PlayerFullOpen() { }
    }
}
