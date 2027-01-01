using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingMusicState
{
    public int[] progress;
    public bool unlock;

    [Rva(0x52acc0)] public BuildingMusicState() { }
}
