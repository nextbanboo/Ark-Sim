using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class MilestoneInfo
    {
        public int point;
        public List<string> got;

        [Rva(0x52acc0)] public MilestoneInfo() { }
    }
}
