using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ImportantEnemyInheritStatus : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d8050)] get { return SourceType.ALL; }
        }
        [Rva(0x11d7e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d7e70); }
        [Rva(0x11d7ff0)] public SandboxV3ImportantEnemyInheritStatus() { throw new NoImpl(0x11d7ff0); }
    }
}
