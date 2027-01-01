using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SandboxV3EmitBaseTakeDamageEvt : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11e28e0)] get { return SourceType.ALL; }
        }
        [Rva(0x11e2770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e2770); }
        [Rva(0x11e2880)] public SandboxV3EmitBaseTakeDamageEvt() { throw new NoImpl(0x11e2880); }
    }
}
