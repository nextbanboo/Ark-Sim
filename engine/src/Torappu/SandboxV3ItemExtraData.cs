using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3ItemExtraData
{
    public string itemId;
    public SandboxPermItemType itemType;
    public string trapCfgId;
    public string recipeCfgId;
    public string relicCfgId;
    public int itemRarity;
    public int itemSortId1;
    public int itemSortId2;
    public bool isBagPreview;

    [Rva(0x25798b0)] public SandboxV3ItemExtraData() { throw new NoImpl(0x25798b0); }
}
