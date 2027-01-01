using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Polygon2DPhysicsUtil
{
    [Rva(0xa3d6c0)] public static bool PolygonCircle(CircleStruct circle, List<Vector2> points) { throw new NoImpl(0xa3d6c0); }
    [Rva(0xa3db60)] public static bool RectangleCircle(CircleStruct circle, RectangleStruct rectangle) { throw new NoImpl(0xa3db60); }
    [Rva(0xa3d8e0)] public static bool PolygonRectangle(RectangleStruct rectangle, List<Vector2> points) { throw new NoImpl(0xa3d8e0); }
    [Rva(0xa3dcf0)] public static bool RectangleLine(Vector2 point1, Vector2 point2, RectangleStruct rectangle) { throw new NoImpl(0xa3dcf0); }
    [Rva(0xa3d3f0)] public static bool LineLine(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4) { throw new NoImpl(0xa3d3f0); }
    [Rva(0xa3d7b0)] public static bool PolygonPoint(Vector2 point, List<Vector2> points) { throw new NoImpl(0xa3d7b0); }
    [Rva(0xa3d000)] public static bool CircleLine(Vector2 point1, Vector2 point2, CircleStruct circle) { throw new NoImpl(0xa3d000); }
    [Rva(0xa3d300)] public static bool CirclePoint(Vector2 point, CircleStruct circle) { throw new NoImpl(0xa3d300); }
    [Rva(0xa3de30)] public static bool RectanglePoint(Vector2 point, RectangleStruct rectangle) { throw new NoImpl(0xa3de30); }
    [Rva(0xa3d530)] public static bool LinePoint(Vector2 point, Vector2 linePoint1, Vector2 linePoint2) { throw new NoImpl(0xa3d530); }

    public partial struct CircleStruct
    {
        public Vector2 center;
        public FP radius;

    }

    public partial struct RectangleStruct
    {
        public Vector2 plu;
        public Vector2 pld;
        public Vector2 pru;
        public Vector2 prd;

    }
}
