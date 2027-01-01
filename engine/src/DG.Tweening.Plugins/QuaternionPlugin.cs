using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins;

public partial class QuaternionPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions>
{
    [Rva(0x527f60)] public override void Reset(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t) { }
    [Rva(0x4519a80)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, bool isRelative) { throw new NoImpl(0x4519a80); }
    [Rva(0x451a2d0)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, Vector3 fromValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x451a2d0); }
    [Rva(0x4518bd0)] public override Vector3 ConvertToStartValue(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, Quaternion value) { return value.eulerAngles; }
    [Rva(0x451a510)] public override void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t) { t.endValue = t.startValue + t.endValue; }
    [Rva(0x45197f0)] public override void SetChangeValue(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t)
    {
        Vector3 end = t.isFrom ? t.endValue : GetEulerValForCalculations(t, t.endValue, t.startValue);
        if (t.plugOptions.rotateMode == RotateMode.Fast && !t.isRelative)
        {
            if (end.x != 360f) end.x %= 360f;
            if (end.y != 360f) end.y %= 360f;
            if (end.z != 360f) end.z %= 360f;
            Vector3 delta = end - t.startValue;
            float absx = Math.Abs(delta.x);
            if (absx > 180f) delta.x = delta.x > 0f ? -(360f - absx) : 360f - absx;
            float absy = Math.Abs(delta.y);
            if (absy > 180f) delta.y = delta.y > 0f ? -(360f - absy) : 360f - absy;
            float absz = Math.Abs(delta.z);
            if (absz > 180f) delta.z = delta.z > 0f ? -(360f - absz) : 360f - absz;
            t.changeValue = delta;
        }
        else if (t.plugOptions.rotateMode == RotateMode.FastBeyond360 || t.isRelative)
            t.changeValue = end - t.startValue;
        else
            t.changeValue = end;
    }
    [Rva(0x45197c0)] public override float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.QuaternionOptions options, float unitsXSecond, Vector3 changeValue) { throw new NoImpl(0x45197c0); }
    [Rva(0x4518c60)] public override void EvaluateAndApply(DG.Tweening.Plugins.Options.QuaternionOptions options, Tween t, bool isRelative, DG.Tweening.Core.DOGetter<Quaternion> getter, DG.Tweening.Core.DOSetter<Quaternion> setter, float elapsed, Vector3 startValue, Vector3 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, DG.Tweening.Core.Enums.UpdateNotice updateNotice)
    {
        if (options.dynamicLookAt)
        {
            var rotation = t as DG.Tweening.Core.TweenerCore<Quaternion, Vector3, Options.QuaternionOptions>;
            rotation.endValue = options.dynamicLookAtWorldPosition;
            // 0x451c800 uses the target's world position, the plug-in axis and its up vector.
            Vector3 forward = rotation.endValue - (rotation.target as Transform).position;
            switch (rotation.plugOptions.axisConstraint)
            {
                case AxisConstraint.X: forward.x = 0f; break;
                case AxisConstraint.Y: forward.y = 0f; break;
                case AxisConstraint.Z: forward.z = 0f; break;
            }
            rotation.endValue = Quaternion.LookRotation(forward, rotation.plugOptions.up).eulerAngles;
            SetChangeValue(rotation);
            changeValue = rotation.changeValue;
        }

        Vector3 original = startValue;
        if (t.loopType == LoopType.Incremental)
            startValue += changeValue * (t.isComplete ? t.completedLoops - 1 : t.completedLoops);
        if (t.isSequenced && t.sequenceParent.loopType == LoopType.Incremental)
        {
            var parent = t.sequenceParent;
            startValue += changeValue * (t.loopType == LoopType.Incremental ? t.loops : 1)
                * (parent.isComplete ? parent.completedLoops - 1 : parent.completedLoops);
        }
        float ease = DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
        Vector3 delta = changeValue * ease;
        if (options.rotateMode == RotateMode.WorldAxisAdd)
        {
            Quaternion start = Quaternion.Euler(original);
            setter(start * Quaternion.Inverse(start) * Quaternion.Euler(delta) * start);
        }
        else if (options.rotateMode == RotateMode.LocalAxisAdd)
            setter(Quaternion.Euler(original) * Quaternion.Euler(delta));
        else
            setter(Quaternion.Euler(startValue + delta));
    }
    [Rva(0x4519570)] public Vector3 GetEulerValForCalculations(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, Vector3 val, Vector3 counterVal)
    {
        if (t.isRelative || t.plugOptions.rotateMode == RotateMode.WorldAxisAdd ||
            t.plugOptions.rotateMode == RotateMode.LocalAxisAdd) return val;
        Vector3 flipped = FlipEulerAngles(val);
        bool x = Mathf.Approximately(counterVal.x, val.x);
        bool fx = Mathf.Approximately(counterVal.x, flipped.x);
        bool y = Mathf.Approximately(counterVal.y, val.y);
        bool fy = Mathf.Approximately(counterVal.y, flipped.y);
        bool z = Mathf.Approximately(counterVal.z, val.z);
        bool fz = Mathf.Approximately(counterVal.z, flipped.z);
        if ((x && (y || z)) || (y && z)) return val;
        if ((fx && (fy || fz)) || (fy && fz)) return flipped;
        return val;
    }
    [Rva(0x4519530)] public Vector3 FlipEulerAngles(Vector3 euler) { return new Vector3(180f - euler.x, euler.y + 180f, euler.z + 180f); }
    [Rva(0x451a570)] public QuaternionPlugin() { return; }
}
