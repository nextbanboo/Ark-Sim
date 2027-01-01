using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxPermShopGoodData
{
    public string goodId;
    public string itemId;
    public int count;
    public SandboxShopCoinType coinType;
    public int value;
    public int stock;

    [Rva(0x52acc0)] public SandboxPermShopGoodData() { }
}
