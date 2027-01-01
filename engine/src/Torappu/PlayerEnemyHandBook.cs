using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerEnemyHandBook
{
    public Dictionary<string, int> enemies;
    public Dictionary<string, List<string>> stage;

    [Rva(0x225a2d0)] public PlayerEnemyHandBook() { throw new NoImpl(0x225a2d0); }
}
