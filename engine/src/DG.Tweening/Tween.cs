using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public abstract partial class Tween : DG.Tweening.Core.ABSSequentiable
{
    public float timeScale;
    public bool isBackwards;
    public bool isInverted;
    public object id;
    public string stringId;
    public int intId;
    public object target;
    public UpdateType updateType;
    public bool isIndependentUpdate;
    public TweenCallback onPlay;
    public TweenCallback onPause;
    public TweenCallback onRewind;
    public TweenCallback onUpdate;
    public TweenCallback onStepComplete;
    public TweenCallback onComplete;
    public TweenCallback onKill;
    public TweenCallback<int> onWaypointChange;
    public bool isFrom;
    public bool isBlendable;
    public bool isRecyclable;
    public bool isSpeedBased;
    public bool autoKill;
    public float duration;
    public int loops;
    public LoopType loopType;
    public float delay;
    public Ease easeType;
    public EaseFunction customEase;
    public float easeOvershootOrAmplitude;
    public float easePeriod;
    public string debugTargetId;
    public Type typeofT1;
    public Type typeofT2;
    public Type typeofTPlugOptions;
    public bool isSequenced;
    public Sequence sequenceParent;
    public int activeId;
    public DG.Tweening.Core.Enums.SpecialStartupMode specialStartupMode;
    public bool creationLocked;
    public bool startupDone;
    public float fullDuration;
    public int completedLoops;
    public bool isPlaying;
    public bool isComplete;
    public float elapsedDelay;
    public bool delayComplete;
    public int miscInt;

    public bool isRelative { get; set; }
    public bool active { get; set; }
    public float fullPosition
    {
        [Rva(0x4501840)] get { throw new NoImpl(0x4501840); }
        [Rva(0x4501930)] set { throw new NoImpl(0x4501930); }
    }
    public bool hasLoops
    {
        [Rva(0x45018e0)] get { throw new NoImpl(0x45018e0); }
    }
    public bool playedOnce { get; set; }
    public float position { get; set; }
    [Rva(0x4501670)] public virtual void Reset() { timeScale=1f; isBackwards=false; id=null; stringId=null; intId=-999; isIndependentUpdate=false; onKill=null; onStepComplete=null; onComplete=null; onUpdate=null; onRewind=null; onPlay=null; onStart=null; onWaypointChange=null; debugTargetId=null; target=null; isFrom=false; isBlendable=false; isSpeedBased=false; duration=0f; loops=1; delay=0f; isRelative=false; customEase=null; isSequenced=false; sequenceParent=null; specialStartupMode=Core.Enums.SpecialStartupMode.None; startupDone=false; playedOnce=false; creationLocked=false; fullDuration=0f; completedLoops=0; position=0f; isPlaying=false; isComplete=false; elapsedDelay=0f; delayComplete=true; miscInt=-1; }
    public abstract bool Validate();
    [Rva(0x55cce0)] public virtual float UpdateDelay(float elapsed) { return 0f; }
    public abstract bool Startup();
    public abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    [Rva(0x45010b0)] public static bool DoGoto(Tween t, float toPosition, int toCompletedLoops, DG.Tweening.Core.Enums.UpdateMode updateMode)
    {
        if (!t.startupDone && !t.Startup()) return true;
        if (!t.playedOnce && updateMode == Core.Enums.UpdateMode.Update)
        {
            t.playedOnce = true;
            if (t.onStart != null)
            {
                OnTweenCallback(t.onStart, t);
                if (!t.active) return true;
            }
            if (t.onPlay != null)
            {
                OnTweenCallback(t.onPlay, t);
                if (!t.active) return true;
            }
        }

        int prevCompletedLoops = t.completedLoops;
        float prevPosition = t.position;
        t.completedLoops = toCompletedLoops;
        bool wasRewound = prevPosition <= 0f && prevCompletedLoops <= 0;
        bool wasComplete = t.isComplete;
        if (t.loops != -1) t.isComplete = toCompletedLoops == t.loops;

        int newCompletedSteps = 0;
        if (updateMode == Core.Enums.UpdateMode.Update)
        {
            if (t.isBackwards)
            {
                if (toCompletedLoops < prevCompletedLoops) newCompletedSteps = prevCompletedLoops - toCompletedLoops;
                else if (toPosition <= 0f && !wasRewound) newCompletedSteps = 1;
                if (wasComplete) --newCompletedSteps;
            }
            else if (toCompletedLoops > prevCompletedLoops)
            {
                newCompletedSteps = toCompletedLoops - prevCompletedLoops;
            }
        }
        else if (t.tweenType == TweenType.Sequence)
        {
            newCompletedSteps = unchecked(prevCompletedLoops - toCompletedLoops);
            if (newCompletedSteps < 0) newCompletedSteps = unchecked(-newCompletedSteps);
        }

        t.position = toPosition;
        if (toPosition > t.duration) t.position = t.duration;
        else if (toPosition <= 0f) t.position = toCompletedLoops > 0 || t.isComplete ? t.duration : 0f;
        bool wasPlaying = t.isPlaying;
        if (wasPlaying)
        {
            t.isPlaying = t.isBackwards ? !(toCompletedLoops == 0 && t.position <= 0f) : !t.isComplete;
        }
        bool useInversePosition = false;
        if ((t.loops == -1 || t.loops > 1) && t.loopType == LoopType.Yoyo)
        {
            useInversePosition = t.position < t.duration ? toCompletedLoops % 2 != 0 : toCompletedLoops % 2 == 0;
        }
        bool rewindStep = !wasRewound &&
            ((t.loopType == LoopType.Restart && toCompletedLoops != prevCompletedLoops &&
              (t.loops == -1 || toCompletedLoops < t.loops)) ||
             (t.position <= 0f && toCompletedLoops <= 0));
        if (t.ApplyTween(prevPosition, prevCompletedLoops, newCompletedSteps, useInversePosition, updateMode,
            rewindStep ? Core.Enums.UpdateNotice.RewindStep : Core.Enums.UpdateNotice.None)) return true;

        if (t.onUpdate != null && updateMode != Core.Enums.UpdateMode.IgnoreOnUpdate)
            OnTweenCallback(t.onUpdate, t);
        if (t.position <= 0f && t.completedLoops <= 0 && !wasRewound && t.onRewind != null)
            OnTweenCallback(t.onRewind, t);
        if (newCompletedSteps > 0 && updateMode == Core.Enums.UpdateMode.Update && t.onStepComplete != null)
        {
            for (int i = 0; i < newCompletedSteps; ++i)
            {
                OnTweenCallback(t.onStepComplete, t);
                if (!t.active) break;
            }
        }
        if (t.isComplete && !wasComplete && updateMode != Core.Enums.UpdateMode.IgnoreOnComplete && t.onComplete != null)
            OnTweenCallback(t.onComplete, t);
        if (wasPlaying && !t.isPlaying && !(t.isComplete && t.autoKill) && t.onPause != null)
            OnTweenCallback(t.onPause, t);
        return t.autoKill && t.isComplete;
    }
    [Rva(0x45014e0)] public static bool OnTweenCallback(TweenCallback callback, Tween t)
    {
        callback();
        return true;
    }
    public static bool OnTweenCallback<T>(TweenCallback<T> callback, Tween t, T param) { throw new NoImpl(0x0); }
    [Rva(0x4501810)] public Tween() { intId=-999; activeId=-1; delayComplete=true; miscInt=-1; }
}
