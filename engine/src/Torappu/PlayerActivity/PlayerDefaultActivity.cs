using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerDefaultActivity
    {
        public int coin;
        public Dictionary<string, int> shop;

        [Rva(0x52acc0)] public PlayerDefaultActivity() { }
    }
}
