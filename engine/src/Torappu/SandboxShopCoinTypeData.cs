using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxShopCoinTypeData
{
    public SandboxShopCoinType coinTye;
    public string itemId;
    public string coinIcon;
    public string coinColorStr;

    [Rva(0x52acc0)] public SandboxShopCoinTypeData() { }
}
