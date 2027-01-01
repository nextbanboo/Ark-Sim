using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerLowQCShopProgressData : PlayerCommonShopProgressData
{
    public string curGroupId;
    public int lggCostTotal;

    [Rva(0x225b550)] public PlayerLowQCShopProgressData() { throw new NoImpl(0x225b550); }
}
