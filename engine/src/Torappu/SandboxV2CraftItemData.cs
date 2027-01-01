using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2CraftItemData
{
    public string itemId;
    public SandboxV2CraftItemType type;
    public string buildingUnlockDesc;
    public Dictionary<string, int> materialItems;
    public Dictionary<string, int> upgradeItems;
    public int outputRatio;
    public int withdrawRatio;
    public int repairCost;
    public bool isHidden;
    public string craftGroupId;
    public int recipeLevel;

    [Rva(0x2575210)] public bool ShouldSerializeisHidden() { return isHidden; }
    [Rva(0x52acc0)] public SandboxV2CraftItemData() { }
}
