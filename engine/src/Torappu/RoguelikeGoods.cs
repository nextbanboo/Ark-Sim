using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeGoods
{
    public string instId;
    public string itemId;
    public int count;
    public string priceId;
    public int priceCount;

    [Rva(0x52acc0)] public RoguelikeGoods() { }
}
