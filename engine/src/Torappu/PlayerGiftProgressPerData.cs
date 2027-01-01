using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerGiftProgressPerData
{
    public List<PlayerGoodItemData> info;
    public List<string> valid;

    [Rva(0x225aeb0)] public PlayerGiftProgressPerData() { throw new NoImpl(0x225aeb0); }
}
