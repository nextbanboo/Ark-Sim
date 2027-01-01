using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHighQCShopProgressData
{
    public List<PlayerGoodItemData> info;
    public Dictionary<string, PlayerGoodProgressData> progressInfo;

    [Rva(0x225b050)] public PlayerHighQCShopProgressData() { throw new NoImpl(0x225b050); }
}
