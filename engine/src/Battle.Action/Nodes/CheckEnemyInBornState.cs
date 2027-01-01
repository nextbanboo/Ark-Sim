using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyInBornState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1222740)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1222570)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1222570); }
        [Rva(0x12226d0)] public CheckEnemyInBornState() { throw new NoImpl(0x12226d0); }
    }
}
