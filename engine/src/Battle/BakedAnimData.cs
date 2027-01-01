using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakedAnimData
{
    public string md5;
    public bool skipZeroFrameUpdate;
    public Dictionary<string, Dictionary<int, BakedMountPointData>> bakedMPDatas;
    public Dictionary<string, BakedEventTimeline> bakedEvents;

    [Rva(0x68d530)] public BakedAnimData() { bakedMPDatas = new(); bakedEvents = new(); }
}
