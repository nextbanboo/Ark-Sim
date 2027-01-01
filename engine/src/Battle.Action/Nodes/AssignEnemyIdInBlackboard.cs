using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyIdInBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x10e2fa0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e2d20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e2d20); }
        [Rva(0x10e2f40)] public AssignEnemyIdInBlackboard() { throw new NoImpl(0x10e2f40); }
    }
}
