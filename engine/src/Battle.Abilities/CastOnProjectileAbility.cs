using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class CastOnProjectileAbility : AbstractAnimatedAbility
{
    public List<ObjectPtr<Projectile>> m_castProjectiles;

    [Rva(0xf8c560)] public override bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) 
    {
        bool hit = false;
        for (int i = 0; i < m_castProjectiles.Count; ++i)
        {
            if (!m_castProjectiles[i].isValid) continue;
            hit = true;
            OnCastOnProjectile(m_castProjectiles[i].Lock(), actions, buffs, attachments);
            if (CheckFinished()) break;
        }
        return hit;
    }
    [Rva(0xf8c4c0)] public override void CleanupForNextCast() { base.CleanupForNextCast(); m_castProjectiles.Clear(); }
    [Rva(0xf8c840)] public override bool UpdateTargets(bool updateInputPos) 
    {
        var current = m_inputTarget.Value.Lock();
        if (updateInputPos && current != null) m_inputTarget = new KeyValuePair<Vector2, ObjectPtr<Entity>>(current.mapPosition, m_inputTarget.Value);
        var pos = m_inputTarget.Key; m_castProjectiles.Clear(); List<Projectile> found = null;
        switch (selectTargetSource)
        {
            case SelectTargetSource.NONE: return true;
            case SelectTargetSource.FROM_OWNER: if (selector != null && m_owner.isValid) found = selector.FindProjectiles_CLEAR(m_owner.Lock().mapPosition); break;
            case SelectTargetSource.INPUT_TARGET: if (selector != null && current != null) found = selector.FindProjectiles_CLEAR(current.mapPosition); break;
            case SelectTargetSource.INPUT_POINT: if (selector != null) found = selector.FindProjectiles_CLEAR(pos); break;
            case SelectTargetSource.INPUT_GRID_POS: if (selector != null) found = selector.FindProjectiles_CLEAR(GridPosition.FromVectorPosition(pos).asLocalPosition); break;
        }
        if (found != null) { foreach (var p in found) m_castProjectiles.Add(new ObjectPtr<Projectile>(p)); found.Clear(); }
        return allowNoTarget || m_castProjectiles.Count > 0;
    }
    public abstract void OnCastOnProjectile(Projectile projectile, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments);
    [Rva(0xf8c730)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf8c7a0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf8cf60)] public CastOnProjectileAbility() { throw new NoImpl(0xf8cf60); }
}
