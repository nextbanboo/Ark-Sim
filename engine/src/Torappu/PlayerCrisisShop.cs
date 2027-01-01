using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrisisShop
{
    public int coin;
    public List<PlayerGoodItemData> info;
    public Dictionary<string, PlayerGoodProgressData> progressInfo;

    [Rva(0x2254370)] public PlayerCrisisShop() { throw new NoImpl(0x2254370); }
}
