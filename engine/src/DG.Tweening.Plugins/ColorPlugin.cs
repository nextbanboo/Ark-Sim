using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins;

public partial class ColorPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<Color, Color, DG.Tweening.Plugins.Options.ColorOptions>
{
    [Rva(0x527f60)] public override void Reset(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t) { }
    [Rva(0x450e670)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t, bool isRelative) { throw new NoImpl(0x450e670); }
    [Rva(0x450e7d0)] public override void SetFrom(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t, Color fromValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x450e7d0); }
    [Rva(0x450e2b0)] public override Color ConvertToStartValue(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t, Color value) { return value; }
    [Rva(0x450e9e0)] public override void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t) { t.endValue += t.startValue; }
    [Rva(0x450e5f0)] public override void SetChangeValue(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t) { t.changeValue = t.endValue - t.startValue; }
    [Rva(0x450dd10)] public override float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.ColorOptions options, float unitsXSecond, Color changeValue) { throw new NoImpl(0x450dd10); }
    [Rva(0x450e2c0)] public override void EvaluateAndApply(DG.Tweening.Plugins.Options.ColorOptions options, Tween t, bool isRelative, DG.Tweening.Core.DOGetter<Color> getter, DG.Tweening.Core.DOSetter<Color> setter, float elapsed, Color startValue, Color changeValue, float duration, bool usingInversePosition, int newCompletedSteps, DG.Tweening.Core.Enums.UpdateNotice updateNotice)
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
        if (options.alphaOnly)
        {
            var value = getter();
            value.a = startValue.a + changeValue.a * ease;
            setter(value);
        }
        else setter(startValue + changeValue * ease);
    }
    [Rva(0x450ea60)] public ColorPlugin() { throw new NoImpl(0x450ea60); }
}
