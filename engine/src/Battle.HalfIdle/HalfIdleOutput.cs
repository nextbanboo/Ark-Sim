using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.HalfIdle;

public partial class HalfIdleOutput
{
    public Dictionary<uint, int> characterLevelDict;
    public ListDict<string, int> resourceNumDict;
    public int bossState;
    public int battleProcess;

    [Rva(0xbbdb10)] public HalfIdleOutput() { throw new NoImpl(0xbbdb10); }
}
