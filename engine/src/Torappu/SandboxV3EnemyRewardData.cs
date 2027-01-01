using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3EnemyRewardData
{
    public string sourceId;
    public ListDict<int, List<SandboxV3EnemyRewardItem>> slotDict;

    [Rva(0x25796c0)] public SandboxV3EnemyRewardData() { throw new NoImpl(0x25796c0); }
}
