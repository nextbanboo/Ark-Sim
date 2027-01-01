using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class AdvancedMovement : BasicMovement
{
    public MoveType _moveType;
    public FuncTimeBasedParamData _moveTypeData;
    public float _speed;
    public string _speedKey;
    public float _distance;
    public bool _comeBack;
    public float _comeBackSpeedScale;
    public float _delayToStart;
    public float _delayAfterReached;
    public float _delayToReachAfterHit;
    public bool _clearTraceTargetWhenReached;
    public bool _updateDelayTimeOnlyOnce;
    public bool _skipSmoothLerpDirection;
    public bool _addInertia;
    public float _turnSpeed;
    public bool _useDynamicSpeed;
    public float _deltaSpeedPerSec;
    public float _finalSpeed;
    public Vector3 _randomOffset;
    public bool _forceUseTargetMountPoint;
    public bool _rotateToTargetOnDelayToStart;
    public bool _drawFuncTurnAndWaveDebugLine;
    public bool _fixProjectileHasReached;
    public bool m_hasTarget;
    public float m_delayToStart;
    public float m_estimatedTime;
    public FP m_delayAfterReached;
    public bool m_isComeBack;
    public FP m_turnSpeed;
    public EnumIntDictionary<MoveType, MovementCalculator> m_movementCalculatorDict;
    public FuncTimeBasedParamData m_runtimeMoveTypeData;
    public bool m_alreadyUpdateAfterDelay;
    public CoroutineId m_reachAfterDelayId;
    public CoroutineId m_stopCoroutineId;
    public bool m_delayToStartWarned;
    public float m_speed;

    public bool needSpeed
    {
        [Rva(0xe1b280)] get { throw new NoImpl(0xe1b280); }
    }
    public bool ableAddInertia
    {
        [Rva(0xe1aa90)] get { return _moveType == AdvancedMovement.MoveType.TRACE_TARGET_WITH_SPEED; }
    }
    public bool addInertia
    {
        [Rva(0xe1ab60)] get { return _addInertia; }
    }
    public bool ableDynamicSpeed
    {
        [Rva(0xe1aaf0)] get { throw new NoImpl(0xe1aaf0); }
    }
    public bool useDynamicSpeed
    {
        [Rva(0xe1b4b0)] get { return _useDynamicSpeed; }
    }
    public bool needDistance
    {
        [Rva(0xe1b220)] get { return _moveType == AdvancedMovement.MoveType.FIXED_DISTANCE; }
    }
    public bool isTwoPoint
    {
        [Rva(0xe1af00)] get { return _moveType == AdvancedMovement.MoveType.TWO_POINTS; }
    }
    public virtual bool comeBack
    {
        [Rva(0xe1ac80)] get { return _comeBack; }
    }
    public bool clearTraceTargetWhenReached
    {
        [Rva(0xe1ac20)] get { return _clearTraceTargetWhenReached; }
    }
    public bool updateDelayTimeOnlyOnce
    {
        [Rva(0xe1b450)] get { return _updateDelayTimeOnlyOnce; }
    }
    public FP delayAfterReached
    {
        [Rva(0xe1ace0)] get { return m_delayAfterReached; }
    }
    public bool isComeBack
    {
        [Rva(0xe1aea0)] get { return m_isComeBack; }
    }
    public bool alreadyUpdateAfterDelay
    {
        [Rva(0xe1abc0)] get { return m_alreadyUpdateAfterDelay; }
        [Rva(0xe1b510)] set { m_alreadyUpdateAfterDelay = value; }
    }
    public float estimateRatio
    {
        [Rva(0xe1ad40)] get { throw new NoImpl(0xe1ad40); }
    }
    public float speed
    {
        [Rva(0xe1b3f0)] get { return m_speed; }
        [Rva(0xe1b580)] set { m_speed = value; }
    }
    public override float realSpeed
    {
        [Rva(0xe1b300)] get { throw new NoImpl(0xe1b300); }
    }
    public MoveType moveType
    {
        [Rva(0xe1af60)] get { return _moveType; }
    }
    public override bool movementAdjustable
    {
        [Rva(0xe1afc0)] get { return true; }
    }
    public MovementCalculator movementCalculator
    {
        [Rva(0xe1b020)] get { throw new NoImpl(0xe1b020); }
    }
    [Rva(0xe19640)] public void SetDelayToStart(float delay) { m_delayToStart = delay; }
    [Rva(0xe17c20)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { var bb=projectile.blackboard;float s=_speed;if(!string.IsNullOrEmpty(_speedKey) && bb!=null)s=bb.GetFloatOrDefault(_speedKey,s,false);m_delayToStart=_delayToStart;m_speed=s;m_isComeBack=false;m_alreadyUpdateAfterDelay=false;m_reachAfterDelayId.MarkInvalid();_CancelStopCoroutine();m_delayToStartWarned=false;if(MathUtil.GT(_delayToStart,0f))m_delayToStartWarned=true;base.Init(start,target,projectile);if(projectile.transform!=projectile.bodyTransform)AssignBodyTransformLocalPos(MathUtil.IsZero(_randomOffset)?Vector3.zero:RandomUtil.RandomVector3(_randomOffset)); }
    [Rva(0xe1a290)] public static float _ResolveInitialSpeed(Blackboard blackboard, string speedKey, float fallback) { throw new NoImpl(0xe1a290); }
    [Rva(0xe188f0)] public override void OnTick(FP deltaTimeFp) { float dt=(float)deltaTimeFp;
        if(m_reachedTarget || (projectile.hasReached && _fixProjectileHasReached)){if(_rotateToTargetOnDelayToStart)DoUpdateRotation();return;}
        if(MathUtil.GT(m_delayToStart,0f)){m_delayToStart-=dt;if(_rotateToTargetOnDelayToStart)DoUpdateRotation();return;}
        float ratio=projectile.timeRatio;var oldDir=direction;var next=position;
        switch(_moveType){
        case MoveType.TRACE_TARGET_WITH_SPEED:{
            m_targetPos=GetTraceTargetMapPosition();var delta=m_targetPos-position;direction=delta.normalized;
            if(_addInertia)direction=SmoothLerpDirection(oldDir,direction,m_turnSpeed*(FP)dt,true);
            if(useDynamicSpeed)m_speed=_UpdateDynamicSpeed(m_speed,_deltaSpeedPerSec,_finalSpeed,dt);
            if(_onlyReachedInTime>0f && projectile.currentTime<(FP)_onlyReachedInTime)m_speed=delta.magnitude/(float)((FP)_onlyReachedInTime-projectile.currentTime);
            var t=MathUtil.IsZero(m_estimatedTime)?1f:(float)MathUtil.Clamp01(projectile.currentTime/(FP)m_estimatedTime);
            var v=GetSpeed(t,speed);next=delta.magnitude<=v*dt?m_targetPos:position+direction*dt*v;break;}
        case MoveType.TRACE_TARGET_WITHIN_TIME:{
            m_targetPos=GetTraceTargetMapPosition();var delta=m_targetPos-position;direction=delta.normalized;float v=delta.magnitude/(float)projectile.remainingTime;next=position+direction*dt*v;break;}
        case MoveType.TWO_POINTS:case MoveType.FIXED_DISTANCE:{float t=ratio<0f?0f:ratio>1f?1f:ratio;next=m_originPos+(m_targetPos-m_originPos)*t;break;}
        case MoveType.FIXED_DIRECTION:{if(useDynamicSpeed)m_speed=_UpdateDynamicSpeed(m_speed,_deltaSpeedPerSec,_finalSpeed,dt);var p=position;var d=direction;var v=GetSpeed(ratio,speed);next=p+d*dt*v;break;}
        case MoveType.FUNC_ANGLE_AND_TIME:case MoveType.FUNC_INIT_SPEED_AND_ACC:case MoveType.FUNC_CURVE_AND_X_LENGTH:case MoveType.FUNC_TURN_AND_WAVE_TO_TARGET:
            movementCalculator.OnTick((FP)dt);direction=movementCalculator.direction;m_speed=dt>0f?(movementCalculator.curPos-position).magnitude/dt:0f;next=movementCalculator.curPos;break;}
        if(!_TryCommitPosition(next))return;if(!_skipSmoothLerpDirection)direction=SmoothLerpDirection(oldDir,direction,deltaTimeFp,false);
        _DrawFuncTurnAndWaveDebugLine();base.OnTick((FP)dt);DoCheckReached(); }
    [Rva(0xe17990)] public override void DoCheckReached() { if(!CheckReached())return;if(gameObject.activeSelf && MathUtil.GT(m_delayAfterReached,(FP)0)){projectile.EnsureLifeTime(m_delayAfterReached,_clearTraceTargetWhenReached);if(_updateDelayTimeOnlyOnce){if(!m_alreadyUpdateAfterDelay){_UpdateAfterReach();m_alreadyUpdateAfterDelay=true;}}else _ScheduleDeferredStop(m_delayAfterReached);return;} Stop(); }
    [Rva(0xe1a530)] public void _UpdateAfterReach() { var delay=m_delayAfterReached; _CancelStopCoroutine();m_stopCoroutineId=AsyncUtil.InvokeAsyncFixedSeconds(this,new System.Action(__ScheduleDeferredStop_b__84_0),(float)delay); }
    [Rva(0xe1a360)] public void _ScheduleDeferredStop(FP delay) { throw new NoImpl(0xe1a360); }
    [Rva(0xe19840)] public void _CancelStopCoroutine() { if(m_stopCoroutineId.isValid){BattleController.StopBattleCoroutine(this,m_stopCoroutineId);m_stopCoroutineId.MarkInvalid();} }
    [Rva(0xe1a860)] public void _WarnIfDelayToStartUnderSwitchController() { throw new NoImpl(0xe1a860); }
    [Rva(0xe17fa0)] public override void OnHitTarget(Entity target) { base.OnHitTarget(target);if(!MathUtil.Equals(_delayToReachAfterHit,0f) && !m_reachAfterDelayId.isValid)m_reachAfterDelayId=AsyncUtil.InvokeAsyncFixedSeconds(this,new System.Action(DealReached),_delayToReachAfterHit); }
    [Rva(0xe18140)] public override void OnInit(ILocatable start, ILocatable target) { base.OnInit(start,target);
        m_delayAfterReached=projectile.blackboard.GetFpOrDefault("projectile_delay_time",(FP)_delayAfterReached,false);if(m_isComeBack)m_delayAfterReached=(FP)0;
        m_turnSpeed=projectile.blackboard.GetFpOrDefault("projectile_turn_speed",(FP)_turnSpeed,false);m_hasTarget=false;
        switch(_moveType){
        case MoveType.TRACE_TARGET_WITH_SPEED:case MoveType.TRACE_TARGET_WITHIN_TIME:m_hasTarget=true;m_targetPos=GetTraceTargetMapPosition();if(!_useSourceToTargetRandomArcAngleStart && !_useSourceToTargetArcAngleWithRatio)direction=(m_targetPos-m_originPos).normalized;break;
        case MoveType.TWO_POINTS:m_hasTarget=true;m_targetPos=target.mapPositionV3;break;
        case MoveType.FIXED_DISTANCE:m_hasTarget=true;m_targetPos=m_originPos+direction*_distance;break;
        case MoveType.FUNC_ANGLE_AND_TIME:case MoveType.FUNC_INIT_SPEED_AND_ACC:_GetMoveTypeData().blackboard.Assign("move_speed",speed);movementCalculator.Init(this,_GetMoveTypeData(),true);break;
        case MoveType.FUNC_CURVE_AND_X_LENGTH:movementCalculator.Init(this,_GetMoveTypeData(),true);break;
        case MoveType.FUNC_TURN_AND_WAVE_TO_TARGET:m_hasTarget=true;m_targetPos=GetTraceTargetMapPosition();movementCalculator.Init(this,_GetMoveTypeData(),true);break;}
        m_estimatedTime=(float)projectile.lifeTime;if(_moveType==MoveType.TRACE_TARGET_WITH_SPEED)m_estimatedTime=MathUtil.IsZero(m_speed)?(float)Consts.LARGE_TIME:(m_targetPos-m_originPos).magnitude/speed; }
    [Rva(0xe17770)] public override bool DoCheckReachedInternal() { if(m_hasTarget && _moveType==MoveType.FUNC_TURN_AND_WAVE_TO_TARGET && MathUtil.CheckDistance((Vector2)m_targetPos,(Vector2)position,0.1f)){DealReached();return true;}if(m_hasTarget && MathUtil.CheckDistance(m_targetPos,position,0.1f)){DealReached();return true;}return false; }
    [Rva(0xe17b20)] public virtual float GetLerpRatio(float ratio) { throw new NoImpl(0xe17b20); }
    [Rva(0xe17b90)] public virtual float GetSpeed(float ratio, float speed) { return speed; }
    [Rva(0xe1a4a0)] public virtual bool _TryCommitPosition(Vector3 nextPosition) { position=nextPosition;return true; }
    [Rva(0xe17190)] public void Comeback() { throw new NoImpl(0xe17190); }
    [Rva(0xe17080)] public bool CheckStartTick(float deltaTime) { throw new NoImpl(0xe17080); }
    [Rva(0xe196c0)] public void SetUnReached() { { _CancelStopCoroutine(); m_alreadyUpdateAfterDelay = false; base.Reset(); projectile.SetUnReached(); } }
    [Rva(0xe195d0)] public void ResetMoveSpeed() { throw new NoImpl(0xe195d0); }
    [Rva(0xe187f0)] public override void OnMovementSwitched() { throw new NoImpl(0xe187f0); }
    [Rva(0xe1a1d0)] public FuncTimeBasedParamData _GetMoveTypeData() { throw new NoImpl(0xe1a1d0); }
    [Rva(0xe1a6c0)] public float _UpdateDynamicSpeed(float lastSpeed, float deltaSpeedPerSec, float finalSpeed, float deltaTime) { throw new NoImpl(0xe1a6c0); }
    [Rva(0xe19cc0)] public void _DrawFuncTurnAndWaveDebugLine() {
        if (!_drawFuncTurnAndWaveDebugLine || _moveType != MoveType.FUNC_TURN_AND_WAVE_TO_TARGET)
            return;
        Vector3 current = transform.position;
        current.z = -1f;
        Vector3 target = Map.instance.MapToWorldPositionV3(m_targetPos);
        target.z = -1f;
        var direction3D = new Vector3(direction.x, direction.y, 0f);
        Vector3 heading = Map.instance.MapToWorldPositionV3(direction3D + position);
        heading.z = -1f;
        Debug.DrawLine(current, target, new Color(0f, 1f, 1f, 1f));
        Debug.DrawLine(current, heading, new Color(1f, 0.9215686321258545f, 0.01568627543747425f, 1f));
        _DrawDebugCross(target, 0.1f, new Color(1f, 0f, 1f, 1f));
    }
    [Rva(0xe1a110)] public Vector3 _GetFlatDebugWorldPosition(Vector3 pos) { throw new NoImpl(0xe1a110); }
    [Rva(0xe19940)] public void _DrawDebugCross(Vector3 center, float size, Color color) { throw new NoImpl(0xe19940); }
    [Rva(0xe1a910)] public AdvancedMovement()
    {
        _comeBackSpeedScale = 0.25f;
        _clearTraceTargetWhenReached = true;
        _randomOffset = Vector3.zero;
        m_movementCalculatorDict = new EnumIntDictionary<MoveType, MovementCalculator>();
        m_reachAfterDelayId = CoroutineId.NULL;
        m_stopCoroutineId = CoroutineId.NULL;
    }
    [Rva(0xe197c0)] public void __ScheduleDeferredStop_b__84_0() { m_stopCoroutineId.MarkInvalid();if(_comeBack && !m_isComeBack)Comeback();else Stop(); }

    public enum MoveType
    {
        NONE = 0,
        TRACE_TARGET_WITH_SPEED = 1,
        TRACE_TARGET_WITHIN_TIME = 2,
        TWO_POINTS = 3,
        FIXED_DIRECTION = 4,
        FIXED_DISTANCE = 5,
        FUNC_ANGLE_AND_TIME = 6,
        FUNC_INIT_SPEED_AND_ACC = 7,
        FUNC_CURVE_AND_X_LENGTH = 8,
        FUNC_TURN_AND_WAVE_TO_TARGET = 9,
    }

    public abstract partial class MovementCalculator
    {
        public FuncTimeBasedParamData option;

        public AdvancedMovement ownerMovement { get; set; }
        public Vector3 targetPosition
        {
            [Rva(0xe40730)] get { throw new NoImpl(0xe40730); }
        }
        public abstract Vector3 direction { get; }
        public abstract Vector3 curPos { get; }
        [Rva(0xe40430)] public void Init(AdvancedMovement movement, FuncTimeBasedParamData param, bool isInit) { throw new NoImpl(0xe40430); }
        [Rva(0xe405d0)] public void OnTick(FP deltaTime) { throw new NoImpl(0xe405d0); }
        public abstract void InitInline(Vector3 pos, Vector3 dir);
        public abstract void OnTickInline(FP deltaTime);
        [Rva(0xe40670)] public MovementCalculator() { }
    }
}
