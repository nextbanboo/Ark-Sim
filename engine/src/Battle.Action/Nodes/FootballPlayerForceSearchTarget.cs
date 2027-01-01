using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FootballPlayerForceSearchTarget : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isActive;

        public override SourceType allowedSource
        {
            [Rva(0x1185ec0)] get { return SourceType.ALL; }
        }
        [Rva(0x1185cf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1185cf0); }
        [Rva(0x1185e50)] public FootballPlayerForceSearchTarget() { throw new NoImpl(0x1185e50); }
    }
}
