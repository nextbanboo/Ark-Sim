using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemyPathCostProfile : ActionNode
    {
        public ActionTargetType _target;
        public PathCostProfile _profile;
        public bool _enable;

        public override SourceType allowedSource
        {
            [Rva(0x117b240)] get { return SourceType.ALL; }
        }
        [Rva(0x117b060)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117b060); }
        [Rva(0x117b1d0)] public SetEnemyPathCostProfile() { throw new NoImpl(0x117b1d0); }
    }
}
