using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHomeBackground
{
    public string selectedId;
    public Dictionary<string, PlayerHomeUnlockStatus> bgs;

    [Rva(0x225b120)] public PlayerHomeBackground() { throw new NoImpl(0x225b120); }
}
