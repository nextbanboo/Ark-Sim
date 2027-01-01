using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TryRemoveRuntimeRoute : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1296390)] get { return SourceType.ALL; }
        }
        [Rva(0x1296180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1296180); }
        [Rva(0x1296330)] public TryRemoveRuntimeRoute() { throw new NoImpl(0x1296330); }
    }
}
