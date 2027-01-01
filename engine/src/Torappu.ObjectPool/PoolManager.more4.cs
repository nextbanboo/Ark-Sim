using System; using System.Collections; using UnityEngine;
namespace Torappu.ObjectPool;

public partial class PoolManager
{
    // Coroutine for delayed recycling, from 0x2aca830 and 0x2aca930
    public sealed class __RecycleAsync_d__43 : IEnumerator
    {
        public int __1__state; public object __2__current; public float delay; public PoolManager __4__this; public GameObject obj; public object Current => __2__current; public void Reset() { throw new NotSupportedException(); }
        public bool MoveNext() { int s = __1__state; if (s == 0) { __1__state = -1; __2__current = _WaitForFixedSeconds(delay); __1__state = 1; return true; } if (s == 1) { __1__state = -1; __4__this._RecycleInternal(obj); } return false; }
    }
    public sealed class __RecycleAsync_d__44 : IEnumerator
    {
        public int __1__state; public object __2__current; public float delay; public Component comp; public PoolManager __4__this; public object Current => __2__current; public void Reset() { throw new NotSupportedException(); }
        public bool MoveNext()
        {
            int s = __1__state; if (s == 0) { __1__state = -1; __2__current = _WaitForFixedSeconds(delay); __1__state = 1; return true; }
            if (s == 1) { __1__state = -1; if (!ObjectExtensions.IsDestroyedOrNull(comp)) { if (comp is IReusable r) r.OnRecycle(); if (!ObjectExtensions.IsDestroyedOrNull(comp)) __4__this._RecycleInternal(comp.gameObject); } } return false;
        }
    }
}
