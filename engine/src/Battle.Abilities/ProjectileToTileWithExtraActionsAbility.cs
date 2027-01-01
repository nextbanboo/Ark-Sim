using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProjectileToTileWithExtraActionsAbility : ProjectileToTileAbility
{
    public string[] _extraProjectileKeys;
    public Projectile.Event _extraActionEvent;
    public ActionArray _extraActions;
    public bool _overwriteHitObjectActions;

    public bool isHitObjectEvent
    {
        [Rva(0xfac150)] get { return _extraActionEvent == Projectile.Event.ON_HIT_OBJECT; }
    }
    [Rva(0xfabb60)] public override void DoSetData(Entity owner, Options options) {
        base.DoSetData(owner, options);
        if (_extraActionEvent == Projectile.Event.ON_HIT_OBJECT && _overwriteHitObjectActions &&
            _extraActions.Value != null && _extraActions.Value.Length > 0)
            m_actions = System.Linq.Enumerable.ToList(_extraActions.Value);
    }
    [Rva(0xfabd40)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xfabd40); }
    [Rva(0xfabe70)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) {
        List<Torappu.Battle.Action.ActionNode> list = null;
        if (ev == Projectile.Event.ON_HIT_OBJECT && m_actions != null && m_actions.Count > 0)
        {
            list = new List<Torappu.Battle.Action.ActionNode>();
            list.AddRange(m_actions);
        }
        if (ev == _extraActionEvent && (_extraActionEvent != Projectile.Event.ON_HIT_OBJECT || !_overwriteHitObjectActions))
        {
            var extra = _extraActions.Value;
            if (extra != null && extra.Length > 0)
            {
                list ??= new List<Torappu.Battle.Action.ActionNode>();
                list.AddRange(extra);
            }
        }
        IList<Torappu.Battle.Action.ActionNode> result = list == null ? Array.Empty<Torappu.Battle.Action.ActionNode>() : list;
        PreprocessActionsForProjectile(result);
        return result;
    }
    [Rva(0xfabca0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xfabca0); }
    [Rva(0xfac0a0)] public ProjectileToTileWithExtraActionsAbility() { throw new NoImpl(0xfac0a0); }
}
