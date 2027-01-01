using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerClassicQCShopProgressData
{
    public List<PlayerGoodItemData> info;
    public Dictionary<string, PlayerGoodProgressData> progressInfo;

    [Rva(0x22540b0)] public PlayerClassicQCShopProgressData() { throw new NoImpl(0x22540b0); }
}
