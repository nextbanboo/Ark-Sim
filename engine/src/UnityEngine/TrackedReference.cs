using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class TrackedReference
{
    public nint m_Ptr;

    [Rva(0x52acc0)] [Visual] public TrackedReference() { }
    [Rva(0x6ee5f40)] [Visual] public static bool operator ==(TrackedReference x, TrackedReference y) { return default; }
    [Rva(0x6ee5fd0)] [Visual] public static bool operator !=(TrackedReference x, TrackedReference y) { return default; }
    [Rva(0x6ee5e50)] [Visual] public override bool Equals(object o) { return default; }
    [Rva(0x6ee5f30)] [Visual] public override int GetHashCode() { return default; }
    [Rva(0x6ee5fa0)] [Visual] public static implicit operator bool(TrackedReference exists) { return default; }
}
