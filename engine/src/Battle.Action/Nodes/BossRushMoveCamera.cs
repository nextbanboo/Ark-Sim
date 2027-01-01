using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BossRushMoveCamera : ActionNode
    {
        public bool _useAnotherColEnd;

        public override SourceType allowedSource
        {
            [Rva(0x10f4090)] get { return SourceType.ALL; }
        }
        [Rva(0x10f3e90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f3e90); }
        [Rva(0x10f4030)] public BossRushMoveCamera() { throw new NoImpl(0x10f4030); }
    }
}
