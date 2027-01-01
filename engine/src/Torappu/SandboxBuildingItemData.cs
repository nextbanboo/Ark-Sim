using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxBuildingItemData
{
    public string itemId;
    public int itemRarity;

    [Rva(0x52acc0)] public SandboxBuildingItemData() { }
}
