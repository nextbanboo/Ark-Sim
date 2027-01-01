using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MoveNextLevelBranch : ActionNode
    {
        public bool _isLoop;
        public string _branchId;
        public int _maxValidEnemyCount;

        public override SourceType allowedSource
        {
            [Rva(0x128a4f0)] get { return SourceType.ALL; }
        }
        [Rva(0x128a2c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var id = blackboard.GetStringOrDefault("branch_id", _branchId, true);
            if (string.IsNullOrEmpty(id) || !BattleController.hasInstance || BattleController.instance.unitManager == null) return false;
            if (_maxValidEnemyCount >= 0 && BattleController.instance.unitManager.enemyCnt >= _maxValidEnemyCount) return true;
            return BattleController.instance.scheduler.TryMoveNextBranch(id, _isLoop);
        }
        [Rva(0x128a460)] public MoveNextLevelBranch() { throw new NoImpl(0x128a460); }
    }
}
