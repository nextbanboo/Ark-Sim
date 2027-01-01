using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerNightmareWake : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11045a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11043e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11043e0); }
        [Rva(0x1104540)] public TriggerNightmareWake() { throw new NoImpl(0x1104540); }
    }
}
