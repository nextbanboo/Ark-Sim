using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ChainLightningEffectBehaviour : Projectile.Behaviour, IEffectSource
{
    public string _mainEffect;
    public bool _playSpecialEffectOnFirstOne;
    public string _specialHitEffect;
    public bool _finishMainEffectsBeforePlay;
    public bool _playEffectOnHitPoint;
    public bool _setMeAsParent;
    public bool _linkSource;
    public Entity.MountPointType _linkSourceMountPoint;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_mainEffect;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_hitEffect;
    public LineRenderer[] m_lineRenderers;
    public List<Vector3> m_positions;

    public bool playSpecialEffectOnFirstOne
    {
        [Rva(0xdf29a0)] [Visual] get { return default; }
    }
    public LineRenderer[] lineRenderers
    {
        [Rva(0xdf28a0)] [Visual] get { return default; }
    }
    [Rva(0xdf2780)] [Visual] public void _ResetLineRenders() { }
    [Rva(0xdf1c30)] [Visual] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start, target, projectile); }
    [Rva(0xdf1cd0)] [Visual] public override void OnProjectileStop() { base.OnProjectileStop(); }
    [Rva(0xdf1eb0)] [Visual] public void PlayLineEffect(List<ObjectPtr<Entity>> targets) { }
    [Rva(0xdf1b60)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0xdf27e0)] [Visual] public ChainLightningEffectBehaviour() { }
}
