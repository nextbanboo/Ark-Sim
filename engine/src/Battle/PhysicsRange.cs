using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PhysicsRange : Range
{
    public bool _extendable;
    public Collider2D[] m_originColliders;
    public Collider2D[] m_allColliders;
    public BoxColliderData[] m_originBoxColliderData;
    public List<Collider2D> m_allCollidersList;
    public List<Collider2D> m_externCollidersList;

    public override bool extendable
    {
        [Rva(0xa3be80)] get { return _extendable; }
        [Rva(0xa3bee0)] set { _extendable = value; }
    }
    [Rva(0xa3b320)] public override void OnInit(Options options) { throw new NoImpl(0xa3b320); }
    [Rva(0xa3bc00)] public void UpdateExternColliders(List<Collider2D> externColliders) { m_externCollidersList = externColliders; }
    [Rva(0xa3b770)] public void UpdateColliders() { if((m_externCollidersList?.Count??0)==0){m_allColliders=m_originColliders;return;}if(m_allCollidersList==null)m_allCollidersList=new List<Collider2D>();else m_allCollidersList.Clear();m_allCollidersList.AddRange(m_externCollidersList);if((m_originColliders?.Length??0)!=0)m_allCollidersList.AddRange(m_originColliders);m_allColliders=m_allCollidersList.ToArray(); }
    [Rva(0xa3b920)] public override void UpdateExtend(FP extend, bool force) { if(!extendable||(!force&&extend==m_currentExtend)||m_originBoxColliderData==null)return;m_currentExtend=extend; for(int i=0;i<m_originColliders.Length;i++){var b=m_originColliders[i] as BoxCollider2D;if(b!=null){var orig=m_originBoxColliderData[i];float height=MathUtil.RoundToInt(extend)+orig.size.y;if(height<0f)height=0f;b.size=new Vector2(orig.size.x,height);b.offset=new Vector2(orig.offset.x,orig.offset.y+(height-orig.size.y)*0.5f);}}UpdateColliders(); }
    [Rva(0xa3ab50)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 mapPos, TargetOptions options, Func<Entity, bool> validator) { if((m_allColliders?.Length??0)==0)return BattleController.AllocateEntityList_DISPOSE();var saved=transform.localPosition;transform.position=Map.instance.MapToWorldPosition(mapPos);var result=Box2dPhysicsUtil.FindTargets_DISPOSE(m_allColliders,options,validator);transform.localPosition=saved;return result; }
    [Rva(0xa3ae80)] public override List<Tile> FindTiles(Vector2 mapPos, Func<Tile, bool> validator) { var prev=transform.localPosition;transform.position=Map.instance.MapToWorldPosition(mapPos);var ret=Box2dPhysicsUtil.FindTiles(m_allColliders,validator);transform.localPosition=prev;return ret; }
    [Rva(0xa3a7d0)] public override bool CheckTargetIn(ILocatable target) { if(m_allColliders==null)return false;for(int i=0;i<m_allColliders.Length;i++){var col=m_allColliders[i];if(ObjectExtensions.IsDestroyedOrNull(col)||col==null)continue;if(col is CircleCollider2D circle){var world=target.worldPosition;var center=col.transform.position;var radius=Box2dPhysicsUtil.GetWorldRadius(circle);if(MathUtil.CheckDistance(world,center,radius))return true;}else if(col is BoxCollider2D box){var world=target.worldPosition;if(MapUtil.InBounds(world,Box2dPhysicsUtil.SafeBounds(box)))return true;}}return false; }
    [Rva(0xa3a450)] public override bool CheckTargetInOriginRange(ILocatable target) { if(m_originColliders==null)return false;for(int i=0;i<m_originColliders.Length;i++){var col=m_originColliders[i];if(ObjectExtensions.IsDestroyedOrNull(col)||col==null)continue;if(col is CircleCollider2D circle){var world=target.worldPosition;var center=col.transform.position;var radius=Box2dPhysicsUtil.GetWorldRadius(circle);if(MathUtil.CheckDistance(world,center,radius))return true;}else if(col is BoxCollider2D box){var world=target.worldPosition;if(MapUtil.InBounds(world,Box2dPhysicsUtil.SafeBounds(box)))return true;}}return false; }
    [Rva(0xa3ade0)] public virtual Collider2D[] FetchColliders(Options options) { throw new NoImpl(0xa3ade0); }
    [Rva(0xa3b040)] public virtual void InitCollidersIfNot(Options options) { throw new NoImpl(0xa3b040); }
    [Rva(0xa3bc80)] public override void UpdateRangeByOptions(Options options) { throw new NoImpl(0xa3bc80); }
    [Rva(0xa3bdb0)] public PhysicsRange() { m_currentExtend=(FP)0; }

    public partial struct BoxColliderData
    {
        public Vector2 size;
        public Vector2 offset;

    }
}
