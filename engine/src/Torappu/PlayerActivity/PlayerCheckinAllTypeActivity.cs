using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerCheckinAllTypeActivity
    {
        public List<int> history;
        public Dictionary<string, int> allRecord;
        public Dictionary<string, int> allRewardStatus;
        public Dictionary<string, int> personalRecord;

        [Rva(0x2253e60)] public PlayerCheckinAllTypeActivity() { throw new NoImpl(0x2253e60); }
    }
}
