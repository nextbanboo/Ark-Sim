using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxFoodData
{
    public string id;
    public List<SandboxFoodAttribute> attributes;
    public List<SandboxFoodRecipeData> recipes;
    public List<SandboxFoodVariantData> variants;
    public int duration;
    public int sortId;

    [Rva(0x2574a50)] public bool ShouldSerializerecipes() { throw new NoImpl(0x2574a50); }
    [Rva(0x52acc0)] public SandboxFoodData() { }
}
