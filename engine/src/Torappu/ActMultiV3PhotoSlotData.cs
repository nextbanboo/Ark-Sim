using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3PhotoSlotData
{
    public float slotPosX;
    public float slotPosY;
    public int slotRotZ;
    public float slotScale;
    public string slotAnimName;

    [Rva(0x52acc0)] public ActMultiV3PhotoSlotData() { }
}
