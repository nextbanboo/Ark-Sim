using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyCurrentCheckpoint : ActionNode
    {
        public CheckpointType[] _checkpointTypes;

        public override SourceType allowedSource
        {
            [Rva(0x120e210)] get { return SourceType.ALL; }
        }
        [Rva(0x120dfb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120dfb0); }
        [Rva(0x120e1b0)] public CheckEnemyCurrentCheckpoint() { throw new NoImpl(0x120e1b0); }
    }
}
