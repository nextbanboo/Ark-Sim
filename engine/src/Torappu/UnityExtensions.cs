using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class UnityExtensions
{
    [Rva(0x6a56160)] public static Vector2 AdvancedWorldToViewportPoint(Camera camera, Vector3 position) { throw new NoImpl(0x6a56160); }
    [Rva(0x6a563a0)] public static float CalculateFarPlaneWorldSpaceLength(Camera camera) { throw new NoImpl(0x6a563a0); }
    [Rva(0x6a56540)] public static float GetAnimationTime(Animation animation, string name) { throw new NoImpl(0x6a56540); }
    [Rva(0x6a56640)] public static void SetPositionZ(Transform transform, float z) { var p = transform.position; p.z = z; transform.position = p; }
    [Rva(0x6a565e0)] public static void SetLocalPositionZ(Transform transform, float z) { throw new NoImpl(0x6a565e0); }
    [Rva(0x6a56280)] public static Matrix4x4 CalcLocalToWorldMatrixNoScale(Transform transform) { throw new NoImpl(0x6a56280); }
}
