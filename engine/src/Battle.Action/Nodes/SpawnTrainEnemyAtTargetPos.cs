using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SpawnTrainEnemyAtTargetPos : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11e5b80)] get { return SourceType.ALL; }
        }
        [Rva(0x11e59c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11e59c0); }
        [Rva(0x11e5b20)] public SpawnTrainEnemyAtTargetPos() { throw new NoImpl(0x11e5b20); }
    }
}
