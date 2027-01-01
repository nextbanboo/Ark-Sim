using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCashProgressData
{
    public List<PlayerGoodItemData> info;

    [Rva(0x2252e80)] public PlayerCashProgressData() { throw new NoImpl(0x2252e80); }
}
