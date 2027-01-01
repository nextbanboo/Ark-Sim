using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public partial class TweenParams
{
    public static TweenParams Params;
    public object id;
    public string stringId;
    public int intId;
    public object target;
    public UpdateType updateType;
    public bool isIndependentUpdate;
    public TweenCallback onStart;
    public TweenCallback onPlay;
    public TweenCallback onRewind;
    public TweenCallback onUpdate;
    public TweenCallback onStepComplete;
    public TweenCallback onComplete;
    public TweenCallback onKill;
    public TweenCallback<int> onWaypointChange;
    public bool isRecyclable;
    public bool isSpeedBased;
    public bool autoKill;
    public int loops;
    public LoopType loopType;
    public float delay;
    public bool isRelative;
    public Ease easeType;
    public EaseFunction customEase;
    public float easeOvershootOrAmplitude;
    public float easePeriod;

    [Rva(0x44ff8f0)] public TweenParams() { throw new NoImpl(0x44ff8f0); }
    [Rva(0x44ff010)] public TweenParams Clear() { throw new NoImpl(0x44ff010); }
    [Rva(0x44ff2e0)] public TweenParams SetAutoKill(bool autoKillOnCompletion) { throw new NoImpl(0x44ff2e0); }
    [Rva(0x44ff520)] public TweenParams SetId(object objectId) { id=objectId; return this; }
    [Rva(0x19d7da0)] public TweenParams SetId(string stringId) { this.stringId=stringId; return this; }
    [Rva(0x44ff540)] public TweenParams SetId(int intId) { this.intId=intId; return this; }
    [Rva(0x44ff610)] public TweenParams SetTarget(object target) { throw new NoImpl(0x44ff610); }
    [Rva(0x44ff550)] public TweenParams SetLoops(int loops, LoopType? loopType) { throw new NoImpl(0x44ff550); }
    [Rva(0x44ff3d0)] public TweenParams SetEase(Ease ease, float? overshootOrAmplitude, float? period) { throw new NoImpl(0x44ff3d0); }
    [Rva(0x44ff300)] public TweenParams SetEase(AnimationCurve animCurve) { throw new NoImpl(0x44ff300); }
    [Rva(0x44ff4f0)] public TweenParams SetEase(EaseFunction customEase) { throw new NoImpl(0x44ff4f0); }
    [Rva(0x44ff5e0)] public TweenParams SetRecyclable(bool recyclable) { throw new NoImpl(0x44ff5e0); }
    [Rva(0x44ff640)] public TweenParams SetUpdate(bool isIndependentUpdate) { throw new NoImpl(0x44ff640); }
    [Rva(0x44ff630)] public TweenParams SetUpdate(UpdateType updateType, bool isIndependentUpdate) { throw new NoImpl(0x44ff630); }
    [Rva(0x44ff260)] public TweenParams OnStart(TweenCallback action) { throw new NoImpl(0x44ff260); }
    [Rva(0x44ff220)] public TweenParams OnPlay(TweenCallback action) { throw new NoImpl(0x44ff220); }
    [Rva(0x44ff240)] public TweenParams OnRewind(TweenCallback action) { throw new NoImpl(0x44ff240); }
    [Rva(0x44ff2a0)] public TweenParams OnUpdate(TweenCallback action) { throw new NoImpl(0x44ff2a0); }
    [Rva(0x44ff280)] public TweenParams OnStepComplete(TweenCallback action) { throw new NoImpl(0x44ff280); }
    [Rva(0x44ff1e0)] public TweenParams OnComplete(TweenCallback action) { throw new NoImpl(0x44ff1e0); }
    [Rva(0x44ff200)] public TweenParams OnKill(TweenCallback action) { throw new NoImpl(0x44ff200); }
    [Rva(0x44ff2c0)] public TweenParams OnWaypointChange(TweenCallback<int> action) { throw new NoImpl(0x44ff2c0); }
    [Rva(0x44ff2f0)] public TweenParams SetDelay(float delay) { throw new NoImpl(0x44ff2f0); }
    [Rva(0x44ff5f0)] public TweenParams SetRelative(bool isRelative) { throw new NoImpl(0x44ff5f0); }
    [Rva(0x44ff600)] public TweenParams SetSpeedBased(bool isSpeedBased) { throw new NoImpl(0x44ff600); }
    static TweenParams() { } // .cctor 0x44ff6b0: static data is imported from original memory
}
