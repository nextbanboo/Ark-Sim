using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ParacurveMovement : BasicMovement
{
    public const float MIN_FULL_HEIGHT = 0f;
    public const float DIRECTION_ZERO_TOLERANCE = 0.00999999978f;
    public const float TOO_CLOSE_THRESHOLD = 0.0500000007f;
    public const float LEFT_TIME_MIN_VALUE = 0.00999999978f;
    public float _speed;
    public float _raiseHeight;
    public bool _delayAfterReached;
    public float _delayTime;
    public bool _updateDelayTimeOnlyOnce;
    public float _noRaiseHeightThreshold;
    public bool _comeBack;
    public float _comeBackSpeedScale;
    public bool _inverseParacurve;
    public bool _useRandomHeight;
    public Vector2 _randomHeightRange;
    public bool _randomInverseParacurve;
    public bool m_isComeBack;
    public float m_gravity;
    public float m_velocityN;
    public bool m_reachedTop;
    public float m_delayAfterReached;
    public bool m_alreadyUpdateAfterDelay;
    public bool m_inverseParacurve;
    public float m_speed;

    public bool comeBack
    {
        [Rva(0xe51cf0)] get { return _comeBack; }
    }
    public float speed
    {
        [Rva(0xe51ea0)] get { return m_speed; }
        [Rva(0xe51f60)] set { m_speed = value; }
    }
    public override float realSpeed
    {
        [Rva(0xe51db0)] get { throw new NoImpl(0xe51db0); }
    }
    public override bool movementAdjustable
    {
        [Rva(0xe51d50)] get { return true; }
    }
    public bool useRandomHeight
    {
        [Rva(0xe51f00)] get { return _useRandomHeight; }
    }
    [Rva(0xe50e40)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { m_isComeBack=false;m_speed=_speed;base.Init(start,target,projectile); }
    [Rva(0xe50f70)] public override void OnInit(ILocatable start, ILocatable target) { base.OnInit(start,target);m_reachedTop=false;m_inverseParacurve=_randomInverseParacurve?BattleController.randomImp.Dice(0.5f):_inverseParacurve;direction=(m_targetPos-m_originPos).normalized;float distance=((Vector2)(m_targetPos-m_originPos)).magnitude;float h=_useRandomHeight?BattleController.randomImp.Range(_randomHeightRange.x,_randomHeightRange.y):_raiseHeight;if(!MathUtil.GT(distance,_noRaiseHeightThreshold))h=0f;float end=(start.height+h)-target.height;if(end<0f)end=0f;float t=distance/m_speed;float g=0f;if(t>=TOO_CLOSE_THRESHOLD){float sqrt=MathF.Sqrt(end*h);float n=sqrt+sqrt+(end+h);g=(n+n)/(t*t);}m_gravity=g;m_velocityN=MathF.Sqrt((h+h)*g);if(m_inverseParacurve){m_velocityN-=t*m_gravity;m_gravity=-m_gravity;}m_delayAfterReached=_delayAfterReached?projectile.blackboard.GetFloatOrDefault("projectile_delay_time",_delayTime,true):0f;m_alreadyUpdateAfterDelay=false; }
    [Rva(0xe50ef0)] public override void OnInitPose() { _CalculateNextPosition(0.033f,true);DoUpdateRotation(); }
    [Rva(0xe51470)] public override void OnTick(FP deltaTimeFp) { float dt=(float)deltaTimeFp;if(m_reachedTarget)return;position=_CalculateNextPosition(dt,false);m_velocityN-=dt*m_gravity;base.OnTick((FP)dt);DoCheckReached(); }
    [Rva(0xe50c90)] public virtual void DoCheckReached() { if(!CheckReached())return;if(_delayAfterReached && gameObject.activeSelf && MathUtil.GT(m_delayAfterReached,0f)){projectile.EnsureLifeTime((FP)m_delayAfterReached,true);if(!_updateDelayTimeOnlyOnce || !m_alreadyUpdateAfterDelay){_UpdateAfterReach();if(_updateDelayTimeOnlyOnce)m_alreadyUpdateAfterDelay=true;}return;}Stop(); }
    [Rva(0xe51b90)] public void _UpdateAfterReach() { throw new NoImpl(0xe51b90); }
    [Rva(0xe505f0)] public void Comeback() { throw new NoImpl(0xe505f0); }
    [Rva(0xe50b50)] public override bool DoCheckReachedInternal() { if(!MathUtil.CheckDistance((Vector2)m_targetPos,(Vector2)position,0.1f))return false;DealReached();return true; }
    [Rva(0xe515f0)] public Vector3 _CalculateNextPosition(float deltaTime, bool forceToResetDir) { m_targetPos=GetTraceTargetMapPosition();_=projectile.timeRatio;var next=position;Vector2 delta=(Vector2)m_targetPos-(Vector2)position;if(delta.magnitude<=deltaTime*m_speed){next.x=m_targetPos.x;next.y=m_targetPos.y;}else{delta=delta.normalized;next.x+=delta.x*deltaTime*m_speed;next.y+=delta.y*deltaTime*m_speed;next.z+=0f;}if(!m_reachedTop && (m_inverseParacurve?0f<=m_velocityN:m_velocityN<=0f))m_reachedTop=true;if(m_reachedTop && MathF.Abs(m_targetPos.z-next.z)<=MathF.Abs(deltaTime*m_velocityN))next.z=m_targetPos.z;else next.z-=deltaTime*m_velocityN;var old=direction;direction=next-position;direction=MapUtil.IsAlmostZero(direction,DIRECTION_ZERO_TOLERANCE)?Vector3.zero:(next-position).normalized;if(!forceToResetDir)direction=SmoothLerpDirection(old,direction,(FP)deltaTime,false);if(m_reachedTop){float t=MathUtil.Max(((Vector2)(m_targetPos-next)).magnitude/m_speed,LEFT_TIME_MIN_VALUE);float n=(m_targetPos.z-next.z)+t*m_velocityN;m_gravity=(n+n)/(t*t);}return next; }
    [Rva(0xe51c70)] public ParacurveMovement() { throw new NoImpl(0xe51c70); }
    [Rva(0xe515d0)] public void __UpdateAfterReach_b__40_0() { throw new NoImpl(0xe515d0); }
}
