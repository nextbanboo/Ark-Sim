using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxCatchInsect : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11d0130)] get { return SourceType.ALL; }
        }
        [Rva(0x11cff30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cff30); }
        [Rva(0x11d00c0)] public SandboxCatchInsect() { throw new NoImpl(0x11d00c0); }
    }
}
