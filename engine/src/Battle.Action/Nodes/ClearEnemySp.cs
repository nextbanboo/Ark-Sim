using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ClearEnemySp : ActionNode
    {
        public ActionTargetType _enemy;

        public override SourceType allowedSource
        {
            [Rva(0x125ba80)] get { return SourceType.ALL; }
        }
        [Rva(0x125b530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x125b530); }
        [Rva(0x125b840)] public bool _ReduceSpToZero(Enemy enemy) { throw new NoImpl(0x125b840); }
        [Rva(0x125ba10)] public ClearEnemySp() { throw new NoImpl(0x125ba10); }
    }
}
