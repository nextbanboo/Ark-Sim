using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTrainEnemyPastGridCntToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x11dd070)] get { return SourceType.ALL; }
        }
        [Rva(0x11dce20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dce20); }
        [Rva(0x11dd010)] public AssignTrainEnemyPastGridCntToBB() { throw new NoImpl(0x11dd010); }
    }
}
