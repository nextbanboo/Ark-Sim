using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class MultiHitBehaviour : HitBehaviour
{
    public const int RIGIDBODY_TICK_INTERVAL = 10;
    public bool _hitAfterReached;
    public Collider2D[] m_colliders;
    public PeriodicTicker m_triggerTicker;

    [Rva(0xe0cc50)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);m_colliders=GetComponents<Collider2D>();m_triggerTicker.Reset(true); }
    [Rva(0xe0cd40)] public override void OnTick(FP deltaTime) { if(!m_triggerTicker.Tick())return;m_triggerTicker.Next();Box2dPhysicsUtil.WakeUpRigidBody(m_colliders,_targetOptions,null); }
    [Rva(0xe0d140)] public void _DoTargetStay(IPtrObject obj) { if(projectile==null)return;var target=obj as Entity;if(target==null || !target.alive || !_targetOptions.VerifyTargetWithoutCheckingTargetSide(target,false))return;if(_markReachedOnlyWhenTargetEnter)Reached();else DealHitTarget(target,false); }
    [Rva(0xe0cf40)] public void OnTriggerStay2D(Collider2D collision) { if((!_markReachedOnlyWhenTargetEnter && (_onlyCheckHitWhenReachTarget || _onlyCheckHitWhenStop)) || !BattleController.hasInstance || !Layers.BelongToLayerMask(collision.gameObject,m_layerMask))return;var hit=collision.GetComponent<Entity>();if(hit!=null)BattleController.instance.TrigOrQueueFixedPtrEvent(hit,behaviourUniqueId,0,_DoTargetStay); }
    [Rva(0xe0d310)] public void _UpdateRigidBody() { throw new NoImpl(0xe0d310); }
    [Rva(0xe0cba0)] public override void DealHitTarget(Entity target, bool force) { if(_hitAfterReached && !hasReached)return;base.DealHitTarget(target,force); }
    [Rva(0xe0d470)] public MultiHitBehaviour() { m_triggerTicker = new PeriodicTicker(10, false); }
}
