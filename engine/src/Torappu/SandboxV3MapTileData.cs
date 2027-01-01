using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3MapTileData
{
    public string tileId;
    public SandboxV3MapTileType tileType;
    public SandboxV3MapGridPos gridPos;
    public string tileResId;
    public int tileResRotateZ;
    public string tileDecoId;
    public int tileDecoRotateZ;
    public int height;
    public string nodeId;

    [Rva(0x52acc0)] public SandboxV3MapTileData() { }
}
