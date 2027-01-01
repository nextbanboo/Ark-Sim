using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Core;

public partial class TweenerCore<T1, T2, TPlugOptions> : Tweener where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
{
    public T2 startValue;
    public T2 endValue;
    public T2 changeValue;
    public TPlugOptions plugOptions;
    public DOGetter<T1> getter;
    public DOSetter<T1> setter;
    public DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin;
    public const string _TxtCantChangeSequencedValues = "You cannot change the values of a tween contained inside a Sequence";
    public Type _colorType;
    public Type _color32Type;

    public TweenerCore()
    {
        _colorType = typeof(Color);
        _color32Type = typeof(Color32);
        typeofT1 = typeof(T1);
        typeofT2 = typeof(T2);
        typeofTPlugOptions = typeof(TPlugOptions);
        tweenType = TweenType.Tweener;
        Reset();
    }
    public override Tweener ChangeStartValue(object newStartValue, float newDuration) { throw new NoImpl(0x0); }
    public override Tweener ChangeEndValue(object newEndValue, bool snapStartValue) { throw new NoImpl(0x0); }
    public override Tweener ChangeEndValue(object newEndValue, float newDuration, bool snapStartValue) { throw new NoImpl(0x0); }
    public override Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration) { throw new NoImpl(0x0); }
    public TweenerCore<T1, T2, TPlugOptions> ChangeStartValue(T2 newStartValue, float newDuration) { throw new NoImpl(0x0); }
    public TweenerCore<T1, T2, TPlugOptions> ChangeEndValue(T2 newEndValue, bool snapStartValue) { throw new NoImpl(0x0); }
    public TweenerCore<T1, T2, TPlugOptions> ChangeEndValue(T2 newEndValue, float newDuration, bool snapStartValue) { throw new NoImpl(0x0); }
    public TweenerCore<T1, T2, TPlugOptions> ChangeValues(T2 newStartValue, T2 newEndValue, float newDuration) { throw new NoImpl(0x0); }
    public override Tweener SetFrom(bool relative) { throw new NoImpl(0x0); }
    public Tweener SetFrom(T2 fromValue, bool setImmediately, bool relative) { throw new NoImpl(0x0); }
    public sealed override void Reset()
    {
        base.Reset();
        if (tweenPlugin != null) tweenPlugin.Reset(this);
        plugOptions.Reset();
        getter = null;
        setter = null;
        hasManuallySetStartValue = false;
        isFromAllowed = true;
    }
    public override bool Validate() { throw new NoImpl(0x0); }
    public bool ValidateChangeValueType(Type newType, out bool isColor32ToColor) { throw new NoImpl(0x0); }
    public override float UpdateDelay(float elapsed) { return DoUpdateDelay(this, elapsed); }
    public override bool Startup() { return Tweener.DoStartup(this); }
    public override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice)
    {
        if (isInverted) useInversePosition = !useInversePosition;
        float elapsed = useInversePosition ? duration - position : position;
        tweenPlugin.EvaluateAndApply(plugOptions, this, isRelative, getter, setter, elapsed,
            startValue, changeValue, duration, useInversePosition, newCompletedSteps, updateNotice);
        return false;
    }
}
