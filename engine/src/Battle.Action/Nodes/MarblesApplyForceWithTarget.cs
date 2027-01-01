using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MarblesApplyForceWithTarget : ActionNode
    {
        public ActionTargetType _target;
        public ActionTargetType _source;
        public bool _changeFaceByDirection;

        public override SourceType allowedSource
        {
            [Rva(0x10c2650)] get { return SourceType.ALL; }
        }
        [Rva(0x10c1650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c1650); }
        [Rva(0x10c2440)] public Vector2 _RotateDirection(Vector2 direction, float angle) { throw new NoImpl(0x10c2440); }
        [Rva(0x10c25e0)] public MarblesApplyForceWithTarget() { throw new NoImpl(0x10c25e0); }
    }
}
