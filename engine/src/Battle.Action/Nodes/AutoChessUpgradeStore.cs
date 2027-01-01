using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessUpgradeStore : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10d7cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d7bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x10d7c50)] public AutoChessUpgradeStore() { throw new NoImpl(0x10d7c50); }
    }
}
