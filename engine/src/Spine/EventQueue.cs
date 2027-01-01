using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class EventQueue
{
    public List<EventQueueEntry> eventQueueEntries;
    public bool drainDisabled;
    public AnimationState state;
    public Pool<TrackEntry> trackEntryPool;
    public Action AnimationsChanged;

    [Rva(0x6431e10)] public EventQueue(AnimationState state, Action HandleAnimationsChanged, Pool<TrackEntry> trackEntryPool) { eventQueueEntries = new List<EventQueueEntry>(); this.state=state; AnimationsChanged+=HandleAnimationsChanged; this.trackEntryPool=trackEntryPool; }
    [Rva(0x6431d40)] public void Start(TrackEntry entry) { eventQueueEntries.Add(new EventQueueEntry(EventType.Start,entry,null)); AnimationsChanged?.Invoke(); }
    [Rva(0x6431c90)] public void Interrupt(TrackEntry entry) { eventQueueEntries.Add(new EventQueueEntry(EventType.Interrupt,entry,null));  }
    [Rva(0x6431b00)] public void End(TrackEntry entry) { eventQueueEntries.Add(new EventQueueEntry(EventType.End,entry,null)); AnimationsChanged?.Invoke(); }
    [Rva(0x6431720)] public void Dispose(TrackEntry entry) { eventQueueEntries.Add(new EventQueueEntry(EventType.Dispose,entry,null));  }
    [Rva(0x6431670)] public void Complete(TrackEntry entry) { eventQueueEntries.Add(new EventQueueEntry(EventType.Complete,entry,null));  }
    [Rva(0x6431bd0)] public void Event(TrackEntry entry, Event e) { eventQueueEntries.Add(new EventQueueEntry(EventType.Event,entry,e));  }
    [Rva(0x64317d0)] public void Drain() { if(drainDisabled) return; var entries=eventQueueEntries; var s=state; drainDisabled=true; for(int i=0;i<entries.Count;++i) { var item=entries[i]; var entry=item.entry; switch(item.type) { case EventType.Start: entry.Start?.Invoke(entry); s.Start?.Invoke(entry); break; case EventType.Interrupt: entry.Interrupt?.Invoke(entry); s.Interrupt?.Invoke(entry); break; case EventType.End: entry.End?.Invoke(entry); s.End?.Invoke(entry); goto case EventType.Dispose; case EventType.Dispose: entry.Dispose?.Invoke(entry); s.Dispose?.Invoke(entry); trackEntryPool.Free(entry); break; case EventType.Complete: entry.Complete?.Invoke(entry); s.Complete?.Invoke(entry); break; case EventType.Event: entry.Event?.Invoke(entry,item.e); s.Event?.Invoke(entry,item.e); break; } } eventQueueEntries.Clear(); drainDisabled=false; }
    [Rva(0x6431610)] public void Clear() { eventQueueEntries.Clear(); }
    protected EventQueue() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct EventQueueEntry
    {
        public EventType type;
        public TrackEntry entry;
        public Event e;

        [Rva(0x64315d0)] public EventQueueEntry(EventType eventType, TrackEntry trackEntry, Event e) : this() { type=eventType; entry=trackEntry; this.e=e; }
    }

    public enum EventType
    {
        Start = 0,
        Interrupt = 1,
        End = 2,
        Dispose = 3,
        Complete = 4,
        Event = 5,
    }
}
