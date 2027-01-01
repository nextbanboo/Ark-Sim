using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ChangeForceWhenHitTgtBehaviour : Projectile.Behaviour
{
    public float _radius;
    public int _deltaForceLevel;
    public float m_radius;
    public int m_deltaForceLevel;

    [Rva(0xdf40a0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);m_radius=-1f;m_deltaForceLevel=0;if(projectile.blackboard==null)return;m_radius=projectile.blackboard.GetFloatOrDefault("range_radius",_radius,false);m_deltaForceLevel=projectile.blackboard.GetIntOrDefault("delta_force",_deltaForceLevel,false); }
    [Rva(0xdf41f0)] public override void OnHitTarget(Entity target) { _OnBeforeHitTarget(target); }
    [Rva(0xdf4280)] public void _OnBeforeHitTarget(Entity target) { if(target==null || source==null || MathUtil.LT(m_radius,0f) || MathUtil.CheckDistance(source.mapPosition,target.mapPosition,m_radius))return;if(projectile is NetCatcherProjectile net)net.SetPullForceLevel(m_deltaForceLevel+net.pullForceLevel);else if(projectile is HarpoonProjectile harpoon)harpoon.SetPullForceLevel(m_deltaForceLevel+harpoon.pullForceLevel); }
    [Rva(0xdf4510)] public ChangeForceWhenHitTgtBehaviour() { throw new NoImpl(0xdf4510); }
}
