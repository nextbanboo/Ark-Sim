using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ShopInfo
{
    public PlayerTemplateShop permShop;
    public Dictionary<string, PlayerTemplateShop> seasonShop;

    [Rva(0x52acc0)] public ShopInfo() { }
}
