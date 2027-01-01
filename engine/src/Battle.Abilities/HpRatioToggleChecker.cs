using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class HpRatioToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public float _minHpRatio;
    public float _maxHpRatio;
    public bool _useLTForMax;
    public float _restoreDelay;
    public bool _toggleOnce;
    public bool _setInitialToggle;
    public bool _initialToggle;
    public bool _loadMinHpRatioFromBlackboard;
    public float m_minHpRatio;
    public float m_maxHpRatio;
    public float m_restoreDelay;
    public bool m_hasToggleChanged;

    public override float restoreDelay
    {
        [Rva(0xff3240)] get { return m_restoreDelay; }
    }
    public bool setInitialToggle
    {
        [Rva(0xff32a0)] get { return _setInitialToggle; }
    }
    [Rva(0xff2d70)] public override void LoadData(Blackboard blackboard) { m_restoreDelay=_restoreDelay;m_maxHpRatio=_maxHpRatio;m_minHpRatio=_minHpRatio;m_hasToggleChanged=false;if(blackboard==null)return;m_restoreDelay=blackboard.GetFloatOrDefault("delay",_restoreDelay,false);if(_loadMinHpRatioFromBlackboard)m_minHpRatio=blackboard.GetFloatOrDefault("hp_ratio",_minHpRatio,false);else m_maxHpRatio=blackboard.GetFloatOrDefault("hp_ratio",_maxHpRatio,false); }
    [Rva(0xff2d00)] public override bool CheckInitialToggled() { return _setInitialToggle?_initialToggle:_CheckCondition(); }
    [Rva(0xff2e80)] public override void OnTick(FP deltaTime) { if(!_toggleOnce){toggled=_CheckCondition();return;}if(m_hasToggleChanged||toggled==_CheckCondition())return;m_hasToggleChanged=true;toggled=!toggled; }
    [Rva(0xff2f50)] public bool _CheckCondition() { if(!owner.alive)return false;if(!_useLTForMax)return MathUtil.Between(owner.hpRatio,(FP)m_minHpRatio,(FP)m_maxHpRatio);return MathUtil.GE(owner.hpRatio,(FP)m_minHpRatio)&&MathUtil.LT(owner.hpRatio,(FP)m_maxHpRatio); }
    [Rva(0xff3190)] public HpRatioToggleChecker() { _maxHpRatio=1f;_initialToggle=true; }
}
