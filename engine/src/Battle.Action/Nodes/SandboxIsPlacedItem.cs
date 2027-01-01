using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxIsPlacedItem : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d24f0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d2360)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d2360); }
        [Rva(0x11d2490)] public SandboxIsPlacedItem() { throw new NoImpl(0x11d2490); }
    }
}
