using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrisisV2Season
{
    public int coin;
    public PermanentMapInfo permanent;
    public Dictionary<string, BasicMapInfo> temporary;
    public PlayerCrisisSocialInfo social;

    [Rva(0x22544d0)] public PlayerCrisisV2Season() { throw new NoImpl(0x22544d0); }

    public enum RuneState
    {
        UNKNOWN = 0,
        LOCKED = 1,
        UNLOCK = 2,
        FINISH = 3,
    }

    public enum NodeState
    {
        INACTIVE = 0,
        ACTIVED = 1,
        CLAIMED = 2,
    }

    public enum BagState
    {
        INCOMPLETE = 0,
        COMPLETED = 1,
        CLAIMED = 2,
    }

    public partial class RewardInfo
    {
        public NodeState state;
        public int progress;

        [Rva(0x52acc0)] public RewardInfo() { }
    }

    public partial class PermanentMapInfo : BasicMapInfo
    {
        public List<int> scoreSingle;
        public List<string> comment;
        public Dictionary<string, RuneState> exRunes;
        public Dictionary<string, BagState> runePack;
        public Dictionary<string, RewardInfo> reward;

        [Rva(0x224cb20)] public PermanentMapInfo() { throw new NoImpl(0x224cb20); }
    }

    public partial class BasicMapInfo
    {
        public bool state;
        public List<int> scoreTotal;
        public Dictionary<string, RuneState> rune;
        public Dictionary<string, NodeState> challenge;

        [Rva(0x2246b40)] public BasicMapInfo() { throw new NoImpl(0x2246b40); }
    }
}
