using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InterruptEnemyAbility : ActionNode
    {
        public ActionTargetType _enemyFrom;
        public bool _resetCooldown;
        public bool _checkBuffAbility;

        public override SourceType allowedSource
        {
            [Rva(0x1116d50)] get { return SourceType.ALL; }
        }
        [Rva(0x1116b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1116b60); }
        [Rva(0x1116ce0)] public InterruptEnemyAbility() { throw new NoImpl(0x1116ce0); }
    }
}
