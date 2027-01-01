using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public static partial class BeforeRenderHelper
{
    public static List<OrderBlock> s_OrderBlocks;

    [Rva(0x6e93bf0)] [Visual] public static void Invoke() { }
    static BeforeRenderHelper() { } // .cctor 0x6e93d50: static data is imported from original memory

    public partial struct OrderBlock
    {
        public int order;
        public UnityEngine.Events.UnityAction callback;

    }
}
