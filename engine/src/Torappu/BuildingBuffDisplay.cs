using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingBuffDisplay
{
    public int baseBuff;
    public int buff;

    [Rva(0x52acc0)] public BuildingBuffDisplay() { }
}
