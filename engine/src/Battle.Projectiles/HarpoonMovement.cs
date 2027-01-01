using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class HarpoonMovement : BasicMovement
{
    public float _speed;
    public float _acceleration;
    public bool _stayWhenReached;
    public bool _keepUpdateDirection;
    public bool _keepUpdateTargetpos;
    public bool _independentUpdateAfterReached;
    public bool _extendToLenth;
    public float _extendLenth;
    public float m_speed;

    public override bool movementAdjustable
    {
        [Rva(0xe3f700)] get { return false; }
    }
    [Rva(0xe3edc0)] public override void OnInit(ILocatable start, ILocatable target) { base.OnInit(start,target);_=source;m_speed=_speed;m_targetPos=GetTraceTargetMapPosition();direction=(m_targetPos-m_originPos).normalized; }
    [Rva(0xe3ef20)] public override void OnTick(FP deltaTimeFp) { base.OnTick(deltaTimeFp);float dt=(float)deltaTimeFp;m_speed=dt*_acceleration+m_speed;if(_keepUpdateDirection){if(_keepUpdateTargetpos)m_targetPos=GetTraceTargetMapPosition();direction=(m_targetPos-m_startMountPoint.mapPositionV3).normalized;}if(m_reachedTarget){if((bool)traceTarget)position=GetTraceTargetMapPosition();return;}_=projectile.timeRatio;m_targetPos=GetTraceTargetMapPosition();var delta=m_targetPos-position;direction=delta.normalized;if(_onlyReachedInTime>0f && projectile.currentTime<(FP)_onlyReachedInTime)m_speed=delta.magnitude/(float)((FP)_onlyReachedInTime-projectile.currentTime);position=MathUtil.Square(m_speed*dt)<delta.x*delta.x+delta.y*delta.y+delta.z*delta.z || _extendToLenth?position+direction*dt*m_speed:m_targetPos;if(CheckReached() && !_stayWhenReached && gameObject.activeSelf && currentHitNum==0)Stop(); }
    [Rva(0xe3e9e0)] public override bool DoCheckReachedInternal() { if(!_extendToLenth)return base.DoCheckReachedInternal();if(MathUtil.CheckDistance(m_originPos,position,_extendLenth))return false;position=m_originPos+direction*_extendLenth;DealReached();return true; }
    [Rva(0xe3ebc0)] public override Vector3 GetTraceTargetMapPosition() { if(_extendToLenth && source!=null)return m_originPos+(base.GetTraceTargetMapPosition()-source.mapPositionV3).normalized*_extendLenth;return base.GetTraceTargetMapPosition(); }
    [Rva(0xe3f550)] public void Update() { if(_independentUpdateAfterReached && m_reachedTarget)position=GetTraceTargetMapPosition(); }
    [Rva(0xe3f610)] public void _UpdateSpeed(float deltaTime) { throw new NoImpl(0xe3f610); }
    [Rva(0xe3f690)] public HarpoonMovement() { throw new NoImpl(0xe3f690); }
}
