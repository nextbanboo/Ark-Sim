using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitInMoveState : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x1229a50)] get { return SourceType.ALL; }
        }
        [Rva(0x1229880)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1229880); }
        [Rva(0x12299e0)] public CheckUnitInMoveState() { throw new NoImpl(0x12299e0); }
    }
}
