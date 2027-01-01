using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerReslock
{
    public Dictionary<string, int> inventory;
    public Dictionary<string, ListDict<int, PlayerConsumableItem>> consumable;

    [Rva(0x225ce70)] public PlayerReslock() { throw new NoImpl(0x225ce70); }
}
