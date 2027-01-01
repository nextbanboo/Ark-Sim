using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyLevelType : ActionNode
    {
        public ActionTargetType _targetType;
        public EnemyLevelType _targetLevelType;

        public override SourceType allowedSource
        {
            [Rva(0x120fb90)] get { return SourceType.ALL; }
        }
        [Rva(0x120f9c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120f9c0); }
        [Rva(0x120fb30)] public CheckEnemyLevelType() { throw new NoImpl(0x120fb30); }
    }
}
