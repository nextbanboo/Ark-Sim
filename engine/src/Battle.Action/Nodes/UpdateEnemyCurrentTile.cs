using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateEnemyCurrentTile : ActionNode
    {
        public ActionTargetType _ownerType;
        public bool _force;

        public override SourceType allowedSource
        {
            [Rva(0x1296960)] get { return SourceType.ALL; }
        }
        [Rva(0x1296790)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1296790); }
        [Rva(0x12968f0)] public UpdateEnemyCurrentTile() { throw new NoImpl(0x12968f0); }
    }
}
