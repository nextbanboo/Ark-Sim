using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EffectData
{
    public List<string> rune;
    public int shopRefreshDiscount;
    public int shopRefreshFree;
    public int shopSlotAdd;
    public Dictionary<string, int> shopStockAdd;
    public int shopDiscountRate;
    public Dictionary<string, int> gapGainItem;
    public int recipeRefreshDiscount;
    public Dictionary<string, List<SandboxV3BattleProductData>> productAdd;
    public Dictionary<string, Dictionary<string, List<SandboxV3BattleTrapDropData>>> trapDrop;
    public Dictionary<string, int> buildReturn;
    public int taskRefreshAdd;

    [Rva(0x52acc0)] public SandboxV3EffectData() { }
}
