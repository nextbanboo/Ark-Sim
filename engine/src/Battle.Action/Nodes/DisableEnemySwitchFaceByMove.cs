using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DisableEnemySwitchFaceByMove : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _disabled;

        public override SourceType allowedSource
        {
            [Rva(0x126dee0)] get { return SourceType.ALL; }
        }
        [Rva(0x126dd10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126dd10); }
        [Rva(0x126de70)] public DisableEnemySwitchFaceByMove() { throw new NoImpl(0x126de70); }
    }
}
