using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class UpdateHealScaleByTraitData : Torappu.Battle.AbilityStandard.Behaviour
{
    public bool _usedToEPHeal;
    public bool _applyEPScaleForEPHealNode;
    public float _defaultValue;
    public float _defaultEPHealRatioValue;
    public bool _overwrite;
    public float m_healScale;
    public float m_epHealScale;

    [Rva(0x10ab640)] public override void SetData(Torappu.Blackboard blackboard) { base.SetData(blackboard); var c = owner as Character; if (c != null && c.traitBlackboard != null) { m_healScale = c.traitBlackboard.GetFloatOrDefault("heal_scale", _defaultValue, false); m_epHealScale = c.traitBlackboard.GetFloatOrDefault("ep_heal_ratio", _defaultEPHealRatioValue, false); return; } m_healScale = _defaultValue; m_epHealScale = _defaultEPHealRatioValue; }
    [Rva(0x10ab430)] public override void OnCastStart() { base.OnCastStart(); var h = ability as Heal; if (h == null) return; if (!_usedToEPHeal) { h.ApplyHealScale((FP)m_healScale, _overwrite, false); return; } if (!_applyEPScaleForEPHealNode) h.ApplyElementHealScale((FP)m_epHealScale, _overwrite); else h.ApplyElementHealScaleForElementHealNode((FP)m_epHealScale); }
    [Rva(0x10ab830)] public UpdateHealScaleByTraitData() { throw new NoImpl(0x10ab830); }
    public bool usedToEPHeal { [Rva(0x10ab8a0)] get { return _usedToEPHeal; } }
}
