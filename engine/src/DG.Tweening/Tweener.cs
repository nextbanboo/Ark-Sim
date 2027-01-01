using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public abstract partial class Tweener : Tween
{
    public bool hasManuallySetStartValue;
    public bool isFromAllowed;

    [Rva(0x4501980)] public Tweener() { isFromAllowed=true; }
    public abstract Tweener ChangeStartValue(object newStartValue, float newDuration);
    public abstract Tweener ChangeEndValue(object newEndValue, float newDuration, bool snapStartValue);
    public abstract Tweener ChangeEndValue(object newEndValue, bool snapStartValue);
    public abstract Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration);
    public abstract Tweener SetFrom(bool relative);
    public static bool Setup<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        if (plugin != null) t.tweenPlugin = plugin;
        else if (t.tweenPlugin == null)
        {
            t.tweenPlugin = Plugins.Core.PluginsManager.GetDefaultPlugin<T1, T2, TPlugOptions>();
            if (t.tweenPlugin == null)
            {
                Core.Debugger.LogError("No suitable plugin found for this type", null);
                return false;
            }
        }
        t.getter = getter;
        t.setter = setter;
        t.endValue = endValue;
        t.duration = duration;
        t.autoKill = DOTween.defaultAutoKill;
        t.isRecyclable = DOTween.defaultRecyclable;
        t.easeType = DOTween.defaultEaseType;
        t.easeOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
        t.easePeriod = DOTween.defaultEasePeriod;
        t.loopType = DOTween.defaultLoopType;
        t.isPlaying = DOTween.defaultAutoPlay == AutoPlay.All || DOTween.defaultAutoPlay == AutoPlay.AutoPlayTweeners;
        return true;
    }
    public static float DoUpdateDelay<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, float elapsed) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { if (elapsed > t.delay) { t.elapsedDelay = t.delay; t.delayComplete = true; return elapsed - t.delay; } t.elapsedDelay = elapsed; return 0f; } // 0x48ad120
    public static bool DoStartup<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        t.startupDone = true;
        if (t.specialStartupMode != Core.Enums.SpecialStartupMode.None && !DOStartupSpecials(t)) return false;
        if (!t.hasManuallySetStartValue)
        {
            if (t.isFrom)
            {
                t.tweenPlugin.SetFrom(t, t.isRelative && !t.isBlendable);
                t.isRelative = false;
            }
            else t.startValue = t.tweenPlugin.ConvertToStartValue(t, t.getter());
        }
        if (t.isRelative) t.tweenPlugin.SetRelativeEndValue(t);
        t.tweenPlugin.SetChangeValue(t);
        DOStartupDurationBased(t);
        if (t.duration <= 0f) t.easeType = Ease.INTERNAL_Zero;
        return true;
    }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeStartValue<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, float newDuration) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeEndValue<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newEndValue, float newDuration, bool snapStartValue) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeValues<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, T2 newEndValue, float newDuration) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    public static bool DOStartupSpecials<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    public static void DOStartupDurationBased<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions
    {
        if (t.isSpeedBased)
            t.duration = t.tweenPlugin.GetSpeedBasedDuration(t.plugOptions, t.duration, t.changeValue);
        t.fullDuration = t.loops > -1 ? t.loops * t.duration : float.PositiveInfinity;
    }
}
