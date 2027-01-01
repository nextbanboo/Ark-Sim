using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ShopGoodPoolData
{
    public string itemPoolId;
    public List<SandboxV3ShopGoodPoolItemData> normalItemList;
    public List<SandboxV3ShopGoodPoolItemData> guaranteeItemList;

    [Rva(0x52acc0)] public SandboxV3ShopGoodPoolData() { }
}
