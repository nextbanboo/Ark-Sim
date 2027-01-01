using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class MovementSwitchControllerAglna2 : Torappu.Battle.Projectiles.MovementSwitchController
{
    public string _selectorAbilityName;
    public float _selectorRefreshInterval;
    public List<Torappu.Battle.Projectiles.MovementSwitchControllerAglna2.MovementSwitchAnimation> _onSwitchAnimations;
    public string _enableBBKey;
    public string _rowBBKey;
    public string _colBBKey;
    public string _respawnTargetRowBBKey;
    public string _respawnTargetColBBKey;
    public Torappu.Battle.Projectiles.MovementSwitchControllerAglna2.MoveState m_moveState;
    public Torappu.Battle.Tile m_currentMovementTargetTile;
    public Torappu.PrecisePeriodicTimer m_selectorRefreshTimer;
    public Torappu.Battle.CoroutineId m_stopCoroutineId;

    [Rva(0xe40950)] public override void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile, Torappu.Battle.Projectiles.GroupedMovement groupedMovement) { { _CancelPendingStopCoroutine(); base.Init(start, target, projectile, groupedMovement); if (m_projectile == null || m_groupedMovement == null) return; m_moveState = MoveState.STOP; m_currentMovementTargetTile = null; m_selectorRefreshTimer.Reset((FP)_selectorRefreshInterval, false); if (_TryStopIfOwnerInvalid(out var o)) return; if (_TrySelectTileFromAbility(o, out var t)) _SwitchToState(MoveState.PRIMARY_SELECTOR_TILE, t, false); else _SwitchToFallback(o, false); } }
    [Rva(0xe40f60)] public override void OnTick(Torappu.FP deltaTime) { { if (m_moveState == MoveState.STOP || m_projectile == null) return; if (_TryStopIfOwnerInvalid(out var o)) return; if (m_projectile.hasReached) { if (!_StopIfReachedValidTile(o)) _UpdateMovementTarget(o); return; } if (!m_selectorRefreshTimer.Update(deltaTime)) return; m_selectorRefreshTimer.Next(); _UpdateMovementTarget(o); } }
    [Rva(0xe40e60)] public override void OnStop() { { _CancelPendingStopCoroutine(); m_moveState = MoveState.STOP; m_currentMovementTargetTile = null; m_selectorRefreshTimer.Reset((FP)_selectorRefreshInterval, false); base.OnStop(); } }
    [Rva(0xe42f90)] public void _UpdateMovementTarget(Torappu.Battle.Entity owner) { { if (_TryFindSelectorTiles(owner, out var ts)) { if (_ContainsTile(ts, m_currentMovementTargetTile)) { _TrySwitchFallbackOrAlternateBackToPrimary(); return; } var t = _GetFirstTile(ts); if (t != null) { _SwitchToState(MoveState.ALTERNATE_SELECTOR_TILE, t, true); return; } } _SwitchToFallback(owner, true); } }
    [Rva(0xe42f00)] public void _TrySwitchFallbackOrAlternateBackToPrimary() { { if (m_moveState == MoveState.FALLBACK_OWNER_ROOT_TILE || m_moveState == MoveState.ALTERNATE_SELECTOR_TILE) _SwitchToState(MoveState.PRIMARY_SELECTOR_TILE, m_currentMovementTargetTile, true); } }
    [Rva(0xe42c10)] public bool _TrySelectTileFromAbility(Torappu.Battle.Entity owner, out Torappu.Battle.Tile tile) { { tile = null; if (!_TryFindSelectorTiles(owner, out var ts)) return false; tile = _GetFirstTile(ts); return tile != null; } }
    [Rva(0xe42680)] public bool _TryFindSelectorTiles(Torappu.Battle.Entity owner, out List<Torappu.Battle.Tile> selectorTiles) { { selectorTiles = null; if (owner == null || string.IsNullOrEmpty(_selectorAbilityName) || !owner.TryFindFirstAttachedAbility(_selectorAbilityName, out var a, false) || a == null || a.selector == null) return false; var p = Map.instance.WorldToMapPosition(a.selector.transform.position); selectorTiles = a.selector.FindTiles(p); return CollectionExtensions.SafeCount(selectorTiles) > 0; } }
    [Rva(0xe42270)] public void _SwitchToFallback(Torappu.Battle.Entity owner, bool inheritDirection) { { var t = owner != null ? _GetRootTile() : null; if (t == null) { _ScheduleStopProjectile(); return; } if (m_moveState == MoveState.FALLBACK_OWNER_ROOT_TILE && m_currentMovementTargetTile == t) return; _SwitchToState(MoveState.FALLBACK_OWNER_ROOT_TILE, t, inheritDirection); } }
    [Rva(0xe423e0)] public void _SwitchToState(Torappu.Battle.Projectiles.MovementSwitchControllerAglna2.MoveState targetState, Torappu.Battle.Tile targetTile, bool inheritDirection) { { if (targetTile == null || m_projectile == null) return; var old = m_moveState; bool changed = m_currentMovementTargetTile != targetTile; m_moveState = targetState; m_currentMovementTargetTile = targetTile; m_projectile.SetTraceTarget(targetTile); if (changed) _AssignRespawnTargetTile(m_projectile.source, targetTile); if (old != targetState) { _SwitchMovementIndexAndRefreshTarget((int)targetState, targetTile, inheritDirection); _TryPlaySwitchAnimation((int)targetState); } else if (changed) _RefreshCurrentMovementTarget(targetTile); } }
    [Rva(0xe420b0)] public void _SwitchMovementIndexAndRefreshTarget(int targetIndex, Torappu.Battle.Tile targetTile, bool inheritDirection) { { if (inheritDirection) m_cacheDirection = m_groupedMovement.curBasicMovement.direction; var a = m_groupedMovement.curBasicMovement as AdvancedMovement; if ((object)a != null) a.SetUnReached(); m_curMovementIndex = targetIndex; if (inheritDirection) m_groupedMovement.curBasicMovement.SetMovementDirectionByMovementController(m_cacheDirection); _RefreshCurrentMovementTarget(targetTile); } }
    [Rva(0xe41a90)] public void _RefreshCurrentMovementTarget(Torappu.Battle.Tile targetTile) { { if (m_projectile.isStopped) return; m_groupedMovement.SwitchTraceTarget(targetTile); var a = m_groupedMovement.curBasicMovement as AdvancedMovement; if (a != null) a.SetUnReached(); else m_projectile.SetUnReached(); m_groupedMovement.curBasicMovement.OnMovementSwitched(); } }
    [Rva(0xe411a0)] public void _AssignRespawnTargetTile(Torappu.Battle.Entity owner, Torappu.Battle.Tile targetTile) { { var c = owner as Character; if (c == null || c.sharedData == null || c.sharedData.blackboard == null || targetTile == null) return; var bb = c.sharedData.blackboard; if (!string.IsNullOrEmpty(_respawnTargetRowBBKey)) bb.Assign(_respawnTargetRowBBKey, (float)targetTile.gridPosition.row); if (!string.IsNullOrEmpty(_respawnTargetColBBKey)) bb.Assign(_respawnTargetColBBKey, (float)targetTile.gridPosition.col); } }
    [Rva(0xe41e20)] public bool _StopIfReachedValidTile(Torappu.Battle.Entity owner) { { var g = m_currentMovementTargetTile; if (g == null) return false; if (!(owner != null && g == _GetRootTile())) { if (!_TryFindSelectorTiles(owner, out var ts) || !_ContainsTile(ts, g)) return false; } _AssignRespawnTargetTile(m_projectile.source, g); _ScheduleStopProjectile(); return true; } }
    [Rva(0xe42d20)] public bool _TryStopIfOwnerInvalid(out Torappu.Battle.Entity owner) { { owner = m_projectile != null ? m_projectile.source : null; if (owner != null && owner.alive) return false; _ScheduleStopProjectile(); return true; } }
    [Rva(0xe41cc0)] public void _ScheduleStopProjectile() { { m_moveState = MoveState.STOP; if (m_projectile == null || m_stopCoroutineId.isValid) return; m_stopCoroutineId = AsyncUtil.InvokeNextFixedFrame(this, _StopProjectileNextFrame); } }
    [Rva(0xe41fd0)] public void _StopProjectileNextFrame() { { m_stopCoroutineId.MarkInvalid(); if (m_projectile != null) StopProjectile(m_projectile); } }
    [Rva(0xe41370)] public void _CancelPendingStopCoroutine() { { if (m_stopCoroutineId.isValid) { BattleController.StopBattleCoroutine(this, m_stopCoroutineId); m_stopCoroutineId.MarkInvalid(); } } }
    [Rva(0xe42920)] public void _TryPlaySwitchAnimation(int toIndex) { { if (CollectionExtensions.SafeCount(_onSwitchAnimations) == 0 || m_projectile == null) return; var u = m_projectile.source as Unit; if (u == null || u.animator == null) return; var key = u.animator.GetCurrentAniState().animKey; if (string.IsNullOrEmpty(key)) return; for (int i = 0; i < CollectionExtensions.SafeCount(_onSwitchAnimations); i++) { var a = _onSwitchAnimations[i]; if (a != null && a.toIndex == toIndex && !string.IsNullOrEmpty(a.targetAnimKey) && _ContainsAnimKey(a.validSourceAnimKeys, key)) { u.PlayAnimation(a.targetAnimKey, false, 1f, false); return; } } } }
    [Rva(0xe41470)] public static bool _ContainsAnimKey(List<string> animKeys, string animKey) { { for (int i = 0; i < CollectionExtensions.SafeCount(animKeys); i++) if (string.Equals(animKeys[i], animKey)) return true; return false; } }
    [Rva(0xe41800)] public Torappu.Battle.Tile _GetRootTile() { { var c = m_projectile.source as Character; var bb = c.sharedData?.blackboard; if (bb != null && (string.IsNullOrEmpty(_enableBBKey) || bb.GetBoolOrDefault(_enableBBKey, false, false)) && bb.TryGetInt(_colBBKey, out int col) && bb.TryGetInt(_rowBBKey, out int row) && Map.instance.TryGetTile(new GridPosition(row, col), out var t)) return t; return c.rootTile; } }
    [Rva(0xe416d0)] public static Torappu.Battle.Tile _GetFirstTile(List<Torappu.Battle.Tile> tiles) { { for (int i = 0; i < CollectionExtensions.SafeCount(tiles); i++) if (tiles[i] != null) return tiles[i]; return null; } }
    [Rva(0xe41570)] public static bool _ContainsTile(List<Torappu.Battle.Tile> tiles, Torappu.Battle.Tile tile) { { if (tile == null) return false; for (int i = 0; i < CollectionExtensions.SafeCount(tiles); i++) if (tiles[i] == tile) return true; return false; } }
    [Rva(0xe43130)] public MovementSwitchControllerAglna2() { throw new NoImpl(0xe43130); }

    public enum MoveState
    {
        PRIMARY_SELECTOR_TILE = 0,
        FALLBACK_OWNER_ROOT_TILE = 1,
        ALTERNATE_SELECTOR_TILE = 2,
        STOP = 3,
    }

    public partial class MovementSwitchAnimation
    {
        public int toIndex;
        public List<string> validSourceAnimKeys;
        public string targetAnimKey;

        [Rva(0xe408a0)] public MovementSwitchAnimation() { throw new NoImpl(0xe408a0); }
    }
}
