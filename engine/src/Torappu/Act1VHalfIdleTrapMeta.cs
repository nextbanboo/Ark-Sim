using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Act1VHalfIdleTrapMeta
{
    public Act1VHalfIdlePlotType trapType;
    public HalfIdleTrapBuildableType buildType;
    public int skillIndex;
    public float dropWeight;
    public string defaultPlotId;

    [Rva(0x52acc0)] public Act1VHalfIdleTrapMeta() { }
}
