using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ResetAllBuffsTriggerTimer : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1102d20)] get { return SourceType.ALL; }
        }
        [Rva(0x1102bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1102bb0); }
        [Rva(0x1102cc0)] public ResetAllBuffsTriggerTimer() { throw new NoImpl(0x1102cc0); }
    }
}
