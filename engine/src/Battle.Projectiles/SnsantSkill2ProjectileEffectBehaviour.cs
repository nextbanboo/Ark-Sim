using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class SnsantSkill2ProjectileEffectBehaviour : Projectile.Behaviour, IEffectSource
{
    public string[] _effectsWhenReached;
    public string _movingEffectsWhenReached;
    public bool _initMovingEffectWithMainEffect;
    public string _harpoonEffect;
    public float _harpoonHeight;
    public float _adjustRangeEffectOffset;
    public bool _hookStartPoint;
    public Entity.MountPointType _hookedStartPointType;
    public const float MAX_PULL_SQR_DIST = 100f;
    public LineRenderer[] m_lineRenderers;
    public MountPoint m_startMountPoint;
    public Vector3[] m_positions;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public bool m_targetIsMarkedEnemy;
    public Enemy m_markedEnemy;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_cachedMovingEffect;
    public uint m_traceTargetUid;
    public float m_cachedSqrDist;
    public bool m_forceInactiveMainEffect;

    public bool hookStartPoint
    {
        [Rva(0xe252d0)] get { return _hookStartPoint; }
    }
    [Rva(0xe23490)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) 
    {
        base.Init(start, target, projectile); if (traceTarget != null) m_traceTargetUid = traceTarget.instanceUid;
        m_cachedSqrDist = MAX_PULL_SQR_DIST; _RefreshTargetAndEffect(); if (m_targetIsMarkedEnemy) _HarpoonInit(start); m_forceInactiveMainEffect = false;
    }
    [Rva(0xe247d0)] public void _HarpoonInit(ILocatable start) 
    {
        if (string.IsNullOrEmpty(_harpoonEffect)) return;
        m_effects.Add(BattleController.instance.CreateEffect(_harpoonEffect, projectile.bodyTransform, source, true, 1f));
        m_lineRenderers = GetComponentsInChildren<LineRenderer>(); if (!_TryHookStartPoint(out m_startMountPoint)) m_startMountPoint = start as MountPoint;
        m_positions[0] = start.worldPosition; m_positions[1] = m_positions[0]; for (int i = 0; i < m_lineRenderers.Length; i++) m_lineRenderers[i].SetPositions(m_positions);
    }
    [Rva(0xe235c0)] public override void OnProjectileBorn() { base.OnProjectileBorn(); if (!m_targetIsMarkedEnemy && projectile.mainEffect != null) projectile.mainEffect.gameObject.SetActive(false); }
    [Rva(0xe23de0)] public override void OnProjectileStop() 
    {
        base.OnProjectileStop(); if (m_cachedMovingEffect != (ObjectPtr<Torappu.Battle.Effects.Effect>)(Torappu.Battle.Effects.Effect)null && m_cachedMovingEffect.isValid) m_cachedMovingEffect.Lock().FinishMe(false);
        if (m_effects != null) { for (int i = 0; i < m_effects.Count; i++) if (m_effects[i].isValid) m_effects[i].Lock().FinishMe(false); m_effects.Clear(); }
    }
    [Rva(0xe236d0)] public override void OnProjectileReached() 
    {
        base.OnProjectileReached();
        if (m_targetIsMarkedEnemy && projectile is NetCatcherProjectile net)
        {
            for (int i = 0; i < _effectsWhenReached.Length; i++)
            {
                var fx = BattleController.instance.CreateEffect(_effectsWhenReached[i], projectile, source, 1f); if (fx == null) continue;
                m_effects.Add(fx); fx.transform.localPosition = net.firstPullBackDestination;
            }
            if (string.IsNullOrEmpty(_movingEffectsWhenReached)) return;
            m_cachedMovingEffect = BattleController.instance.CreateEffect(_movingEffectsWhenReached, projectile, source, 1f);
            if (_initMovingEffectWithMainEffect && projectile.mainEffect != null)
            {
                m_cachedMovingEffect.Lock().transform.position = projectile.mainEffect.transform.position; m_cachedMovingEffect.Lock().transform.rotation = projectile.mainEffect.transform.rotation;
                projectile.mainEffect.gameObject.SetActive(false); m_forceInactiveMainEffect = true;
            }
            m_cachedMovingEffect.Lock().transform.localPosition = net.firstPullBackDestination; return;
        }
        if (_initMovingEffectWithMainEffect) { projectile.mainEffect.gameObject.SetActive(false); m_forceInactiveMainEffect = true; }
    }
    [Rva(0xe25020)] public bool _TryHookStartPoint(out MountPoint startPoint) { startPoint = null; if (!_hookStartPoint || projectile == null || projectile.source == null) return false; startPoint = projectile.source.GetMountPoint(_hookedStartPointType); return startPoint != null; }
    [Rva(0xe24c80)] public bool _RefreshTargetAndEffect() 
    {
        if (!(projectile is NetCatcherProjectile net)) return false; m_markedEnemy = net.GetEffectFollowTarget(); if (m_markedEnemy == null) { m_targetIsMarkedEnemy = false; return false; }
        if ((traceTarget == null || !traceTarget.alive) && m_cachedMovingEffect != (ObjectPtr<Torappu.Battle.Effects.Effect>)(Torappu.Battle.Effects.Effect)null && m_cachedMovingEffect.Lock() != null) m_traceTargetUid = m_markedEnemy.instanceUid;
        m_targetIsMarkedEnemy = m_markedEnemy.instanceUid == m_traceTargetUid; if (projectile.mainEffect != null && !m_forceInactiveMainEffect) projectile.mainEffect.gameObject.SetActive(m_targetIsMarkedEnemy); return true;
    }
    [Rva(0xe24040)] public override void OnTick(FP deltaTime) 
    {
        base.OnTick(deltaTime); if (!(projectile is NetCatcherProjectile)) return; if (m_startMountPoint != null && m_startMountPoint.isValid) m_positions[0] = m_startMountPoint.worldPosition;
        if (!hasReached) m_positions[1] = projectile.worldPosition;
        else if (_RefreshTargetAndEffect() && m_cachedMovingEffect != (ObjectPtr<Torappu.Battle.Effects.Effect>)(Torappu.Battle.Effects.Effect)null && m_cachedMovingEffect.Lock() != null)
        {
            _DoEffectMovement(); var p = m_cachedMovingEffect.Lock().transform.position; m_positions[1] = new Vector3 { x = p.x, y = p.y, z = p.z + _harpoonHeight };
        }
        if (m_lineRenderers != null) for (int i = 0; i < m_lineRenderers.Length; i++) if (m_lineRenderers[i] != null) m_lineRenderers[i].SetPositions(m_positions);
    }
    [Rva(0xe24400)] public void _DoEffectMovement() 
    {
        if (!(projectile is NetCatcherProjectile net)) return; var way = SharedConsts.FOUR_WAYS[(int)source.direction]; var e = m_markedEnemy.transform.position;
        var to = new Vector3 { x = _adjustRangeEffectOffset * way.x + e.x, y = _adjustRangeEffectOffset * way.y + e.y, z = e.z + 0f }; var from = projectile.source.transform.position; float dx = to.x - from.x, dy = to.y - from.y, dz = to.z - from.z;
        float d = dy * dy + dx * dx + dz * dz; if (!MathUtil.GT(m_cachedSqrDist, d) || net.isFirstPart) return; m_cachedMovingEffect.Lock().transform.position = to; m_cachedSqrDist = d;
    }
    [Rva(0xe233a0)] public void GatherEffects(List<string> effects) { if (_movingEffectsWhenReached != null) effects.Add(_movingEffectsWhenReached); if (_effectsWhenReached != null) effects.AddRange(_effectsWhenReached); if (!string.IsNullOrEmpty(_harpoonEffect)) effects.Add(_harpoonEffect); }
    [Rva(0xe251c0)] public SnsantSkill2ProjectileEffectBehaviour() { _effectsWhenReached = new string[0]; m_positions = new Vector3[2]; m_effects = new List<ObjectPtr<Torappu.Battle.Effects.Effect>>(); }
}
