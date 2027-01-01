using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakedSpineData
{
    public Dictionary<string, BakedAnimData> bakedAnimDatas;

    [Rva(0x68d600)] public BakedSpineData() { bakedAnimDatas = new(); }
}
