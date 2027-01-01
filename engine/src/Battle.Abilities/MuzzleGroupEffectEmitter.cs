using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MuzzleGroupEffectEmitter : AbstractEffectEmitter
{
    public string _muzzleEffect;
    public AbilityStandard.Event _event;
    public RangedAttack m_rangedAttack;

    [Rva(0x1088f20)] public override void Init(AbilityStandard ability) { base.Init(ability); m_rangedAttack = ability as RangedAttack; }
    [Rva(0x1089080)] public override void OnEvent(AbilityStandard.Event ev)
    {
        if (string.IsNullOrEmpty(_muzzleEffect) || ev != _event || m_rangedAttack == null || m_rangedAttack.owner == null) return;
        for (int i = 0; i < CollectionExtensions.SafeCount(m_rangedAttack.mountPointCache); i++) BattleController.instance.CreateEffect(_muzzleEffect, ability.owner.GetMountPoint(m_rangedAttack.mountPointCache[i]), ability.owner, 1f);
    }
    [Rva(0x1088e80)] public override void GatherEffects(List<string> effects) { if (!string.IsNullOrEmpty(_muzzleEffect)) effects.Add(_muzzleEffect); }
    [Rva(0x1089310)] [Visual] public MuzzleGroupEffectEmitter() { }
}
