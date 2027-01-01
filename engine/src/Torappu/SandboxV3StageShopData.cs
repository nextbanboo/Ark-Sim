using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3StageShopData
{
    public string shopId;
    public string stageId;
    public SandboxV3ShopType shopType;
    public int priority;
    public bool canRefresh;
    public int displaySlot;

    [Rva(0x52acc0)] public SandboxV3StageShopData() { }
}
