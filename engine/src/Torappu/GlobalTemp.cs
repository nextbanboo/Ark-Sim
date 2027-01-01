using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class GlobalTemp
{
    public static Collider2D[] COLLIDERS_ARRAY;
    public static List<int> INT_LIST;

    static GlobalTemp() { } // .cctor 0x6a408f0：静态数据从原版内存导入
}
