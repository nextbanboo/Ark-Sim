using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingShop
{
    public PlayerBuildingShopStock[] stock;
    public List<PlayerBuildingShopOutputItem> outputItem;

    [Rva(0x2251fa0)] public PlayerBuildingShop() { throw new NoImpl(0x2251fa0); }
}
