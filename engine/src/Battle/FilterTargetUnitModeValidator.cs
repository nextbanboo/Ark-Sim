using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class FilterTargetUnitModeValidator : Torappu.Battle.TargetValidator
{
    public int _targetModeIndex;
    public string _loadCurModeBbKey;
    public int m_targetModeIndex;

    [Rva(0xad0320)] public override void SetData(Torappu.Battle.Entity owner, Torappu.Blackboard blackboard, bool ignoreTargetSide) { base.SetData(owner, blackboard, ignoreTargetSide); m_targetModeIndex = _targetModeIndex; if (!string.IsNullOrEmpty(_loadCurModeBbKey) && blackboard != null) m_targetModeIndex = blackboard.GetIntOrDefault(_loadCurModeBbKey, _targetModeIndex, false); }
    [Rva(0xad0410)] public override bool Validate(Torappu.Battle.Entity target) { if (!base.Validate(target)) return false; var c = target as Character; if (c == null) return false; return c.currentModeIndex == m_targetModeIndex; }
    [Rva(0xad0570)] public FilterTargetUnitModeValidator() { throw new NoImpl(0xad0570); }
}
