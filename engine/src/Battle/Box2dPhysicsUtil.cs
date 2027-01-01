using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Box2dPhysicsUtil
{
    public static Dictionary<int, bool> s_colliderOverlapFixedFlag;
    public static Dictionary<int, Entity> s_colliderEntityMap;
    public static Collider2D[] s_sharedColliders;
    public static List<Tile> s_sharedTiles;
    public static ContactFilter2D s_contactFilter2D;

    [Rva(0xa12830)] public static void ClearStaticVariables() { throw new NoImpl(0xa12830); }
    [Rva(0xa132e0)] public static float GetWorldRadius(CircleCollider2D collider) { return collider.transform.TransformVector(collider.radius,0f,0f).magnitude; }
    [Rva(0xa13360)] public static Bounds SafeBounds(BoxCollider2D collider) { if(collider.isActiveAndEnabled)return collider.bounds;var size=collider.transform.TransformVector(collider.size);var center=collider.transform.TransformPoint(collider.offset);return new Bounds(center,MathUtil.Abs(size)); }
    [Rva(0xa12960)] public static ReusableList<Entity> FindTargets_DISPOSE(IList<Collider2D> colliders, TargetOptions options, Func<Entity, bool> validator) { int mask=options.GetLayerMask();var result=BattleController.AllocateEntityList_DISPOSE();if(colliders==null||colliders.Count==0){DLog.LogError(LogChannel.BATTLE,"FindTargets_DISPOSE: colliders is null or empty.");return result;}using(var selected=BattleController.AllocateSelectedUidSet_DISPOSE(out var seen)){List<Collider2D> cached=null;using(var storage=validator==null?default(BattleController.TargetingPoolRef<List<Collider2D>>):BattleController.AllocateColliderList_DISPOSE(out cached)){for(int i=0;i<colliders.Count;i++){if(ObjectExtensions.IsDestroyedOrNull(colliders[i]))continue;var hits=_OverlapCollider(colliders[i],mask,out var n);if(validator!=null){cached.Clear();for(int j=0;j<n;j++)cached.Add(hits[j]);}for(int j=0;j<n;j++){var hit=validator==null?hits[j]:cached[j];int id=hit.GetInstanceID();if(!s_colliderEntityMap.TryGetValue(id,out var e)){e=hit.GetComponent<Entity>();s_colliderEntityMap.Add(id,e);}if(e==null||!e.isValid||!e.alive||seen.Contains(e.instanceUid)||!options.VerifyTargetWithoutCheckingTargetSide(e,false)||(validator!=null&&!validator(e)))continue;seen.Add(e.instanceUid);result.Add(e);if(result.Count>=128){if(BattleController.isDeterministic)result.Sort();return result;}}}if(BattleController.isDeterministic)result.Sort();return result;}} }
    [Rva(0xa130e0)] public static List<Tile> FindTiles(Collider2D[] colliders, Func<Tile, bool> validator)
    {
        // The original validates a tile, then asks the colliders whether they cover it. Both have side effects: validation caches m_tileTypes, the overlap test syncs colliders.
        // So validate every tile, leave the colliders alone if none passed, and only then compute coverage in one batch
        s_sharedTiles.Clear(); var map = Map.instance; int h = map.height, w = map.width, n = colliders?.Length ?? 0, any = 0; if (h * w == 0) return s_sharedTiles; Span<bool> ok = h * w <= 4096 ? stackalloc bool[h * w] : new bool[h * w];
        for (int r = 0, k = 0; r < h; r++) for (int c = 0; c < w; c++, k++) { ok[k] = validator == null || validator(map[r, c]); if (ok[k]) any++; }
        if (any == 0 || n == 0) return s_sharedTiles; var at = UnityEngine._Spots.Of(map, h, w); var on = UnityEngine._Spots.Covered(colliders, at, h * w);
        for (int r = 0, k = 0; r < h; r++) for (int c = 0; c < w; c++, k++) if (ok[k] && on[k]) s_sharedTiles.Add(map[r, c]);
        return s_sharedTiles;
    }
    [Rva(0xa13550)] public static void WakeUpRigidBody(Collider2D[] colliders, TargetOptions options, Func<Entity, bool> validator) { using(var entities=FindTargets_DISPOSE(colliders,options,validator)){foreach(var entity in entities){var rigid=entity.GetComponent<Rigidbody2D>();if(rigid!=null&&rigid.IsSleeping())rigid.WakeUp();}} }
    [Rva(0xa137e0)] public static Collider2D[] _OverlapCollider(Collider2D collider, int layerMask, out int num) { num=0;if(collider is CircleCollider2D c){float radius=GetWorldRadius(c);int id=collider.GetInstanceID();if(!s_colliderOverlapFixedFlag.TryGetValue(id,out bool fix)){fix=collider.GetComponent<CircleColliderOverlapFixed>()!=null;s_colliderOverlapFixedFlag.Add(id,fix);}Vector2 center=fix?collider.bounds.center:collider.transform.position;num=Physics2D.OverlapCircleNonAlloc(center,radius,s_sharedColliders,layerMask);}else if(collider is BoxCollider2D b){var bs=b.bounds;Vector2 min=bs.min,max=bs.max;num=Physics2D.OverlapAreaNonAlloc(min,max,s_sharedColliders,layerMask);}return s_sharedColliders; }
    [Rva(0xa12730)] public static bool CheckOverlap(Collider2D[] colliders, ILocatable pos) { Vector2 point=pos.worldPosition;for(int i=0;i<(colliders?.Length??0);i++)if(colliders[i].OverlapPoint(point))return true;return false; }
    static Box2dPhysicsUtil() { } // .cctor 0xa13c70: static data is imported from original memory
}
