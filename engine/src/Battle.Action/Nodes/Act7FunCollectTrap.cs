using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act7FunCollectTrap : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10c9830)] get { return SourceType.ALL; }
        }
        [Rva(0x10c9690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c9690); }
        [Rva(0x10c97d0)] public Act7FunCollectTrap() { throw new NoImpl(0x10c97d0); }
    }
}
