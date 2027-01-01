using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCommonShopProgressData
{
    public string curShopId;
    public List<PlayerGoodItemData> info;

    [Rva(0x22542e0)] public PlayerCommonShopProgressData() { throw new NoImpl(0x22542e0); }
}
