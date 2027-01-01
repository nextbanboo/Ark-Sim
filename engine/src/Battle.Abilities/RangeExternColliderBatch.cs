using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public sealed partial class RangeExternColliderBatch
{
    public List<Collider2D> m_active;
    public List<Collider2D> m_pendingDestroy;

    [Rva(0x10a2bb0)] public void Forget() { m_active.Clear(); m_pendingDestroy.Clear(); }
    [Rva(0x10a2d30)] public void Rebuild(GameObject host, RangeData rangeData, PhysicsRange targetRange) { throw new NoImpl(0x10a2d30); }
    [Rva(0x10a2c70)] public void MarkAllPending() { { m_pendingDestroy.AddRange(m_active); m_active.Clear(); } }
    [Rva(0x10a2850)] public void Clear(PhysicsRange targetRange) { { MarkAllPending(); targetRange.UpdateExternColliders(m_active); } }
    [Rva(0x10a29e0)] public void DestroyPending(bool destroyAtEndOfFrame) {
        if (CollectionExtensions.IsNullOrEmpty(m_pendingDestroy)) return;
        for (int i = 0; i < m_pendingDestroy.Count; i++)
        {
            var collider = m_pendingDestroy[i];
            if (collider == null) continue;
            collider.enabled = false;
            if (destroyAtEndOfFrame) UnityEngine.Object.Destroy(collider);
            else UnityEngine.Object.DestroyImmediate(collider);
        }
        m_pendingDestroy.Clear();
    }
    [Rva(0x10a2930)] public IEnumerator DestroyPendingNextFixedUpdate() { return new _DestroyPendingNextFixedUpdate_d__7(0){__4__this=this}; }
    [Rva(0x10a26f0)] public void AppendActiveTo(List<Collider2D> outList) { { if (outList == null) return; for (int i = 0; i < m_active.Count; i++) if (m_active[i] != null) outList.Add(m_active[i]); } }
    [Rva(0x10a3030)] public static void _CollectColliders(GameObject host, RangeData data, List<Collider2D> outList) { throw new NoImpl(0x10a3030); }
    [Rva(0x10a3250)] public RangeExternColliderBatch() { throw new NoImpl(0x10a3250); }

    public sealed partial class _DestroyPendingNextFixedUpdate_d__7 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public RangeExternColliderBatch __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DestroyPendingNextFixedUpdate_d__7(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x10a7ad0)] public bool MoveNext() {
        if (__1__state == 0)
        {
            __1__state = -1;
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = 1;
            return true;
        }
        if (__1__state == 1)
        {
            __1__state = -1;
            __4__this.DestroyPending(false);
        }
        return false;
    }
        [Rva(0x10a7b80)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DestroyPendingNextFixedUpdate_d__7() { } // Placeholder: for subclasses and for loading snapshots
    }
}
