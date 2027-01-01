using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public partial class LinearDecoder : ABSPathDecoder
{
    public override int minInputWaypoints
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0x4512fd0)] public override void FinalizePath(Path p, Vector3[] wps, bool isClosedPath) { throw new NoImpl(0x4512fd0); }
    [Rva(0x4513040)] public override Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints) { throw new NoImpl(0x4513040); }
    [Rva(0x4513240)] public void SetTimeToLengthTables(Path p, int subdivisions) { throw new NoImpl(0x4513240); }
    [Rva(0x527f60)] public void SetWaypointsLengths(Path p, int subdivisions) { }
    [Rva(0x52acc0)] public LinearDecoder() { }
}
