using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AdvancedProjectileSelector : RangeSelector
{
    public SideType _targetSide;
    public SideType m_sideTypeMask;
    public List<Projectile> m_projectileCache;

    public override SideType targetSide
    {
        [Rva(0xa83390)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa83330)] get { return (MotionMask)0; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa832d0)] get { return (EntityCategory)0; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa83270)] get { return false; }
    }
    [Rva(0xa82f70)] public override void Reset(Entity owner, Ability ability, Func<Entity, bool> validator) { base.Reset(owner, ability, validator); m_sideTypeMask = BattleUtil.ConvertSideType(owner.side, _targetSide); m_projectileCache.Clear(); }
    [Rva(0xa82f10)] public override void OnPostFilter(List<Entity> candidates) { }
    [Rva(0xa82eb0)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa82c50)] public override List<Projectile> FindProjectiles_CLEAR(Vector2 pos)
    {
        m_projectileCache.Clear();
        foreach (var p in BattleController.instance.objectManager.projectiles)
            if (m_range.CheckTargetIn(p) && _ValidateProjectile(p)) m_projectileCache.Add(p);
        return m_projectileCache;
    }
    [Rva(0xa830e0)] public bool _ValidateProjectile(Projectile projectile) { return projectile != null && (m_sideTypeMask & projectile.side) == projectile.side; }
    [Rva(0xa831a0)] public AdvancedProjectileSelector() { throw new NoImpl(0xa831a0); }
}
