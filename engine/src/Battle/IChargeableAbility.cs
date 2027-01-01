using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IChargeableAbility : IMultiChargeUberEffectEmitterAbility, IChargeableSource
{
    void SetChargeTimes(int times);
    void SetIsChargeAction(bool isChargeAttack);
    void FinishAbility(Ability.FinishReason reason);
    void OnChargeCastEvent(AbilityStandard.Event ev);
}
