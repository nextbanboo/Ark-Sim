using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial class GameObjectPool
{
    public int m_counter;
    public Options m_options;
    public List<GameObject> m_unusedObjs;
    public HashSet<GameObject> m_usingObjs;
    public Func<GameObjectPool, GameObject> m_constructor;
    public float m_lastAllocateAt;
    public float m_lastRecycleAt;
    public Queue<GameObject> m_pendingObjsToAutoReuse;

    public int availableUnusedCnt
    {
        [Rva(0x2ab75b0)] get { throw new NoImpl(0x2ab75b0); }
    }
    public int allLoadedCnt
    {
        [Rva(0x2ab7520)] get { return m_unusedObjs.Count + m_usingObjs.Count; }
    }
    public Transform parentTransform
    {
        [Rva(0x2ab7720)] get { return m_options.container; }
    }
    public IPoolReleasePolicy releasePolicy
    {
        [Rva(0x2ab7780)] get { throw new NoImpl(0x2ab7780); }
    }
    public bool isInUse
    {
        [Rva(0x2ab7620)] get { throw new NoImpl(0x2ab7620); }
    }
    public Options options
    {
        [Rva(0x2ab76a0)] get { throw new NoImpl(0x2ab76a0); }
    }
    [Rva(0x2ab7320)] public GameObjectPool(Func<GameObjectPool, GameObject> constructor, Options options)
    {
        m_unusedObjs = new List<GameObject>();
        m_usingObjs = new HashSet<GameObject>();
        m_constructor = constructor;
        m_options = options;
        m_options.Prepare();
        if (m_options.allowPoolAutoReuse) m_pendingObjsToAutoReuse = new Queue<GameObject>();
        _LoadToSize(options.preloadSize);
    }
    [Rva(0x2ab5540)] public GameObject Allocate(Vector3 position, Quaternion rotation, Transform parent)
    {
        GameObject obj = null;
        if (m_unusedObjs.Count > 0)
        {
            obj = m_unusedObjs[m_unusedObjs.Count - 1];
            m_unusedObjs.RemoveAt(m_unusedObjs.Count - 1);
        }
        else if (allLoadedCnt < m_options.maxCapacity) obj = _CreateNew(true);
        else if (m_options.allowPoolAutoReuse) obj = _PickOneAndForceReuse();
        if (obj != null)
        {
            m_usingObjs.Add(obj);
            if (m_options.allowPoolAutoReuse) m_pendingObjsToAutoReuse.Enqueue(obj);
            m_lastAllocateAt = Time.time;
            bool active = obj.activeSelf;
            obj.transform.SetParent(parent);
            obj.transform.SetLocalPositionAndRotation(position, rotation);
            if (!active) obj.gameObject.SetActive(true);
            _SendNotification(obj, NotificationEvent.ON_ALLOCATE);
        }
        return obj;
    }
    [Rva(0x2ab6450)] public bool Recycle(GameObject obj)
    {
        if (ObjectExtensions.IsDestroyedOrNull(obj) || !m_usingObjs.Remove(obj)) return false;
        _RemoveFromPendingAutoReuse(obj);
        _RecycleInternal(obj);
        return true;
    }
    [Rva(0x2ab61c0)] public void RecoverAfterSceneReloaded(bool allowComplement) { throw new NoImpl(0x2ab61c0); }
    [Rva(0x2ab5890)] public bool ClearIfNotUsed() { throw new NoImpl(0x2ab5890); }
    [Rva(0x2ab59f0)] public void ComplementToPreloadSize() { throw new NoImpl(0x2ab59f0); }
    [Rva(0x2ab6bf0)] public GameObject _PickOneAndForceReuse()
    {
        if (m_usingObjs.Count <= 0) return null;
        GameObject obj = null;
        while (m_pendingObjsToAutoReuse.Count > 0)
        {
            GameObject pending = m_pendingObjsToAutoReuse.Dequeue();
            if (ObjectExtensions.IsDestroyedOrNull(pending) || !m_usingObjs.Contains(pending)) continue;
            obj = pending;
            break;
        }
        if (obj == null)
        {
            DLog.LogError("[PoolManager] There should be an valid object but not found!");
            return null;
        }
        m_usingObjs.Remove(obj);
        _SendNotification(obj, NotificationEvent.ON_RECYCLE);
        return obj;
    }
    [Rva(0x2ab5ef0)] public void PrunePool() { throw new NoImpl(0x2ab5ef0); }
    [Rva(0x2ab6ab0)] public void _LoadToSize(int size)
    {
        int target = size - m_usingObjs.Count;
        for (int i = m_unusedObjs.Count; i < target; i++)
        {
            GameObject obj = _CreateNew(false);
            if (obj != null) m_unusedObjs.Add(obj);
        }
    }
    [Rva(0x2ab7080)] public void _RemoveFromPendingAutoReuse(GameObject obj)
    {
        if (m_pendingObjsToAutoReuse == null) return;
        int count = m_pendingObjsToAutoReuse.Count;
        for (int i = 0; i < count; i++)
        {
            GameObject pending = m_pendingObjsToAutoReuse.Dequeue();
            if (pending != obj && !ObjectExtensions.IsDestroyedOrNull(pending))
                m_pendingObjsToAutoReuse.Enqueue(pending);
        }
    }
    [Rva(0x2ab6ea0)] public void _RecycleInternal(GameObject obj)
    {
        m_unusedObjs.Add(obj);
        _SendNotification(obj, NotificationEvent.ON_RECYCLE);
        GameObjectUtil.SetActiveIfNecessary(obj.gameObject, false);
        obj.transform.SetParent(parentTransform);
        m_lastRecycleAt = Time.time;
    }
    [Rva(0x2ab7220)] public void _SendNotification(GameObject obj, NotificationEvent ev)
    {
        string name;
        if (ev == NotificationEvent.ON_ALLOCATE) name = "OnAllocate";
        else if (ev == NotificationEvent.ON_RECYCLE) name = "OnRecycle";
        else return;
        if (m_options.notificationType == NotificationType.SEND_MESSAGE)
            obj.SendMessage(name, SendMessageOptions.DontRequireReceiver);
        else if (m_options.notificationType == NotificationType.BROADCAST_MESSAGE)
            obj.BroadcastMessage(name, SendMessageOptions.DontRequireReceiver);
    }
    [Rva(0x2ab6820)] public GameObject _CreateNew(bool initActive)
    {
        GameObject obj = m_constructor(this);
        if (obj == null)
        {
            DLog.LogError("[ObjectPool] Failed to create new object: " +
                (m_options.container == null ? "(unknown)" : m_options.container.name));
            return null;
        }
        obj.name = string.Format("{0}#{1}", obj.name, m_counter++);
        obj.transform.SetParent(parentTransform);
        obj.gameObject.SetActive(initActive);
        return obj;
    }
    [Rva(0x2ab5a50)] public void EmptyPool(Action<GameObject> preProcess) { throw new NoImpl(0x2ab5a50); }
    [Rva(0x2ab5db0)] public GameObjectPoolStats GetStats() { throw new NoImpl(0x2ab5db0); }
    [Rva(0x2ab66b0)] public int ReleaseUnused(int countToRelease) { throw new NoImpl(0x2ab66b0); }
    protected GameObjectPool() { } // Placeholder: for subclasses and for loading snapshots

    public enum NotificationType
    {
        NONE = 0,
        SEND_MESSAGE = 1,
        BROADCAST_MESSAGE = 2,
    }

    public partial struct Options
    {
        public static Options DEFAULT;
        public int preloadSize;
        public int maxCapacity;
        public bool allowPoolAutoReuse;
        public NotificationType notificationType;
        public Transform container;
        public IPoolReleasePolicy releasePolicy;

        [Rva(0x2abc620)] public void Prepare() { if (maxCapacity <= 0) maxCapacity = int.MaxValue; }
        static Options() { } // .cctor 0x527f60: static data is imported from original memory
    }
}
