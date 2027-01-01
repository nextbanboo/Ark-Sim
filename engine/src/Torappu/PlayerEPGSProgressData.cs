using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerEPGSProgressData
{
    public List<PlayerGoodItemData> info;

    [Rva(0x225a1b0)] public PlayerEPGSProgressData() { throw new NoImpl(0x225a1b0); }
}
