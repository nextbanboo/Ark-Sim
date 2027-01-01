using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxMarkRushEnemyReachExit : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d33b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d31b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d31b0); }
        [Rva(0x11d3350)] public SandboxMarkRushEnemyReachExit() { throw new NoImpl(0x11d3350); }
    }
}
