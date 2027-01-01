using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class BasicMovement : Projectile.Behaviour
{
    public bool _rotateToTarget;
    public bool _forceReachedWhenTimeup;
    public bool _useSourceDirection;
    public bool _useTargetDirection;
    public bool _useStartToTarget;
    public bool _awayFromSourceAsDirection;
    public bool _flyToTargetLocationOnly;
    public bool _useSourceDirectionRandomArcAngleStart;
    public bool _useSourceToTargetRandomArcAngleStart;
    public bool _useSourceDirectionArcAngleWithRatio;
    public bool _useSourceToTargetArcAngleWithRatio;
    public float _sourceDirectionArcAngleRatio;
    public float _sourceToTargetArcAngle;
    public bool _adjustSourceToTargetArcAngleBySourceFace;
    public bool _flyToPredefinedLocation;
    public PredefinedLocation _predefinedLocation;
    public bool _freezeRotationZ;
    public bool _freezeRotationXY;
    public bool _exactMatchCameraForward;
    public bool _resetToTargetPosWhenReached;
    public bool _resetToTracetargetMapPosV3;
    public bool _handleWithIBuildableTarget;
    public bool _forceResetToTargetPosWhenReached;
    public bool _fixProjectileZWhenReached;
    public bool _fixOnProjectileReached;
    public float _onlyReachedInTime;
    public Vector3 m_originPos;
    public Vector3 m_targetPos;
    public bool m_reachedTarget;
    public MountPoint m_targetMountPoint;
    public MountPoint m_startMountPoint;
    public bool m_doHandleWithIBuildableTarget;
    public Vector3 m_cachedTargetMapPos;
    public List<FP> m_movementModifiers;

    public abstract bool movementAdjustable { get; }
    public FP moveScale { get; set; }
    public virtual float realSpeed
    {
        [Rva(0x948db0)] get { return 0.0f; }
    }
    public virtual bool followsLogicProjectile
    {
        [Rva(0x948be0)] get { return false; }
    }
    public Vector3 direction { get; set; }
    public Vector3 position
    {
        [Rva(0x948ca0)] get { return _flyToPredefinedLocation ? projectile.transform.position : projectile.mapPositionV3; }
        [Rva(0x949090)] set { if(_flyToPredefinedLocation) projectile.transform.position=value;else projectile.SetPositionV3(value); }
    }
    public bool useWorldPosition
    {
        [Rva(0x948f30)] get { return _flyToPredefinedLocation; }
    }
    public bool rotateToTarget
    {
        [Rva(0x948e10)] get { return _rotateToTarget; }
    }
    public bool useTargetDirection
    {
        [Rva(0x948ed0)] get { return _useTargetDirection; }
    }
    public bool useSourceDirection
    {
        [Rva(0x948e70)] get { return _useSourceDirection; }
    }
    [Rva(0x946460)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile); moveScale=FP.One;OnInit(start,target);OnInitPose();projectile.RegisterMovement(this); }
    [Rva(0x9466c0)] public virtual void OnInit(ILocatable start, ILocatable target) { m_originPos=start.mapPositionV3;_InitDirectionByStart(start,target);m_reachedTarget=false;if(target!=null){m_targetPos=target.mapPositionV3;if(_flyToTargetLocationOnly){var n=(m_targetPos-m_originPos).normalized;direction=new Vector3(n.x,n.y,0f);}}m_doHandleWithIBuildableTarget=_HandleWithBuildableTargetNotValid(target);if(target is MountPoint mp)m_targetMountPoint=mp;else if(target is Entity entity)m_targetMountPoint=new MountPoint(entity,entity.transform);else m_targetMountPoint=MountPoint.INVALID;m_startMountPoint=start as MountPoint ?? MountPoint.INVALID; }
    [Rva(0x947ff0)] public void _InitDirectionByStart(ILocatable start, ILocatable target) { Vector3 axis=new Vector3(0f,0f,-1f); FP arc;
        if(_useSourceDirection){
            var initial=SharedConsts.FOUR_WAYS[(int)source.direction];direction=new Vector3(initial.x,initial.y,0f);
            if(!_useSourceDirectionRandomArcAngleStart && !_useSourceDirectionArcAngleWithRatio)return;
            arc=projectile.blackboard.GetFpOrDefault("angle",(FP)0,true);
            arc=_useSourceDirectionRandomArcAngleStart ? BattleController.randomImp.Range(-arc,arc) : arc*(FP)2*(FP)_sourceDirectionArcAngleRatio-arc;
            direction=LitePhysicsUtil.Rotate(arc,direction,axis);return;
        }
        if(_awayFromSourceAsDirection){direction=m_originPos-source.mapPositionV3;return;}
        if(_useSourceToTargetRandomArcAngleStart || _useSourceToTargetArcAngleWithRatio){
            if(_useSourceToTargetRandomArcAngleStart){arc=projectile.blackboard.GetFpOrDefault("angle",(FP)0,true);arc=BattleController.randomImp.Range(-arc,arc);}
            else{arc=projectile.blackboard.GetFpOrDefault("angle",(FP)_sourceToTargetArcAngle,false);}
            var dir=(target.mapPositionV3-source.mapPositionV3).normalized;
            if(!_useSourceToTargetRandomArcAngleStart){arc=arc*(FP)2*(FP)_sourceDirectionArcAngleRatio-arc;
            if(_adjustSourceToTargetArcAngleBySourceFace && (((int)source.faceDirection==0 && (int)source.faceLOrR==3)||((int)source.faceDirection==2 && (int)source.faceLOrR==1)))arc=-arc;}
            direction=LitePhysicsUtil.Rotate(arc,dir,axis);return;}
        if(_useTargetDirection){if(target is MountPoint mp && mp.entity!=null)direction=mp.entity.faceVector;else direction=target.faceTo;}
        else if(_useStartToTarget)direction=(target.mapPositionV3-start.mapPositionV3).normalized;else direction=start.faceTo; }
    [Rva(0x947210)] public virtual void Reset() { { m_reachedTarget = false; } }
    [Rva(0x947ea0)] public bool _HandleWithBuildableTargetNotValid(ILocatable target) { m_cachedTargetMapPos=Vector3.zero;if(_handleWithIBuildableTarget && target!=null && ((target is MountPoint mp && mp.entity is IBuildable) || target is IBuildable)){m_cachedTargetMapPos=target.mapPositionV3;return true;}return false; }
    [Rva(0x946290)] public override FP GetTimeScale() { return moveScale; }
    [Rva(0x946f00)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);RotateToCertainDirection(direction); }
    [Rva(0x946e00)] public override void OnProjectileStop() { if(!projectile.isEliminated && _forceReachedWhenTimeup) DealReached(); if(m_movementModifiers!=null && m_movementModifiers.Count!=0)m_movementModifiers.Clear(); }
    [Rva(0x946d60)] public override void OnProjectileReached() { base.OnProjectileReached(); if(!_fixOnProjectileReached || m_reachedTarget)return;m_reachedTarget=true;DoCheckReached(); }
    [Rva(0x946160)] public virtual void DoCheckReached() { }
    [Rva(0x946600)] public virtual void OnInitPose() { OnTick((FP)0); }
    [Rva(0x945cb0)] public virtual void DealReached() { if(m_reachedTarget)return; m_reachedTarget=true; TryClearMainEffectWhenReachedIfNot(); if(_forceResetToTargetPosWhenReached) position=GetTraceTargetMapPosition(); else if(traceTarget!=null){ if(_resetToTracetargetMapPosV3) position=traceTarget.mapPositionV3; else {float z=_fixProjectileZWhenReached?projectile.mapPositionV3.z:transform.localPosition.z; position=new Vector3(traceTarget.mapPosition.x,traceTarget.mapPosition.y,z);} } else if(_resetToTargetPosWhenReached) position=GetTraceTargetMapPosition(); else if(m_doHandleWithIBuildableTarget)position=m_cachedTargetMapPos; Reached(); }
    [Rva(0x945c10)] public bool CheckReached() { return m_reachedTarget || (behavioursInited && DoCheckReachedInternal()); }
    [Rva(0x945ee0)] public virtual bool DoCheckReachedInternal() { bool reached=_onlyReachedInTime>0f ? projectile.currentTime>=(FP)_onlyReachedInTime : MathUtil.CheckDistance(m_targetPos,position,0.1f);if(reached)DealReached();return reached; }
    [Rva(0x946320)] public virtual Vector3 GetTraceTargetMapPosition() { if(_flyToPredefinedLocation)return BattleController.instance.GetPredefinedLocationPosition(_predefinedLocation); return m_targetMountPoint.m_entity.isValid ? m_targetMountPoint.mapPositionV3 : m_targetPos; }
    [Rva(0x947a10)] public virtual void SwitchTraceTarget(ILocatable newTarget) { throw new NoImpl(0x947a10); }
    [Rva(0x9477d0)] public static Vector3 SmoothLerpDirection(Vector3 oldDir, Vector3 newDir, FP deltaTime, bool alwaysLerp) { if (MathUtil.GE(newDir.y*oldDir.y + newDir.x*oldDir.x + newDir.z*oldDir.z,0f) && !alwaysLerp)return newDir;float t=(float)deltaTime;if(t<0f)t=0f;else if(t>1f)t=1f;return new Vector3((newDir.x-oldDir.x)*t+oldDir.x,(newDir.y-oldDir.y)*t+oldDir.y,(newDir.z-oldDir.z)*t+oldDir.z); }
    [Rva(0x9461c0)] public void DoUpdateRotation() { RotateToCertainDirection(direction); }
    [Rva(0x947270)] public void RotateToCertainDirection(Vector3 direction) { if(!_rotateToTarget || MathUtil.IsZero(direction))return; if(_freezeRotationXY) MapUtil.FaceTo2d(projectile.bodyTransform,(Vector2)direction);else if(!_freezeRotationZ && !BattleController.instance.gameMode.isOnline)MapUtil.FaceToWithCameraForward(projectile.bodyTransform,direction,_exactMatchCameraForward);else MapUtil.FaceTo3dUpwardMajor(projectile.bodyTransform,direction,Vector3.forward); }
    [Rva(0x947700)] public void SetMovementDirectionByMovementController(Vector3 inputDirection) { { direction = inputDirection; } }
    [Rva(0x946c80)] public virtual void OnLogicProjectileAttached(Projectile logicProjectile, BasicMovement logicMovement) { }
    [Rva(0x946d00)] public virtual void OnMovementSwitched() { }
    [Rva(0x947040)] public virtual bool RegisterMoveScale(FP moveScale) { throw new NoImpl(0x947040); }
    [Rva(0x947c80)] public virtual void UnregisterMoveScale(FP moveScale) { throw new NoImpl(0x947c80); }
    [Rva(0x947d60)] public FP _CalculateFinalMoveScale() { throw new NoImpl(0x947d60); }
    [Rva(0x947630)] public void SetMoveDirection(Vector3 newDirection) { throw new NoImpl(0x947630); }
    [Rva(0x948af0)] public BasicMovement() { _rotateToTarget = true; _forceReachedWhenTimeup = true; }
}
