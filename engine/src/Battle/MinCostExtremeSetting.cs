using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MinCostExtremeSetting
{
    public string key;
    public bool takeMax;
    public static MinCostExtremeSetting NONE;

    public bool isActive
    {
        [Rva(0x71f890)] get { return !string.IsNullOrEmpty(key); }
    }
    [Rva(0x52acc0)] public MinCostExtremeSetting() { }
    static MinCostExtremeSetting() { } // .cctor 0x71f7f0: static data is imported from original memory
}
