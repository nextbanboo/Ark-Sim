using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerGridGachaActivity
    {
        public bool lastDay;
        public bool firstDay;
        public List<int> openedPosition;
        public int openedType;
        public int rewardCount;
        public List<List<int>> grandPositions;

        [Rva(0x52acc0)] public PlayerGridGachaActivity() { }
    }
}
