using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharacterNextAttackOrCombatSkill : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1221660)] get { return SourceType.ALL; }
        }
        [Rva(0x1221370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1221370); }
        [Rva(0x12215f0)] public CheckCharacterNextAttackOrCombatSkill() { throw new NoImpl(0x12215f0); }
    }
}
