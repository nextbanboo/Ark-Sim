using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIsFootballEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11804b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11802f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11802f0); }
        [Rva(0x1180440)] public CheckIsFootballEnemy() { throw new NoImpl(0x1180440); }
    }
}
