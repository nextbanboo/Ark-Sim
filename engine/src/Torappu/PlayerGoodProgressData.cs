using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerGoodProgressData
{
    public int count;
    public int order;

    [Rva(0x225af80)] public PlayerGoodProgressData() { throw new NoImpl(0x225af80); }
}
