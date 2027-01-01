using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingDIYPreset
{
    public string name;
    public string roomType;
    public PlayerBuildingDIYSolution solution;
    public string thumbnail;

    [Rva(0x52acc0)] public PlayerBuildingDIYPreset() { }
}
