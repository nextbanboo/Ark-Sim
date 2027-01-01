using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.EventPoolInternal;

// Added in the second skeleton revision

abstract partial class EventPoolBase
{
    public partial class AddOrRemoveSafeCallbackSet
    {
        public ushort m_iterCounter;
        public HashSet<EventPool.EventCallbackDelegate> m_internalSet;
        public List<KeyValuePair<bool, EventPool.EventCallbackDelegate>> m_pendingAddOrRemove;

        [Rva(0x6a8bd00)] public void Add(EventPool.EventCallbackDelegate cb) { if(m_iterCounter==0)m_internalSet.Add(cb);else m_pendingAddOrRemove.Add(new(true,cb)); }
        [Rva(0x6a8c030)] public void Remove(EventPool.EventCallbackDelegate cb) { if(m_iterCounter==0)m_internalSet.Remove(cb);else m_pendingAddOrRemove.Add(new(false,cb)); }
        [Rva(0x6a8bdd0)] public void Emit(object arg) { unchecked{m_iterCounter++;} var it=m_internalSet.GetEnumerator();while(m_iterCounter>0 && it.MoveNext())it.Current?.Invoke(arg); if(m_iterCounter>0 && --m_iterCounter==0){int n=m_pendingAddOrRemove.Count;for(int i=0;i<n;i++){var p=m_pendingAddOrRemove[i];if(p.Key)m_internalSet.Add(p.Value);else m_internalSet.Remove(p.Value);}m_pendingAddOrRemove.Clear();} }
        [Rva(0x6a8c100)] public void Reset() { m_iterCounter=0;m_internalSet.Clear();m_pendingAddOrRemove.Clear(); }
        [Rva(0x6a8c190)] public AddOrRemoveSafeCallbackSet() { m_internalSet=new();m_pendingAddOrRemove=new(); }
    }
}
