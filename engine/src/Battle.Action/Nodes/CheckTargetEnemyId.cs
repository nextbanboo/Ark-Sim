using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetEnemyId : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x1157610)] get { return SourceType.ALL; }
        }
        [Rva(0x11573a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11573a0); }
        [Rva(0x11575b0)] public CheckTargetEnemyId() { throw new NoImpl(0x11575b0); }
    }
}
