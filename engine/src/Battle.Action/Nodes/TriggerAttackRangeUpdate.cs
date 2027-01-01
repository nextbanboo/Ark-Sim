using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerAttackRangeUpdate : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1166a50)] get { return SourceType.ALL; }
        }
        [Rva(0x11668e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11668e0); }
        [Rva(0x11669e0)] public TriggerAttackRangeUpdate() { throw new NoImpl(0x11669e0); }
    }
}
