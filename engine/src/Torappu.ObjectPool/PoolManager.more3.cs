using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.ObjectPool;

// Nested class added in the second skeleton revision

partial class PoolManager
{
    public sealed partial class __c__DisplayClass33_0
    {
        public PoolManager __4__this;
        public GameObject prefab;

        [Rva(0x52acc0)] public __c__DisplayClass33_0() { }
        [Rva(0x2ac9180)] public GameObject __NewPool_b__0(GameObjectPool p) { return __4__this._OnNewObject(UnityEngine.Object.Instantiate(prefab), p); }
    }

    public sealed partial class __c__DisplayClass34_0
    {
        public PoolManager __4__this;
        public GameObject battleEffectPrefab;
        public string name;
        public string poolName;

        [Rva(0x52acc0)] public __c__DisplayClass34_0() { }
        [Rva(0x2ac9220)] public GameObject __NewPool_b__0(GameObjectPool p)
        {
            GameObject prefab;
            if (__4__this.m_option.allowUnload)
            {
                if (!__4__this.m_initialObjects.TryGetValue(poolName, out prefab)) { prefab = battleEffectPrefab ?? _Assets.Prefab(name); __4__this.m_initialObjects[poolName] = prefab; }
                return __4__this._OnNewObject(UnityEngine.Object.Instantiate(prefab, p.m_options.container), p);
            }
            prefab = battleEffectPrefab ?? _Assets.Prefab(name);
            if (prefab == null) return null;
            return __4__this._OnNewObject(UnityEngine.Object.Instantiate(prefab, p.m_options.container), p);
        }
    }

    public sealed partial class __WaitForFixedSeconds_d__45 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public float time;
        public int _frameCnt_5__2;
        public int _frameI_5__3;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __WaitForFixedSeconds_d__45(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x2acb310)] public bool MoveNext()
        {
            if (__1__state == 0)
            {
                __1__state = -1;
                _frameCnt_5__2 = Math.Max(1, (int)Math.Round(time / Time.fixedDeltaTime));
                _frameI_5__3 = 0;
            }
            else if (__1__state == 1)
            {
                __1__state = -1;
                _frameI_5__3++;
            }
            else return false;
            if (_frameI_5__3 >= _frameCnt_5__2) return false;
            __2__current = new WaitForFixedUpdate();
            __1__state = 1;
            return true;
        }
        [Rva(0x2acb4b0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __WaitForFixedSeconds_d__45() { } // Placeholder: for subclasses and for loading snapshots
    }
}
