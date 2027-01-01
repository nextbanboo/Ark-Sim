using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class Svash2ProjectileEffectBehaviour : Projectile.Behaviour, IEffectSource
{
    public string[] _effectsAlignToTargetDirection;
    public string[] _effectsAlignToProjectileDirectionWhenDirRight;
    public string[] _effectsAlignToProjectileDirection;
    public bool _useTargetAsMountPoint;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effectsToTarget;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effectsFollowProjectile;
    public SharedConsts.Direction m_lastTargetDirection;
    public MountPoint m_mountPoint;
    public bool m_isInit;
    public Vector2 m_sourceToTargetDirection;

    [Rva(0xe28d30)] [Visual] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start, target, projectile); }
    [Rva(0xe28fb0)] [Visual] public override void OnProjectileBorn() { base.OnProjectileBorn(); }
    [Rva(0xe29670)] [Visual] public void _CreateAlignToProjectileEffect() { }
    [Rva(0xe29970)] [Visual] public void _CreateAlignToTargetEff() { }
    [Rva(0xe29030)] [Visual] public override void OnProjectileStop() { base.OnProjectileStop(); }
    [Rva(0xe292e0)] [Visual] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); }
    [Rva(0xe28c50)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0xe29ce0)] [Visual] public Svash2ProjectileEffectBehaviour() { }
}
