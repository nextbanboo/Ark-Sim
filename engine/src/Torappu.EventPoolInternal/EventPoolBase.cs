using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.EventPoolInternal;

public abstract partial class EventPoolBase
{
    public static List<AddOrRemoveSafeCallbackSet> s_unusedSet;
    public Dictionary<int, AddOrRemoveSafeCallbackSet> eventsMap;
    public Dictionary<int, AddOrRemoveSafeCallbackSet> onceEventsMap;

    [Rva(0x6a8f7d0)] public void Remove(EventPool.EventCallbackDelegate cb) { foreach(var p in eventsMap)p.Value.Remove(cb);foreach(var p in onceEventsMap)p.Value.Remove(cb); }
    [Rva(0x6a8f440)] public void Clear() { eventsMap.Clear();onceEventsMap.Clear(); }
    [Rva(0x6a8f9e0)] public void Reset() { foreach(var p in eventsMap)p.Value.Reset();foreach(var p in onceEventsMap)p.Value.Reset(); }
    [Rva(0x6a8f4a0)] public AddOrRemoveSafeCallbackSet EnsureEvents(Dictionary<int, AddOrRemoveSafeCallbackSet> events, int ev) { if(events.TryGetValue(ev,out var had))return had; {AddOrRemoveSafeCallbackSet c;if(s_unusedSet==null || s_unusedSet.Count==0)c=new AddOrRemoveSafeCallbackSet();else {c=s_unusedSet[s_unusedSet.Count-1];s_unusedSet.RemoveAt(s_unusedSet.Count-1);}events[ev]=c;return c;} }
    [Rva(0x6a8f6c0)] public void RecycleEvents(Dictionary<int, AddOrRemoveSafeCallbackSet> events, int ev) { if(events.ContainsKey(ev)){var c=events[ev];events.Remove(ev);c.Reset();s_unusedSet.Add(c);} }
    [Rva(0x6a8fd80)] public EventPoolBase() { eventsMap=new();onceEventsMap=new(); }
    static EventPoolBase() { } // .cctor 0x6a8fcf0: static data is imported from original memory

    public partial class AddOrRemoveSafeCallbackSet {
    } // Contents are in EventPoolBase.more.cs
}
