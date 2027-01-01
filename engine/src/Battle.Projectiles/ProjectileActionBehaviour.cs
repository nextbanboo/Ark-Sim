using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ProjectileActionBehaviour : Projectile.Behaviour, IActionNodeSource, IEffectSource
{
    public Projectile.Event _ev;
    public ActionArray _actions;
    public bool _overwriteActions;
    public bool _preprocessActionsForProjectile;
    public bool _applyOnApplyAtkScaleToDamageNode;

    [Rva(0xe10da0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);_AssignActionsInternal(); }
    [Rva(0xe10e50)] public override void TryRegisterExtraActionNode() { throw new NoImpl(0xe10e50); }
    [Rva(0xe10ed0)] public void _AssignActionsInternal() { if (projectile != null) projectile.RegisterActions(_ev, _actions.Value, !_overwriteActions, _preprocessActionsForProjectile); }
    [Rva(0xe10bb0)] public void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0xe10bb0); }
    [Rva(0xe10c50)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xe10c50); }
    [Rva(0xe10fc0)] public ProjectileActionBehaviour() { throw new NoImpl(0xe10fc0); }
}
