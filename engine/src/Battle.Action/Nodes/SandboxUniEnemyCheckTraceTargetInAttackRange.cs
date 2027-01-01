using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxUniEnemyCheckTraceTargetInAttackRange : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d7670)] get { return SourceType.ALL; }
        }
        [Rva(0x11d7410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d7410); }
        [Rva(0x11d7610)] public SandboxUniEnemyCheckTraceTargetInAttackRange() { throw new NoImpl(0x11d7610); }
    }
}
