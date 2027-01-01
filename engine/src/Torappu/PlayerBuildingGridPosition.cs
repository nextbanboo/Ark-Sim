using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingGridPosition
{
    public int x;
    public int y;
    public int dir;

    [Rva(0x52acc0)] public PlayerBuildingGridPosition() { }
}
