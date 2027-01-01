using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2MapZoneData
{
    public string zoneId;
    public Vector2 center;
    public List<Vector2> vertices;
    public List<List<int>> triangles;
    public bool hasBorder;

    [Rva(0x876920)] public bool ShouldSerializecenter() { return hasBorder; }
    [Rva(0x876920)] public bool ShouldSerializevertices() { return hasBorder; }
    [Rva(0x876920)] public bool ShouldSerializetriangles() { return hasBorder; }
    [Rva(0x52acc0)] public SandboxV2MapZoneData() { }
}
