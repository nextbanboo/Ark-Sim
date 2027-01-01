using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideSwitchAreaAnimatorState : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _state;

        public override SourceType allowedSource
        {
            [Rva(0x10b6780)] get { return SourceType.ALL; }
        }
        [Rva(0x10b6590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b6590); }
        [Rva(0x10b6710)] public Act46SideSwitchAreaAnimatorState() { throw new NoImpl(0x10b6710); }
    }
}
