using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyEnemyDeathDrop : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11a6cf0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a6ac0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a6ac0); }
        [Rva(0x11a6c80)] public LegionModeOnlyEnemyDeathDrop() { throw new NoImpl(0x11a6c80); }
    }
}
