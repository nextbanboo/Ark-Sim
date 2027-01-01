using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2NodeUpgradeData
{
    public string nodeUpgradeId;
    public string name;
    public string description;
    public string upgradeDesc;
    public string upgradeTips;
    public SandboxPermItemType itemType;
    public SandboxV2ItemTrapTag itemTag;
    public int itemCnt;
    public int itemRarity;

    [Rva(0x52acc0)] public SandboxV2NodeUpgradeData() { }
}
