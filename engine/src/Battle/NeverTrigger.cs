using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class NeverTrigger : TargetTrigger
{
    public override Entity target
    {
        [Rva(0xad67f0)] get { return null; }
    }
    [Rva(0xad66e0)] public override bool Search(bool force) { return false; }
    [Rva(0xad6670)] public override bool CheckTargetIn(ILocatable target) { return false; }
    [Rva(0xad6750)] public NeverTrigger() { throw new NoImpl(0xad6750); }
}
