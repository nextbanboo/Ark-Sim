using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeZone
{
    public string zoneId;
    public Dictionary<int, PlayerRoguelikeNode> nodes;

    [Rva(0x225dc60)] public PlayerRoguelikeZone() { throw new NoImpl(0x225dc60); }
}
