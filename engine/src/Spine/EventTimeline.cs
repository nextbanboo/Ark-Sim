using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class EventTimeline : Timeline
{
    public float[] frames;
    public Event[] events;

    public int PropertyId
    {
        [Rva(0x6432410)] get { return 117440512; }
    }
    public int FrameCount
    {
        [Rva(0x1a961c0)] get { return frames.Length; }
    }
    public float[] Frames
    {
        [Rva(0x52e660)] get { return frames; }
        [Rva(0x5308d0)] set { frames=value; }
    }
    public Event[] Events
    {
        [Rva(0x523c50)] get { return events; }
        [Rva(0x52e730)] set { events=value; }
    }
    [Rva(0x6432380)] public EventTimeline(int frameCount) { frames=new float[frameCount]; events=new Event[frameCount]; }
    [Rva(0x64322e0)] public void SetFrame(int frameIndex, Event e) { float time=e.time; frames[frameIndex]=time; events[frameIndex]=e; }
    [Rva(0x6432090)] public void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction) { if(firedEvents==null)return; var f=frames; int count=f.Length; if(lastTime>time){Apply(skeleton,lastTime,2147483648f,firedEvents,alpha,blend,direction); lastTime=-1f;} else if(lastTime>=f[count-1])return; if(f[0]>time)return; int i; if(f[0]>lastTime) i=0; else {i=Animation.BinarySearch(f,lastTime); float same=f[i]; while(i>0 && f[i-1]==same)--i;} for(;i<count && time>=f[i];i++) firedEvents.Add(events[i]); }
    protected EventTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
