using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct SafeRect
{
    public static SafeRect EMPTY;
    public int left;
    public int right;
    public int top;
    public int bottom;

    static SafeRect() { } // .cctor 0x527f60: static data is imported from original memory
}
