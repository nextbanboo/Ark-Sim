using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core.Easing;

public partial class EaseCurve
{
    public readonly AnimationCurve _animCurve;

    [Rva(0x596fb0)] public EaseCurve(AnimationCurve animCurve) { _animCurve = animCurve; }
    [Rva(0x4522c10)] public float Evaluate(float time, float duration, float unusedOvershoot, float unusedPeriod) { float last = _animCurve[_animCurve.length - 1].time; return _animCurve.Evaluate(time / duration * last); }
    protected EaseCurve() { } // Placeholder: for subclasses and for loading snapshots
}
