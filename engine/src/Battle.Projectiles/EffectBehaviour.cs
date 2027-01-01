using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class EffectBehaviour : Projectile.Behaviour, IEffectSource
{
    public string[] _effectsWhenStart;
    public string[] _effectsWhenReached;
    public string[] _effectsWhenHit;
    public string[] _effectsToTargetWhenStart;
    public string[] _effectsToTileWhenStart;
    public string[] _effectsWhenStop;
    public string[] _effectOnTrigger;
    public bool _replaceHitEffectAfterFirstHit;
    public string[] _repalceEffectsWhenHit;
    public bool _onlyPlayHitEffectOnTraceTarget;
    public bool _onlyPlayHitEffectOnNotTraceTarget;
    public bool _onlyPlayHitEffectOnce;
    public bool _clearHitEffectOnStop;
    public bool _clearPlayEffectOnStop;
    public bool _clearEffectsOnTileOnStop;
    public bool _clearReachedEffectWhenStop;
    public bool _alwaysPlayStartEffects;
    public bool _playStartEffectOnlyOnProjectile;
    public bool _useSourceFaceVector;
    public bool _useSourceFaceVectorOnHit;
    public bool _useSourceFaceVectorOnStart;
    public bool _forceReachTargetGround;
    public bool _followTargetGround;
    public bool _replaceMainEffectWhenReach;
    public string _mainEffectToReplace;
    public bool _useTraceTargetWhenReach;
    public bool _setReachEffectOnProjectile;
    public bool _syncEffectScaleViaProjectile;
    public float m_targetGroundPosZ;
    public ILocatable m_target;
    public int m_hitEffectCount;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;

    public bool IsReplaceMainEffectWhenReach
    {
        [Rva(0xe043a0)] [Visual] get { return default; }
    }
    public bool needReplaceHitEffect
    {
        [Rva(0xe04400)] [Visual] get { return default; }
    }
    [Rva(0xe02520)] [Visual] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start, target, projectile); }
    [Rva(0xe02d20)] [Visual] public override void OnProjectileBorn() { base.OnProjectileBorn(); }
    [Rva(0xe03a70)] [Visual] public override void OnProjectileStop() { base.OnProjectileStop(); }
    [Rva(0xe03db0)] [Visual] public override void OnProjectileTrigger() { base.OnProjectileTrigger(); }
    [Rva(0xe03fb0)] [Visual] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); }
    [Rva(0xe034e0)] [Visual] public override void OnProjectileReached() { base.OnProjectileReached(); }
    [Rva(0xe02690)] [Visual] public override void OnHitTarget(Entity target) { base.OnHitTarget(target); }
    [Rva(0xe040f0)] [Visual] public void _GetNewEffectIfHooked(ref string effectKey) { }
    [Rva(0xe04080)] [Visual] public string[] _GetCurrentHitEffects() { return default; }
    [Rva(0xe02310)] [Visual] public virtual void GatherEffects(List<string> effects) { }
    [Rva(0xe04240)] [Visual] public EffectBehaviour() { }
}
