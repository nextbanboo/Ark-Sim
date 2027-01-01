using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ForceUnitDirty : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d7e10)] get { return SourceType.ALL; }
        }
        [Rva(0x11d7c40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d7c40); }
        [Rva(0x11d7db0)] public SandboxV3ForceUnitDirty() { throw new NoImpl(0x11d7db0); }
    }
}
