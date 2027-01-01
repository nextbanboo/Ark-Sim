using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TileAppendInfo
{
    public string tileKey;
    public string name;
    public string description;
    public bool isFunctional;

    [Rva(0x52acc0)] public TileAppendInfo() { }
}
