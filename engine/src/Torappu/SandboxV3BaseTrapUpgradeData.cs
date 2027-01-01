using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BaseTrapUpgradeData
{
    public string itemId;
    public string upgradeItemId;
    public List<SandboxV3CoinCostData> costCoinList;
    public string upgradeDesc;
    public string upgradeCondition;
    public List<string> upgradeParamList;

    [Rva(0x52acc0)] public SandboxV3BaseTrapUpgradeData() { }
}
