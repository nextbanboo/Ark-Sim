using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RemoveGlobalBuffByAlias : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1119400)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11192b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11192b0); }
        [Rva(0x11193a0)] public RemoveGlobalBuffByAlias() { throw new NoImpl(0x11193a0); }
    }
}
