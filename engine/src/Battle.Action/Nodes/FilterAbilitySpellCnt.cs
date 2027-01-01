using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterAbilitySpellCnt : ActionNode
    {
        public ActionTargetType _ownerType;
        public CompareType _condType;
        public float _compareValue;

        public override SourceType allowedSource
        {
            [Rva(0x11fbf40)] get { return SourceType.ALL; }
        }
        [Rva(0x11fbd00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fbd00); }
        [Rva(0x11fbed0)] public FilterAbilitySpellCnt() { throw new NoImpl(0x11fbed0); }
    }
}
