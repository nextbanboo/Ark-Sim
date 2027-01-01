using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleEnemyDropItem : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x118b850)] get { return SourceType.ALL; }
        }
        [Rva(0x118b5b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118b5b0); }
        [Rva(0x118b7e0)] public HalfIdleEnemyDropItem() { throw new NoImpl(0x118b7e0); }
    }
}
