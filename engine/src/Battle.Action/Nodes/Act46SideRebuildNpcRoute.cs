using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideRebuildNpcRoute : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b6530)] get { return SourceType.ALL; }
        }
        [Rva(0x10b62c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b62c0); }
        [Rva(0x10b64c0)] public Act46SideRebuildNpcRoute() { throw new NoImpl(0x10b64c0); }
    }
}
