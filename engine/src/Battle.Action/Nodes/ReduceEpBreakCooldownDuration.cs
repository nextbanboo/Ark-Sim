using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReduceEpBreakCooldownDuration : ActionNode
    {
        public ActionTargetType _target;
        public string _durationSecondsKey;

        public override SourceType allowedSource
        {
            [Rva(0x122f630)] get { return SourceType.ALL; }
        }
        [Rva(0x122f410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122f410); }
        [Rva(0x122f5a0)] public ReduceEpBreakCooldownDuration() { throw new NoImpl(0x122f5a0); }
    }
}
