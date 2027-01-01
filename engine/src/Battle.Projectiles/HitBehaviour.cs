using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class HitBehaviour : Projectile.Behaviour
{
    public static List<Entity> s_sharedList;
    public TargetOptions _targetOptions;
    public bool _goThroughWall;
    public bool _onlyCheckHitWhenReachTarget;
    public bool _onlyCheckHitWhenStop;
    public bool _canFlyThroughTheDeathArea;
    public bool _exceptTraceTarget;
    public bool _overridePurposeMaskWithTargetOptions;
    public Range _rangeToLoad;
    public bool _onlyTraceTarget;
    public bool _ignoreCamouflage;
    public bool _ignoreRangeScale;
    public bool _exceptSource;
    public bool _mergeTraceTargetMotion;
    public bool _markReachedOnlyWhenTargetEnter;
    public bool _exceptFlyCharacter;
    public bool _dontCheckTargetLeft;
    public bool _checkHitRange;
    public ActionPurposeMask _hitRangePurposeMask;
    public bool m_goThroughWall;
    public int m_layerMask;
    public MotionMask m_originTargetMotion;

    public int currentFoundTargetNum
    {
        [Rva(0xe09f10)] get { throw new NoImpl(0xe09f10); }
    }
    [Rva(0xe086e0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { throw new NoImpl(0xe086e0); }
    [Rva(0xe08c20)] public override void OnProjectileReached() { base.OnProjectileReached();if(!_onlyCheckHitWhenReachTarget)return;s_sharedList.Clear();
        using(var coll=Box2dPhysicsUtil.FindTargets_DISPOSE(GetComponentsInChildren<Collider2D>(),_targetOptions,null)){s_sharedList.AddRange(coll);}
        if(source!=null && s_sharedList.Count>0)source.OnProjectileSelectTargets(projectile,s_sharedList.Count);for(int i=0;i<s_sharedList.Count;i++)DealHitTarget(s_sharedList[i],false); }
    [Rva(0xe090a0)] public override void OnProjectileStop() { base.OnProjectileStop();if(!projectile.isEliminated && _onlyCheckHitWhenStop){s_sharedList.Clear();using(var coll=Box2dPhysicsUtil.FindTargets_DISPOSE(GetComponentsInChildren<Collider2D>(),_targetOptions,null)){s_sharedList.AddRange(coll);}
        if(source!=null && s_sharedList.Count>0)source.OnProjectileSelectTargets(projectile,s_sharedList.Count);for(int i=0;i<s_sharedList.Count;i++)DealHitTarget(s_sharedList[i],false);}
        if(_mergeTraceTargetMotion)_targetOptions.targetMotion=m_originTargetMotion; }
    [Rva(0xe082c0)] public virtual void DealHitTarget(Entity target, bool force) { if(!_ignoreCamouflage && target.isCamouflage)return;if(_exceptSource && target==source)return;if(_onlyTraceTarget && target!=traceTarget)return;if(_exceptFlyCharacter && target is Character ch && (int)ch.blockMode==1)return;if(_exceptTraceTarget && target==traceTarget)return;
        if(_checkHitRange){var opt=new Entity.HitRangeOption{pos=GridPosition.FromVectorPosition(projectile.sourceMapPos),sourceEntity=source,sourceSide=source!=null?source.side:projectile.side,purposeMask=_hitRangePurposeMask};if(!target.IsInHitRange(opt))return;}projectile.DealHitTarget(target,force); }
    [Rva(0xe09a60)] public void _DoTargetEnter(IPtrObject obj) { if(projectile==null)return;if(obj is Tile){if(!m_goThroughWall)Stop();return;}var target=obj as Entity;if(target!=null && target.alive && _targetOptions.VerifyTargetWithoutCheckingTargetSide(target,false)){if(!_markReachedOnlyWhenTargetEnter)DealHitTarget(target,false);else Reached();} }
    [Rva(0xe09cb0)] public void _DoTargetExit(IPtrObject obj) { if(projectile==null || _dontCheckTargetLeft)return;var target=obj as Entity;if(target!=null)projectile.DealHitTargetLeft(target); }
    [Rva(0xe09560)] public void OnTriggerEnter2D(Collider2D collision) { if((!_markReachedOnlyWhenTargetEnter && (_onlyCheckHitWhenReachTarget || _onlyCheckHitWhenStop)) || !BattleController.hasInstance)return;
        if(Layers.BelongToLayerMask(collision.gameObject,Layers.DEATH_AREA_MASK)){if(!_canFlyThroughTheDeathArea)Stop();return;}
        Component hit;if(Layers.BelongToLayerMask(collision.gameObject,Layers.TILE_MASK)){if(m_goThroughWall)return;hit=collision.GetComponent<Tile>();}else{if(!Layers.BelongToLayerMask(collision.gameObject,m_layerMask))return;hit=collision.GetComponent<Entity>();}
        if(hit!=null)BattleController.instance.TrigOrQueueFixedPtrEvent((IPtrObject)hit,behaviourUniqueId,1000,_DoTargetEnter); }
    [Rva(0xe09850)] public void OnTriggerExit2D(Collider2D collision) { if(_onlyCheckHitWhenReachTarget || _onlyCheckHitWhenStop || !BattleController.hasInstance || !Layers.BelongToLayerMask(collision.gameObject,m_layerMask))return;var hit=collision.GetComponent<Entity>();if(hit!=null)BattleController.instance.TrigOrQueueFixedPtrEvent(hit,behaviourUniqueId,2000,_DoTargetExit); }
    [Rva(0xe08200)] public static void ClearStaticMethods() { throw new NoImpl(0xe08200); }
    [Rva(0xe09e80)] public HitBehaviour() { _goThroughWall = true; _ignoreCamouflage = true; }
    static HitBehaviour() { } // .cctor 0xe09df0: static data is imported from original memory
}
