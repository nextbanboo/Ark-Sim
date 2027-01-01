using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu;

// 骨架第二版补的嵌套类

partial class LevelData
{
    public partial class SubLevelInfo
    {
        public GridPosition bottomLeft;
        public int subSchedulerIndex;
        public LevelData subLevelData;
        public bool necessary;
        public bool isActive;
        public object payload;

        [Rva(0x52acc0)] public SubLevelInfo() { }
    }
}
