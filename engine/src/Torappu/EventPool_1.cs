using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EventPool<TEnum> : Torappu.EventPoolInternal.EventPoolBase where TEnum : struct
{
    public void On(TEnum enumEv, EventPool.EventCallbackDelegate cb) { EnsureEvents(eventsMap, UnityEngine._Enum.Int(enumEv)).Add(cb); }
    public void Once(TEnum enumEv, EventPool.EventCallbackDelegate cb) { EnsureEvents(onceEventsMap, UnityEngine._Enum.Int(enumEv)).Add(cb); }
    public void Emit(TEnum enumEv, object arg) { int ev = UnityEngine._Enum.Int(enumEv); EnsureEvents(eventsMap, ev).Emit(arg); if (s_unusedSet is { Count: > 0 } && !onceEventsMap.ContainsKey(ev)) return; /* 没人只听一次：原版拿一个空的出来、叫一遍、再放回去，等于没动 */ EnsureEvents(onceEventsMap, ev).Emit(arg); RecycleEvents(onceEventsMap, ev); }
    public void EmitWithArgs(TEnum ev, object[] args) { throw new NoImpl(0x0); }
    public void Remove(TEnum enumEv, EventPool.EventCallbackDelegate cb) { int ev = UnityEngine._Enum.Int(enumEv); EnsureEvents(eventsMap, ev).Remove(cb); EnsureEvents(onceEventsMap, ev).Remove(cb); }
    public EventPool() { throw new NoImpl(0x0); }
}
