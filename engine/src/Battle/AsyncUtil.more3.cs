using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class AsyncUtil
{
    public sealed partial class __InvokeAsyncFixedSeconds_d__17<T> : IEnumerator<object>, IEnumerator, IDisposable where T : MonoBehaviour
    {
        public int __1__state;
        public object __2__current;
        public float delay;
        public Action<T> cb;
        public T mono;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        public __InvokeAsyncFixedSeconds_d__17(int __1__state) { this.__1__state = __1__state; }
        void IDisposable.Dispose() {  }
        public bool MoveNext() { switch (__1__state) { case 0: __1__state = -1; __2__current = WaitForFixedSeconds(delay); __1__state = 1; return true; case 1: __1__state = -1; cb(mono); return false; default: return false; } }
        void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __InvokeAsyncFixedSeconds_d__17() { } // Placeholder: for subclasses and for loading snapshots
    }
    public sealed partial class __InvokeAsyncFixedSeconds_d__18<T> : IEnumerator<object>, IEnumerator, IDisposable where T : MonoBehaviour
    {
        public int __1__state;
        public object __2__current;
        public float delay;
        public System.Action cb;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        public __InvokeAsyncFixedSeconds_d__18(int __1__state) { this.__1__state = __1__state; }
        void IDisposable.Dispose() {  }
        public bool MoveNext() { switch (__1__state) { case 0: __1__state = -1; __2__current = WaitForFixedSeconds(delay); __1__state = 1; return true; case 1: __1__state = -1; cb(); return false; default: return false; } }
        void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __InvokeAsyncFixedSeconds_d__18() { } // Placeholder: for subclasses and for loading snapshots
    }
    public sealed partial class __InvokeNextFixedFrame_d__12<T> : IEnumerator<object>, IEnumerator, IDisposable where T : MonoBehaviour
    {
        public int __1__state;
        public object __2__current;
        public Action<T> cb;
        public T mono;
        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        public __InvokeNextFixedFrame_d__12(int __1__state) { this.__1__state = __1__state; }
        void IDisposable.Dispose() {  }
        public bool MoveNext() { switch (__1__state) { case 0: __1__state = -1; __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; case 1: __1__state = -1; cb(mono); return false; default: return false; } }
        void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __InvokeNextFixedFrame_d__12() { } // Placeholder: for subclasses and for loading snapshots
    }
    public sealed partial class __InvokeNextFixedFrame_d__13<T> : IEnumerator<object>, IEnumerator, IDisposable where T : MonoBehaviour
    {
        public int __1__state;
        public object __2__current;
        public System.Action cb;
        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        public __InvokeNextFixedFrame_d__13(int __1__state) { this.__1__state = __1__state; }
        void IDisposable.Dispose() {  }
        public bool MoveNext() { switch (__1__state) { case 0: __1__state = -1; __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; case 1: __1__state = -1; cb(); return false; default: return false; } }
        void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __InvokeNextFixedFrame_d__13() { } // Placeholder: for subclasses and for loading snapshots
    }
}
