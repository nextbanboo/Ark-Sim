using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeV2Dungeon
{
    public Dictionary<int, PlayerRoguelikeV2Zone> zones;
    public int verticalCostDelta;

    [Rva(0x225da40)] public PlayerRoguelikeV2Dungeon() { throw new NoImpl(0x225da40); }
}
