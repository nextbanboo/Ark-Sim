using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class ObjectPool<T> where T : class, IReusable
{
    public ObjectPool<T>.Options m_options;
    public Stack<T> m_unusedObjs;
    public HashSet<T> m_usingObjs;
    public Func<T> m_constructor;
    public Queue<T> m_pendingObjsToAutoReuse;

    public int availableUnusedCnt
    {
        get { return m_unusedObjs.Count; }
    }
    public int allLoadedCnt
    {
        get { return m_unusedObjs.Count+m_usingObjs.Count; }
    }
    public ObjectPool(Func<T> constructor, ObjectPool<T>.Options options) { m_unusedObjs=new Stack<T>(); m_usingObjs=new(); m_constructor=constructor; m_options=options; m_options.Prepare(); if(m_options.allowPoolAutoReuse)m_pendingObjsToAutoReuse=new Queue<T>(); _LoadToSize(options.preloadSize); }
    public T Allocate() { T obj; if(m_unusedObjs.Count<1){if(allLoadedCnt<m_options.maxCapacity)obj=_CreateNew(); else if(!m_options.allowPoolAutoReuse)return null; else obj=_PickOneAndForceReuse();}else obj=m_unusedObjs.Pop(); if(obj!=null){m_usingObjs.Add(obj);if(m_options.allowPoolAutoReuse)m_pendingObjsToAutoReuse.Enqueue(obj);_SendNotification(obj,NotificationEvent.ON_ALLOCATE);}return obj; }
    public bool Recycle(T obj) { if(obj==null || !m_usingObjs.Remove(obj))return false; _RecycleInternal(obj); return true; }
    public void Reset() { m_usingObjs.Clear(); _LoadToSize(m_options.preloadSize); }
    public void ClearUsingLinksOnly() { m_usingObjs.Clear();m_unusedObjs.Clear();m_pendingObjsToAutoReuse?.Clear(); }
    public T _PickOneAndForceReuse() { if(m_usingObjs.Count<=0)return null;while(m_pendingObjsToAutoReuse.Count>0){var obj=m_pendingObjsToAutoReuse.Dequeue();if(!m_usingObjs.Contains(obj))continue;m_usingObjs.Remove(obj);_SendNotification(obj,NotificationEvent.ON_RECYCLE);return obj;}UnityEngine.DLog.LogError("[PoolManager] There should be an valid object but not found!");return null; }
    public void _LoadToSize(int size) { int used=m_usingObjs.Count;for(int n=m_unusedObjs.Count;n<size-used;n++){T obj=_CreateNew();if(obj!=null)m_unusedObjs.Push(obj);} }
    public void _RecycleInternal(T obj) { m_unusedObjs.Push(obj);_SendNotification(obj,NotificationEvent.ON_RECYCLE); }
    public void _SendNotification(T obj, NotificationEvent ev) { if(ev==NotificationEvent.ON_ALLOCATE)obj.OnAllocate();else if(ev==NotificationEvent.ON_RECYCLE)obj.OnRecycle(); }
    public T _CreateNew() { return m_constructor(); }
    protected ObjectPool() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Options
    {
        public int preloadSize;
        public int maxCapacity;
        public bool allowPoolAutoReuse;

        public void Prepare() { if(maxCapacity<1)maxCapacity=int.MaxValue; }
    }
}
