using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public static partial class TweenExtensions
{
    [Rva(0x44fc770)] public static void Complete(Tween t) { throw new NoImpl(0x44fc770); }
    [Rva(0x44fc8b0)] public static void Complete(Tween t, bool withCallbacks) { throw new NoImpl(0x44fc8b0); }
    [Rva(0x44fcc80)] public static void Done(Tween t) { throw new NoImpl(0x44fcc80); }
    [Rva(0x44fd140)] public static void Flip(Tween t) { throw new NoImpl(0x44fd140); }
    [Rva(0x44fd270)] public static void ForceInit(Tween t) { throw new NoImpl(0x44fd270); }
    [Rva(0x44fd730)] public static void Goto(Tween t, float to, bool andPlay) { throw new NoImpl(0x44fd730); }
    [Rva(0x44fd710)] public static void GotoWithCallbacks(Tween t, float to, bool andPlay) { throw new NoImpl(0x44fd710); }
    [Rva(0x44fcae0)] public static void DoGoto(Tween t, float to, bool andPlay, bool withCallbacks) { throw new NoImpl(0x44fcae0); }
    [Rva(0x44fd9e0)] public static void Kill(Tween t, bool complete)
    {
        if (!DOTween.initialized || t == null || !t.active) return;
        if (t.isSequenced)
        {
            if (Core.Debugger.logPriority > 1) Core.Debugger.LogNestedTween(t);
            return;
        }
        if (complete)
        {
            Core.TweenManager.Complete(t, true, Core.Enums.UpdateMode.Goto);
            if (t.autoKill && t.loops >= 0) return;
        }
        if (Core.TweenManager.isUpdateLoop) t.active = false;
        else Core.TweenManager.Despawn(t, true);
    }
    [Rva(0x44fdba0)] public static void ManualUpdate(Tween t, float deltaTime, float unscaledDeltaTime) { throw new NoImpl(0x44fdba0); }
    public static T Pause<T>(T t) where T : Tween { throw new NoImpl(0x0); }
    public static T Play<T>(T t) where T : Tween
    {
        if (t == null)
        {
            if (Core.Debugger.logPriority > 1) Core.Debugger.LogNullTween(null);
        }
        else if (!t.active)
        {
            if (Core.Debugger.logPriority > 1) Core.Debugger.LogInvalidTween(t);
        }
        else if (t.isSequenced)
        {
            if (Core.Debugger.logPriority > 1) Core.Debugger.LogNestedTween(t);
        }
        else Core.TweenManager.Play(t);
        return t;
    }
    [Rva(0x44fe330)] public static void PlayBackwards(Tween t) { throw new NoImpl(0x44fe330); }
    [Rva(0x44fe460)] public static void PlayForward(Tween t) { throw new NoImpl(0x44fe460); }
    [Rva(0x44fe590)] public static void Restart(Tween t, bool includeDelay, float changeDelayTo) { throw new NoImpl(0x44fe590); }
    [Rva(0x44fe700)] public static void Rewind(Tween t, bool includeDelay) { throw new NoImpl(0x44fe700); }
    [Rva(0x44fe850)] public static void SmoothRewind(Tween t) { throw new NoImpl(0x44fe850); }
    [Rva(0x44fe980)] public static void TogglePause(Tween t) { throw new NoImpl(0x44fe980); }
    [Rva(0x44fd3a0)] public static void GotoWaypoint(Tween t, int waypointIndex, bool andPlay) { throw new NoImpl(0x44fd3a0); }
    [Rva(0x44feab0)] public static YieldInstruction WaitForCompletion(Tween t) { throw new NoImpl(0x44feab0); }
    [Rva(0x44fee50)] public static YieldInstruction WaitForRewind(Tween t) { throw new NoImpl(0x44fee50); }
    [Rva(0x44fec80)] public static YieldInstruction WaitForKill(Tween t) { throw new NoImpl(0x44fec80); }
    [Rva(0x44feb90)] public static YieldInstruction WaitForElapsedLoops(Tween t, int elapsedLoops) { throw new NoImpl(0x44feb90); }
    [Rva(0x44fed60)] public static YieldInstruction WaitForPosition(Tween t, float position) { throw new NoImpl(0x44fed60); }
    [Rva(0x44fef30)] public static Coroutine WaitForStart(Tween t) { throw new NoImpl(0x44fef30); }
    [Rva(0x44fca00)] public static int CompletedLoops(Tween t) { throw new NoImpl(0x44fca00); }
    [Rva(0x44fca70)] public static float Delay(Tween t) { throw new NoImpl(0x44fca70); }
    [Rva(0x44fce80)] public static float ElapsedDelay(Tween t) { throw new NoImpl(0x44fce80); }
    [Rva(0x44fcdd0)] public static float Duration(Tween t, bool includeLoops) { throw new NoImpl(0x44fcdd0); }
    [Rva(0x44fd0a0)] public static float Elapsed(Tween t, bool includeLoops) { throw new NoImpl(0x44fd0a0); }
    [Rva(0x44fcfc0)] public static float ElapsedPercentage(Tween t, bool includeLoops) { throw new NoImpl(0x44fcfc0); }
    [Rva(0x44fcef0)] public static float ElapsedDirectionalPercentage(Tween t) { throw new NoImpl(0x44fcef0); }
    [Rva(0x44fd750)] public static bool IsActive(Tween t) { return t != null && t.active; }
    [Rva(0x44fd760)] public static bool IsBackwards(Tween t) { throw new NoImpl(0x44fd760); }
    [Rva(0x44fd8b0)] public static bool IsLoopingOrExecutingBackwards(Tween t) { throw new NoImpl(0x44fd8b0); }
    [Rva(0x44fd7d0)] public static bool IsComplete(Tween t) { throw new NoImpl(0x44fd7d0); }
    [Rva(0x44fd840)] public static bool IsInitialized(Tween t) { throw new NoImpl(0x44fd840); }
    [Rva(0x44fd970)] public static bool IsPlaying(Tween t) { throw new NoImpl(0x44fd970); }
    [Rva(0x44fdb30)] public static int Loops(Tween t) { throw new NoImpl(0x44fdb30); }
    [Rva(0x44fdf00)] public static Vector3 PathGetPoint(Tween t, float pathPercentage) { throw new NoImpl(0x44fdf00); }
    [Rva(0x44fdd10)] public static Vector3[] PathGetDrawPoints(Tween t, int subdivisionsXSegment) { throw new NoImpl(0x44fdd10); }
    [Rva(0x44fe140)] public static float PathLength(Tween t) { throw new NoImpl(0x44fe140); }
}
