using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class MultiEnterExitHandler<T> where T : class, IPtrObject
{
    public Dictionary<ObjectPtr<T>, MultiEnterExitHandler<T>.TargetRef> m_targetMap;

    public virtual void Clear() { m_targetMap.Clear(); }
    public bool Contains(T target) { throw new NoImpl(0x0); }
    public abstract void OnRealEnter(T target);
    public abstract void OnRealExit(T target);
    public void DoMultiEnter(T target) { if (!m_targetMap.TryGetValue(target, out var x)) { x = new TargetRef(); m_targetMap.Add(target, x); OnRealEnter(target); } x.refCnt++; }
    public void DoMultiExit(T target) { if(m_targetMap.TryGetValue(target,out var x) && --x.refCnt<1){m_targetMap.Remove(target);OnRealExit(target);} }
    public MultiEnterExitHandler() { m_targetMap = new Dictionary<ObjectPtr<T>, TargetRef>(); }

    public partial class TargetRef
    {
        public int refCnt;

        public TargetRef() {  }
    }
}
