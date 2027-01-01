using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class RotateAroundMovement : BasicMovement
{
    public const int MAX_DEGREES = 360;
    public const float RADIUS_CHANGE_RATE = 0.00999999978f;
    public const string FINAL_RADIUS = "final_radius";
    public const string DEFAULT_RADIUS = "default_radius";
    public float _aroundSpeed;
    public bool _stopIfTargetDead;
    public bool _rotateAndMoving;
    public bool _rotateWithWorldPosition;
    public float _projectileAroundRadius;
    public bool _clockwise;
    public bool _pointYAxisToTraceTarget;
    public Vector3 m_direction;
    public bool m_pointYAxisToTraceTarget;
    public float m_finalRadius;
    public float m_defaultRadius;
    public float m_curRadius;
    public float m_progress;

    public bool rotateAndMoving
    {
        [Rva(0xe55030)] get { return _rotateAndMoving; }
    }
    public bool dynamicChangeProjectileAroundRadius
    {
        [Rva(0xe54f00)] get { return !_rotateAndMoving && m_finalRadius!=0f && m_defaultRadius!=0f; }
    }
    public override bool movementAdjustable
    {
        [Rva(0xe54fd0)] get { return true; }
    }
    public float aroundSpeed { get; set; }
    public float accumulatedDegree { get; set; }
    [Rva(0xe53ff0)] public override void OnProjectileBorn() { base.OnProjectileBorn();if(_rotateAndMoving){var center=_rotateWithWorldPosition?traceTarget.worldPosition:traceTarget.rootTile.worldPosition;m_direction=projectile.transform.position-center;} }
    [Rva(0xe53b40)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);if(projectile==null || projectile.blackboard==null)return;aroundSpeed=projectile.blackboard.GetFloatOrDefault("dynamic_spd",_aroundSpeed,true);m_finalRadius=projectile.blackboard.GetFloatOrDefault("final_radius",0f,true);m_defaultRadius=projectile.blackboard.GetFloatOrDefault("default_radius",0f,true);m_curRadius=m_defaultRadius;
        float y=projectile.transform.position.y-traceTarget.rootTile.worldPosition.y;float x=projectile.transform.position.x-traceTarget.rootTile.worldPosition.x; float angle=UnityEngine._Crt.Atan2f(y,x);
        m_pointYAxisToTraceTarget=_pointYAxisToTraceTarget;
        m_progress=angle; }
    [Rva(0xe53f10)] public override void OnInit(ILocatable start, ILocatable target) { accumulatedDegree=0f; }
    [Rva(0xe53eb0)] public override void OnInitPose() { }
    [Rva(0xe53ae0)] public override void DealReached() { }
    [Rva(0xe54190)] public override void OnTick(FP deltaTime) { if(_stopIfTargetDead && (traceTarget==null || !traceTarget.alive)){Stop();return;}var center=_rotateWithWorldPosition?traceTarget.worldPosition:traceTarget.rootTile.worldPosition;if(_rotateAndMoving){projectile.transform.position=m_direction.normalized*_projectileAroundRadius+center;projectile.transform.RotateAround(center,Vector3.forward,aroundSpeed*(float)deltaTime);m_direction=projectile.transform.position-center;}else if(dynamicChangeProjectileAroundRadius){_CalculateProjectileRadiusAndRotate(deltaTime);}else{projectile.transform.RotateAround(traceTarget.rootTile.worldPosition,Vector3.forward,_clockwise?-aroundSpeed*(float)deltaTime:(float)deltaTime*aroundSpeed);}accumulatedDegree=aroundSpeed*(float)deltaTime+accumulatedDegree;if(m_pointYAxisToTraceTarget){var d=projectile.bodyTransform.position-traceTarget.transform.position;d.z=0f;projectile.bodyTransform.rotation=Quaternion.LookRotation(Vector3.forward,d);} }
    [Rva(0xe54ae0)] public void _CalculateProjectileRadiusAndRotate(FP deltaTime) { m_progress=aroundSpeed*(float)deltaTime+m_progress;if(m_progress>=360f)m_progress-=360f;float r=m_curRadius,end=m_finalRadius;bool more;if((FP)(m_defaultRadius-end)>FP.Zero){r-=RADIUS_CHANGE_RATE;more=r>end;}else{r+=RADIUS_CHANGE_RATE;more=r<end;}m_curRadius=more?r:end;float x=UnityEngine._Crt.Cosf(m_progress)*m_curRadius+traceTarget.rootTile.worldPosition.x,y=UnityEngine._Crt.Sinf(m_progress)*m_curRadius+traceTarget.rootTile.worldPosition.y;projectile.transform.position=new Vector3(x,y,0f); }
    [Rva(0xe54dd0)] public RotateAroundMovement() { _aroundSpeed=1f;_projectileAroundRadius=1f; }
}
