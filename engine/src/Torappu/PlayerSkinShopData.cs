using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSkinShopData
{
    public List<PlayerGoodItemData> info;
    public PlayerBlindboxData gachaGood;

    [Rva(0x225faf0)] public PlayerSkinShopData() { throw new NoImpl(0x225faf0); }
}
