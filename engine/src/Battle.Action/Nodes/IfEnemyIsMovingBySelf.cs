using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfEnemyIsMovingBySelf : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1219650)] get { return SourceType.ALL; }
        }
        [Rva(0x1219460)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1219460); }
        [Rva(0x12195e0)] public IfEnemyIsMovingBySelf() { throw new NoImpl(0x12195e0); }
    }
}
