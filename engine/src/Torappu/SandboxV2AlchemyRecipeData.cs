using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2AlchemyRecipeData
{
    public string recipeId;
    public List<SandboxV2AlchemyMaterialData> materials;
    public string itemId;
    public int onceAlchemyRatio;
    public int recipeLevel;
    public string unlockDesc;

    [Rva(0x52acc0)] public SandboxV2AlchemyRecipeData() { }
}
