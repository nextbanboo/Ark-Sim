using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Torappu.Battle.Action;

namespace Torappu.Battle.Abilities;

public partial class RangeTileToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public TargetSelector _selector;
    public PhysicsRange _rangeToLoad;
    public int m_minCnt;

    [Rva(0xff7b70)] public override void LoadData(Blackboard blackboard) { throw new NoImpl(0xff7b70); }
    [Rva(0xff7ea0)] public override void OnTick(FP deltaTime) { toggled = _CheckCondition(owner.mapPosition); }
    [Rva(0xff7e40)] public override void OnDetached() { toggled = false; }
    [Rva(0xff7aa0)] public override bool CheckInitialToggled() { if (owner == null) return false; return _CheckCondition(owner.mapPosition); }
    [Rva(0xff7f80)] public bool _CheckCondition(Vector2 pos) { if (_selector == null) return false; return m_minCnt <= _selector.FindTiles(pos).Count; }
    [Rva(0xff80a0)] public RangeTileToggleChecker() { throw new NoImpl(0xff80a0); }
}
