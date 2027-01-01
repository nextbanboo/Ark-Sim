using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingMusic
{
    public bool inUse;
    public string selected;
    public Dictionary<string, BuildingMusicState> state;

    [Rva(0x52acc0)] public BuildingMusic() { }
}
