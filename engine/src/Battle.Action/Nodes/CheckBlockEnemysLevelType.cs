using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlockEnemysLevelType : ActionNode
    {
        public ActionTargetType _targetType;
        public EnemyLevelType _targetLevelType;
        public bool isAND;

        public override SourceType allowedSource
        {
            [Rva(0x121f080)] get { return SourceType.ALL; }
        }
        [Rva(0x121ec10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121ec10); }
        [Rva(0x121f020)] public CheckBlockEnemysLevelType() { throw new NoImpl(0x121f020); }
    }
}
