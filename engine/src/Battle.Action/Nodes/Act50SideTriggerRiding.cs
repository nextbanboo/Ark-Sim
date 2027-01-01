using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act50SideTriggerRiding : ActionNode
    {
        public ActionTargetType _targetType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bfe80)] get { return SourceType.ALL; }
        }
        [Rva(0x10bfc40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bfc40); }
        [Rva(0x10bfdf0)] public Act50SideTriggerRiding() { throw new NoImpl(0x10bfdf0); }
    }
}
