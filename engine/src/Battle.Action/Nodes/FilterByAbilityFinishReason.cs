using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByAbilityFinishReason : ActionNode
    {
        public Ability.FinishReason _finishReason;
        public bool _useBuffAbility;

        public override SourceType allowedSource
        {
            [Rva(0x11fc110)] get { return SourceType.ALL; }
        }
        [Rva(0x11fbfa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var a=_useBuffAbility?snapshot.buff?.ability:snapshot.ability;return a!=null&&a.abilityFinishReason==_finishReason; }
        [Rva(0x11fc0b0)] public FilterByAbilityFinishReason() { throw new NoImpl(0x11fc0b0); }
    }
}
