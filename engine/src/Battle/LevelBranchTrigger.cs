using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LevelBranchTrigger : TargetTrigger
{
    public bool _isLoop;
    public string _branchId;
    public string m_branchId;

    public override Entity target
    {
        [Rva(0xad5ca0)] get { return null; }
    }
    public override bool isReadyToTrig
    {
        [Rva(0xad5ba0)] get
        {
            if (!BattleController.hasInstance) return false;
            var scheduler = BattleController.instance.scheduler;
            return _isLoop ? scheduler.CheckBranchIsNotEmpty(m_branchId) : scheduler.CheckBranchIsReadyToMoveNext(m_branchId);
        }
    }
    [Rva(0xad5a10)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard); m_branchId = blackboard.GetStringOrDefault("branch_id", _branchId, true); }
    [Rva(0xad5980)] public override bool Search(bool force) { return isReadyToTrig; }
    [Rva(0xad58f0)] public override bool CheckTargetIn(ILocatable target) { return isReadyToTrig; }
    [Rva(0xad5b00)] public LevelBranchTrigger() { throw new NoImpl(0xad5b00); }
}
