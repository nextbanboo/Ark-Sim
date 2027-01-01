using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemySkillAffecting : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1223090)] get { return SourceType.ALL; }
        }
        [Rva(0x1222ec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1222ec0); }
        [Rva(0x1223020)] public CheckEnemySkillAffecting() { throw new NoImpl(0x1223020); }
    }
}
