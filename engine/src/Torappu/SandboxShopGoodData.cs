using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxShopGoodData
{
    public string goodId;
    public string itemId;
    public int count;
    public SandboxShopCoinType coinType;
    public int value;
    public string itemPoolId;
    public int stock;
    public int weight;

    [Rva(0x52acc0)] public SandboxShopGoodData() { }
}
