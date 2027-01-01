using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class AsyncUtil
{
    [Rva(0x682550)] public static IEnumerator WaitForFixedSeconds(float time) { return new _WaitForFixedSeconds_d__0(0) { time = time }; }
    [Rva(0x682760)] public static IEnumerator WaitWhileForFixedSeconds(Func<bool> predicate, float time) { return new _WaitWhileForFixedSeconds_d__1(0) { predicate = predicate, time = time }; }
    [Rva(0x6825c0)] public static IEnumerator WaitUntilForFixedSeconds(Func<bool> predicate, float time) { throw new NoImpl(0x6825c0); }
    [Rva(0x682450)] public static IEnumerator WaitForConditionalFixedSeconds(float time, Func<bool> condition) { throw new NoImpl(0x682450); }
    [Rva(0x6826e0)] public static IEnumerator WaitWhileFixed(Func<bool> predicate) { return new _WaitWhileFixed_d__4(0) { predicate = predicate }; }
    [Rva(0x6824e0)] public static IEnumerator WaitForFixedSeconds(FP time) { return new _WaitForFixedSeconds_d__5(0) { time=time }; }
    [Rva(0x6827f0)] public static IEnumerator WaitWhileForFixedSeconds(Func<bool> predicate, FP time) { return new _WaitWhileForFixedSeconds_d__6(0) { time=time, predicate=predicate }; }
    [Rva(0x682650)] public static IEnumerator WaitUntilForFixedSeconds(Func<bool> predicate, FP time) { throw new NoImpl(0x682650); }
    [Rva(0x682220)] public static CoroutineId InvokeFixedDelayGlobal(System.Action cb, float delay) { if(!BattleController.hasInstance){DLog.LogError("[BattleController] Failed to invoke asyncly since BattleController is invalid.");return CoroutineId.NULL;}return InvokeAsyncFixedSeconds(BattleController.instance,cb,delay); }
    [Rva(0x682340)] public static CoroutineId InvokeNextFixedFrameGlobal(System.Action cb) { if(!BattleController.hasInstance){DLog.LogError("[BattleController] Failed to invoke asyncly since BattleController is invalid.");return CoroutineId.NULL;}return InvokeNextFixedFrame(BattleController.instance,cb); }
    public static CoroutineId InvokeNextFixedFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { return BattleController.StartBattleCoroutine(mono, _InvokeNextFixedFrame(mono, cb)); }
    public static CoroutineId InvokeNextFixedFrame<T>(T mono, System.Action cb) where T : MonoBehaviour { return BattleController.StartBattleCoroutine(mono, _InvokeNextFixedFrame(mono, cb)); }
    public static IEnumerator _InvokeNextFixedFrame<T>(T mono, Action<T> cb) where T : MonoBehaviour { return new __InvokeNextFixedFrame_d__12<T>(0) { mono = mono, cb = cb }; }
    public static IEnumerator _InvokeNextFixedFrame<T>(T mono, System.Action cb) where T : MonoBehaviour { return new __InvokeNextFixedFrame_d__13<T>(0) { cb = cb }; }
    public static CoroutineId InvokeAsyncFixedSeconds<T>(T mono, Action<T> cb, float delay) where T : MonoBehaviour { return BattleController.StartBattleCoroutine(mono, _InvokeAsyncFixedSeconds(mono, cb, delay)); }
    public static CoroutineId InvokeAsyncFixedSeconds<T>(T mono, System.Action cb, float delay) where T : MonoBehaviour { return BattleController.StartBattleCoroutine(mono, _InvokeAsyncFixedSeconds(mono, cb, delay)); }
    public static CoroutineId InvokeAsyncConditionalFixedSeconds<T>(T mono, System.Action cb, float delay, Func<bool> condition) where T : MonoBehaviour { throw new NoImpl(0x0); }
    public static IEnumerator _InvokeAsyncFixedSeconds<T>(T mono, Action<T> cb, float delay) where T : MonoBehaviour { return new __InvokeAsyncFixedSeconds_d__17<T>(0) { mono = mono, cb = cb, delay = delay }; }
    public static IEnumerator _InvokeAsyncFixedSeconds<T>(T mono, System.Action cb, float delay) where T : MonoBehaviour { return new __InvokeAsyncFixedSeconds_d__18<T>(0) { cb = cb, delay = delay }; }
    public static IEnumerator _InvokeAsyncConditionalFixedSeconds<T>(T mono, System.Action cb, float delay, Func<bool> condition) where T : MonoBehaviour { throw new NoImpl(0x0); }

    public sealed partial class _WaitForFixedSeconds_d__0 : IEnumerator<object>, IEnumerator, IDisposable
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
        [Rva(0x552860)] public _WaitForFixedSeconds_d__0(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x693ec0)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;_frameCnt_5__2=Math.Max(1,Mathf.RoundToInt(time/BattleController.deltaPlayTime));_frameI_5__3=0;break;case 1:__1__state=-1;++_frameI_5__3;break;default:return false;}if(_frameCnt_5__2<=_frameI_5__3)return false;__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true; }
        [Rva(0x693fc0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitForFixedSeconds_d__0() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _WaitWhileForFixedSeconds_d__1 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public float time;
        public Func<bool> predicate;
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
        [Rva(0x552860)] public _WaitWhileForFixedSeconds_d__1(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x694610)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;_frameCnt_5__2=Math.Max(1,Mathf.RoundToInt(time/BattleController.deltaPlayTime));_frameI_5__3=0;break;case 1:__1__state=-1;if(!predicate())return false;++_frameI_5__3;break;default:return false;}if(_frameCnt_5__2<=_frameI_5__3)return false;__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true; }
        [Rva(0x694730)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitWhileForFixedSeconds_d__1() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _WaitWhileFixed_d__4 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Func<bool> predicate;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _WaitWhileFixed_d__4(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x694510)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;break;case 1:__1__state=-1;if(!predicate())return false;break;default:return false;}__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true; }
        [Rva(0x6945c0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitWhileFixed_d__4() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _WaitForFixedSeconds_d__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public FP time;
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
        [Rva(0x552860)] public _WaitForFixedSeconds_d__5(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x694010)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;_frameCnt_5__2=Math.Max(1,MathUtil.RoundToInt(time/(FP)BattleController.deltaPlayTime));_frameI_5__3=0;break;case 1:__1__state=-1;++_frameI_5__3;break;default:return false;}if(_frameCnt_5__2<=_frameI_5__3)return false;__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true; }
        [Rva(0x694180)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitForFixedSeconds_d__5() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _WaitWhileForFixedSeconds_d__6 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public FP time;
        public Func<bool> predicate;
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
        [Rva(0x552860)] public _WaitWhileForFixedSeconds_d__6(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x694780)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;_frameCnt_5__2=Math.Max(1,MathUtil.RoundToInt(time/(FP)BattleController.deltaPlayTime));_frameI_5__3=0;break;case 1:__1__state=-1;if(!predicate())return false;++_frameI_5__3;break;default:return false;}if(_frameCnt_5__2<=_frameI_5__3)return false;__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true; }
        [Rva(0x694910)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _WaitWhileForFixedSeconds_d__6() { } // Placeholder: for subclasses and for loading snapshots
    }
}
