using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopChangeVelocityByDirection : ActionNode
    {
        public ActionTargetType _target;
        public float _velocity;

        public override SourceType allowedSource
        {
            [Rva(0x1158cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1158700)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1158700); }
        [Rva(0x1158c40)] public CoopChangeVelocityByDirection() { throw new NoImpl(0x1158c40); }
    }
}
