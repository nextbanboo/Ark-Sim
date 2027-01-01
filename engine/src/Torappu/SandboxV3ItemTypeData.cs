using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ItemTypeData
{
    public SandboxPermItemType itemType;
    public string itemTypeName;
    public bool isShopSell;
    public bool isBagShow;
    public SandboxV3BagItemType bagItemType;

    [Rva(0x52acc0)] public SandboxV3ItemTypeData() { }
}
