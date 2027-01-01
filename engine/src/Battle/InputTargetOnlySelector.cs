using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class InputTargetOnlySelector : Torappu.Battle.RangeSelector
{
    public Torappu.Battle.SideType _targetSide;
    public Torappu.MotionMask _targetMotion;
    public Torappu.Battle.EntityCategory _targetCategory;
    public bool _ignoreTargetFree;

    [Rva(0xa7e3a0)] public override void OnPostFilter(List<Torappu.Battle.Entity> candidates) { var ab = ability as AbilityStandard; if (ab == null || !ab.inputTarget.Value.isValid) candidates.Clear(); var t = ab.inputTarget.Value.Lock(); for (int i = CollectionExtensions.SafeCount(candidates) - 1; i >= 0; i--) { var c = candidates[i]; if (c != t) candidates.Remove(c); } }
    [Rva(0xa7e340)] public override void OnPostFilter(List<Torappu.Battle.Tile> candidates) {  }
    [Rva(0xa7e670)] public InputTargetOnlySelector() { throw new NoImpl(0xa7e670); }
    public override Torappu.Battle.SideType targetSide { [Rva(0xa7e810)] get { return _targetSide; } }
    public override Torappu.MotionMask targetMotion { [Rva(0xa7e7b0)] get { return _targetMotion; } }
    public override Torappu.Battle.EntityCategory targetCategory { [Rva(0xa7e750)] get { return _targetCategory; } }
    public override bool ignoreTargetFree { [Rva(0xa7e6f0)] get { return _ignoreTargetFree; } }
}
