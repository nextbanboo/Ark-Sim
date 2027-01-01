using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DisableEnemyHud : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x115e3d0)] get { return SourceType.ALL; }
        }
        [Rva(0x115e200)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115e200); }
        [Rva(0x115e360)] public DisableEnemyHud() { throw new NoImpl(0x115e360); }
    }
}
