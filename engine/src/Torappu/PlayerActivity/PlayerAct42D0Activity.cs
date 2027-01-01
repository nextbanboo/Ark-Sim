using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct42D0Activity
    {
        public int milestone;
        public Dictionary<string, AreaInfo> areas;
        public Dictionary<string, ChallengeStageInfo> spStages;
        public List<string> milestoneRecv;
        public string theHardestStage;

        [Rva(0x224e8c0)] public PlayerAct42D0Activity() { throw new NoImpl(0x224e8c0); }

        public partial class AreaInfo
        {
            public bool canUseBuff;
            public Dictionary<string, NoramlStageInfo> stages;

            [Rva(0x2246320)] public AreaInfo() { throw new NoImpl(0x2246320); }
        }

        public partial class NoramlStageInfo
        {
            public int rating;

            [Rva(0x52acc0)] public NoramlStageInfo() { }
        }

        public partial class ChallengeStageInfo
        {
            public Dictionary<string, ChallengeStageMissionInfo> missions;

            [Rva(0x2247050)] public ChallengeStageInfo() { throw new NoImpl(0x2247050); }
        }

        public partial class ChallengeStageMissionInfo
        {
            public int target;
            public int value;
            public int state;

            [Rva(0x52acc0)] public ChallengeStageMissionInfo() { }
        }
    }
}
