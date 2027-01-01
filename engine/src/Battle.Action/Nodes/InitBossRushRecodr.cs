using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InitBossRushRecodr : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1101170)] get { return SourceType.ALL; }
        }
        [Rva(0x1100fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1100fd0); }
        [Rva(0x1101110)] public InitBossRushRecodr() { throw new NoImpl(0x1101110); }
    }
}
