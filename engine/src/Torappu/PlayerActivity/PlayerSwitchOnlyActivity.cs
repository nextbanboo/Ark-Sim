using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerActivity
{
    public partial class PlayerSwitchOnlyActivity
    {
        public Dictionary<string, int> rewards;

        [Rva(0x2260970)] public PlayerSwitchOnlyActivity() { throw new NoImpl(0x2260970); }
    }
}
