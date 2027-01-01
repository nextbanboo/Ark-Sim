using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ProcessRecipeData
{
    public string recipeCfgId;
    public int recipeLevel;
    public string recipeItemId;
    public Dictionary<string, int> materials;
    public string outputItemId;
    public int outputCnt;
    public int outputProsperity;
    public string recipeName;
    public string outputSkillIcon;

    [Rva(0x52acc0)] public SandboxV3ProcessRecipeData() { }
}
