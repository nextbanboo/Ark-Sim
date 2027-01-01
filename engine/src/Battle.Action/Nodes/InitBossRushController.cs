using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InitBossRushController : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1100f70)] get { return SourceType.ALL; }
        }
        [Rva(0x1100dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1100dd0); }
        [Rva(0x1100f10)] public InitBossRushController() { throw new NoImpl(0x1100f10); }
    }
}
