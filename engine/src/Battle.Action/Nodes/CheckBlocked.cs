using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBlocked : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkBlockedBySource;
        public bool _checkBlockedBySourceToken;
        public ActionTargetType _sourceType;
        public bool _checkBlockedCount;

        public override SourceType allowedSource
        {
            [Rva(0x121fb20)] get { return SourceType.ALL; }
        }
        [Rva(0x121f310)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _targetType) as Unit;
        if (unit == null || !unit.isInCombat) return false;
        if (_checkBlockedBySource)
        {
            var source = GetActionTarget(ref snapshot, _sourceType);
            bool found = unit is Enemy enemy
                ? (enemy.blocker == source) | enemy.blockedEnemies.Contains(source as Enemy)
                : ((Character)unit).blockedEnemies.Contains(source as Enemy);
            if (!found) return false;
        }
        if (_checkBlockedBySourceToken)
        {
            var character = GetActionTarget(ref snapshot, _sourceType) as Character;
            if (character == null || unit is not Enemy enemy) return false;
            using var tokens = BattleController.AllocateEntityList_DISPOSE();
            character.FetchTokenOrHost(128, tokens, null);
            for (int i = 0; i < tokens.Count; i++)
                if (enemy.blocker == (tokens[i] as Character)) return true;
            return false;
        }
        if (!_checkBlockedCount) return true;
        if (unit is not IBlocker blocker || !blocker.canBlockEnemies) return false;
        int count = blocker.blockedEnemies.Count;
        int min = blackboard.GetIntOrDefault("min_cnt", 1, false);
        int max = blackboard.GetIntOrDefault("max_cnt", -1, false);
        return count >= min && (max < 0 || count <= max);
    }
        [Rva(0x121fab0)] public CheckBlocked() { throw new NoImpl(0x121fab0); }
    }
}
