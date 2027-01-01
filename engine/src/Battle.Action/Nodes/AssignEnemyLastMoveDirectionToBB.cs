using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyLastMoveDirectionToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1254da0)] get { return SourceType.ALL; }
        }
        [Rva(0x1254b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1254b60); }
        [Rva(0x1254d30)] public AssignEnemyLastMoveDirectionToBB() { throw new NoImpl(0x1254d30); }
    }
}
