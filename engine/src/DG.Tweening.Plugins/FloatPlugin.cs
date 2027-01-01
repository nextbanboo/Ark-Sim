using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins;

public partial class FloatPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<float, float, DG.Tweening.Plugins.Options.FloatOptions>
{
    [Rva(0x527f60)] public override void Reset(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t) { }
    [Rva(0x4512a20)] public override void SetFrom(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, bool isRelative) { throw new NoImpl(0x4512a20); }
    [Rva(0x4512b10)] public override void SetFrom(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, float fromValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x4512b10); }
    [Rva(0x45124a0)] public override float ConvertToStartValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, float value) { return value; }
    [Rva(0x4512c10)] public override void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t) { t.endValue += t.startValue; }
    [Rva(0x45129f0)] public override void SetChangeValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t) { t.changeValue=t.endValue-t.startValue; }
    [Rva(0x45129d0)] public override float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.FloatOptions options, float unitsXSecond, float changeValue) { throw new NoImpl(0x45129d0); }
    [Rva(0x4512800)] public override void EvaluateAndApply(DG.Tweening.Plugins.Options.FloatOptions options, Tween t, bool isRelative, DG.Tweening.Core.DOGetter<float> getter, DG.Tweening.Core.DOSetter<float> setter, float elapsed, float startValue, float changeValue, float duration, bool usingInversePosition, int newCompletedSteps, DG.Tweening.Core.Enums.UpdateNotice updateNotice)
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
        float value = startValue + changeValue * ease;
        setter(options.snapping ? (float)Math.Round(value) : value);
    }
    [Rva(0x4512c40)] public FloatPlugin() { return; }
}
