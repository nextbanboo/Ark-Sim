using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerFurnitureShopData
{
    public List<PlayerGoodItemData> info;
    public Dictionary<string, int> groupInfo;

    [Rva(0x225a930)] public PlayerFurnitureShopData() { throw new NoImpl(0x225a930); }
}
