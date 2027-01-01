using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsEnemyReached : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x121b340)] get { return SourceType.ALL; }
        }
        [Rva(0x121b120)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121b120); }
        [Rva(0x121b2d0)] public IsEnemyReached() { throw new NoImpl(0x121b2d0); }
    }
}
