using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfEnemyIsMoving : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1219920)] get { return SourceType.ALL; }
        }
        [Rva(0x12196b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12196b0); }
        [Rva(0x12198b0)] public IfEnemyIsMoving() { throw new NoImpl(0x12198b0); }
    }
}
