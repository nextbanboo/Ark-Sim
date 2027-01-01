using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyIsHanging : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1222970)] get { return SourceType.ALL; }
        }
        [Rva(0x12227a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12227a0); }
        [Rva(0x1222900)] public CheckEnemyIsHanging() { throw new NoImpl(0x1222900); }
    }
}
