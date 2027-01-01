using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerAct3D0Activity
    {
        public string faction;
        public int gachaCoin;
        public int ticket;
        public Dictionary<string, int> clue;
        public Dictionary<string, BoxState> box;
        public MileStone milestone;
        public List<string> favorList;

        [Rva(0x224e740)] public PlayerAct3D0Activity() { throw new NoImpl(0x224e740); }

        public partial class BoxState
        {
            public Dictionary<string, int> content;

            [Rva(0x52acc0)] public BoxState() { }
        }

        public partial class MileStone
        {
            public int point;
            public Dictionary<string, int> rewards;

            [Rva(0x224ab50)] public MileStone() { throw new NoImpl(0x224ab50); }
        }
    }
}
