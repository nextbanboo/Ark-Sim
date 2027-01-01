using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopCheckInResting : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11590b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1158f10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1158f10); }
        [Rva(0x1159050)] public CoopCheckInResting() { throw new NoImpl(0x1159050); }
    }
}
