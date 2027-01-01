using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ServiceSave
{
    public GridPosition gridPosition;
    public int recipeIdx;
    public bool isAffecting;

    [Rva(0x52acc0)] public SandboxV3ServiceSave() { }
}
