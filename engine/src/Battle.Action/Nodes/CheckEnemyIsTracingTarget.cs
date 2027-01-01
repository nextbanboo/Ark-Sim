using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyIsTracingTarget : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x120ef80)] get { return SourceType.ALL; }
        }
        [Rva(0x120ed90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120ed90); }
        [Rva(0x120ef10)] public CheckEnemyIsTracingTarget() { throw new NoImpl(0x120ef10); }
    }
}
