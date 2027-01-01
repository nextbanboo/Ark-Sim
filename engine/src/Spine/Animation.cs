using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class Animation
{
    public string name;
    public ExposedList<Timeline> timelines;
    public Torappu.HashSet<int> timelineIds;
    public float duration;
    public SkeletonBinary _binary;
    public SkeletonData _data;
    public byte[] _buffer;
    public ExposedList<string> _strings;

    public ExposedList<Timeline> Timelines
    {
        [Rva(0x642d670)] get { TORA_ReadAnimation(); return timelines; }
        [Rva(0x642d180)] set { _SetTimelines(value); }
    }
    public float Duration
    {
        [Rva(0x877d80)] get { return duration; }
        [Rva(0x877d90)] set { duration=value; }
    }
    public string Name
    {
        [Rva(0x52e660)] get { return name; }
    }
    [Rva(0x642d330)] public Animation(string name, ExposedList<Timeline> timelines, float duration) { if(name==null) throw new ArgumentNullException("name","name cannot be null."); if(timelines==null) throw new ArgumentNullException("timelines","timelines cannot be null."); var ids=new int[timelines.Count]; for(int i=0;i<timelines.Count;i++) ids[i]=timelines.Items[i].PropertyId; timelineIds=new Torappu.HashSet<int>(ids); this.name=name; this.timelines=timelines; this.duration=duration; }
    [Rva(0x642d580)] public Animation(string name, byte[] buffer, SkeletonBinary binary, SkeletonData data, ExposedList<string> strings) { if(name==null) throw new ArgumentNullException("name cannot be null."); this.name=name; _buffer=buffer; _binary=binary; _data=data; _strings=strings; }
    [Rva(0x642cf30)] public void TORA_ReadAnimation() { if(_binary==null) return; var parsed=_binary.ReadAnimation(this,_buffer,_data,_strings); _SetTimelines(parsed.Timelines); duration=parsed.duration; _binary=null; _data=null; _buffer=null; _strings=null; }
    [Rva(0x642d180)] public void _SetTimelines(ExposedList<Timeline> timelines) { if(timelines==null) throw new ArgumentNullException("timelines","timelines cannot be null."); this.timelines=timelines; var ids=new int[timelines.Count]; for(int i=0;i<timelines.Count;i++) ids[i]=timelines.Items[i].PropertyId; timelineIds=new Torappu.HashSet<int>(ids); }
    [Rva(0x642ce60)] public bool HasTimeline(int id) { TORA_ReadAnimation(); return timelineIds.Contains(id); }
    [Rva(0x642cb60)] public void Apply(Skeleton skeleton, float lastTime, float time, bool loop, ExposedList<Event> events, float alpha, MixBlend blend, MixDirection direction) { throw new NoImpl(0x642cb60); }
    [Rva(0x52e660)] public override string ToString() { return name; }
    [Rva(0x642cdd0)] public static int BinarySearch(float[] values, float target, int step) { int lo=0,hi=values.Length/step-2; if(hi==0) return step; while(true){int mid=(int)((uint)unchecked(lo+hi)>>1); if(target>=values[unchecked((mid+1)*step)]) lo=mid+1; else hi=mid; if(lo==hi) return unchecked((lo+1)*step);} }
    [Rva(0x642cd60)] public static int BinarySearch(float[] values, float target) { int lo=0,hi=values.Length-2; if(hi==0) return 1; while(true){int mid=(int)((uint)unchecked(lo+hi)>>1); if(target>=values[mid+1]) lo=mid+1; else hi=mid; if(lo==hi) return lo+1;} }
    [Rva(0x642cec0)] public static int LinearSearch(float[] values, float target, int step) { int end=values.Length-step; for(int i=0;i<=end;i+=step) if(values[i]>target) return i; return -1; }
    protected Animation() { } // Placeholder: for subclasses and for loading snapshots
}
