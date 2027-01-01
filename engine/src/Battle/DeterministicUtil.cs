using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class DeterministicUtil
{
    public const int TRUNCATE_DIGIT_NUM = 4;

    [Rva(0xb731e0)] public static Vector2 TruncateLocalPos(Vector2 v) { throw new NoImpl(0xb731e0); }
    [Rva(0xb73160)] public static Vector3 TruncateLocalPos(Vector3 v) { throw new NoImpl(0xb73160); }
    [Rva(0xb73000)] public static void ProcessVectorByDeterministic(ref Vector3 localPos) { if (BattleController.isDeterministic) { float x = _TruncateInternal(localPos.x, 4); float y = _TruncateInternal(localPos.y, 4); float z = _TruncateInternal(localPos.z, 4); localPos.x = x; localPos.y = y; localPos.z = z; } }
    [Rva(0xb730c0)] public static void ProcessVectorByDeterministic(ref Vector2 localPos) { if (!BattleController.isDeterministic) return; var v = localPos; float x = _TruncateInternal(v.x, 4); v.y = _TruncateInternal(v.y, 4); v.x = x; localPos = v; }
    [Rva(0xb73230)] public static float _TruncateInternal(float val, int digits) { throw new NoImpl(0xb73230); }
}
