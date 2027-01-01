using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class HpRatioTrigger : TargetTrigger
{
    public CompareType _compareType;
    public FP _hpRatio;
    public bool _lockAfterSatisfied;
    public CompareType _lockCompareType;
    public FP _lockHpRatio;
    public bool m_locked;

    public override Entity target
    {
        [Rva(0xad3120)] get { return null; }
    }
    public bool lockAfterSatisfied
    {
        [Rva(0xad30c0)] get { return _lockAfterSatisfied; }
    }
    public override bool isReadyToTrig
    {
        [Rva(0xad3050)] get { return !_lockAfterSatisfied || !m_locked; }
    }
    [Rva(0xad2cb0)] public override void Reset(Entity owner, Ability ability) { base.Reset(owner, ability); m_locked = false; }
    [Rva(0xad2d50)] public override bool Search(bool force)
    {
        if (m_locked)
            return false;
        var unit = ability.owner as Unit;
        if (unit == null)
            return false;
        if (_lockAfterSatisfied && MathUtil.GetCompareFuncFP(_lockCompareType)(unit.hpRatio, _lockHpRatio))
        {
            m_locked = true;
            return false;
        }
        return MathUtil.GetCompareFuncFP(_compareType)(unit.hpRatio, _hpRatio);
    }
    [Rva(0xad2c40)] public override bool CheckTargetIn(ILocatable target) { return true; }
    [Rva(0xad2fa0)] public HpRatioTrigger() { throw new NoImpl(0xad2fa0); }
}
