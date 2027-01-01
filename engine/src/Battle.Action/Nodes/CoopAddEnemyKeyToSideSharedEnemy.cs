using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopAddEnemyKeyToSideSharedEnemy : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1157c00)] get { return SourceType.ALL; }
        }
        [Rva(0x1157990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1157990); }
        [Rva(0x1157ba0)] public CoopAddEnemyKeyToSideSharedEnemy() { throw new NoImpl(0x1157ba0); }
    }
}
