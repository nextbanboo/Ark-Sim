using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct RangeInt
{
    public int start;
    public int length;

    public int end
    {
        [Rva(0x6edb8f0)] [Visual] get { return default; }
    }
    [Rva(0x533de0)] [Visual] public RangeInt(int start, int length) : this() { }
}
