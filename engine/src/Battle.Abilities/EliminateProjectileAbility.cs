using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class EliminateProjectileAbility : CastOnProjectileAbility
{
    [Rva(0xf8d8f0)] public override void OnCastOnProjectile(Projectile projectile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { projectile.TryEliminate(); }
    [Rva(0xf8d9a0)] public EliminateProjectileAbility() { throw new NoImpl(0xf8d9a0); }
}
