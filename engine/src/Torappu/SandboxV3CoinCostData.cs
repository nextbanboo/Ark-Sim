using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3CoinCostData
{
    public SandboxShopCoinType coinType;
    public int coinCount;

    [Rva(0x52acc0)] public SandboxV3CoinCostData() { }
}
