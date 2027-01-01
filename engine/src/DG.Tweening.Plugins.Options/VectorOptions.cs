using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Options;

public partial struct VectorOptions : IPlugOptions
{
    public AxisConstraint axisConstraint;
    public bool snapping;

    [Rva(0x4521da0)] public void Reset() { axisConstraint=AxisConstraint.None; snapping=false; }
}
