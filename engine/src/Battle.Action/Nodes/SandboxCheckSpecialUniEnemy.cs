using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCheckSpecialUniEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d0f00)] get { return SourceType.ALL; }
        }
        [Rva(0x11d0cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d0cb0); }
        [Rva(0x11d0ea0)] public SandboxCheckSpecialUniEnemy() { throw new NoImpl(0x11d0ea0); }
    }
}
