using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCheckEnemyCanTraceTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkHasTraceTarget;
        public bool _checkHasTraceTargetNow;

        public override SourceType allowedSource
        {
            [Rva(0x11d06b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d03b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d03b0); }
        [Rva(0x11d0650)] public SandboxCheckEnemyCanTraceTarget() { throw new NoImpl(0x11d0650); }
    }
}
