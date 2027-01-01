using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxRefreshUnitState : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11d6160)] get { return SourceType.ALL; }
        }
        [Rva(0x11d5ab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d5ab0); }
        [Rva(0x11d6100)] public SandboxRefreshUnitState() { throw new NoImpl(0x11d6100); }
    }
}
