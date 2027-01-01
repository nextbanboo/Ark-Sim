using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorIgnoredHitRange : Torappu.Battle.AdvancedSelector
{

    [Rva(0xa83d80)] public AdvancedSelectorIgnoredHitRange() { throw new NoImpl(0xa83d80); }
    public override bool ignoreHitRange { [Rva(0xa83e00)] get { return true; } }
}
