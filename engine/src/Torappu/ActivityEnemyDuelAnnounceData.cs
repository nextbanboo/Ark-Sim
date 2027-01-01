using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActivityEnemyDuelAnnounceData : ITimeValidInfo
{
    public long startTs;
    public long endTs;
    public string announceText;
    public bool showNew;

    [Rva(0x52e660)] public long GetStartTs() { return startTs; }
    [Rva(0x523c50)] public long GetEndTs() { return endTs; }
    [Rva(0x52acc0)] public ActivityEnemyDuelAnnounceData() { }
}
