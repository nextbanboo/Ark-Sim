using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyLevelMask : ActionNode
    {
        public ActionTargetType _targetType;
        public EnemyLevelMask _targetLevelMask;

        public override SourceType allowedSource
        {
            [Rva(0x120f960)] get { return SourceType.ALL; }
        }
        [Rva(0x120f790)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120f790); }
        [Rva(0x120f900)] public CheckEnemyLevelMask() { throw new NoImpl(0x120f900); }
    }
}
