using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class PassiveBuffAbility : AbilityStandard
{
    public BuffData[] _buffs;

    public override FP cooldown
    {
        [Rva(0xff49e0)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0xff4980)] get { return Category.PASSIVE; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xff4a60)] get { throw new NoImpl(0xff4a60); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xff4920)] get { return false; }
    }
    [Rva(0xff4610)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xff46e0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xff4680)] public override IList<BuffData> GetPassiveBuffs() { return _buffs; }
    [Rva(0xff45b0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xff4800)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xff4800); }
    [Rva(0xff4770)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xff4770); }
    [Rva(0xff4890)] public PassiveBuffAbility() { throw new NoImpl(0xff4890); }
}
