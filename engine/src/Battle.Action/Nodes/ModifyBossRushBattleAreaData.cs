using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyBossRushBattleAreaData : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1101c20)] get { return SourceType.ALL; }
        }
        [Rva(0x1101a70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1101a70); }
        [Rva(0x1101bc0)] public ModifyBossRushBattleAreaData() { throw new NoImpl(0x1101bc0); }
    }
}
