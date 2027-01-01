using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerInterlockActivity
    {
        public int milestoneCoin;
        public List<string> milestoneGot;
        public string specialDefendStageId;
        public Dictionary<string, List<DefendCharData>> defend;
        public Dictionary<string, PlayerSquadItem[]> squad;

        [Rva(0x225b2c0)] public PlayerInterlockActivity() { throw new NoImpl(0x225b2c0); }

        public partial class DefendCharData
        {
            public int charInstId;
            public string currentTmpl;

            [Rva(0x52acc0)] public DefendCharData() { }
        }
    }
}
