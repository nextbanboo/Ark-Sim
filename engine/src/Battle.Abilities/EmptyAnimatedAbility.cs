using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class EmptyAnimatedAbility : AbstractAnimatedAbility
{
    public override bool ignorePalsyInterrupt
    {
        [Rva(0xf76de0)] get { return true; }
    }
    [Rva(0xf76ce0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf76c70)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf76d80)] public EmptyAnimatedAbility() { throw new NoImpl(0xf76d80); }
}
