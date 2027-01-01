using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SimpleProjectile : Projectile
{
    public LifeType _lifeTimeType;
    public float _lifeTime;
    public bool _getLifeTimeFromBB;
    public LifeType _hitNumType;
    public int _maxHitNum;
    public bool _getMaxHitNumFromBB;
    public string _maxHitNumBBKey;
    public bool _stopAfterMaxHit;
    public bool _stopAfterFirstHit;
    public bool _stopWhenSourceInvalid;
    public bool _alwaysHitTraceTargetInTheEnd;
    public bool _alwaysHitTraceTargetWhenReached;
    public bool _alwaysReachInTheEnd;
    public bool _limitedMaxHitNumToSourceBlockedCnt;
    public bool _allowZeroBlockCntLimit;

    public bool needLifeTime
    {
        [Rva(0x979230)] get { return _lifeTimeType == LifeType.LIMITED; }
    }
    public bool limitedHitNum
    {
        [Rva(0x9791d0)] get { return _hitNumType != LifeType.INFINITY; }
    }
    public override bool stopAfterMaxHit
    {
        [Rva(0x9792f0)] get { return _stopAfterMaxHit; }
    }
    public override bool stopAfterFirstHit
    {
        [Rva(0x979290)] get { return _stopAfterFirstHit; }
    }
    public override bool stopWhenSourceInvalid
    {
        [Rva(0x979350)] get { return _stopWhenSourceInvalid; }
    }
    public override bool alwaysHitTraceTargetInTheEnd
    {
        [Rva(0x9790b0)] get { return _alwaysHitTraceTargetInTheEnd; }
    }
    public override bool alwaysHitTraceTargetWhenReached
    {
        [Rva(0x979110)] get { return _alwaysHitTraceTargetWhenReached; }
    }
    public override bool alwaysReachInTheEnd
    {
        [Rva(0x979170)] get { return _alwaysReachInTheEnd; }
    }
    [Rva(0x978d40)] public override float GetLifeTime() { if(_getLifeTimeFromBB && blackboard!=null)return blackboard.GetFloatOrDefault("projectile_life_time",0f,false);return Misc.GetLifeValue(_lifeTime,_lifeTimeType,(float)Consts.LARGE_TIME); }
    [Rva(0x978ea0)] public override int GetMaxHitNum() { if(_getMaxHitNumFromBB)return blackboard.GetIntOrDefault(string.IsNullOrEmpty(_maxHitNumBBKey)?"max_target":_maxHitNumBBKey,_maxHitNum,false);int n=Misc.GetLifeValue(_maxHitNum,_hitNumType,128);return _limitedMaxHitNumToSourceBlockedCnt?BattleUtil.LimitMaxNumToBlockCnt(n,source.blockCnt,_allowZeroBlockCntLimit):n; }
    [Rva(0x979020)] public SimpleProjectile() {
        _lifeTimeType = LifeType.LIMITED;
        _hitNumType = LifeType.LIMITED;
        _maxHitNum = 1;
        _stopAfterMaxHit = true;
        _alwaysHitTraceTargetInTheEnd = true;
    }
}
