using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Map
{
    public Dictionary<string, PlayerSandboxV3Zone> unlockZones;
    public Dictionary<string, PlayerSandboxV3Node> unlockNodes;

    [Rva(0x225eac0)] public PlayerSandboxV3Map() { throw new NoImpl(0x225eac0); }
}
