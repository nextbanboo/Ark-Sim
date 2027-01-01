using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AlwaysTrigger : TargetTrigger
{
    public override Entity target
    {
        [Rva(0xa9acd0)] get { return null; }
    }
    public override bool isReadyToTrig
    {
        [Rva(0xa9ac70)] get { return true; }
    }
    [Rva(0xa9ab90)] public override bool Search(bool force) { return true; }
    [Rva(0xa9ab20)] public override bool CheckTargetIn(ILocatable target) { return true; }
    [Rva(0xa9ac10)] public AlwaysTrigger() { throw new NoImpl(0xa9ac10); }
}
