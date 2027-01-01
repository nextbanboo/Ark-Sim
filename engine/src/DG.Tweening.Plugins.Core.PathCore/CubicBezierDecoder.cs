using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public partial class CubicBezierDecoder : ABSPathDecoder
{
    public static ControlPoint[] _PartialControlPs;
    public static Vector3[] _PartialWps;

    public override int minInputWaypoints
    {
        [Rva(0x8418b0)] get { return 3; }
    }
    [Rva(0x450ec70)] public override void FinalizePath(Path p, Vector3[] wps, bool isClosedPath) { throw new NoImpl(0x450ec70); }
    [Rva(0x450f270)] public override Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints) { throw new NoImpl(0x450f270); }
    [Rva(0x450f4d0)] public void SetTimeToLengthTables(Path p, int subdivisions) { throw new NoImpl(0x450f4d0); }
    [Rva(0x450f820)] public void SetWaypointsLengths(Path p, int subdivisions) { throw new NoImpl(0x450f820); }
    [Rva(0x52acc0)] public CubicBezierDecoder() { }
    static CubicBezierDecoder() { } // .cctor 0x450fc60: static data is imported from original memory
}
