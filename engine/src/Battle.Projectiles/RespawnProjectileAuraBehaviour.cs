using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class RespawnProjectileAuraBehaviour : Torappu.Battle.Projectiles.AuraHitBehaviour, Torappu.Battle.BattleAttackRangeController.IRangeListener
{
    public Torappu.Battle.PhysicsRange _targetRange;
    public string _replacedRangeIdKey;
    public string _sharedBlackboardLocatedDirBBKey;
    public string m_rangeId;
    public Torappu.RangeData m_rangeData;
    public Torappu.Battle.Abilities.RangeExternColliderBatch m_externColliderBatch;
    public bool m_attackRangeListenerRegistered;
    public Torappu.GridPosition m_lastRefreshedGridPosition;
    public List<Collider2D> m_originColliders;

    [Rva(0xe14c20)] public override void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile) { { m_externColliderBatch.Forget(); m_attackRangeListenerRegistered = false; m_lastRefreshedGridPosition = new GridPosition(int.MinValue, int.MinValue); base.Init(start, target, projectile); m_originColliders.Clear(); m_originColliders.AddRange(m_colliders); _InitSourceCardUidTracking(projectile); _ResolveRangeId(projectile); _RegisterAttackRangeListenerIfNeeded(); _DoRefreshRange(); } }
    [Rva(0xe15090)] public override void OnTick(Torappu.FP deltaTime) { { var old = m_charSource.isValid ? m_charSource.Lock() : null; _RefreshSourceForCardUidTracking(); var cur = _GetCurrentLiveSource(); if (cur != null && cur.alive && projectile != null && (cur != old || projectile.gridPosition != m_lastRefreshedGridPosition)) _DoRefreshRange(); else if (cur == null || !cur.alive) _ClearRangeColliders(); base.OnTick(deltaTime); } }
    [Rva(0xe14f60)] public override void OnProjectileStop() { { _UnregisterAttackRangeListener(); _ClearRangeColliders(); m_externColliderBatch.DestroyPending(false); base.OnProjectileStop(); } }
    [Rva(0xe15670)] public override void _InitRangeFromProjectile(Torappu.Battle.Projectile projectile) { { if (_targetRange == null) { var r = rangeToLoad as PhysicsRange; _targetRange = (object)r != null ? r : GetComponentInChildren<PhysicsRange>(); } if (_targetRange != null) _targetRange.Reset(default, projectile.blackboard); } }
    [Rva(0xe15990)] public void _ResolveRangeId(Torappu.Battle.Projectile projectile) { { m_rangeId = string.Empty; var a = projectile != null ? projectile.ability : null; if (a != null) m_rangeId = projectile.ability.options.rangeId; if (projectile.blackboard != null && !string.IsNullOrEmpty(_replacedRangeIdKey)) m_rangeId = projectile.blackboard.GetStringOrDefault(_replacedRangeIdKey, string.Empty, false); } }
    [Rva(0xe158c0)] public void _RegisterAttackRangeListenerIfNeeded() { { if (m_attackRangeListenerRegistered || !BattleController.hasInstance) return; BattleController.instance.attackRangeController.AddRangeListener(this); m_attackRangeListenerRegistered = true; } }
    [Rva(0xe163d0)] public void _UnregisterAttackRangeListener() { { if (m_attackRangeListenerRegistered && BattleController.hasInstance) BattleController.instance.attackRangeController.RemoveRangeListener(this); m_attackRangeListenerRegistered = false; } }
    [Rva(0xe16170)] public override bool _ShouldTrackSourceByCardUid() { { return m_sourceCardUid > 0; } }
    [Rva(0xe154c0)] public bool _DoRefreshRange() { { if (_targetRange == null || projectile == null) return false; var c = _GetCurrentLiveSource(); if (c == null || !c.alive) { _ClearRangeColliders(); return false; } _SetRangeEnabled(true, c, c.sharedData?.blackboard); m_lastRefreshedGridPosition = projectile.gridPosition; _SyncCollisionColliders(); return true; } }
    [Rva(0xe15360)] public void _ClearRangeColliders() { { if (_targetRange != null) { m_externColliderBatch.Clear(_targetRange); if (projectile != null) BattleController.StartBattleCoroutine(projectile, m_externColliderBatch.DestroyPendingNextFixedUpdate()); } _SyncCollisionColliders(); } }
    [Rva(0xe162b0)] public bool _TryGetRangeDirection(Torappu.Battle.Character character, Torappu.Blackboard sharedBlackboard, out Torappu.SharedConsts.Direction direction) { { direction = SharedConsts.Direction.RIGHT; if (character == null || sharedBlackboard == null || string.IsNullOrEmpty(_sharedBlackboardLocatedDirBBKey) || !sharedBlackboard.TryGetInt(_sharedBlackboardLocatedDirBBKey, out int d) || d == -1) return false; direction = (SharedConsts.Direction)d; return true; } }
    [Rva(0xe15b50)] public void _SetRangeEnabled(bool enabled, Torappu.Battle.Character character, Torappu.Blackboard sharedBlackboard) { { if (_targetRange == null || projectile == null) return; if (enabled && m_charSource.isValid) { var src = m_charSource.Lock(); if (!BattleController.instance.attackRangeController.attackRangeTiles.TryGetValue(src, out var tiles)) return; m_rangeData.grids.Clear(); if (!_TryGetRangeDirection(character, sharedBlackboard, out var dir)) dir = src.direction; foreach (var t in tiles) m_rangeData.grids.Add(GridPosition.RotateVector(t.gridPosition - projectile.gridPosition, SharedConsts.Direction.UP, dir)); m_rangeData.direction = dir; m_rangeData.OnInit(); m_externColliderBatch.Rebuild(gameObject, m_rangeData, _targetRange); } else m_externColliderBatch.Clear(_targetRange); BattleController.StartBattleCoroutine(projectile, m_externColliderBatch.DestroyPendingNextFixedUpdate()); } }
    [Rva(0xe161d0)] public void _SyncCollisionColliders() { { m_colliders.Clear(); m_colliders.AddRange(m_originColliders); m_externColliderBatch.AppendActiveTo(m_colliders); } }
    [Rva(0xe14e60)] public void OnCharacterAttackRangeUpdate(Torappu.Battle.Character character, Dictionary<Torappu.Battle.Character,List<Torappu.Battle.Tile>> allRangeTiles) { { if (character.cardUid != m_sourceCardUid || !projectile.isAlive) return; m_lastRefreshedGridPosition = new GridPosition(int.MinValue, int.MinValue); _DoRefreshRange(); } }
    [Rva(0xe16490)] public RespawnProjectileAuraBehaviour() { throw new NoImpl(0xe16490); }
}
