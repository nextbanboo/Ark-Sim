using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsElementDamage : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bba40)] get { return SourceType.ALL; }
        }
        [Rva(0x11bb920)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bb920); }
        [Rva(0x11bb9e0)] public IsElementDamage() { throw new NoImpl(0x11bb9e0); }
    }
}
