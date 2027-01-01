using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCrisisV2
{
    public string currentSeason;
    public Dictionary<string, PlayerCrisisV2Season> seasons;
    public PlayerCrisisShop shop;
    public long newRecordTs;
    public long nextRefreshTs;

    [Rva(0x2254640)] public PlayerCrisisV2() { throw new NoImpl(0x2254640); }
}
