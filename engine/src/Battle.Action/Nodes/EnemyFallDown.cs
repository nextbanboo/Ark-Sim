using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyFallDown : ActionNode
    {
        public ActionTargetType _target;
        public bool _exceptDisappearedEnemy;

        public override SourceType allowedSource
        {
            [Rva(0x126fe60)] get { return SourceType.ALL; }
        }
        [Rva(0x126fc30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126fc30); }
        [Rva(0x126fdf0)] public EnemyFallDown() { throw new NoImpl(0x126fdf0); }
    }
}
