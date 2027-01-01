using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ProcessorRecipeSave
{
    public GridPosition gridPosition;
    public int recipeIdx;
    public bool isEnabled;

    [Rva(0x52acc0)] public SandboxV3ProcessorRecipeSave() { }
}
