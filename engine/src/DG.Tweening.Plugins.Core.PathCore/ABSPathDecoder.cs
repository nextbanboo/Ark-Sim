using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public abstract partial class ABSPathDecoder
{
    public abstract int minInputWaypoints { get; }
    public abstract void FinalizePath(Path p, Vector3[] wps, bool isClosedPath);
    public abstract Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints);
    [Rva(0x52acc0)] public ABSPathDecoder() { }
}
