using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxSetEnemyTraceTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x11d6740)] get { return SourceType.ALL; }
        }
        [Rva(0x11d61c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d61c0); }
        [Rva(0x11d66e0)] public SandboxSetEnemyTraceTarget() { throw new NoImpl(0x11d66e0); }
    }
}
