using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class FuncCurveMovementData : MonoBehaviour
{
    public static AnimationCurve DEFAULT_Z_OFFSET_CURVE;
    public AnimationCurve _curve;
    public float _speed;
    public AnimationCurve _offsetCurve;
    public float _offsetScale;
    public AnimationCurve _zOffsetCurve;
    public float _zOffsetScale;
    public float _distanceX;

    [Rva(0xe3a040)] public FuncCurveMovementData() { throw new NoImpl(0xe3a040); }
    public AnimationCurve curve { [Rva(0xe3a110)] get { { return _curve ??= AnimationCurve.Linear(0f, 0f, 1f, 0f); } } }
    public float speed { [Rva(0x9818b0)] get { { return _speed; } } }
    public AnimationCurve offsetCurve { [Rva(0xe3a180)] get { { return _offsetCurve ??= AnimationCurve.Linear(0f, 0f, 1f, 0f); } } }
    public float offsetScale { [Rva(0x5398d0)] get { throw new NoImpl(0x5398d0); } }
    public AnimationCurve zOffsetCurve { [Rva(0xe3a1e0)] get { { return _zOffsetCurve ?? DEFAULT_Z_OFFSET_CURVE; } } }
    public float zOffsetScale { [Rva(0xe3a240)] get { { return _zOffsetScale; } } }
    public float distanceX { [Rva(0xe3a170)] get { { return _distanceX; } } }
}
