using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3TryProcess : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11da5f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11da370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11da370); }
        [Rva(0x11da590)] public SandboxV3TryProcess() { throw new NoImpl(0x11da590); }
    }
}
