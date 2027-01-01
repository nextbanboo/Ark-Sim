using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ExtraAbilityPreloads : AbilityStandard.Behaviour, IEffectSource, IProjectileSource
{
    public string[] _effects;
    public string[] _projectileKeys;

    [Rva(0x10869b0)] public void GatherEffects(List<string> effects) { if (_effects == null || _effects.Length == 0) return; foreach (var x in _effects) if (!string.IsNullOrEmpty(x)) effects.Add(x); }
    [Rva(0x1086ac0)] public void GatherProjectiles(List<string> projectiles) { if (_projectileKeys == null || _projectileKeys.Length == 0) return; foreach (var x in _projectileKeys) if (!string.IsNullOrEmpty(x)) projectiles.Add(x); }
    [Rva(0x1086bd0)] public ExtraAbilityPreloads() {  }
}
