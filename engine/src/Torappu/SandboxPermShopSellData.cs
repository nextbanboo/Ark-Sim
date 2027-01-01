using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxPermShopSellData
{
    public string itemId;
    public int countInUnit;
    public SandboxShopCoinType sellCoinType;
    public int sellVal;

    [Rva(0x52acc0)] public SandboxPermShopSellData() { }
}
