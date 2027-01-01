using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial class RecycleRoomConsts
    {
        public long recycleTimeRequirement;
        public int recycleBaseCapacity;
        public float recycleBoostSpeed;
        public long recycleBoostLimit;
        public long recycleBoostLimitProtect;
        public int recycleSpeedUpUnlockLevel;
        public int recycleTwoPersonUnlockLevel;

        [Rva(0x52acc0)] public RecycleRoomConsts() { }
    }
}
