using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetAtkScaleZero : ActionNode
    {
        public bool _filterApplyWay;
        public SourceApplyWay _applyWay;

        public override SourceType allowedSource
        {
            [Rva(0x117b000)] get { return SourceType.ALL; }
        }
        [Rva(0x117ae60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117ae60); }
        [Rva(0x117afa0)] public SetAtkScaleZero() { throw new NoImpl(0x117afa0); }
    }
}
