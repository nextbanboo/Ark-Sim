using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public static partial class BeforeRenderHelper
{
    public static List<OrderBlock> s_OrderBlocks;

    [Rva(0x6e93bf0)] [Visual] public static void Invoke() { }
    static BeforeRenderHelper() { } // .cctor 0x6e93d50：静态数据从原版内存导入

    public partial struct OrderBlock
    {
        public int order;
        public UnityEngine.Events.UnityAction callback;

    }
}
