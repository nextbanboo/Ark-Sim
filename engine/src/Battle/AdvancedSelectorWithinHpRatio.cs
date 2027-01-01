using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedSelectorWithinHpRatio : AdvancedSelector
{
    public bool _filerMaxHp;
    public bool _maxHpExcludeEqual;
    public float _maxHpRatio;
    public bool _filterMinHp;
    public float _minHpRatio;

    [Rva(0xa329d0)] public override bool ValidateTarget(Entity target) { if(!base.ValidateTarget(target))return false;bool ok=true;if(_filerMaxHp)ok=_maxHpExcludeEqual?target.hpRatio<(FP)_maxHpRatio:target.hpRatio<=(FP)_maxHpRatio;if(_filterMinHp)ok &= target.hpRatio >= (FP)_minHpRatio;return ok; }
    [Rva(0xa32bd0)] public bool _CheckHpRatio(Entity target) { throw new NoImpl(0xa32bd0); }
    [Rva(0xa32d70)] public AdvancedSelectorWithinHpRatio() { throw new NoImpl(0xa32d70); }
}
