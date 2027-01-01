using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins;

public partial class Vector2Plugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions>
{
    [Rva(0x527f60)] public override void Reset(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t) { }
    [Rva(0x451f5b0)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative) { throw new NoImpl(0x451f5b0); }
    [Rva(0x451f3f0)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, Vector2 fromValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x451f3f0); }
    [Rva(0xd817a0)] public override Vector2 ConvertToStartValue(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, Vector2 value) { return value; }
    [Rva(0x451f720)] public override void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t) { t.endValue = t.startValue + t.endValue; }
    [Rva(0x451f340)] public override void SetChangeValue(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t) { switch(t.plugOptions.axisConstraint){case AxisConstraint.X: t.changeValue=new Vector2(t.endValue.x-t.startValue.x,0f); break; case AxisConstraint.Y: t.changeValue=new Vector2(0f,t.endValue.y-t.startValue.y); break; default: t.changeValue=new Vector2(t.endValue.x-t.startValue.x,t.endValue.y-t.startValue.y); break;} }
    [Rva(0x451f2a0)] public override float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, Vector2 changeValue) { throw new NoImpl(0x451f2a0); }
    [Rva(0x451ef20)] public override void EvaluateAndApply(DG.Tweening.Plugins.Options.VectorOptions options, Tween t, bool isRelative, DG.Tweening.Core.DOGetter<Vector2> getter, DG.Tweening.Core.DOSetter<Vector2> setter, float elapsed, Vector2 startValue, Vector2 changeValue, float duration, bool usingInversePosition, int newCompletedSteps, DG.Tweening.Core.Enums.UpdateNotice updateNotice)
    {
        if (t.loopType == LoopType.Incremental)
            startValue += changeValue * (t.isComplete ? t.completedLoops - 1 : t.completedLoops);
        if (t.isSequenced && t.sequenceParent.loopType == LoopType.Incremental)
        {
            var parent = t.sequenceParent;
            startValue += changeValue * (t.loopType == LoopType.Incremental ? t.loops : 1)
                * (parent.isComplete ? parent.completedLoops - 1 : parent.completedLoops);
        }
        float ease = DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
        Vector2 value;
        switch (options.axisConstraint)
        {
            case AxisConstraint.X:
                value = getter();
                value.x = startValue.x + changeValue.x * ease;
                if (options.snapping) value.x = (float)Math.Round(value.x);
                break;
            case AxisConstraint.Y:
                value = getter();
                value.y = startValue.y + changeValue.y * ease;
                if (options.snapping) value.y = (float)Math.Round(value.y);
                break;
            default:
                value = startValue + changeValue * ease;
                if (options.snapping)
                {
                    value.x = (float)Math.Round(value.x);
                    value.y = (float)Math.Round(value.y);
                }
                break;
        }
        setter(value);
    }
    [Rva(0x451f770)] public Vector2Plugin() { return; }
}
