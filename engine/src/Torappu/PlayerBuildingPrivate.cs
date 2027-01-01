using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingPrivate
{
    public int[] owners;
    public int comfort;
    public PlayerBuildingDIYSolution diySolution;

    [Rva(0x52acc0)] public PlayerBuildingPrivate() { }
}
