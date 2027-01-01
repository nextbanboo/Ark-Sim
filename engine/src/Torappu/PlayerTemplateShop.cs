using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTemplateShop
{
    public int coin;
    public List<PlayerGoodItemData> info;
    public Dictionary<string, PlayerGoodProgressData> progressInfo;
    public int? coinUsed;
    public List<string> mainRewardRecv;

    [Rva(0x2260a00)] public PlayerTemplateShop() { throw new NoImpl(0x2260a00); }
}
