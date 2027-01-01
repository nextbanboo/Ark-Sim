using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarkEnemyHeightChanged : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1274470)] get { return SourceType.ALL; }
        }
        [Rva(0x12742a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12742a0); }
        [Rva(0x1274400)] public MarkEnemyHeightChanged() { throw new NoImpl(0x1274400); }
    }
}
