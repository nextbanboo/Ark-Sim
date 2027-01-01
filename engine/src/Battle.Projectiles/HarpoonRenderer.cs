using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class HarpoonRenderer : Projectile.Behaviour, IEffectSource
{
    public string _mainEffect;
    public bool _throwEffect;
    public bool _includeInactive;
    public bool _useEndPointAsStartPos;
    public bool _hookStartPoint;
    public Entity.MountPointType _hookedStartPointType;
    public bool _finishOnMountPointInvalid;
    public bool _spawnOnSource;
    public bool _independentUpdateAfterReached;
    public bool _useHitAsEndPoint;
    public bool _followProjectile;
    public bool _onlyUpdateEnd;
    public bool _useOffsetByProjectileDirection;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_mainEffect;
    public LineRenderer[] m_lineRenderers;
    public MountPoint m_startMountPoint;
    public MountPoint m_endMountPoint;
    public bool m_isProjectileReached;
    public Vector3[] m_positions;
    public Vector3 m_startPosOffset;
    public Vector3 m_endPosOffset;

    public bool hookStartPoint
    {
        [Rva(0xe08130)] get { return _hookStartPoint; }
    }
    public Torappu.Battle.Effects.Effect mainEffect
    {
        [Rva(0xe08190)] get { return m_mainEffect.Lock(); }
    }
    // The line drawing part (m_lineRenderers, m_positions, two offsets) is only for viewing and is skipped. The chain effect itself must be created: it takes an effect id and decides when to recycle
    [Rva(0xe06c00)] public override void Init(ILocatable start, ILocatable target, Projectile projectile)
    {
        base.Init(start, target, projectile);
        if (string.IsNullOrEmpty(_mainEffect)) m_mainEffect = (Torappu.Battle.Effects.Effect)null;
        else if (!_spawnOnSource) m_mainEffect = BattleController.instance.CreateEffect(_mainEffect, projectile.bodyTransform, source, true, 1f);
        else m_mainEffect = BattleController.instance.CreateEffect(_mainEffect, (ILocatable)source, source, 1f);
        if (!_TryHookStartPoint(out m_startMountPoint)) m_startMountPoint = start as MountPoint;
        m_isProjectileReached = false;
        if (target is MountPoint point) m_endMountPoint = point;
        else if (target is Entity entity) m_endMountPoint = new MountPoint(entity, entity.transform); // When _useHitAsEndPoint is set the original uses the hit point; that only affects the line drawing
        else m_endMountPoint = MountPoint.INVALID;
    }
    [Rva(0xe07760)] public override void OnProjectileStop() { base.OnProjectileStop(); _FinishMainEffect(); }
    void _FinishMainEffect() // Inlined once each in 0xe07760 and 0xe078b0
    {
        if (!m_mainEffect.isValid) return;
        if (_throwEffect && BattleController.hasInstance) BattleController.instance.ThrowEffect(m_mainEffect);
        m_mainEffect.Lock().FinishMe(false);
        m_mainEffect = (Torappu.Battle.Effects.Effect)null;
    }
    [Rva(0xe07700)] public override void OnProjectileReached() { base.OnProjectileReached(); m_isProjectileReached = true; }
    [Rva(0xe078b0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); if (_finishOnMountPointInvalid && !(m_endMountPoint.isValid && m_startMountPoint.isValid)) _FinishMainEffect(); }
    [Rva(0xe07c90)] [Visual] public void _UpdatePosition() { }
    [Rva(0xe07a60)] [Visual] public void Update() { }
    [Rva(0xe06b60)] public void GatherEffects(List<string> effects) { if (!string.IsNullOrEmpty(_mainEffect)) effects.Add(_mainEffect); }
    [Rva(0xe07af0)] public bool _TryHookStartPoint(out MountPoint startPoint) { startPoint = null; if (!_hookStartPoint || projectile == null || projectile.source == null) return false; startPoint = projectile.source.GetMountPoint(_hookedStartPointType); return startPoint != null; }
    [Rva(0xe08020)] [Visual] public HarpoonRenderer() { }
}
