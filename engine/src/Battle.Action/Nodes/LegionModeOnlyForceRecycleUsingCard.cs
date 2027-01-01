using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyForceRecycleUsingCard : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a7640)] get { return SourceType.ALL; }
        }
        [Rva(0x11a73b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a73b0); }
        [Rva(0x11a75d0)] public LegionModeOnlyForceRecycleUsingCard() { throw new NoImpl(0x11a75d0); }
    }
}
