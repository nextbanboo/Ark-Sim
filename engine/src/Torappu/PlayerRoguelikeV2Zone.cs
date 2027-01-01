using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeV2Zone
{
    public string id;
    public Dictionary<int, PlayerRoguelikeNode> nodes;
    public List<string> variation;
    public PlayerRoguelikeZoneType zoneType;

    [Rva(0x225dad0)] public PlayerRoguelikeV2Zone() { throw new NoImpl(0x225dad0); }
}
