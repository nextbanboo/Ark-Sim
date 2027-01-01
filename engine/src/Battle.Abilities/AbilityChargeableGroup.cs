using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilityChargeableGroup : AbilityStandard, IChargeableAbilityCounter, IChargeableAbility, IMultiChargeUberEffectEmitterAbility, IChargeableSource
{
    public int _maxChargeTimes;
    public AbilityStandard[] _abilities;
    public bool _feedData;
    public bool _attachAndDetach;
    public int m_chargeTimes;
    public int m_maxChargeTimes;
    public bool m_isChargeAction;
    public Ability m_activatedAbility;
    public IChargeableAbilityReactor m_activatedAbilityReactor;

    public override Category category
    {
        [Rva(0xfa0760)] get { throw new NoImpl(0xfa0760); }
    }
    public override FP cooldown
    {
        [Rva(0xfa07c0)] get { throw new NoImpl(0xfa07c0); }
    }
    public override bool isReady
    {
        [Rva(0xfa0840)] get { return true; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfa08a0)] get { throw new NoImpl(0xfa08a0); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfa0700)] get { return false; }
    }
    public bool IsFullCharge
    {
        [Rva(0xfa0690)] get { throw new NoImpl(0xfa0690); }
    }
    [Rva(0xf9f9f0)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xf9f9f0); }
    [Rva(0xf9f850)] public override void DoAttach(Entity owner) { throw new NoImpl(0xf9f850); }
    [Rva(0xf9f930)] public override void DoDetach() { throw new NoImpl(0xf9f930); }
    [Rva(0xf9f580)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xf9f580); }
    [Rva(0xf9fbe0)] public void FinishAbility(FinishReason reason) { throw new NoImpl(0xf9fbe0); }
    [Rva(0xf9ff60)] public void OnCastOnTargetBehaviours(Entity target) { throw new NoImpl(0xf9ff60); }
    [Rva(0xf9fda0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf9fed0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf9fe70)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xf9fce0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfa01f0)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfa01f0); }
    [Rva(0xfa0160)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfa0160); }
    [Rva(0xf9f7e0)] public void Charge(int times) { throw new NoImpl(0xf9f7e0); }
    [Rva(0xfa03d0)] public void SetChargeTimes(int times) { throw new NoImpl(0xfa03d0); }
    [Rva(0xfa0490)] public void SetIsChargeAction(bool isChargeAction) { throw new NoImpl(0xfa0490); }
    [Rva(0xfa0080)] public void OnChargeCastEvent(Event ev) { throw new NoImpl(0xfa0080); }
    [Rva(0xfa0280)] public void SetActivateAbility(Ability ability) { throw new NoImpl(0xfa0280); }
    [Rva(0xf9fd40)] public int GetChargeTimes() { return m_chargeTimes; }
    [Rva(0xf9fe10)] public bool GetIsChargeAction() { return m_isChargeAction; }
    [Rva(0xfa0630)] public AbilityChargeableGroup() { throw new NoImpl(0xfa0630); }
}
