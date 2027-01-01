using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins;

public partial struct CircleOptions : DG.Tweening.Plugins.Options.IPlugOptions
{
    public float endValueDegrees;
    public bool relativeCenter;
    public bool snapping;
    public Vector2 center;
    public float radius;
    public float startValueDegrees;
    public bool initialized;

    [Rva(0x44e7d50)] public void Reset() { throw new NoImpl(0x44e7d50); }
    [Rva(0x44e7c20)] public void Initialize(Vector2 startValue, Vector2 endValue) { throw new NoImpl(0x44e7c20); }
}
