using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class KnockBackWithCharacterDirection : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _dontChangeFaceByDirection;

        public override SourceType allowedSource
        {
            [Rva(0x11bd140)] get { return SourceType.ALL; }
        }
        [Rva(0x11bcd70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = GetActionTarget(ref snapshot, _source) as Character;
        var enemy = GetActionTarget(ref snapshot, _target) as Enemy;
        if (source == null || enemy == null) return false;
        float force = BattleFormula.CalculatePushForce(blackboard.GetIntOrDefault("force", 0, true) + source.baseForceLevel, enemy.massLevel);
        if (MathUtil.LE(force, 0f)) return false;
        enemy.KnockBack(SharedConsts.FOUR_WAYS[(int)source.direction], force, !_dontChangeFaceByDirection);
        return true;
    }
        [Rva(0x11bd0d0)] public KnockBackWithCharacterDirection() { throw new NoImpl(0x11bd0d0); }
    }
}
