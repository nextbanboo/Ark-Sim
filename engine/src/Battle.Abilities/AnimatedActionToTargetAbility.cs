using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AnimatedActionToTargetAbility : AbstractAnimatedAbility
{
    public ActionArray _actions;
    public Modifier.SourceAttackType _attackType;
    public bool _useDynamicAttackType;

    public override Modifier.SourceAttackType attackType
    {
        [Rva(0xf6f860)] get { return _attackType; }
    }
    public override bool useDynamicAttackType
    {
        [Rva(0xf6f8c0)] get { return _useDynamicAttackType; }
    }
    [Rva(0xf6f720)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf6f690)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return ev==Event.ON_SPELL_ON?_actions.Value:null; }
    [Rva(0xf6f5f0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xf6f5f0); }
    [Rva(0xf6f7b0)] public AnimatedActionToTargetAbility() { throw new NoImpl(0xf6f7b0); }
}
