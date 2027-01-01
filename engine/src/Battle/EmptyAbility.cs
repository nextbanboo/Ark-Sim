using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class EmptyAbility : AbilityStandard
{
    public override FP cooldown
    {
        [Rva(0x612e20)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0x612dc0)] get { return Category.PASSIVE; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0x612f00)] get { throw new NoImpl(0x612f00); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0x612d60)] get { return false; }
    }
    public override bool ignorePalsyInterrupt
    {
        [Rva(0x612ea0)] get { return true; }
    }
    [Rva(0x612900)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0x6129d0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0x612970)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0x6128a0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0x612af0)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0x612af0); }
    [Rva(0x612a60)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0x612a60); }
    [Rva(0x612b80)] public EmptyAbility() { throw new NoImpl(0x612b80); }
}
