using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxSetUniEnemyStatus : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d6ba0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d67a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d67a0); }
        [Rva(0x11d6b40)] public SandboxSetUniEnemyStatus() { throw new NoImpl(0x11d6b40); }
    }
}
