using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterDamageCancellation : ActionNode
    {
        public bool _acceptUncancelled;
        public Modifier.CancelReason[] _allowedCancelReasons;

        public override SourceType allowedSource
        {
            [Rva(0x12171b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1216f20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1216f20); }
        [Rva(0x1217150)] public FilterDamageCancellation() { throw new NoImpl(0x1217150); }
    }
}
