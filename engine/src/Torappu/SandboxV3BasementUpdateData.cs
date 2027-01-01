using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BasementUpdateData
{
    public string baseLevelId;
    public int baseLevel;
    public string baseDesc;
    public string levelId;
    public string wonderId;
    public SandboxV3BasementUpdateCondition[] conditions;
    public Dictionary<string, int> items;
    public SandboxV3BasementFunctionPreviewData[] previewDatas;
    public List<ItemBundle> rewards;

    [Rva(0x25778b0)] public SandboxV3BasementUpdateData() { throw new NoImpl(0x25778b0); }
}
