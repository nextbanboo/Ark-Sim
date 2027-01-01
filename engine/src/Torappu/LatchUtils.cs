using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class LatchUtils
{
    [Rva(0x6a84df0)] public static void NullableUnlock(InvokeWhenUnlock latch) { throw new NoImpl(0x6a84df0); }
    [Rva(0x6a84d80)] public static void NullableInvoke(InvokeWhenUnlock latch, Action callback) { throw new NoImpl(0x6a84d80); }
    [Rva(0x6a84e40)] public static IEnumerator NullableWaitUntilUnlocked(InvokeWhenUnlock latch) { throw new NoImpl(0x6a84e40); }

    public partial class InvokeWhenUnlock
    {
        public bool m_unlocked;
        public Action m_callback;

        [Rva(0x6a83b60)] public void Unlock() { throw new NoImpl(0x6a83b60); }
        [Rva(0x6a83b00)] public void Invoke(Action callback) { throw new NoImpl(0x6a83b00); }
        [Rva(0x5244c0)] public bool IsUnlocked() { return m_unlocked; }
        [Rva(0x6a83ac0)] public void Forget(Action callback) { throw new NoImpl(0x6a83ac0); }
        [Rva(0x6a83a90)] public void ForgetAndLock() { throw new NoImpl(0x6a83a90); }
        [Rva(0x6a83bb0)] public void _ConsumeIfUnlocked() { throw new NoImpl(0x6a83bb0); }
        [Rva(0x52acc0)] public InvokeWhenUnlock() { }
    }
}
