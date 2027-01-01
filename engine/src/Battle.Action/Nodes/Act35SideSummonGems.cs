using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act35SideSummonGems : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;
        public Act35SideBattleManager.GemsType _gemsType;

        public override SourceType allowedSource
        {
            [Rva(0x10b1480)] get { return SourceType.ALL; }
        }
        [Rva(0x10b1250)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b1250); }
        [Rva(0x10b13e0)] public Act35SideSummonGems() { throw new NoImpl(0x10b13e0); }
    }
}
