using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrisis
{
    public string currentSeason;
    public PlayerCrisisShop shop;
    public Dictionary<string, PlayerCrisisSeason> season;

    [Rva(0x2254700)] public PlayerCrisis() { throw new NoImpl(0x2254700); }
}
