using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SelectorTriggerWithCertainCondition : SelectorTrigger
{
    public bool _checkContainBuffs;
    public bool _excludeBuffs;
    public bool _isAnd;
    public string[] _buffKeys;
    public bool _checkHasSp;
    public bool _checkNotAbnormalFlags;
    public AbnormalFlag[] _abnormalFlags;

    public bool checkContainBuffs
    {
        [Rva(0xada350)] get { return _checkContainBuffs; }
    }
    public bool checkNotAbnormalFlags
    {
        [Rva(0xada3b0)] get { return _checkNotAbnormalFlags; }
    }
    [Rva(0xad9f60)] public override bool Search(bool force) { bool ok = true;
        if (_checkContainBuffs)
        {
            ok = _isAnd;
            foreach (var key in _buffKeys)
                if (_isAnd)
                    ok &= owner.ContainsBuff(key);
                else if (owner.ContainsBuff(key))
                {
                    ok = true;
                    break;
                }
        }
        else if (_excludeBuffs)
            foreach (var key in _buffKeys)
                ok &= !m_selector.owner.ContainsBuff(key);
        if (_checkHasSp)
            ok &= m_selector.owner.sp > (FP)0;
        if (_checkNotAbnormalFlags)
            foreach (var flag in _abnormalFlags)
                if (m_selector.owner.attributes.GetAbnormalFlag(flag))
                {
                    ok = false;
                    break;
                }
        return base.Search(force) & ok; }
    [Rva(0xada2f0)] public SelectorTriggerWithCertainCondition() { throw new NoImpl(0xada2f0); }
}
