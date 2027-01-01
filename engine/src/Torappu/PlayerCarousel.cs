using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCarousel
{
    public PlayerCarouselFurnitureShopData furnitureShop;

    [Rva(0x2252c20)] public PlayerCarousel() { throw new NoImpl(0x2252c20); }

    public partial class PlayerCarouselFurnitureShopData
    {
        public Dictionary<string, int> goods;
        public Dictionary<string, int> groups;

        [Rva(0x2252b60)] public PlayerCarouselFurnitureShopData() { throw new NoImpl(0x2252b60); }
    }
}
