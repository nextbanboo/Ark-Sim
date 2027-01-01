using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class AnimationState
{
    public static Animation EmptyAnimation;
    public const int Subsequent = 0;
    public const int First = 1;
    public const int HoldSubsequent = 2;
    public const int HoldFirst = 3;
    public const int HoldMix = 4;
    public const int Setup = 1;
    public const int Current = 2;
    public AnimationStateData data;
    public ExposedList<TrackEntry> tracks;
    public ExposedList<Event> events;
    public TrackEntryDelegate Start;
    public TrackEntryDelegate Interrupt;
    public TrackEntryDelegate End;
    public TrackEntryDelegate Dispose;
    public TrackEntryDelegate Complete;
    public TrackEntryEventDelegate Event;
    public EventQueue queue;
    public Torappu.HashSet<int> propertyIDs;
    public bool animationsChanged;
    public float timeScale;
    public int unkeyedState;
    public Pool<TrackEntry> trackEntryPool;

    public float TimeScale
    {
        [Rva(0x642c6e0)] get { return timeScale; }
        [Rva(0x642cb50)] set { timeScale=value; }
    }
    public AnimationStateData Data
    {
        [Rva(0x52e660)] get { return data; }
        [Rva(0x642cab0)] set { if(data==null) throw new ArgumentNullException("data","data cannot be null."); data=value; }
    }
    public ExposedList<TrackEntry> Tracks
    {
        [Rva(0x523c50)] get { return tracks; }
    }
    [Rva(0x55a300)] public void OnStart(TrackEntry entry) { Start?.Invoke(entry); }
    [Rva(0x41f5650)] public void OnInterrupt(TrackEntry entry) { Interrupt?.Invoke(entry); }
    [Rva(0x3f4e500)] public void OnEnd(TrackEntry entry) { End?.Invoke(entry); }
    [Rva(0x39fb640)] public void OnDispose(TrackEntry entry) { Dispose?.Invoke(entry); }
    [Rva(0x4006b70)] public void OnComplete(TrackEntry entry) { Complete?.Invoke(entry); }
    [Rva(0x41b3830)] public void OnEvent(TrackEntry entry, Event e) { Event?.Invoke(entry,e); }
    [Rva(0x6429a60)] public void AssignEventSubscribersFrom(AnimationState src) { Event=src.Event; Start=src.Start; Interrupt=src.Interrupt; End=src.End; Dispose=src.Dispose; Complete=src.Complete; }
    [Rva(0x6427810)] public void AddEventSubscribersFrom(AnimationState src) { {var extra=src.Event;var seen=Event;while(true){var old=seen;var next=(TrackEntryEventDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref Event,next,old);if(ReferenceEquals(old,seen))break;}}{var extra=src.Start;var seen=Start;while(true){var old=seen;var next=(TrackEntryDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref Start,next,old);if(ReferenceEquals(old,seen))break;}}{var extra=src.Interrupt;var seen=Interrupt;while(true){var old=seen;var next=(TrackEntryDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref Interrupt,next,old);if(ReferenceEquals(old,seen))break;}}{var extra=src.End;var seen=End;while(true){var old=seen;var next=(TrackEntryDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref End,next,old);if(ReferenceEquals(old,seen))break;}}{var extra=src.Dispose;var seen=Dispose;while(true){var old=seen;var next=(TrackEntryDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref Dispose,next,old);if(ReferenceEquals(old,seen))break;}}{var extra=src.Complete;var seen=Complete;while(true){var old=seen;var next=(TrackEntryDelegate)Delegate.Combine(old,extra);seen=System.Threading.Interlocked.CompareExchange(ref Complete,next,old);if(ReferenceEquals(old,seen))break;}} }
    [Rva(0x642bf80)] public AnimationState(AnimationStateData data) { tracks=new ExposedList<TrackEntry>(); events=new ExposedList<Event>(); propertyIDs=new Torappu.HashSet<int>(); timeScale=1f; trackEntryPool=new Pool<TrackEntry>(16,int.MaxValue); if(data==null)throw new ArgumentNullException("data","data cannot be null."); this.data=data; queue=new EventQueue(this,__ctor_b__45_0,trackEntryPool); }
    [Rva(0x642bac0)] public void Update(float delta) { delta=delta*timeScale; var list=tracks; int n=list.Count; var items=list.Items; for(int i=0;i<n;i++){var current=items[i]; if(current==null)continue; current.animationLast=current.nextAnimationLast; current.trackLast=current.nextTrackLast; float d=delta*current.timeScale; if(current.delay>0f){current.delay=current.delay-d; if(current.delay>0f)continue; d=-current.delay; current.delay=0f;} var next=current.next; if(next!=null){float nt=current.trackLast-next.delay; if(nt>=0f){next.delay=0f; float nd=current.timeScale==0f?0f:(nt/current.timeScale+delta)*next.timeScale; next.trackTime=nd+next.trackTime; current.trackTime=d+current.trackTime; SetCurrent(i,next,true); while(next.mixingFrom!=null){next.mixTime=delta+next.mixTime; next=next.mixingFrom;} continue;}} else if(current.trackLast>=current.trackEnd && current.mixingFrom==null){items[i]=null;queue.End(current);DisposeNext(current);continue;} if(current.mixingFrom!=null && UpdateMixingFrom(current,delta)){var from=current.mixingFrom; current.mixingFrom=null;if(from!=null)from.mixingTo=null; while(from!=null){queue.End(from);from=from.mixingFrom;}}current.trackTime=d+current.trackTime;}queue.Drain(); }
    [Rva(0x642b980)] public bool UpdateMixingFrom(TrackEntry to, float delta) { var from=to.mixingFrom; if(from==null)return true; bool finished=UpdateMixingFrom(from,delta); from.animationLast=from.nextAnimationLast; from.trackLast=from.nextTrackLast; if(to.mixTime>0f && to.mixTime>=to.mixDuration){if(from.totalAlpha==0f || to.mixDuration==0f){to.mixingFrom=from.mixingFrom; if(from.mixingFrom!=null)from.mixingFrom.mixingTo=to; to.interruptAlpha=from.interruptAlpha; queue.End(from);}return finished;} from.trackTime=delta*from.timeScale+from.trackTime; to.mixTime=delta+to.mixTime; return false; }
    [Rva(0x6429230)] public bool Apply(Skeleton skeleton) { if(skeleton==null)throw new ArgumentNullException("skeleton","skeleton cannot be null.");
        if(animationsChanged)AnimationsChanged();
        var fired=events;bool applied=false;int trackCount=tracks.Count;var trackItems=tracks.Items;
        for(int i=0;i<trackCount;i++){
            var entry=trackItems[i];if(entry==null || entry.delay>0f)continue;
            applied=true;MixBlend blend=i==0?MixBlend.First:entry.mixBlend;float mix=entry.alpha;
            if(entry.mixingFrom!=null)mix*=ApplyMixingFrom(entry,skeleton,blend);
            else if(entry.trackTime>=entry.trackEnd && entry.next==null)mix=0f;
            float last=entry.animationLast;float time=entry.AnimationTime;int count=entry.animation.Timelines.Count;var ts=entry.animation.Timelines.Items;
            if((i==0 && mix==1f) || blend==MixBlend.Add){
                for(int j=0;j<count;j++){var t=ts[j];if(t is AttachmentTimeline at)ApplyAttachmentTimeline(at,skeleton,time,blend,true);
                    else t.Apply(skeleton,last,time,fired,mix,blend,MixDirection.In);}
            }else{
                var mode=entry.timelineMode.Items;bool first=entry.timelinesRotation.Count!=count*2;if(first)entry.timelinesRotation.Resize(count*2);
                var rotations=entry.timelinesRotation.Items;for(int j=0;j<count;j++){var t=ts[j];var per=mode[j]==Subsequent?blend:MixBlend.Setup;
                    if(t is RotateTimeline rt)ApplyRotateTimeline(rt,skeleton,time,mix,per,rotations,2*j,first);
                    else if(t is AttachmentTimeline at)ApplyAttachmentTimeline(at,skeleton,time,blend,true);
                    else t.Apply(skeleton,last,time,fired,mix,per,MixDirection.In);}
            }
            QueueEvents(entry,time);fired.Clear(false);entry.nextTrackLast=entry.trackTime;entry.nextAnimationLast=time;
        }
        int setup=unkeyedState+Setup;var slots=skeleton.slots;int n=slots.Count;var items=slots.Items;
        for(int j=0;j<n;j++){var slot=items[j];if(slot.attachmentState==setup){string name=slot.data.attachmentName;slot.Attachment=name==null?null:skeleton.GetAttachment(slot.data.index,name);}}
        unkeyedState+=2;queue.Drain();return applied; }
    [Rva(0x642b7e0)] public void SetEventQueueDrainDisabled(bool disabled) { queue.drainDisabled=disabled; }
    [Rva(0x642a7b0)] public void DrainEventQueue() { queue.Drain(); }
    [Rva(0x6427e20)] public bool ApplyEventTimelinesOnly(Skeleton skeleton) { if(skeleton==null)throw new ArgumentNullException("skeleton","skeleton cannot be null."); var fired=events; int n=tracks.Count; var items=tracks.Items; bool applied=false; for(int i=0;i<n;i++){var current=items[i]; if(current==null || current.delay>0f)continue; applied=true; if(current.mixingFrom!=null)ApplyMixingFromEventTimelinesOnly(current,skeleton); float last=current.animationLast,time=current.AnimationTime; int nt=current.animation.Timelines.Count; var ts=current.animation.Timelines.Items; for(int j=0;j<nt;j++)if(ts[j] is EventTimeline)ts[j].Apply(skeleton,last,time,fired,1f,MixBlend.Setup,MixDirection.In); QueueEvents(current,time); fired.Clear(false); current.nextTrackLast=current.trackTime; current.nextAnimationLast=time;} queue.Drain(); return applied; }
    [Rva(0x64284f0)] public float ApplyMixingFrom(TrackEntry to, Skeleton skeleton, MixBlend blend) { throw new NoImpl(0x64284f0); }
    [Rva(0x64281f0)] public float ApplyMixingFromEventTimelinesOnly(TrackEntry to, Skeleton skeleton) { var from=to.mixingFrom; if(from.mixingFrom!=null)ApplyMixingFromEventTimelinesOnly(from,skeleton); float mix=to.mixDuration==0f ? 1f : to.mixTime/to.mixDuration; if(mix>1f)mix=1f; if(from.eventThreshold>mix && events!=null){var fired=events; float last=from.animationLast,time=from.AnimationTime; var timelines=from.animation.Timelines; int n=timelines.Count; var items=timelines.Items; for(int i=0;i<n;i++)if(items[i] is EventTimeline)items[i].Apply(skeleton,last,time,fired,0f,MixBlend.Setup,MixDirection.Out); if(to.mixDuration>0f)QueueEvents(from,time);events.Clear(false); from.nextTrackLast=from.trackTime; from.nextAnimationLast=time;} return mix; }
    [Rva(0x6427c60)] public void ApplyAttachmentTimeline(AttachmentTimeline timeline, Skeleton skeleton, float time, MixBlend blend, bool attachments) { var slot=skeleton.slots.Items[timeline.slotIndex];if(!slot.bone.active)return;var frames=timeline.frames;if(time<frames[0]){if(blend==MixBlend.Setup||blend==MixBlend.First)SetAttachment(skeleton,slot,slot.data.attachmentName,attachments);}else{int index=time>=frames[frames.Length-1]?frames.Length-1:Animation.BinarySearch(frames,time)-1;SetAttachment(skeleton,slot,timeline.attachmentNames[index],attachments);}if(slot.attachmentState<=unkeyedState)slot.attachmentState=unkeyedState+Setup; }
    [Rva(0x642b040)] public void SetAttachment(Skeleton skeleton, Slot slot, string attachmentName, bool attachments) { slot.Attachment=attachmentName==null?null:skeleton.GetAttachment(slot.data.index,attachmentName);if(attachments)slot.attachmentState=unkeyedState+Current; }
    [Rva(0x6428c20)] public static void ApplyRotateTimeline(RotateTimeline timeline, Skeleton skeleton, float time, float alpha, MixBlend blend, float[] timelinesRotation, int i, bool firstFrame) { throw new NoImpl(0x6428c20); }
    [Rva(0x642aad0)] public void QueueEvents(TrackEntry entry, float animationTime) { float end=entry.animationEnd,start=entry.animationStart,duration=end-start; float last=entry.trackLast%duration; var list=events; int n=list.Count; var items=list.Items; int i=0; for(;i<n;i++){var e=items[i]; if(last>e.time)break; if(!(e.time>end))queue.Event(entry,e);} bool complete=entry.loop?(duration==0f || last>entry.trackTime%duration):(animationTime>=end && end>entry.animationLast); if(complete)queue.Complete(entry); for(;i<n;i++){var e=items[i]; if(!(start>e.time))queue.Event(entry,e);} }
    [Rva(0x6429cb0)] public void ClearTracks() { bool old=queue.drainDisabled; queue.drainDisabled=true; for(int i=0,n=tracks.Count;i<n;i++) ClearTrack(i); tracks.Clear(true); queue.drainDisabled=old; queue.Drain(); }
    [Rva(0x6429b60)] public void ClearTrack(int trackIndex) { if(trackIndex>=tracks.Count) return; var current=tracks.Items[trackIndex]; if(current==null)return; queue.End(current); DisposeNext(current); var entry=current; while(entry.mixingFrom!=null){var from=entry.mixingFrom; queue.End(from); entry.mixingFrom=null; entry.mixingTo=null; entry=from;} tracks.Items[current.trackIndex]=null; queue.Drain(); }
    [Rva(0x642b0c0)] public void SetCurrent(int index, TrackEntry current, bool interrupt) { var from=ExpandToIndex(index); tracks.Items[index]=current; if(from!=null){if(interrupt)queue.Interrupt(from); current.mixingFrom=from; from.mixingTo=current; current.mixTime=0f; if(from.mixingFrom!=null && from.mixDuration>0f) current.interruptAlpha*=Math.Min(1f,from.mixTime/from.mixDuration); from.timelinesRotation.Clear(true);} queue.Start(current); }
    [Rva(0x642ad50)] public TrackEntry SetAnimation(int trackIndex, string animationName, bool loop) { var animation=data.skeletonData.FindAnimation(animationName); if(animation==null) throw new ArgumentException("Animation not found: "+animationName,"animationName"); return SetAnimation(trackIndex,animation,loop); }
    [Rva(0x642ae40)] public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop) { if(animation==null) throw new ArgumentNullException("animation","animation cannot be null."); bool interrupt=true; var current=ExpandToIndex(trackIndex); if(current!=null){if(current.nextTrackLast==-1f){ tracks.Items[trackIndex]=current.mixingFrom; queue.Interrupt(current); queue.End(current); DisposeNext(current); current=current.mixingFrom; interrupt=false;}else DisposeNext(current);} var entry=NewTrackEntry(trackIndex,animation,loop,current); SetCurrent(trackIndex,entry,interrupt); queue.Drain(); return entry; }
    [Rva(0x6427320)] public TrackEntry AddAnimation(int trackIndex, string animationName, bool loop, float delay) { var animation=data.skeletonData.FindAnimation(animationName); if(animation==null) throw new ArgumentException("Animation not found: "+animationName,"animationName"); return AddAnimation(trackIndex,animation,loop,delay); }
    [Rva(0x6427410)] public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay) { if(animation==null)throw new ArgumentNullException("animation","animation cannot be null."); var last=ExpandToIndex(trackIndex); if(last!=null)while(last.next!=null)last=last.next; var entry=NewTrackEntry(trackIndex,animation,loop,last); if(last==null){SetCurrent(trackIndex,entry,true);queue.Drain();}else{last.next=entry; if(delay<=0f){float duration=last.animationEnd-last.animationStart; if(duration==0f)delay=last.trackTime;else{float trackTime=last.trackTime; float span=last.loop?unchecked(1+(int)(trackTime/duration))*duration:(duration>trackTime||float.IsNaN(duration)?duration:trackTime); delay=delay+span; delay=delay-data.GetMix(last.animation,animation);}}}entry.delay=delay;return entry; }
    [Rva(0x642b360)] public TrackEntry SetEmptyAnimation(int trackIndex, float mixDuration) { var entry=SetAnimation(trackIndex,EmptyAnimation,false);entry.mixDuration=mixDuration;entry.trackEnd=mixDuration;return entry; }
    [Rva(0x6427750)] public TrackEntry AddEmptyAnimation(int trackIndex, float mixDuration, float delay) { if(delay<=0f)delay-=mixDuration;var entry=AddAnimation(trackIndex,EmptyAnimation,false,delay);entry.mixDuration=mixDuration;entry.trackEnd=mixDuration;return entry; }
    [Rva(0x642b400)] public void SetEmptyAnimations(float mixDuration) { throw new NoImpl(0x642b400); }
    [Rva(0x642a7d0)] public TrackEntry ExpandToIndex(int index) { if(index<tracks.Count) return tracks.Items[index]; tracks.Resize(index+1); return null; }
    [Rva(0x642a8a0)] public TrackEntry NewTrackEntry(int trackIndex, Animation animation, bool loop, TrackEntry last) { var e=trackEntryPool.Obtain(); e.trackIndex=trackIndex; e.animation=animation; e.loop=loop; e.holdPrevious=false; e.eventThreshold=0f; e.attachmentThreshold=0f; e.drawOrderThreshold=0f; e.animationStart=0f; e.animationEnd=animation.duration; e.animationLast=-1f; e.nextAnimationLast=-1f; e.delay=0f; e.trackTime=0f; e.trackLast=-1f; e.nextTrackLast=-1f; e.trackEnd=float.MaxValue; e.timeScale=1f; e.alpha=1f; e.mixTime=0f; e.interruptAlpha=1f; e.mixDuration=last==null ? 0f:data.GetMix(last.animation,animation); return e; }
    [Rva(0x642a690)] public void DisposeNext(TrackEntry entry) { for(var next=entry.next;next!=null;next=next.next) queue.Dispose(next); entry.next=null; }
    [Rva(0x6427b40)] public void AnimationsChanged() { animationsChanged=false;propertyIDs.Clear();int n=tracks.Count;var items=tracks.Items;for(int i=0;i<n;i++){var entry=items[i];if(entry==null)continue;while(entry.mixingFrom!=null)entry=entry.mixingFrom;while(entry!=null){if(entry.mixingTo==null || entry.mixBlend!=MixBlend.Add)ComputeHold(entry);entry=entry.mixingTo;}} }
    [Rva(0x642a1f0)] public void ComputeHold(TrackEntry entry) { var to=entry.mixingTo;var ts=entry.animation.Timelines.Items;int n=entry.animation.Timelines.Count;var mode=entry.timelineMode.Resize(n).Items;entry.timelineHoldMix.Clear(true);var holds=entry.timelineHoldMix.Resize(n).Items;var ids=propertyIDs;
        if(to!=null&&to.holdPrevious){for(int i=0;i<n;i++)mode[i]=ids.Add(ts[i].PropertyId)?HoldFirst:HoldSubsequent;return;}
        for(int i=0;i<n;i++){var t=ts[i];int id=t.PropertyId;
            if(!ids.Add(id)){mode[i]=Subsequent;continue;}
            if(to==null || t is AttachmentTimeline || t is DrawOrderTimeline || t is EventTimeline || !to.animation.HasTimeline(id)){mode[i]=First;continue;}
            var next=to.mixingTo;while(next!=null && next.animation.HasTimeline(id))next=next.mixingTo;
            if(next!=null && next.mixDuration>0f){mode[i]=HoldMix;holds[i]=next;}else mode[i]=HoldFirst;
        } }
    [Rva(0x642a860)] public TrackEntry GetCurrent(int trackIndex) { if(trackIndex>=tracks.Count) return null; return tracks.Items[trackIndex]; }
    [Rva(0x6429af0)] public void ClearListenerNotifications() { queue.Clear(); }
    [Rva(0x642b800)] public override string ToString() { throw new NoImpl(0x642b800); }
    static AnimationState() { } // .cctor 0x642be90: static data is imported from original memory
    [Rva(0x56cc950)] public void __ctor_b__45_0() { animationsChanged=true; }
    protected AnimationState() { } // Placeholder: for subclasses and for loading snapshots

    public delegate void TrackEntryDelegate(TrackEntry trackEntry);

    public delegate void TrackEntryEventDelegate(TrackEntry trackEntry, Event e);
}
