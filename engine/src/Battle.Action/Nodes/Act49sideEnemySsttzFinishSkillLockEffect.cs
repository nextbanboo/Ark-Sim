using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideEnemySsttzFinishSkillLockEffect : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10bcc30)] get { return SourceType.ALL; }
        }
        [Rva(0x10bc980)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bc980); }
        [Rva(0x10bcbc0)] public Act49sideEnemySsttzFinishSkillLockEffect() { throw new NoImpl(0x10bcbc0); }
    }
}
