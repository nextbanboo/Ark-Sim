using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasEnemyIdInBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool _doNotCheckSourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10eb2a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10eafc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eafc0); }
        [Rva(0x10eb240)] public CheckHasEnemyIdInBlackboard() { throw new NoImpl(0x10eb240); }
    }
}
