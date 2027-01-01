using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRoguelikeCursor
{
    public int zoneIndex;
    public RoguelikeNodePosition position;
    public PlayerRoguelikeState state;

    [Rva(0x225d360)] public PlayerRoguelikeCursor() { throw new NoImpl(0x225d360); }
}
