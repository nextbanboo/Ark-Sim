using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerCheckinVsTypeActivity
    {
        public int sweetVote;
        public int saltyVote;
        public bool canVote;
        public int todayVoteState;
        public int voteRewardState;
        public int signedCnt;
        public int availSignCnt;
        public int socialState;
        public int actDay;

        [Rva(0x52acc0)] public PlayerCheckinVsTypeActivity() { }
    }
}
