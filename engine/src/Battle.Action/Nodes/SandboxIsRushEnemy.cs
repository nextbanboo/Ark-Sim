using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxIsRushEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d2930)] get { return SourceType.ALL; }
        }
        [Rva(0x11d26e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d26e0); }
        [Rva(0x11d28d0)] public SandboxIsRushEnemy() { throw new NoImpl(0x11d28d0); }
    }
}
