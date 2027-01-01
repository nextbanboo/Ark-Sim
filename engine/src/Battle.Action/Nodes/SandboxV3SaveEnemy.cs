using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3SaveEnemy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11e3b50)] get { return SourceType.ALL; }
        }
        [Rva(0x11e3990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e3990); }
        [Rva(0x11e3af0)] public SandboxV3SaveEnemy() { throw new NoImpl(0x11e3af0); }
    }
}
