using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ProsParam : IComparable
{
    public int threshold;
    public float plusValue;
    public int level;

    [Rva(0x2579b20)] public int CompareTo(object obj) { throw new NoImpl(0x2579b20); }
    [Rva(0x52acc0)] public SandboxV3ProsParam() { }
}
