using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopCheckInLastWave : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1158eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1158d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1158d10); }
        [Rva(0x1158e50)] public CoopCheckInLastWave() { throw new NoImpl(0x1158e50); }
    }
}
