using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideEnemySheartCheckTriggerSkill : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10bc920)] get { return SourceType.ALL; }
        }
        [Rva(0x10bc630)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bc630); }
        [Rva(0x10bc8b0)] public Act49sideEnemySheartCheckTriggerSkill() { throw new NoImpl(0x10bc8b0); }
    }
}
