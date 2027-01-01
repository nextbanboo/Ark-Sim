using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakedEventTimeline
{
    public float[] eventTime;
    public string[] events;

    [Rva(0x52acc0)] public BakedEventTimeline() { }
}
