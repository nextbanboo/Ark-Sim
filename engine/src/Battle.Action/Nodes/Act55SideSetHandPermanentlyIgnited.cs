using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act55SideSetHandPermanentlyIgnited : ActionNode
    {
        public bool _ignited;

        public override SourceType allowedSource
        {
            [Rva(0x10c7850)] get { return SourceType.ALL; }
        }
        [Rva(0x10c76d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c76d0); }
        [Rva(0x10c77f0)] public Act55SideSetHandPermanentlyIgnited() { throw new NoImpl(0x10c77f0); }
    }
}
