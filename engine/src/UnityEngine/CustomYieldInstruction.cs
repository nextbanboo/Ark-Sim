using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public abstract partial class CustomYieldInstruction : IEnumerator
{
    public abstract bool keepWaiting { get; }
    public object Current
    {
        [Rva(0x6ea0510)] get { return null; }
    }
    [Rva(0x6eced50)] public bool MoveNext() { return keepWaiting; }
    [Rva(0x527f60)] public virtual void Reset() { }
    [Rva(0x52acc0)] public CustomYieldInstruction() { }
}
