using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class RangedHeal : Heal
{
    public string _projectileKey;
    public bool _useCachedAtkOnly;
    public Entity.MountPointType _mountPointType;

    public override bool alwaysIncludeTarget
    {
        [Rva(0xf9ba60)] get { return _alwaysIncludeTarget; }
    }
    [Rva(0xf9b790)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { base.OnCastOnTarget(target, actions, null, null); BattleController.instance.CreateProjectile(GetProjectileKey(), owner, owner.GetMountPoint(_mountPointType), target.hitMountPoint, this, out _); }
    [Rva(0xf9b470)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf9b5b0)] public override Torappu.Battle.Action.Nodes.ApplyHeal NewHealNode(FP healScale) { if(_useCachedAtkOnly)return new Torappu.Battle.Action.Nodes.ApplyHeal(healScale,_isCont,_isHpRatio,_ignoreHealFree,_useCachedAtkOnly);return base.NewHealNode(healScale); }
    [Rva(0xf9b4e0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if(ev!=Projectile.Event.ON_HIT_OBJECT)return null;PreprocessActionsForProjectile(m_actions);return m_actions; }
    [Rva(0xf9b3b0)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xf9b3b0); }
    [Rva(0xf8d690)] public virtual string GetProjectileKey() { return _projectileKey; }
    [Rva(0xf9b9f0)] public RangedHeal() { throw new NoImpl(0xf9b9f0); }
}
