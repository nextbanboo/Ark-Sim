using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MultiChargeRangedAttack : RangedAttack, IMultiChargeUberEffectEmitterAbility, IChargeableSource, IAlwaysTrigger
{
    public bool _useChargeableGroup;
    public AbilityChargeableGroup _chargeableGroup;
    public ChargeRangedAttack _chargeAbility;
    public string _chargeAnimKey;
    public string _chargeDownAnimKey;
    public string _chargeUpAnimKey;
    public bool _attachAndDetach;
    public bool _dontEmitCastStartOnCharge;
    public bool m_isChargeAction;

    public bool isUseChargeableGroup
    {
        [Rva(0xf8f880)] get { return _useChargeableGroup; }
    }
    [Rva(0xf8f0b0)] public override void OnAttached() { throw new NoImpl(0xf8f0b0); }
    [Rva(0xf8f570)] public override void OnDetached() { throw new NoImpl(0xf8f570); }
    [Rva(0xf8e9f0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xf8e9f0); }
    [Rva(0xf8f270)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { throw new NoImpl(0xf8f270); }
    [Rva(0xf8f3c0)] public override void OnCastStart() { throw new NoImpl(0xf8f3c0); }
    [Rva(0xf8ec80)] public override void DoEmitAudioSignalForCastStart() { throw new NoImpl(0xf8ec80); }
    [Rva(0xf8f190)] public override void OnCastEnd(FinishReason reason) { throw new NoImpl(0xf8f190); }
    [Rva(0xf8ebc0)] public override Projectile CreateProjectile(ILocatable target, out Projectile fakeProjectile) { throw new NoImpl(0xf8ebc0); }
    [Rva(0xf8ed00)] public override void DoEmitAudioSignalForSpellOn() { throw new NoImpl(0xf8ed00); }
    [Rva(0xf8ef90)] public Ability GetChargeAbility() { return _chargeAbility; }
    [Rva(0xf8eea0)] public override string GetAnimKey() { throw new NoImpl(0xf8eea0); }
    [Rva(0xf8f740)] public void _SetIsChargeAction(bool isChargeAction) { throw new NoImpl(0xf8f740); }
    [Rva(0xf8f050)] public bool GetIsChargeAction() { return m_isChargeAction; }
    [Rva(0xf8eff0)] public int GetChargeTimes() { return -1; }
    [Rva(0xf8f690)] public bool _CheckCanCharge() { throw new NoImpl(0xf8f690); }
    [Rva(0xf8e990)] public bool CanAlwaysTrigger() { throw new NoImpl(0xf8e990); }
    [Rva(0xf8f820)] public MultiChargeRangedAttack() { throw new NoImpl(0xf8f820); }
}
