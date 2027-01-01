using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxFoodRecipeData
{
    public string foodId;
    public List<string> mats;

    [Rva(0x52acc0)] public SandboxFoodRecipeData() { }
}
