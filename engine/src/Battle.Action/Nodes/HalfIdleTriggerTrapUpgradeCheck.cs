using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleTriggerTrapUpgradeCheck : ActionNode
    {
        public ActionTargetType _sourcePosType;

        public override SourceType allowedSource
        {
            [Rva(0x1190ec0)] get { return SourceType.ALL; }
        }
        [Rva(0x1190c60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1190c60); }
        [Rva(0x1190e50)] public HalfIdleTriggerTrapUpgradeCheck() { throw new NoImpl(0x1190e50); }
    }
}
