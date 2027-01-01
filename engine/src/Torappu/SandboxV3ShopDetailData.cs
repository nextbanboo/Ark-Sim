using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ShopDetailData
{
    public List<SandboxShopSlotData> slotDataList;

    [Rva(0x2579be0)] public SandboxV3ShopDetailData() { throw new NoImpl(0x2579be0); }
}
