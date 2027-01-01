using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3TryMaintainService : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11da310)] get { return SourceType.ALL; }
        }
        [Rva(0x11da090)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11da090); }
        [Rva(0x11da2b0)] public SandboxV3TryMaintainService() { throw new NoImpl(0x11da2b0); }
    }
}
