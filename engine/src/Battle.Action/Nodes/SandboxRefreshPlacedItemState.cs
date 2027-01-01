using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRefreshPlacedItemState : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d5a50)] get { return SourceType.ALL; }
        }
        [Rva(0x11d5580)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d5580); }
        [Rva(0x11d59f0)] public SandboxRefreshPlacedItemState() { throw new NoImpl(0x11d59f0); }
    }
}
