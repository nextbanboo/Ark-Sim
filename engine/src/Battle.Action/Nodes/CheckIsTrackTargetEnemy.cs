using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIsTrackTargetEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11808b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11806f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11806f0); }
        [Rva(0x1180840)] public CheckIsTrackTargetEnemy() { throw new NoImpl(0x1180840); }
    }
}
