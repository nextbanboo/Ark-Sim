using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2MapData
{
    public Dictionary<string, SandboxV2NodeData> nodes;
    public Dictionary<string, SandboxV2MapZoneData> zones;
    public SandboxV2MapConfig mapConfig;
    public string centerNodeId;
    public string monthModeNodeId;

    [Rva(0x2576e00)] public bool ShouldSerializezones() { throw new NoImpl(0x2576e00); }
    [Rva(0x52acc0)] public SandboxV2MapData() { }
}
