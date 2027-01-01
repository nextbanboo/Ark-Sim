using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class PoolManagerExtensions
{
    [Rva(0x692380)] public static void _RecycleInternal(Torappu.ObjectPool.PoolManager pool, GameObject obj, float delay) { throw new NoImpl(0x692380); }
    [Rva(0x692260)] public static void _RecycleInternal(Torappu.ObjectPool.PoolManager pool, Component comp, float delay) { throw new NoImpl(0x692260); }
    [Rva(0x692100)] public static IEnumerator _RecycleAsync(Torappu.ObjectPool.PoolManager pool, GameObject obj, float delay) { throw new NoImpl(0x692100); }
    [Rva(0x6921b0)] public static IEnumerator _RecycleAsync(Torappu.ObjectPool.PoolManager pool, Component comp, float delay) { throw new NoImpl(0x6921b0); }
    [Rva(0x691f70)] public static void RecycleAsyncByBattleCoroutine(GameObject obj, float delay) { throw new NoImpl(0x691f70); }
    [Rva(0x691d70)] public static void RecycleAsyncByBattleCoroutine(Component comp, float delay) { var pool=SingletonMonoBehaviour<Torappu.ObjectPool.PoolManager>.instance;if(pool.usePoolManager){if(comp!=null)BattleController.StartBattleCoroutine(pool,new __RecycleAsync_d__3(0){pool=pool,comp=comp,delay=delay});}else{if(comp is Torappu.ObjectPool.IReusable r)r.OnRecycle();UnityEngine.Object.Destroy(comp.gameObject,delay);} }

    public sealed partial class __RecycleAsync_d__3 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public float delay;
        public Component comp;
        public Torappu.ObjectPool.PoolManager pool;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __RecycleAsync_d__3(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x694a30)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;__2__current=AsyncUtil.WaitForFixedSeconds(delay);__1__state=1;return true;case 1:__1__state=-1;if(!ObjectExtensions.IsDestroyedOrNull(comp)){if(comp is Torappu.ObjectPool.IReusable r)r.OnRecycle();pool.BattleOnly_RawRecycle(comp.gameObject);}break;}return false; }
        [Rva(0x694b60)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __RecycleAsync_d__3() { } // Placeholder: for subclasses and for loading snapshots
    }
}
