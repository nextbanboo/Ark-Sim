using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Yields
{
    public static WaitForFixedUpdate sharedWaitForFixedUpdate;
    public static WaitForEndOfFrame sharedWaitForEndOfFrame;

    static Yields() { } // .cctor 0x61c1f0：静态数据从原版内存导入
}
