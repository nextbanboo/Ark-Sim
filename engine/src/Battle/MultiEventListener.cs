using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MultiEventListener
{
    public Entity.Event m_cachedEv;
    public ObjectPtr<Entity> m_cachedOwner;
    public int m_receivedEventCounter;
    public int m_consumedEventCounter;

    [Rva(0xb7d480)] public void Bind(Entity.Event ev, Entity owner) { _ClearIfNot();m_cachedEv=ev;m_cachedOwner=owner;if(owner!=null)owner.eventPool.On(ev,_OnReceiveEvent); }
    [Rva(0xb7d5f0)] public void Unbind() { _ClearIfNot(); }
    [Rva(0xb7d5d0)] public bool CheckReceivedNext() { throw new NoImpl(0xb7d5d0); }
    [Rva(0xb7d5c0)] public bool CheckNotReceivedNext() { return m_receivedEventCounter<=m_consumedEventCounter; }
    [Rva(0xb7d5e0)] public void ConsumeNext() { m_consumedEventCounter++; }
    [Rva(0xb7d600)] public void _ClearIfNot() { m_receivedEventCounter=0;m_consumedEventCounter=0;var owner=m_cachedOwner.Lock();if(owner!=null)owner.eventPool.Remove(m_cachedEv,_OnReceiveEvent);m_cachedOwner=(Entity)null; }
    [Rva(0xb7d750)] public void _OnReceiveEvent(object arg) { m_receivedEventCounter++; }
    [Rva(0x52acc0)] public MultiEventListener() { }
}
