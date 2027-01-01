using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshTokenRespawnTimerUsingCurrentPeriod : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1119020)] get { return SourceType.ALL; }
        }
        [Rva(0x1118da0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1118da0); }
        [Rva(0x1118fb0)] public RefreshTokenRespawnTimerUsingCurrentPeriod() { throw new NoImpl(0x1118fb0); }
    }
}
