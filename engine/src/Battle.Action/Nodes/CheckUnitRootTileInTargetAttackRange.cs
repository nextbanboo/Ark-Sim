using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitRootTileInTargetAttackRange : ActionNode
    {
        public ActionTargetType _ownerType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x122a010)] get { return SourceType.ALL; }
        }
        [Rva(0x1229d00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1229d00); }
        [Rva(0x1229fa0)] public CheckUnitRootTileInTargetAttackRange() { throw new NoImpl(0x1229fa0); }
    }
}
