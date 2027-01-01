using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxIsConstructItem : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d20a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d1ea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d1ea0); }
        [Rva(0x11d2040)] public SandboxIsConstructItem() { throw new NoImpl(0x11d2040); }
    }
}
