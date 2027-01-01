using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Coroutine : YieldInstruction
{
    public nint m_Ptr;

    [Rva(0x52acc0)] public Coroutine() { }
    [Rva(0x6eced10)] public static void ReleaseCoroutine(nint ptr) { throw new NoImpl(0x6eced10); }
}
