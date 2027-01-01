using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByAbilityIgnorePalsyInterrupt : ActionNode
    {
        public bool _unset;
        public bool _skipUnitCheck;

        public override SourceType allowedSource
        {
            [Rva(0x11fc360)] get { return SourceType.ALL; }
        }
        [Rva(0x11fc170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var a=snapshot.ability;if(a==null)return false;bool ok=a.ignorePalsyInterrupt;if(!_skipUnitCheck)ok=a.owner.CanDoAbilitySpellOn(a,out var reason)||reason!=Ability.FinishReason.PALSY||ok;return ok!=_unset; }
        [Rva(0x11fc300)] public FilterByAbilityIgnorePalsyInterrupt() { throw new NoImpl(0x11fc300); }
    }
}
