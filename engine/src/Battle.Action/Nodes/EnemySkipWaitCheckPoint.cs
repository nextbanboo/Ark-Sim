using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemySkipWaitCheckPoint : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _useSkipInsteadOfSetToZero;

        public override SourceType allowedSource
        {
            [Rva(0x12700d0)] get { return SourceType.ALL; }
        }
        [Rva(0x126fec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126fec0); }
        [Rva(0x1270070)] public EnemySkipWaitCheckPoint() { throw new NoImpl(0x1270070); }
    }
}
