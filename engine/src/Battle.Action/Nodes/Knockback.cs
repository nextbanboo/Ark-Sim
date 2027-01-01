using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Knockback : ActionNode
    {
        public const float TOO_CLOSE_TOLERANCE_SQR = 0.0625f;
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _useSourceDirection;
        public int _decreaseForceLevelWhenNotInDirection;

        public override SourceType allowedSource
        {
            [Rva(0x11bdaa0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bd660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = GetActionTarget(ref snapshot, _source);
        var enemy = GetActionTarget(ref snapshot, _target) as Enemy;
        if (source == null || enemy == null) return false;
        int level = blackboard.GetIntOrDefault("force", 0, true) + source.baseForceLevel;
        var delta = enemy.mapPosition - source.mapPosition;
        var direction = MapUtil.ParseDirection(delta, 0f);
        Vector2 push;
        if (_useSourceDirection && direction == source.direction && delta.sqrMagnitude > TOO_CLOSE_TOLERANCE_SQR)
            push = SharedConsts.FOUR_WAYS[(int)source.direction];
        else
        {
            if (_useSourceDirection) level -= _decreaseForceLevelWhenNotInDirection;
            push = MathUtil.NormalizeDirectionSafely(delta, 1e-5f);
        }
        float force = BattleFormula.CalculatePushForce(level, enemy.massLevel);
        if (MathUtil.LE(force, 0f)) return false;
        enemy.KnockBack(push, force, true);
        return true;
    }
        [Rva(0x11bda30)] public Knockback() { throw new NoImpl(0x11bda30); }
    }
}
