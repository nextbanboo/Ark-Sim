using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessRefreshStore : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10d4cf0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d4c00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x10d4c90)] public AutoChessRefreshStore() { throw new NoImpl(0x10d4c90); }
    }
}
