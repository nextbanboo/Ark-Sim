using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyInMagicCircuit : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x119acd0)] get { return SourceType.ALL; }
        }
        [Rva(0x119aaa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119aaa0); }
        [Rva(0x119ac60)] public CheckEnemyInMagicCircuit() { throw new NoImpl(0x119ac60); }
    }
}
