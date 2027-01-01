using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3SummonEnemiesSave
{
    public GridPosition gridPosition;
    public string id;
    public List<SummonEnemy> enemies;

    [Rva(0x52acc0)] public SandboxV3SummonEnemiesSave() { }
}
