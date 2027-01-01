using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AnimatedActionToOwnerAbility : AbstractAnimatedAbility
{
    public ActionArray _actions;

    [Rva(0xf6f230)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf6f1c0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xf6f2c0)] public override bool OnSpellStart() {
        if (!base.OnSpellStart()) return false;
        var entity = m_owner.Lock();
        var guard = context.BeginChangeGard();
        guard.ability = this;
        guard.target = entity;
        guard.source = entity;
        var actions = _actions.Value;
        if (actions != null)
        {
            var snapshot = context.TakeSnapshot();
            Torappu.Battle.Action.ActionUtil.RunActions(actions, (Torappu.Battle.Action.ActionNode.SourceType)2, blackboard, ref snapshot);
        }
        guard.Dispose();
        return true;
    }
    [Rva(0xf6f130)] public override ActionPurposeMask GeneratePurposeMask() { return base.GeneratePurposeMask()|Torappu.Battle.Action.ActionUtil.GeneratePurposeMask(_actions.Value); }
    [Rva(0xf6f090)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xf6f090); }
    [Rva(0xf6f540)] public AnimatedActionToOwnerAbility() { throw new NoImpl(0xf6f540); }
}
