using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTower
{
    public TowerCurrent current;
    public TowerOuter outer;
    public TowerSeason season;

    [Rva(0x2260b60)] public PlayerTower() { throw new NoImpl(0x2260b60); }
}
