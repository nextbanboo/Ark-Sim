using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2BaseUpdateData
{
    public string baseLevelId;
    public int baseLevel;
    public SandboxV2BaseUpdateCondition[] conditions;
    public Dictionary<string, int> items;
    public SandboxV2BaseFunctionPreviewData[] previewDatas;
    public string scoreFactor;
    public int portableRepairCost;
    public int entryCount;
    public int repairCost;

    [Rva(0x52acc0)] public SandboxV2BaseUpdateData() { }
}
