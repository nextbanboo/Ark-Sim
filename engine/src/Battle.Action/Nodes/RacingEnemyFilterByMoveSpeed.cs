using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyFilterByMoveSpeed : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _compareType;
        public bool _isRealSpeed;

        public override SourceType allowedSource
        {
            [Rva(0x11c1350)] get { return SourceType.ALL; }
        }
        [Rva(0x11c10b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c10b0); }
        [Rva(0x11c12e0)] public RacingEnemyFilterByMoveSpeed() { throw new NoImpl(0x11c12e0); }
    }
}
