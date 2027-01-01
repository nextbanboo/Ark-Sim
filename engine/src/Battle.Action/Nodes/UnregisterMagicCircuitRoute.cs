using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UnregisterMagicCircuitRoute : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ae420)] get { return SourceType.ALL; }
        }
        [Rva(0x11ae200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ae200); }
        [Rva(0x11ae3b0)] public UnregisterMagicCircuitRoute() { throw new NoImpl(0x11ae3b0); }
    }
}
