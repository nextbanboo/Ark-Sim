using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterModifierCancelReason : ActionNode
    {
        public Modifier.CancelReason _reason;

        public override SourceType allowedSource
        {
            [Rva(0x11ba320)] get { return SourceType.ALL; }
        }
        [Rva(0x11ba1e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.isCancelled&&snapshot.modifier.cancelReason==_reason; }
        [Rva(0x11ba2c0)] public FilterModifierCancelReason() { throw new NoImpl(0x11ba2c0); }
    }
}
