using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act6FunCollectCoin : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x10c9630)] get { return SourceType.ALL; }
        }
        [Rva(0x10c9490)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c9490); }
        [Rva(0x10c95d0)] public Act6FunCollectCoin() { throw new NoImpl(0x10c95d0); }
    }
}
