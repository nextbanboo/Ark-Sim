using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BuildRecipeData
{
    public string recipeCfgId;
    public string recipeItemId;
    public Dictionary<string, int> materials;
    public string outputItemId;
    public SandboxV3TrapType outputTrapType;
    public int withdrawRatio;
    public int outputCnt;

    [Rva(0x52acc0)] public SandboxV3BuildRecipeData() { }
}
