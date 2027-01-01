using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class EPBreakBuffData
{
    public float elementBreakDuration;
    public float enemyElementBreakDuration;
    public List<string> elementBuffs;

    [Rva(0x52acc0)] public EPBreakBuffData() { return; }
}
