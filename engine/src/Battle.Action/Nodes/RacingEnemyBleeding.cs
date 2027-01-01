using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyBleeding : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11c0df0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c0a90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c0a90); }
        [Rva(0x11c0d80)] public RacingEnemyBleeding() { throw new NoImpl(0x11c0d80); }
    }
}
