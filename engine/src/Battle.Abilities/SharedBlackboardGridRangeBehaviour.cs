using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SharedBlackboardGridRangeBehaviour : Torappu.Battle.AbilityStandard.Behaviour, Torappu.Battle.BattleAttackRangeController.IRangeListener
{
    public Torappu.Battle.PhysicsRange[] _targetRanges;
    public string _enableBBKey;
    public string _rowBBKey;
    public string _colBBKey;
    public string _replacedRangeIdKey;
    public string _defaultRangeId;
    public bool _refreshOnAttach;
    public bool _useAttackRangeInsteadOfRangeId;
    public bool _notifyAttackRangeChanged;
    public string _sharedBlackboardLocatedDirBBKey;
    public string m_rangeId;
    public Torappu.RangeData m_rangeData;
    public List<Torappu.Battle.Abilities.RangeExternColliderBatch> m_externColliderBatches;

    [Rva(0x10a3f50)] public override void Init(Torappu.Battle.AbilityStandard ability) { throw new NoImpl(0x10a3f50); }
    [Rva(0x10a4410)] public override void SetData(Torappu.Blackboard blackboard) { throw new NoImpl(0x10a4410); }
    [Rva(0x10a40f0)] public override void OnEvent(Torappu.Battle.AbilityStandard.Event ev) { throw new NoImpl(0x10a40f0); }
    [Rva(0x10a4aa0)] public void _RefreshRange(object _) { throw new NoImpl(0x10a4aa0); }
    [Rva(0x10a4750)] public bool _DoRefreshRange() { throw new NoImpl(0x10a4750); }
    [Rva(0x10a3e10)] public void ClearRange() { throw new NoImpl(0x10a3e10); }
    [Rva(0x10a5740)] public bool _TryGetRangePosition(Torappu.Battle.Character character, Torappu.Blackboard sharedBlackboard, out Torappu.GridPosition offset) { throw new NoImpl(0x10a5740); }
    [Rva(0x10a5620)] public bool _TryGetRangeDirection(Torappu.Battle.Character character, Torappu.Blackboard sharedBlackboard, out Torappu.SharedConsts.Direction direction) { throw new NoImpl(0x10a5620); }
    [Rva(0x10a4bd0)] public void _SetRangeEnabled(bool enabled, Torappu.GridPosition offset, Torappu.Battle.Character character, Torappu.Blackboard sharedBlackboard) { throw new NoImpl(0x10a4bd0); }
    [Rva(0x10a4b10)] public void _ResolveTargetRanges() { throw new NoImpl(0x10a4b10); }
    [Rva(0x10a48e0)] public void _EnsureExternColliderBatches(int count) { throw new NoImpl(0x10a48e0); }
    [Rva(0x10a49e0)] public void _NotifyAttackRangeChanged(Torappu.Battle.Character character) { throw new NoImpl(0x10a49e0); }
    [Rva(0x10a4020)] public void OnCharacterAttackRangeUpdate(Torappu.Battle.Character character, Dictionary<Torappu.Battle.Character,List<Torappu.Battle.Tile>> allRangeTiles) { throw new NoImpl(0x10a4020); }
    [Rva(0x10a5a10)] public SharedBlackboardGridRangeBehaviour() { throw new NoImpl(0x10a5a10); }
}
