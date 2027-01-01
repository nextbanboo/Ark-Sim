using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Options;

public partial struct Vector3ArrayOptions : IPlugOptions
{
    public AxisConstraint axisConstraint;
    public bool snapping;
    public float[] durations;

    [Rva(0x451f7b0)] public void Reset() { throw new NoImpl(0x451f7b0); }
}
