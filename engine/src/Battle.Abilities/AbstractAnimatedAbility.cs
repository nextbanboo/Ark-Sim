using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class AbstractAnimatedAbility : EasyToStartAbility
{
    public const float MIN_ANIM_SCALE = 0.100000001f;
    public SelectTargetSource _selectTargetSource;
    public SelectTargetTiming _selectTargetTiming;
    public TimeMode _timeMode;
    public bool _alwaysIncludeTarget;
    public bool _allowNoTarget;
    public string _animKey;
    public string _endAnimKey;
    public string _downAnimKey;
    public string _downEndAnimKey;
    public string _upAnimKey;
    public string _upEndAnimKey;
    public float _cooldown;
    public string _cooldownKey;
    public float _preDelay;
    public float _escapeTime;
    public bool _faceToTarget;
    public bool _faceToDefault;
    public bool _faceToFront;
    public bool _faceToFirstCastTarget;
    public bool _checkFaceToFirstCastTargetDownAttack;
    public bool _forceFaceToDirection;
    public BuffData[] _activeBuffs;
    public float _maxAnimScale;
    public bool _onlyPlayEndAnimWhenIsLastAbility;
    public bool _ignorePalsyInterrupt;
    public bool _affectedBySlowDown;
    public FP m_preDelay;
    public FP m_attackTime;
    public float m_animScale;
    public float m_spineAnimSpeed;
    public Torappu.Battle.Action.Nodes.ApplyDamage m_damageNode;
    public Torappu.Battle.Action.Nodes.ApplyElementDamage m_epDamageNode;

    public override bool affectedBySlowDown
    {
        [Rva(0xfc1550)] get { return _affectedBySlowDown; }
    }
    public bool needSpecifiedCooldown
    {
        [Rva(0xfc1c80)] get { return _timeMode == AbstractAnimatedAbility.TimeMode.SPECIFIED; }
    }
    public bool loadFromBlackboard
    {
        [Rva(0xfc1c20)] get { return _timeMode == AbstractAnimatedAbility.TimeMode.LOAD_FROM_BLACKBOARD; }
    }
    public TimeMode timeMode
    {
        [Rva(0xfc1e60)] get { return _timeMode; }
    }
    public float animScale
    {
        [Rva(0xfc1680)] get { return m_animScale; }
    }
    public float spineAnimSpeed
    {
        [Rva(0xfc1e00)] get { return m_spineAnimSpeed; }
    }
    public virtual Modifier.SourceAttackType attackType
    {
        [Rva(0xfc16e0)] get { return Modifier.SourceAttackType.NORMAL; }
    }
    public virtual bool useDynamicAttackType
    {
        [Rva(0xfc1ec0)] get { return false; }
    }
    public override bool canSelectCamouflageTarget
    {
        [Rva(0xfc1740)] get { return useDynamicAttackType || attackType == Modifier.SourceAttackType.SPLASH; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfc1d40)] get { return _selectTargetSource; }
    }
    public override SelectTargetTiming selectTargetTiming
    {
        [Rva(0xfc1da0)] get { return _selectTargetTiming; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfc1620)] get { return _alwaysIncludeTarget; }
    }
    public bool forceFaceToDirection
    {
        [Rva(0xfc1b60)] get { return _forceFaceToDirection; }
    }
    public override bool allowNoTarget
    {
        [Rva(0xfc15b0)] get { return base.allowNoTarget || _allowNoTarget; }
    }
    public override FP preDelay
    {
        [Rva(0xfc1ce0)] get { return m_preDelay; }
    }
    public override FP escapeTime
    {
        [Rva(0xfc1ad0)] get { return (FP)_escapeTime; }
    }
    public override Category category
    {
        [Rva(0xfc17f0)] get { return Category.ACTIVE; }
    }
    public override FP cooldown
    {
        [Rva(0xfc1850)] get { switch (_timeMode) {
            case TimeMode.FROM_ATTACK_SPEED: return owner != null ? owner.attackTime : (FP)0;
            case TimeMode.FROM_ANIMATION: if (affectedBySlowDown && owner != null && owner.slowDown != FP.One) return (FP)(_cooldown / (float)owner.animSlowDown); break;
            case TimeMode.SPECIFIED: case TimeMode.LOAD_FROM_BLACKBOARD: break;
            default: return (FP)0;
        } return (FP)_cooldown; }
    }
    public override bool ignorePalsyInterrupt
    {
        [Rva(0xfc1bc0)] get { return _ignorePalsyInterrupt; }
    }
    [Rva(0xfc0870)] public override void OnAttackTimeChanged(FP newValue) { if (_timeMode == TimeMode.FROM_ATTACK_SPEED) { DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.FORCE_UPDATE); m_cooldownTimer.ResetButKeepProgress(cooldown); }
        for (int i=0; i<m_behaviours.Length; ++i) m_behaviours[i].OnAttackTimeChanged(newValue); }
    [Rva(0xfc0eb0)] public override void OnSlowDownChanged() { if (affectedBySlowDown) { DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.FORCE_UPDATE); if (_timeMode == TimeMode.FROM_ANIMATION) m_cooldownTimer.ResetButKeepProgress(cooldown); } }
    [Rva(0xfbf930)] public void ApplyAttackTime(FP newAttackTime) { throw new NoImpl(0xfbf930); }
    [Rva(0xfc0280)] public override IList<BuffData> GetActiveBuffs() { return _activeBuffs; }
    [Rva(0xfc0440)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfc0130)] public override void DoAttach(Entity owner) { if (_timeMode == TimeMode.FROM_ANIMATION) owner.GetAnimationTime(_animKey, out _cooldown);
        if (_timeMode == TimeMode.LOAD_FROM_BLACKBOARD) _cooldown = blackboard.GetFloat(_cooldownKey);
        base.DoAttach(owner); var timer=m_cooldownTimer; var period=cooldown; var remain=TSMath.Max((FP)0,period-(timer.m_periodTime-timer.m_remainingTime)); timer.m_periodTime=period; timer.m_remainingTime=remain; }
    [Rva(0xfc0d80)] public override void OnCastStart() { base.OnCastStart(); DealWithFaceDirection(); var own = owner; string anim = GetAnimKey(); if (!string.IsNullOrEmpty(anim)) own.PlayAnimation(anim,true,(1f/m_animScale)*m_spineAnimSpeed,false); }
    [Rva(0xfbfe60)] public virtual void DealWithFaceDirection() { var own=owner; if(_faceToTarget){var t=m_inputTarget.Value.Lock(); own.FaceToTarget(t!=null?t.mapPosition:m_inputTarget.Key,_forceFaceToDirection,false);return;} if(_faceToDefault){own.FaceToDirection(_forceFaceToDirection,false);return;}if(_faceToFront){own.FaceToFront(_forceFaceToDirection,false);return;}if(!_faceToFirstCastTarget || (m_castTargets?.Count??0)<1) return;var first=m_castTargets[0];if(first.isValid && first.Lock().alive) own.FaceToTarget(first.Lock().mapPosition,_forceFaceToDirection,false); }
    [Rva(0xfc09f0)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason); if (owner == null) return;
        if (_onlyPlayEndAnimWhenIsLastAbility && owner is Enemy enemy && enemy.lastAttackOrCombatAbility != this) return;
        if (string.IsNullOrEmpty(_endAnimKey) || !owner.canUseAbility) return;
        if (_timeMode == TimeMode.FROM_ATTACK_SPEED && !MathUtil.LT(m_cooldownTimer.progress,(FP)1) && !MathUtil.LT(m_attackTime,cooldown) && !MathUtil.GT(_escapeTime,0f)) return;
        string key=!string.IsNullOrEmpty(_downEndAnimKey) && CheckDownAttack() ? _downEndAnimKey : (!string.IsNullOrEmpty(_upEndAnimKey) && CheckUpAttack() ? _upEndAnimKey : _endAnimKey);
        owner.PlayAnimation(key,true,1f,false); }
    [Rva(0xfbfc50)] public virtual Torappu.Battle.Action.Nodes.ApplyDamage CreateDamageNode(DamageType damageType, FP atkScale) { return m_damageNode = NewDamageNode(damageType, atkScale); }
    [Rva(0xfc0620)] public virtual Torappu.Battle.Action.Nodes.ApplyDamage NewDamageNode(DamageType damageType, FP atkScale) { return new Torappu.Battle.Action.Nodes.ApplyDamage(damageType, applyWay, atkScale, attackType, useDynamicAttackType, string.Empty); }
    [Rva(0xfbfd20)] public virtual Torappu.Battle.Action.Nodes.ApplyElementDamage CreateElementDamageNode(ElementType elementType, FP epDamageRatio) { return m_epDamageNode = new Torappu.Battle.Action.Nodes.ApplyElementDamage(elementType,epDamageRatio); }
    [Rva(0xfc07b0)] public Torappu.Battle.Action.Nodes.ApplyElementDamage NewElementDamageNode(ElementType elementType, FP epDamageRatio) { throw new NoImpl(0xfc07b0); }
    [Rva(0xfc04a0)] public static bool HasThreePartAnim(Ability ability) { throw new NoImpl(0xfc04a0); }
    [Rva(0xfbfa00)] public static bool AutoDetermineAffectedBySlowDown(TimeMode timeMode, bool hasThreePartAnim) { throw new NoImpl(0xfbfa00); }
    [Rva(0xfc03e0)] public override FP GetDuration() { return m_attackTime; }
    [Rva(0xfc1020)] public override bool UpdatePlaybackSpeed(UpdatePlaybackSpeedTiming timing, out float animSpeed) { if (timing == UpdatePlaybackSpeedTiming.ON_CAST_START || timing == UpdatePlaybackSpeedTiming.RECOVER_FROM_INTERRUPT) { animSpeed=1f; return false; }
        m_attackTime = cooldown; m_animScale = 1f; m_spineAnimSpeed = 1f;
        if (owner.GetAnimationTime(_animKey, out float duration, out float speed)) {
            bool slowed = affectedBySlowDown && owner.slowDown != FP.One;
            if (slowed && _timeMode == TimeMode.FROM_ANIMATION) { speed = (float)owner.animSlowDown * speed; duration /= (float)owner.animSlowDown; }
            m_spineAnimSpeed = speed; float ratio = (float)m_attackTime / duration;
            m_animScale = ratio > 0.1f ? ratio : 0.1f;
            if (_maxAnimScale >= 0f) { float limit = _maxAnimScale; if (slowed) { float adj = limit / (float)owner.animSlowDown; limit = 2.5f < adj ? 2.5f : adj; } m_animScale = m_animScale < limit ? m_animScale : limit; }
            m_attackTime = (FP)(m_animScale * duration);
        }
        m_preDelay = waitForAttackEvent ? m_attackTime : TSMath.Min(m_attackTime,(FP)(m_animScale*_preDelay));
        animSpeed = (1f/m_animScale)*speed; return true; }
    [Rva(0xfc02e0)] public virtual string GetAnimKey() { if (!string.IsNullOrEmpty(_downAnimKey) && CheckDownAttack()) return _downAnimKey; if (!string.IsNullOrEmpty(_upAnimKey) && CheckUpAttack()) return _upAnimKey; return _animKey; }
    [Rva(0xfbfa90)] public virtual bool CheckDownAttack() { if ((_faceToTarget ? owner.faceDirection : owner.direction) == SharedConsts.Direction.DOWN) return true; return _faceToFirstCastTarget && _checkFaceToFirstCastTargetDownAttack && owner.faceDirection == SharedConsts.Direction.DOWN; }
    [Rva(0xfbfb90)] public virtual bool CheckUpAttack() { if (_faceToTarget) return owner.faceDirection == 0; return owner.direction == 0; }
    [Rva(0xfc1470)] public AbstractAnimatedAbility() { throw new NoImpl(0xfc1470); }

    public enum TimeMode
    {
        FROM_ATTACK_SPEED = 0,
        FROM_ANIMATION = 1,
        SPECIFIED = 2,
        LOAD_FROM_BLACKBOARD = 3,
    }
}
