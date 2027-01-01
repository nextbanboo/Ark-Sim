using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyRouteDistToBB : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _buffTarget;
        public string _buffkey;
        public string _blackBoardkey;

        public override SourceType allowedSource
        {
            [Rva(0x1207ac0)] get { return SourceType.ALL; }
        }
        [Rva(0x1207870)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1207870); }
        [Rva(0x1207a60)] public AssignEnemyRouteDistToBB() { throw new NoImpl(0x1207a60); }
    }
}
