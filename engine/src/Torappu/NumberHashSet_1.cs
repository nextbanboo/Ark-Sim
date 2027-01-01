using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public abstract partial class NumberHashSet<TNumber> : Dictionary<TNumber, object> where TNumber : struct
{
    public bool Contains(TNumber target) { throw new NoImpl(0x0); }
    public bool Add(TNumber target) { throw new NoImpl(0x0); }
    public NumberHashSet<TNumber>.SetEnumerator GetEnumerator() { throw new NoImpl(0x0); }
    public NumberHashSet() { // Native calls only the base Dictionary<TNumber,object> constructor.
 }

    public partial struct SetEnumerator : IDisposable
    {
        public Dictionary<TNumber, object>.Enumerator dictEnum;

        public TNumber Current
        {
            get { throw new NoImpl(0x0); }
        }
        public bool MoveNext() { throw new NoImpl(0x0); }
        public void Dispose() { throw new NoImpl(0x0); }
    }
}
