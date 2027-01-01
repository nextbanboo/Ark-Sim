using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearCheckpointInRuntimeRoute : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x12837c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1283310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1283310); }
        [Rva(0x1283760)] public ClearCheckpointInRuntimeRoute() { throw new NoImpl(0x1283760); }
    }
}
