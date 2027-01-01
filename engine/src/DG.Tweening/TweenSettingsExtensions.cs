using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public static partial class TweenSettingsExtensions
{
    public static T SetAutoKill<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T SetAutoKill<T>(T t, bool autoKillOnCompletion) where T : Tween { throw new NoImpl(0x0); }
    public static T SetId<T>(T t, object objectId) where T : Tween { throw new NoImpl(0x0); }
    public static T SetId<T>(T t, string stringId) where T : Tween { throw new NoImpl(0x0); }
    public static T SetId<T>(T t, int intId) where T : Tween { throw new NoImpl(0x0); }
    public static T SetLink<T>(T t, GameObject gameObject) where T : Tween { throw new NoImpl(0x0); }
    public static T SetLink<T>(T t, GameObject gameObject, LinkBehaviour behaviour) where T : Tween { throw new NoImpl(0x0); }
    public static T SetTarget<T>(T t, object target) where T : Tween
    {
        if (t == null || !t.active) return t;
        if (DOTween.debugStoreTargetId)
        {
            var obj = target as UnityEngine.Object;
            t.debugTargetId = obj != null ? obj.name : target.ToString();
        }
        t.target = target;
        return t;
    }
    public static T SetLoops<T>(T t, int loops) where T : Tween { if(t==null)return t;throw new NoImpl(0x0); }
    public static T SetLoops<T>(T t, int loops, LoopType loopType) where T : Tween { throw new NoImpl(0x0); }
    public static T SetEase<T>(T t, Ease ease) where T : Tween
    {
        if (t == null || !t.active) return t;
        t.easeType = ease;
        if (Core.Easing.EaseManager.IsFlashEase(ease)) t.easeOvershootOrAmplitude = (int)t.easeOvershootOrAmplitude;
        t.customEase = null;
        return t;
    }
    public static T SetEase<T>(T t, Ease ease, float overshoot) where T : Tween
    {
        if (t == null || !t.active) return t;
        t.easeType = ease;
        t.easeOvershootOrAmplitude = Core.Easing.EaseManager.IsFlashEase(ease) ? (int)overshoot : overshoot;
        t.customEase = null;
        return t;
    }
    public static T SetEase<T>(T t, Ease ease, float amplitude, float period) where T : Tween
    {
        if (t == null || !t.active) return t;
        t.easeType = ease;
        t.easeOvershootOrAmplitude = Core.Easing.EaseManager.IsFlashEase(ease) ? (int)amplitude : amplitude;
        t.easePeriod = period;
        t.customEase = null;
        return t;
    }
    public static T SetEase<T>(T t, AnimationCurve animCurve) where T : Tween
    {
        if (t == null || !t.active) return t;
        t.easeType = Ease.INTERNAL_Custom;
        t.customEase = new Core.Easing.EaseCurve(animCurve).Evaluate;
        return t;
    }
    public static T SetEase<T>(T t, EaseFunction customEase) where T : Tween
    {
        if (t == null || !t.active) return t;
        t.easeType = Ease.INTERNAL_Custom;
        t.customEase = customEase;
        return t;
    }
    public static T SetRecyclable<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T SetRecyclable<T>(T t, bool recyclable) where T : Tween { throw new NoImpl(0x0); }
    public static T SetUpdate<T>(T t, bool isIndependentUpdate) where T : Tween
    {
        if (t != null && t.active) Core.TweenManager.SetUpdateType(t, DOTween.defaultUpdateType, isIndependentUpdate);
        return t;
    }
    public static T SetUpdate<T>(T t, UpdateType updateType) where T : Tween
    {
        if (t != null && t.active) Core.TweenManager.SetUpdateType(t, updateType, DOTween.defaultTimeScaleIndependent);
        return t;
    }
    public static T SetUpdate<T>(T t, UpdateType updateType, bool isIndependentUpdate) where T : Tween
    {
        if (t != null && t.active) Core.TweenManager.SetUpdateType(t, updateType, isIndependentUpdate);
        return t;
    }
    public static T SetInverted<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T SetInverted<T>(T t, bool inverted) where T : Tween { throw new NoImpl(0x0); }
    public static T OnStart<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnPlay<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnPause<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnRewind<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnUpdate<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnStepComplete<T>(T t, TweenCallback action) where T : Tween { throw new NoImpl(0x0); }
    public static T OnComplete<T>(T t, TweenCallback action) where T : Tween
    {
        if (t != null && t.active) t.onComplete = action;
        return t;
    }
    public static T OnKill<T>(T t, TweenCallback action) where T : Tween
    {
        if (t != null && t.active) t.onKill = action;
        return t;
    }
    public static T OnWaypointChange<T>(T t, TweenCallback<int> action) where T : Tween { throw new NoImpl(0x0); }
    public static T SetAs<T>(T t, Tween asTween) where T : Tween { throw new NoImpl(0x0); }
    public static T SetAs<T>(T t, TweenParams tweenParams) where T : Tween { throw new NoImpl(0x0); }
    [Rva(0x44ffbc0)] public static Sequence Append(Sequence s, Tween t)
    {
        if (s == null) Core.Debugger.Sequence.LogAddToNullSequence();
        else if (!s.active) Core.Debugger.Sequence.LogAddToInactiveSequence();
        else if (s.creationLocked) Core.Debugger.Sequence.LogAddToLockedSequence();
        else if (t == null) Core.Debugger.Sequence.LogAddNullTween();
        else if (!t.active) Core.Debugger.Sequence.LogAddInactiveTween(t);
        else if (t.isSequenced) Core.Debugger.Sequence.LogAddAlreadySequencedTween(t);
        else Sequence.DoInsert(s, t, s.duration);
        return s;
    }
    [Rva(0x4500280)] public static Sequence Prepend(Sequence s, Tween t) { throw new NoImpl(0x4500280); }
    [Rva(0x4500040)] public static Sequence Join(Sequence s, Tween t) { throw new NoImpl(0x4500040); }
    [Rva(0x44fff10)] public static Sequence Insert(Sequence s, float atPosition, Tween t) { throw new NoImpl(0x44fff10); }
    [Rva(0x44ffb40)] public static Sequence AppendInterval(Sequence s, float interval) { throw new NoImpl(0x44ffb40); }
    [Rva(0x4500170)] public static Sequence PrependInterval(Sequence s, float interval) { throw new NoImpl(0x4500170); }
    [Rva(0x44ffad0)] public static Sequence AppendCallback(Sequence s, TweenCallback callback) { throw new NoImpl(0x44ffad0); }
    [Rva(0x4500100)] public static Sequence PrependCallback(Sequence s, TweenCallback callback) { throw new NoImpl(0x4500100); }
    [Rva(0x44fffd0)] public static Sequence JoinCallback(Sequence s, TweenCallback callback) { throw new NoImpl(0x44fffd0); }
    [Rva(0x44ffea0)] public static Sequence InsertCallback(Sequence s, float atPosition, TweenCallback callback) { throw new NoImpl(0x44ffea0); }
    [Rva(0x4501010)] public static bool ValidateAddToSequence(Sequence s, Tween t, bool ignoreTween) { throw new NoImpl(0x4501010); }
    public static T From<T>(T t) where T : Tweener { throw new NoImpl(0x0); }
    public static T From<T>(T t, bool isRelative) where T : Tweener { throw new NoImpl(0x0); }
    public static T From<T>(T t, bool setImmediately, bool isRelative) where T : Tweener { throw new NoImpl(0x0); }
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> From<T1, T2, TPlugOptions>(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 fromValue, bool setImmediately, bool isRelative) where TPlugOptions : struct, DG.Tweening.Plugins.Options.IPlugOptions { throw new NoImpl(0x0); }
    [Rva(0x44ffc80)] public static DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> From(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t, float fromAlphaValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x44ffc80); }
    [Rva(0x44ffd40)] public static DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> From(DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, float fromValue, bool setImmediately, bool isRelative) { throw new NoImpl(0x44ffd40); }
    [Rva(0x44ffdf0)] public static DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.CircleOptions> From(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.CircleOptions> t, float fromValueDegrees, bool setImmediately, bool isRelative) { throw new NoImpl(0x44ffdf0); }
    public static T SetDelay<T>(T t, float delay) where T : Tween // 0x489d2e0
    {
        if (t == null || !t.active || t.creationLocked) return t;
        if (t.tweenType == TweenType.Sequence) { PrependInterval(t as Sequence, delay); return t; }
        t.delay = delay; t.delayComplete = delay <= 0f; return t;
    }
    public static T SetDelay<T>(T t, float delay, bool asPrependedIntervalIfSequence) where T : Tween // 0x489d220
    {
        if (t == null || !t.active || t.creationLocked) return t;
        if (t.tweenType == TweenType.Sequence && asPrependedIntervalIfSequence) { PrependInterval(t as Sequence, delay); return t; }
        t.delay = delay; t.delayComplete = delay <= 0f; return t;
    }
    public static T SetRelative<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T SetRelative<T>(T t, bool isRelative) where T : Tween { throw new NoImpl(0x0); }
    public static T SetSpeedBased<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T SetSpeedBased<T>(T t, bool isSpeedBased) where T : Tween { throw new NoImpl(0x0); }
    [Rva(0x4500c00)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, bool snapping) { throw new NoImpl(0x4500c00); }
    [Rva(0x4500a20)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping) { throw new NoImpl(0x4500a20); }
    [Rva(0x4500c50)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping) { throw new NoImpl(0x4500c50); }
    [Rva(0x4500bc0)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping) { throw new NoImpl(0x4500bc0); }
    [Rva(0x4500be0)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector3, Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping) { throw new NoImpl(0x4500be0); }
    [Rva(0x45009e0)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector4, Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping) { throw new NoImpl(0x45009e0); }
    [Rva(0x45009c0)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector4, Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, AxisConstraint axisConstraint, bool snapping) { throw new NoImpl(0x45009c0); }
    [Rva(0x4500a40)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Quaternion, Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, bool useShortest360Route) { throw new NoImpl(0x4500a40); }
    [Rva(0x4500a00)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Color, Color, DG.Tweening.Plugins.Options.ColorOptions> t, bool alphaOnly) { throw new NoImpl(0x4500a00); }
    [Rva(0x4500a00)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Rect, Rect, DG.Tweening.Plugins.Options.RectOptions> t, bool snapping) { throw new NoImpl(0x4500a00); }
    [Rva(0x4500a60)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t, bool richTextEnabled, ScrambleMode scrambleMode, string scrambleChars) { throw new NoImpl(0x4500a60); }
    [Rva(0x4500a20)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, bool snapping) { throw new NoImpl(0x4500a20); }
    [Rva(0x4500c50)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector3, Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, AxisConstraint axisConstraint, bool snapping) { throw new NoImpl(0x4500c50); }
    [Rva(0x4500b90)] public static Tweener SetOptions(DG.Tweening.Core.TweenerCore<Vector2, Vector2, DG.Tweening.Plugins.CircleOptions> t, float endValueDegrees, bool relativeCenter, bool snapping) { throw new NoImpl(0x4500b90); }
    [Rva(0x4500c20)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetOptions(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, AxisConstraint lockPosition, AxisConstraint lockRotation) { throw new NoImpl(0x4500c20); }
    [Rva(0x4500b60)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetOptions(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, bool closePath, AxisConstraint lockPosition, AxisConstraint lockRotation) { throw new NoImpl(0x4500b60); }
    [Rva(0x4500640)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, Vector3 lookAtPosition, Vector3? forwardDirection, Vector3? up) { throw new NoImpl(0x4500640); }
    [Rva(0x4500790)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, Vector3 lookAtPosition, bool stableZRotation) { throw new NoImpl(0x4500790); }
    [Rva(0x4500560)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, Transform lookAtTransform, Vector3? forwardDirection, Vector3? up) { throw new NoImpl(0x4500560); }
    [Rva(0x4500800)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, Transform lookAtTransform, bool stableZRotation) { throw new NoImpl(0x4500800); }
    [Rva(0x45006b0)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, float lookAhead, Vector3? forwardDirection, Vector3? up) { throw new NoImpl(0x45006b0); }
    [Rva(0x4500490)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, float lookAhead, bool stableZRotation) { throw new NoImpl(0x4500490); }
    [Rva(0x45008f0)] public static DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, DG.Tweening.Plugins.Options.OrientType orientType, Vector3 lookAtPosition, Transform lookAtTransform, float lookAhead, Vector3? forwardDirection, Vector3? up, bool stableZRotation) { throw new NoImpl(0x45008f0); }
    [Rva(0x4500c70)] public static void SetPathForwardDirection(DG.Tweening.Core.TweenerCore<Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, Vector3? forwardDirection, Vector3? up) { throw new NoImpl(0x4500c70); }
}
