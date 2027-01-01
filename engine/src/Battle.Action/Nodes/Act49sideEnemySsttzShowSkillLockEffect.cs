using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49sideEnemySsttzShowSkillLockEffect : ActionNode
    {
        public ActionTargetType _targetType;
        public string _posKey;

        public override SourceType allowedSource
        {
            [Rva(0x10bcfc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10bcc90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bcc90); }
        [Rva(0x10bcf30)] public Act49sideEnemySsttzShowSkillLockEffect() { throw new NoImpl(0x10bcf30); }
    }
}
