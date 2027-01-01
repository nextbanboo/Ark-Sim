using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class SimpleProjectileEmitter : AbstractProjectileEmitter
{
    public string _projectileKey;
    public Entity.MountPointType _mountPointType;
    public AbilityStandard.Event _emitEvent;
    public bool _includeDeadTargets;
    public bool _manageProjectileByOwner;
    public bool _onlyToInputTarget;

    public bool projectileValid
    {
        [Rva(0x10a7750)] get { throw new NoImpl(0x10a7750); }
    }
    [Rva(0x10a70c0)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x10a70c0); }
    [Rva(0x10a71a0)] public override void OnEvent(AbilityStandard.Event ev)
    {
        base.OnEvent(ev);
        if (string.IsNullOrEmpty(_projectileKey) || ev != _emitEvent) return;
        if (CollectionExtensions.IsNullOrEmpty(ability.castTargets)) return;
        foreach (var target in ability.castTargets)
        {
            bool valid = _includeDeadTargets ? target.isValid : BattleUtil.ValidAndAlive(target);
            if (_onlyToInputTarget && !target.Equals(ability.inputTarget.Value)) continue;
            if (!valid) continue;
            var projectile = BattleController.instance.CreateProjectile(_projectileKey, owner,
                owner.GetMountPoint(_mountPointType), target.Lock(), ability, out _);
            if (!_manageProjectileByOwner) continue;
            var character = owner as Character;
            if (character != null) character.managedProjectiles.Add(projectile);
        }
    }
    [Rva(0x10a76a0)] public SimpleProjectileEmitter() { throw new NoImpl(0x10a76a0); }
}
