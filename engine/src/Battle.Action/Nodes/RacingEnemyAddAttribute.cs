using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyAddAttribute : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isFinish;

        public override SourceType allowedSource
        {
            [Rva(0x11c0a30)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11c0800)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c0800); }
        [Rva(0x11c09c0)] public RacingEnemyAddAttribute() { throw new NoImpl(0x11c09c0); }
    }
}
