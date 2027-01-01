using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public partial class Path
{
    public static CatmullRomDecoder _catmullRomDecoder;
    public static LinearDecoder _linearDecoder;
    public static CubicBezierDecoder _cubicBezierDecoder;
    public float[] wpLengths;
    public Vector3[] wps;
    public PathType type;
    public int subdivisionsXSegment;
    public int subdivisions;
    public ControlPoint[] controlPoints;
    public float length;
    public bool isFinalized;
    public float[] timesTable;
    public float[] lengthsTable;
    public int linearWPIndex;
    public bool addedExtraStartWp;
    public bool addedExtraEndWp;
    public DG.Tweening.Plugins.Options.PathOptions plugOptions;
    public Path _incrementalClone;
    public int _incrementalIndex;
    public ABSPathDecoder _decoder;
    public bool _changed;
    public Vector3[] nonLinearDrawWps;
    public Vector3 targetPosition;
    public Vector3? lookAtPosition;
    public Color gizmoColor;

    public int minInputWaypoints
    {
        [Rva(0x4517e80)] get { throw new NoImpl(0x4517e80); }
    }
    [Rva(0x4517a90)] public Path(PathType type, Vector3[] waypoints, int subdivisionsXSegment, Color? gizmoColor) { throw new NoImpl(0x4517a90); }
    [Rva(0x4517e60)] public Path() { throw new NoImpl(0x4517e60); }
    [Rva(0x4517470)] public void FinalizePath(bool isClosedPath, AxisConstraint lockPositionAxes, Vector3 currTargetVal) { throw new NoImpl(0x4517470); }
    [Rva(0x4517750)] public Vector3 GetPoint(float perc, bool convertToConstantPerc) { throw new NoImpl(0x4517750); }
    [Rva(0x4516850)] public float ConvertToConstantPathPerc(float perc) { throw new NoImpl(0x4516850); }
    [Rva(0x4517820)] public int GetWaypointIndexFromPerc(float perc, bool isMovingForward) { throw new NoImpl(0x4517820); }
    [Rva(0x45175c0)] public static Vector3[] GetDrawPoints(Path p, int drawSubdivisionsXSegment) { throw new NoImpl(0x45175c0); }
    [Rva(0x45178e0)] public static void RefreshNonLinearDrawWps(Path p) { throw new NoImpl(0x45178e0); }
    [Rva(0x4516a80)] public void Destroy() { throw new NoImpl(0x4516a80); }
    [Rva(0x4516150)] public Path CloneIncremental(int loopIncrement) { throw new NoImpl(0x4516150); }
    [Rva(0x4516060)] public void AssignWaypoints(Vector3[] newWps, bool cloneWps) { throw new NoImpl(0x4516060); }
    [Rva(0x4515ea0)] public void AssignDecoder(PathType pathType) { throw new NoImpl(0x4515ea0); }
    [Rva(0x4517460)] public void Draw() { throw new NoImpl(0x4517460); }
    [Rva(0x4516bf0)] public static void Draw(Path p) { throw new NoImpl(0x4516bf0); }
    [Rva(0x45169a0)] public static Vector3 ConvertToDrawPoint(Vector3 wp, DG.Tweening.Plugins.Options.PathOptions plugOptions) { throw new NoImpl(0x45169a0); }
}
