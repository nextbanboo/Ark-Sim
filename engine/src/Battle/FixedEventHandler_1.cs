using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FixedEventHandler<T> where T : class, IPtrObject
{
    public List<FixedEventHandler<T>.PendingEvent> m_pendingActions;
    public CoroutineId m_coroutine;

    public void Clear() { throw new NoImpl(0x0); }
    public void QueueEvent(T target, uint secondaryCompareUid, uint thirdCompareWeight, Action<T> callback) { m_pendingActions.Add(new PendingEvent{callback=callback,target=target,secondaryCompUid=secondaryCompareUid,thirdCompareWeight=thirdCompareWeight,seqNum=m_pendingActions.Count});if(m_pendingActions.Count<2)m_coroutine=AsyncUtil.InvokeNextFixedFrameGlobal(_DealPendingActions); }
    public void _DealPendingActions() { if(m_pendingActions.Count>1)LegacySortUtil.LegacySort(m_pendingActions,_CompareEvent);for(int i=0,n=m_pendingActions.Count;i<n;i++){var e=m_pendingActions[i];var t=e.target.Lock();if(t!=null && e.callback!=null)e.callback(t);}m_pendingActions.Clear();m_coroutine.MarkInvalid(); }
    public int _CompareEvent(FixedEventHandler<T>.PendingEvent lhs, FixedEventHandler<T>.PendingEvent rhs) { int r=lhs.target.CompareTo(rhs.target);if(r==0)r=lhs.secondaryCompUid.CompareTo(rhs.secondaryCompUid);if(r==0)r=-lhs.thirdCompareWeight.CompareTo(rhs.thirdCompareWeight);if(r==0)r=lhs.seqNum.CompareTo(rhs.seqNum);return r; }
    public FixedEventHandler() { throw new NoImpl(0x0); }

    public partial struct PendingEvent
    {
        public Action<T> callback;
        public ObjectPtr<T> target;
        public uint secondaryCompUid;
        public uint thirdCompareWeight;
        public int seqNum;

    }
}
