using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class AttachToTarget : BasicMovement
{
    public bool _keepUpdate;
    public bool _attachToMountPoint;
    public bool _ignoreMountPointHeight;
    public Entity.MountPointType _mountPointType;
    public bool _checkReached;
    public bool _delayAfterReached;
    public bool _updateDelayTimeOnlyOnce;
    public float _delayTime;
    public float _extraDelayTime;
    public float _delayToStart;
    public bool _immediatelyReach;
    public bool _stopIfTargetDead;
    public bool _stopIfTargetDisappeared;
    public bool _followTarget;
    public bool _rotBySourceToTarget;
    public MountPoint m_mountPoint;
    public FP m_delayTime;
    public float m_delayToStart;
    public bool m_alreadyUpdateAfterDelay;

    public bool delayAfterReached
    {
        [Rva(0xe34700)] get { return _delayAfterReached; }
    }
    public bool attachToMountPoint
    {
        [Rva(0xe346a0)] get { return _attachToMountPoint; }
    }
    public override bool movementAdjustable
    {
        [Rva(0xe34760)] get { return false; }
    }
    [Rva(0xe33b30)] public override void OnTick(FP deltaTimeFp) { float dt=(float)deltaTimeFp;if(MathUtil.GT(m_delayToStart,0f)){if(!m_reachedTarget)m_delayToStart-=dt;return;}base.OnTick((FP)dt);
        if(_keepUpdate){_KeepUpdatePosition();_KeepUpdateRotation();}
        if(_checkReached && CheckReached() && _delayAfterReached && gameObject.activeSelf && MathUtil.GT(m_delayTime,(FP)0)){projectile.EnsureLifeTime(m_delayTime,false);if(!_updateDelayTimeOnlyOnce || !m_alreadyUpdateAfterDelay){AsyncUtil.InvokeAsyncFixedSeconds(this,new System.Action(Stop),(float)m_delayTime);if(_updateDelayTimeOnlyOnce)m_alreadyUpdateAfterDelay=true;}}
        if(_stopIfTargetDead && (traceTarget==null || !traceTarget.alive))Stop();if(projectile.validAndBorned && _stopIfTargetDisappeared && traceTarget!=null && traceTarget.isDisappeared)Stop();
        if(_followTarget && traceTarget!=null && traceTarget.alive && !traceTarget.isDisappeared)position=traceTarget.mapPosition; }
    [Rva(0xe34250)] public void _KeepUpdatePosition() { if(_attachToMountPoint&&m_mountPoint.isValid){var p=m_mountPoint.mapPositionV3;position=_ignoreMountPointHeight?new Vector3(p.x,p.y,0f):p;}else if(traceTarget!=null)position=traceTarget.mapPositionV3; }
    [Rva(0xe343e0)] public void _KeepUpdateRotation() { if(_rotBySourceToTarget)direction=(position-source.mapPositionV3).normalized; }
    [Rva(0xe335f0)] public override void OnInit(ILocatable start, ILocatable target) { m_alreadyUpdateAfterDelay=false;m_delayToStart=_delayToStart;base.OnInit(start,target);
        m_mountPoint=_attachToMountPoint && traceTarget!=null ? traceTarget.GetMountPoint(_mountPointType) : MountPoint.INVALID;
        if(_attachToMountPoint && m_mountPoint.isValid){var p=m_mountPoint.mapPositionV3;if(_ignoreMountPointHeight)p=new Vector3(p.x,m_mountPoint.mapPositionV3.y,0f);position=p;}else if(target!=null)position=target.mapPositionV3;
        _KeepUpdateRotation();m_delayTime=_delayAfterReached?projectile.blackboard.GetFpOrDefault("projectile_delay_time",(FP)_delayTime,false)+(FP)_extraDelayTime:(FP)0;
        if(_stopIfTargetDisappeared && traceTarget!=null)traceTarget.eventPool.On((Entity.Event)0x1e,_OnBeforeAppearOrDisappear); }
    [Rva(0xe34510)] public void _OnBeforeAppearOrDisappear(object arg) { throw new NoImpl(0xe34510); }
    [Rva(0xe33550)] public override bool DoCheckReachedInternal() { if(!_immediatelyReach)return base.DoCheckReachedInternal();DealReached();return true; }
    [Rva(0xe339e0)] public override void OnProjectileStop() { base.OnProjectileStop();if(_stopIfTargetDisappeared && traceTarget!=null)traceTarget.eventPool.Remove((Entity.Event)0x1e,_OnBeforeAppearOrDisappear); }
    [Rva(0xe33470)] public bool CheckStartTick(float deltaTime) { throw new NoImpl(0xe33470); }
    [Rva(0xe34600)] public AttachToTarget() { throw new NoImpl(0xe34600); }
}
