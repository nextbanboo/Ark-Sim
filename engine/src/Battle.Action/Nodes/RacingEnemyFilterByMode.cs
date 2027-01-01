using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyFilterByMode : ActionNode
    {
        public ActionTargetType _targetType;
        public RacingEnemy.RacingMode _racingMode;

        public override SourceType allowedSource
        {
            [Rva(0x11c1050)] get { return SourceType.ALL; }
        }
        [Rva(0x11c0e50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c0e50); }
        [Rva(0x11c0fe0)] public RacingEnemyFilterByMode() { throw new NoImpl(0x11c0fe0); }
    }
}
