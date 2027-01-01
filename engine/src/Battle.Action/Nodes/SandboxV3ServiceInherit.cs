using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3ServiceInherit : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d9af0)] get { return SourceType.ALL; }
        }
        [Rva(0x11d98f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11d98f0); }
        [Rva(0x11d9a90)] public SandboxV3ServiceInherit() { throw new NoImpl(0x11d9a90); }
    }
}
