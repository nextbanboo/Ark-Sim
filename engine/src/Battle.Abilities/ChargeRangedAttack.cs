using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ChargeRangedAttack : RangedAttack, IChargeableAttackAbilityReactor, IChargeableAbilityReactor, IChargeableAbility, IMultiChargeUberEffectEmitterAbility, IChargeableSource
{
    public int _maxChargeTimes;
    public List<Entity.MountPointType> _mountPointForProjectiles;
    public int m_chargeTimes;
    public bool m_isChargeAction;
    public int m_maxChargeTimes;
    public bool m_isLastActiveAbility;
    public bool m_isActiveAbility;

    public override bool isReady
    {
        [Rva(0xf748b0)] get { return true; }
    }
    public bool isChargeAction
    {
        [Rva(0xf74850)] get { return m_isChargeAction; }
    }
    public virtual int chargeTimes
    {
        [Rva(0xf747f0)] get { return m_chargeTimes; }
        [Rva(0xf74a50)] set { m_chargeTimes = value; }
    }
    public int maxChargeTimes
    {
        [Rva(0xf74910)] get { return m_maxChargeTimes; }
        [Rva(0xf74ac0)] set { m_maxChargeTimes = value; }
    }
    public List<Entity.MountPointType> mountPointForProjectiles
    {
        [Rva(0xf74970)] get { return _mountPointForProjectiles; }
    }
    public IChargeableAbilityCounter chargeCounter { get; set; }
    [Rva(0xf73960)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xf73960); }
    [Rva(0xf73580)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xf73580); }
    [Rva(0xf73470)] public bool BaseCastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xf73470); }
    [Rva(0xf73640)] public override Projectile CreateProjectile(ILocatable target, out Projectile fakeProjectile) { throw new NoImpl(0xf73640); }
    [Rva(0xf74160)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xf74160); }
    [Rva(0xf73410)] public virtual void AddChargeTimes() { throw new NoImpl(0xf73410); }
    [Rva(0xf73510)] public virtual bool CanCharge() { throw new NoImpl(0xf73510); }
    [Rva(0xf74630)] public virtual void SetIsChargeAction(bool isChargeAttack) { m_isChargeAction = isChargeAttack; }
    [Rva(0xf740e0)] public void OnChargeCastEvent(Event ev) { throw new NoImpl(0xf740e0); }
    [Rva(0xf73a90)] public void FinishAbility(FinishReason reason) { throw new NoImpl(0xf73a90); }
    [Rva(0xf73b30)] public int GetChargeTimes() { return m_chargeTimes; }
    [Rva(0xf73b90)] public int GetCounterChargeTime() { throw new NoImpl(0xf73b90); }
    [Rva(0xf73d60)] public bool GetIsChargeAction() { return m_isChargeAction; }
    [Rva(0xf73dc0)] public void MergeAtkScale(FP atkScale) { throw new NoImpl(0xf73dc0); }
    [Rva(0xf741f0)] public void ResetAtkScale() { throw new NoImpl(0xf741f0); }
    [Rva(0xf743b0)] public void SetChargeCounter(IChargeableAbilityCounter counter) { chargeCounter = counter; }
    [Rva(0xf74470)] public void SetChargeTimes(int times) { throw new NoImpl(0xf74470); }
    [Rva(0xf73f90)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { throw new NoImpl(0xf73f90); }
    [Rva(0xf746d0)] public ChargeRangedAttack() { throw new NoImpl(0xf746d0); }
}
