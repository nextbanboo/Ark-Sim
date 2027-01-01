using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class BouncedAdvancedMovement : AdvancedMovement
{
    public float _speedAfterFirstReach;
    public float _delayToBounce;
    public bool _followLogicProjectile;
    public bool m_firstReachFlag;
    public bool m_checkReachInNextTick;
    public float m_originSpeed;
    public float m_delayToBounce;
    public Vector3 m_graphicSpawnOffset;
    public Vector3 m_lastLogicPosition;
    public float m_logicTravelledDistance;
    public float m_logicFollowWeight;
    public uint m_followInstanceUid;
    public ObjectPtr<Projectile> m_logicProjectile;
    public ObjectPtr<Projectile> m_followingGraphicProjectile;
    public BouncedAdvancedMovement m_graphicMovement;
    public bool m_pendingLogicFollow;
    public bool m_followsLogicProjectile;

    public override bool followsLogicProjectile
    {
        [Rva(0xe36670)] get { return m_followsLogicProjectile; }
    }
    public bool checkReachInNextTick
    {
        [Rva(0xe36610)] get { return m_checkReachInNextTick; }
        [Rva(0xe36730)] set { m_checkReachInNextTick = value; }
    }
    public bool hasBouncedOnce
    {
        [Rva(0xe366d0)] get { return m_firstReachFlag; }
    }
    [Rva(0xe35520)] public override void OnLogicProjectileAttached(Projectile logicProjectile, BasicMovement logicMovement) { throw new NoImpl(0xe35520); }
    [Rva(0xe34e00)] public override void DealReached() { if(followsLogicProjectile)return;if(isComeBack){base.DealReached();_SyncGraphicProjectile(true);return;}if(traceTarget!=null || _resetToTargetPosWhenReached)position=GetTraceTargetMapPosition();_SyncGraphicProjectile(true);TouchReached(); }
    [Rva(0xe34c70)] public void ChangeTraceTarget(Entity target) { if(!m_firstReachFlag)m_firstReachFlag=true;m_checkReachInNextTick=true;projectile.SetTraceTarget(target.hitMountPoint);Init(projectile,target.hitMountPoint,projectile);if(MathUtil.GT(m_delayToBounce,0f))SetDelayToStart(m_delayToBounce); }
    [Rva(0xe351d0)] public void EndBounce() { m_reachedTarget=true;projectile.SetHasReached();TryClearMainEffectWhenReachedIfNot(); }
    [Rva(0xe35a40)] public override void OnTick(FP deltaTimeFp) { if(m_pendingLogicFollow){if(!behavioursInited){DoUpdateRotation();return;}_DisablePendingFollow("AttachGraphicProjectile was not called before the first tick.");}
        if(!followsLogicProjectile){base.OnTick(deltaTimeFp);m_checkReachInNextTick=false;_SyncGraphicProjectile(false);return;}if(behavioursInited && (!m_logicProjectile.isValid || m_logicProjectile.obj.isStopped))Stop(); }
    [Rva(0xe34f70)] public override void DoCheckReached() { if(followsLogicProjectile || m_checkReachInNextTick)return;if(isComeBack)base.DoCheckReached();else CheckReached(); }
    [Rva(0xe35250)] public override void OnInit(ILocatable start, ILocatable target) { if(m_followInstanceUid!=projectile.instanceUid){m_followInstanceUid=projectile.instanceUid;m_logicProjectile=(Projectile)null;m_followingGraphicProjectile=(Projectile)null;m_graphicMovement=null;m_followsLogicProjectile=false;m_pendingLogicFollow=_followLogicProjectile && projectile.type==Projectile.Type.ONLY_GRAPHIC;if(m_pendingLogicFollow && GetType()!=typeof(BouncedAdvancedMovement))_DisablePendingFollow("Derived graphic movements are not supported.");}
        _ResetFollowState();if(!isComeBack){if(!m_firstReachFlag)m_originSpeed=speed;else speed=_speedAfterFirstReach;}base.OnInit(start,target);m_delayToBounce=projectile.blackboard.GetFloatOrDefault("delay",_delayToBounce,false); }
    [Rva(0xe358a0)] public override void OnProjectileStop() { if(m_pendingLogicFollow)_DisablePendingFollow("The graphic stopped before AttachGraphicProjectile was called.");_SyncGraphicProjectile(false);m_firstReachFlag=false;base.OnProjectileStop();
        var graphic=_GetFollowingGraphic();m_logicProjectile=(Projectile)null;m_followingGraphicProjectile=(Projectile)null;m_graphicMovement=null;if(graphic!=null)StopProjectile(graphic.projectile);m_followsLogicProjectile=false;_ResetFollowState(); }
    [Rva(0xe35020)] public void DoComeBack() { throw new NoImpl(0xe35020); }
    [Rva(0xe35c50)] public BouncedAdvancedMovement _GetFollowingGraphic() { return m_followingGraphicProjectile.isValid && !m_followingGraphicProjectile.obj.isStopped && m_graphicMovement!=null && m_graphicMovement.m_logicProjectile.isValid && m_graphicMovement.m_logicProjectile.obj==projectile ? m_graphicMovement : null; }
    [Rva(0xe35eb0)] public void _SyncGraphicProjectile(bool reachedTarget) { var graphic=_GetFollowingGraphic();if(graphic!=null){graphic._UpdateLogicPose(projectile,this,reachedTarget);if(reachedTarget)graphic.projectile.ClearMainEffectIfNot();} }
    [Rva(0xe35fc0)] public void _UpdateLogicPose(Projectile logicProjectile, BasicMovement logicMovement, bool reachedTarget) { throw new NoImpl(0xe35fc0); }
    [Rva(0xe35be0)] public void _DisablePendingFollow(string reason) { throw new NoImpl(0xe35be0); }
    [Rva(0xe35dd0)] public void _ResetFollowState() { m_graphicSpawnOffset=Vector3.zero;m_lastLogicPosition=Vector3.zero;m_logicTravelledDistance=0f;m_logicFollowWeight=0f; }
    [Rva(0xe365b0)] public BouncedAdvancedMovement() { throw new NoImpl(0xe365b0); }
}
