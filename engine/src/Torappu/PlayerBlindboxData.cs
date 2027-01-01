using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBlindboxData
{
    public List<PlayerGoodItemData> info;

    [Rva(0x2251190)] public PlayerBlindboxData() { throw new NoImpl(0x2251190); }
}
