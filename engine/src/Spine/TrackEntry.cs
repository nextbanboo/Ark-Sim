using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class TrackEntry : Pool<TrackEntry>.IPoolable
{
    public Animation animation;
    public TrackEntry next;
    public TrackEntry mixingFrom;
    public TrackEntry mixingTo;
    public AnimationState.TrackEntryDelegate Start;
    public AnimationState.TrackEntryDelegate Interrupt;
    public AnimationState.TrackEntryDelegate End;
    public AnimationState.TrackEntryDelegate Dispose;
    public AnimationState.TrackEntryDelegate Complete;
    public AnimationState.TrackEntryEventDelegate Event;
    public int trackIndex;
    public bool loop;
    public bool holdPrevious;
    public float eventThreshold;
    public float attachmentThreshold;
    public float drawOrderThreshold;
    public float animationStart;
    public float animationEnd;
    public float animationLast;
    public float nextAnimationLast;
    public float delay;
    public float trackTime;
    public float trackLast;
    public float nextTrackLast;
    public float trackEnd;
    public float timeScale;
    public float alpha;
    public float mixTime;
    public float mixDuration;
    public float interruptAlpha;
    public float totalAlpha;
    public MixBlend mixBlend;
    public ExposedList<int> timelineMode;
    public ExposedList<TrackEntry> timelineHoldMix;
    public ExposedList<float> timelinesRotation;

    public int TrackIndex
    {
        [Rva(0x2baece0)] get { return trackIndex; }
    }
    public Animation Animation
    {
        [Rva(0x52e660)] get { return animation; }
    }
    public bool Loop
    {
        [Rva(0x638e4c0)] get { return loop; }
        [Rva(0x64372e0)] set { throw new NoImpl(0x64372e0); }
    }
    public float Delay
    {
        [Rva(0x5925310)] get { return delay; }
        [Rva(0x5925380)] set { throw new NoImpl(0x5925380); }
    }
    public float TrackTime
    {
        [Rva(0x85c960)] get { return trackTime; }
        [Rva(0x6437310)] set { throw new NoImpl(0x6437310); }
    }
    public float TrackEnd
    {
        [Rva(0x6436ee0)] get { return trackEnd; }
        [Rva(0x6437300)] set { throw new NoImpl(0x6437300); }
    }
    public float AnimationStart
    {
        [Rva(0x18b7470)] get { return animationStart; }
        [Rva(0x18b7900)] set { throw new NoImpl(0x18b7900); }
    }
    public float AnimationEnd
    {
        [Rva(0x2887c30)] get { return animationEnd; }
        [Rva(0x6434de0)] set { throw new NoImpl(0x6434de0); }
    }
    public float AnimationLast
    {
        [Rva(0x18b7490)] get { return animationLast; }
        [Rva(0x64372c0)] set { animationLast=value; nextAnimationLast=value; }
    }
    public float NextAnimationLast
    {
        [Rva(0x18b7480)] get { return nextAnimationLast; }
    }
    public float AnimationTime
    {
        [Rva(0x6436de0)] get { if (!loop) { float t=animationStart+trackTime; return t<animationEnd || float.IsNaN(t) ? t : animationEnd; } float duration=animationEnd-animationStart; return duration==0f ? animationStart : trackTime%duration+animationStart; }
    }
    public float TimeScale
    {
        [Rva(0x6436ed0)] get { return timeScale; }
        [Rva(0x64372f0)] set { throw new NoImpl(0x64372f0); }
    }
    public float Alpha
    {
        [Rva(0x1d59690)] get { return alpha; }
        [Rva(0x64372b0)] set { throw new NoImpl(0x64372b0); }
    }
    public float EventThreshold
    {
        [Rva(0x18b7360)] get { return eventThreshold; }
        [Rva(0x18b7880)] set { throw new NoImpl(0x18b7880); }
    }
    public float AttachmentThreshold
    {
        [Rva(0x642c6e0)] get { return attachmentThreshold; }
        [Rva(0x642cb50)] set { throw new NoImpl(0x642cb50); }
    }
    public float DrawOrderThreshold
    {
        [Rva(0x16f72e0)] get { return drawOrderThreshold; }
        [Rva(0x179d7d0)] set { throw new NoImpl(0x179d7d0); }
    }
    public TrackEntry Next
    {
        [Rva(0x523c50)] get { return next; }
    }
    public bool IsComplete
    {
        [Rva(0x6436eb0)] get { return trackTime>=animationEnd-animationStart; }
    }
    public float MixTime
    {
        [Rva(0x6434ce0)] get { return mixTime; }
        [Rva(0x6434e10)] set { throw new NoImpl(0x6434e10); }
    }
    public float MixDuration
    {
        [Rva(0x6434d00)] get { return mixDuration; }
        [Rva(0x6434e30)] set { throw new NoImpl(0x6434e30); }
    }
    public MixBlend MixBlend
    {
        [Rva(0xb408f0)] get { return mixBlend; }
        [Rva(0xb409c0)] set { throw new NoImpl(0xb409c0); }
    }
    public TrackEntry MixingFrom
    {
        [Rva(0x523c40)] get { return mixingFrom; }
    }
    public TrackEntry MixingTo
    {
        [Rva(0x5222c0)] get { return mixingTo; }
    }
    public bool HoldPrevious
    {
        [Rva(0x638e460)] get { return holdPrevious; }
        [Rva(0x64372d0)] set { throw new NoImpl(0x64372d0); }
    }
    [Rva(0x4004830)] public void OnStart() { Start?.Invoke(this); }
    [Rva(0x64366d0)] public void OnInterrupt() { Interrupt?.Invoke(this); }
    [Rva(0x6436680)] public void OnEnd() { End?.Invoke(this); }
    [Rva(0x3f5e740)] public void OnDispose() { Dispose?.Invoke(this); }
    [Rva(0x6436660)] public void OnComplete() { Complete?.Invoke(this); }
    [Rva(0x64366a0)] public void OnEvent(Event e) { Event?.Invoke(this, e); }
    [Rva(0x6436740)] public void Reset() { next=null; mixingFrom=null; mixingTo=null; animation=null; Start=null; Interrupt=null; End=null; Dispose=null; Complete=null; Event=null; timelineMode.Clear(true); timelineHoldMix.Clear(true); timelinesRotation.Clear(true); }
    [Rva(0x64366f0)] public void ResetRotationDirections() { timelinesRotation.Clear(true); }
    [Rva(0x6436880)] public override string ToString() { return animation==null?"<none>":animation.name; }
    [Rva(0x64368d0)] public TrackEntry() { timeScale=1f; mixBlend=MixBlend.Replace; timelineMode=new ExposedList<int>(); timelineHoldMix=new ExposedList<TrackEntry>(); timelinesRotation=new ExposedList<float>(); }
}
