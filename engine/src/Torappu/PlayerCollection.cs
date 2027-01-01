using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCollection
{
    public Dictionary<string, int> team;

    [Rva(0x2254250)] public PlayerCollection() { throw new NoImpl(0x2254250); }
}
