using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsUnharmfulEnemy : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121ba00)] get { return SourceType.ALL; }
        }
        [Rva(0x121b820)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121b820); }
        [Rva(0x121b990)] public IsUnharmfulEnemy() { throw new NoImpl(0x121b990); }
    }
}
