using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveCostTimerModifier : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1119250)] get { return SourceType.ALL; }
        }
        [Rva(0x1119080)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1119080); }
        [Rva(0x11191e0)] public RemoveCostTimerModifier() { throw new NoImpl(0x11191e0); }
    }
}
