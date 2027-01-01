using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRefreshBossState : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d5520)] get { return SourceType.ALL; }
        }
        [Rva(0x11d50a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d50a0); }
        [Rva(0x11d54c0)] public SandboxRefreshBossState() { throw new NoImpl(0x11d54c0); }
    }
}
