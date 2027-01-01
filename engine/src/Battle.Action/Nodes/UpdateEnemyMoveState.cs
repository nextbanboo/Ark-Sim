using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateEnemyMoveState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x111b6c0)] get { return SourceType.ALL; }
        }
        [Rva(0x111b540)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x111b540); }
        [Rva(0x111b650)] public UpdateEnemyMoveState() { throw new NoImpl(0x111b650); }
    }
}
