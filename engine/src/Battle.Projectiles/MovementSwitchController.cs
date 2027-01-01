using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public abstract partial class MovementSwitchController : Torappu.Battle.Projectile.FriendComponent
{
    public List<string> _abilityNames;
    public Torappu.Battle.Projectile m_projectile;
    public Torappu.Battle.Projectiles.GroupedMovement m_groupedMovement;
    public int m_curMovementIndex;
    public Vector3 m_cacheDirection;

    [Rva(0xe45950)] public virtual void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile, Torappu.Battle.Projectiles.GroupedMovement groupedMovement) { { if (projectile == null || groupedMovement == null) { DLog.LogError("GroupMovement Controller: either projectile or grounped movement behaviour is null!"); return; } m_projectile = projectile; m_groupedMovement = groupedMovement; m_curMovementIndex = 0; m_cacheDirection = Vector3.zero; } }
    [Rva(0xe45af0)] public virtual void OnStop() { { m_projectile = null; m_groupedMovement = null; } }
    [Rva(0xe41140)] public virtual void OnTick(Torappu.FP deltaTime) { { } }
    [Rva(0xe45cd0)] public virtual bool UpdateTarget() { { if (!reselectTargetWhenSwitchingMovement) return false; var s = m_projectile.source; if (s == null || !s.alive || !CollectionExtensions.CheckValidIndex(_abilityNames, m_curMovementIndex) || string.IsNullOrEmpty(_abilityNames[m_curMovementIndex]) || !s.TryFindFirstAttachedAbility(_abilityNames[m_curMovementIndex], out var a, false) || a.selector == null) return false; using (var t = a.selector.FindTargets_DISPOSE(s)) { if (CollectionExtensions.SafeCount(t) > 0) { m_projectile.SetTraceTarget(t[0]); m_groupedMovement.SwitchTraceTarget(t[0]); return true; } } return false; } }
    [Rva(0xe45b70)] public void SwitchMovementIndex(int targetIndex, bool inheritDirection) { { if (inheritDirection) { m_cacheDirection = m_groupedMovement.curBasicMovement.direction; m_curMovementIndex = targetIndex; m_groupedMovement.curBasicMovement.SetMovementDirectionByMovementController(m_cacheDirection); } else m_curMovementIndex = targetIndex; m_groupedMovement.curBasicMovement.OnMovementSwitched(); } }
    [Rva(0xe460a0)] public MovementSwitchController() { throw new NoImpl(0xe460a0); }
    public Torappu.Battle.Projectile projectile { [Rva(0xe461c0)] get { { return m_projectile; } } }
    public bool reselectTargetWhenSwitchingMovement { [Rva(0xe46220)] get { { return CollectionExtensions.SafeCount(_abilityNames) > 0; } } }
    public int curMovementIndex { [Rva(0xe46160)] get { { return m_curMovementIndex; } } }
}
