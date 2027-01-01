using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3MapData
{
    public Dictionary<string, SandboxV3MapTileData> tiles;
    public Dictionary<string, SandboxV3MapNodeData> nodes;
    public Dictionary<string, SandboxV3ZoneData> zones;
    public SandboxV3MapConfig mapConfig;

    [Rva(0x2579940)] public SandboxV3MapData() { throw new NoImpl(0x2579940); }
}
