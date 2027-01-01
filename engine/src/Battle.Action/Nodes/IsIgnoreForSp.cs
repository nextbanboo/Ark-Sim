using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsIgnoreForSp : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11bc130)] get { return SourceType.ALL; }
        }
        [Rva(0x11bc040)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bc040); }
        [Rva(0x11bc0d0)] public IsIgnoreForSp() { throw new NoImpl(0x11bc0d0); }
    }
}
