using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterAbilityApplyWay : ActionNode
    {
        public SourceApplyWay _applyWayFilter;

        public override SourceType allowedSource
        {
            [Rva(0x11fb930)] get { return SourceType.ALL; }
        }
        [Rva(0x11fb7c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fb7c0); }
        [Rva(0x11fb8c0)] public FilterAbilityApplyWay() { throw new NoImpl(0x11fb8c0); }
    }
}
