using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessIsInBattle : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10d2da0)] get { return SourceType.ALL; }
        }
        [Rva(0x10d2c80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d2c80); }
        [Rva(0x10d2d40)] public AutoChessIsInBattle() { throw new NoImpl(0x10d2d40); }
    }
}
