using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IChargeableAbilityReactor : IChargeableAbility, IMultiChargeUberEffectEmitterAbility, IChargeableSource
{
    IChargeableAbilityCounter chargeCounter { get; set; }
    void SetChargeCounter(IChargeableAbilityCounter counter);
}
