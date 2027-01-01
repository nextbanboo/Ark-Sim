using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act20SideModeOnlyIncreaseScore : ActionNode
    {
        public int _value;

        public override SourceType allowedSource
        {
            [Rva(0x117ebf0)] get { return SourceType.ALL; }
        }
        [Rva(0x117ea10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117ea10); }
        [Rva(0x117eb90)] public Act20SideModeOnlyIncreaseScore() { throw new NoImpl(0x117eb90); }
    }
}
