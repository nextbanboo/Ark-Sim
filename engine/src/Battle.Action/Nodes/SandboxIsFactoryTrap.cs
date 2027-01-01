using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxIsFactoryTrap : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d2300)] get { return SourceType.ALL; }
        }
        [Rva(0x11d2100)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d2100); }
        [Rva(0x11d22a0)] public SandboxIsFactoryTrap() { throw new NoImpl(0x11d22a0); }
    }
}
