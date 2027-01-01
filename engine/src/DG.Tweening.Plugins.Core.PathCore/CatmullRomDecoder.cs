using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public partial class CatmullRomDecoder : ABSPathDecoder
{
    public static ControlPoint[] _PartialControlPs;
    public static Vector3[] _PartialWps;

    public override int minInputWaypoints
    {
        [Rva(0x841b90)] get { return 1; }
    }
    [Rva(0x450c8d0)] public override void FinalizePath(Path p, Vector3[] wps, bool isClosedPath) { throw new NoImpl(0x450c8d0); }
    [Rva(0x450cc20)] public override Vector3 GetPoint(float perc, Vector3[] wps, Path p, ControlPoint[] controlPoints) { throw new NoImpl(0x450cc20); }
    [Rva(0x450d090)] public void SetTimeToLengthTables(Path p, int subdivisions) { throw new NoImpl(0x450d090); }
    [Rva(0x450d3e0)] public void SetWaypointsLengths(Path p, int subdivisions) { throw new NoImpl(0x450d3e0); }
    [Rva(0x52acc0)] public CatmullRomDecoder() { }
    static CatmullRomDecoder() { } // .cctor 0x450d8d0: static data is imported from original memory
}
