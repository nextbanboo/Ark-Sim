using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessFreezeStore : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10d28f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d2800)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x10d2890)] public AutoChessFreezeStore() { throw new NoImpl(0x10d2890); }
    }
}
