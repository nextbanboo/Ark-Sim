using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithElementBreak : AdvancedSelector
{
    public bool _CheckNotInElementBreak;

    [Rva(0xa2b2f0)] public override void OnPostFilter(List<Entity> candidates) { for(int i=(candidates?.Count??0)-1;i>=0;i--)if(candidates[i].isInEpBreakRecovery==_CheckNotInElementBreak)candidates.RemoveAt(i);base.OnPostFilter(candidates); }
    [Rva(0xa2b400)] public AdvancedSelectorWithElementBreak() { throw new NoImpl(0xa2b400); }
}
