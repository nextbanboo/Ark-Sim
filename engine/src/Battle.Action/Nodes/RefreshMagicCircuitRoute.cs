using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RefreshMagicCircuitRoute : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11ac0a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11abef0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11abef0); }
        [Rva(0x11ac040)] public RefreshMagicCircuitRoute() { throw new NoImpl(0x11ac040); }
    }
}
