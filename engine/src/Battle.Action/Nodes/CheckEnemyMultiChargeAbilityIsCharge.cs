using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyMultiChargeAbilityIsCharge : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11f6f60)] get { return SourceType.ALL; }
        }
        [Rva(0x11f6d00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6d00); }
        [Rva(0x11f6f00)] public CheckEnemyMultiChargeAbilityIsCharge() { throw new NoImpl(0x11f6f00); }
    }
}
