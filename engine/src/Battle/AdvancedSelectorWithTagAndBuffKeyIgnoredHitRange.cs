using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithTagAndBuffKeyIgnoredHitRange : Torappu.Battle.AdvancedSelectorWithTagAndBuffKey
{

    [Rva(0xa85f50)] public AdvancedSelectorWithTagAndBuffKeyIgnoredHitRange() { throw new NoImpl(0xa85f50); }
    public override bool ignoreHitRange { [Rva(0xa85fb0)] get { return true; } }
}
