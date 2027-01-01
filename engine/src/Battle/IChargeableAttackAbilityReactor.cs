using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IChargeableAttackAbilityReactor : IChargeableAbilityReactor, IChargeableAbility, IMultiChargeUberEffectEmitterAbility, IChargeableSource
{
    void MergeAtkScale(FP atkScale);
    void ResetAtkScale();
}
