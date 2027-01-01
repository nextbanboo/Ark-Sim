using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideTriggerAvalanche : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b69d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b67e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b67e0); }
        [Rva(0x10b6960)] public Act46SideTriggerAvalanche() { throw new NoImpl(0x10b6960); }
    }
}
