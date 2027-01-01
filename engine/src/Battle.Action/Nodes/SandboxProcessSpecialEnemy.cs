using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxProcessSpecialEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d3870)] get { return SourceType.ALL; }
        }
        [Rva(0x11d3670)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d3670); }
        [Rva(0x11d3810)] public SandboxProcessSpecialEnemy() { throw new NoImpl(0x11d3810); }
    }
}
