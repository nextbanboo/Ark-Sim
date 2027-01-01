using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerDexNav
{
    public PlayerEnemyHandBook enemy;
    public PlayerFormulaUnlockRecord formula;

    [Rva(0x2259cf0)] public PlayerDexNav() { throw new NoImpl(0x2259cf0); }
}
