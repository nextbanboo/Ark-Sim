using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class SelectorHitBehaviour : Projectile.Behaviour, IEffectSource
{
    public TargetSelector _selector;
    public bool _resetRangeSelectorByBB;
    public bool _ignoreRangeScale;
    public float _interval;
    public bool _waitFirstPeriod;
    public float _firstPeriod;
    public bool _onlyCheckHitWhenReachTarget;
    public bool _onlyCheckHitWhenStop;
    public bool _exceptTraceTarget;
    public bool _hitPasserby;
    public bool _ignoreSmallEps;
    public float _effectsWhenSelectPredict;
    public bool _selectEffectOnGround;
    public string[] _effectsWhenSelect;
    public bool _playAudioWhenSelect;
    public string _intervalBbKey;
    public string _limitedHitTimesBbKey;
    public int _limitedHitTimes;
    public bool _stopWhenLimitedHitTimesUsedUp;
    public bool _exceptSource;
    public PeriodicTimer m_periodicTimer;
    public float m_effectsWhenSelectPredict;
    public bool m_effectsWhenSelectPredictPlayed;
    public List<string> m_effectsWhenSelect;
    public float m_targetGroundPosZ;
    public int m_limitedHitTimes;
    public int m_currentHitTimes;
    public ILocatable m_target;

    public TargetSelector selector
    {
        [Rva(0xe20450)] get { return _selector; }
    }
    public bool playAudioWhenSelect
    {
        [Rva(0xe20390)] get { return _playAudioWhenSelect; }
    }
    public bool selectEffectOnGround
    {
        [Rva(0xe203f0)] get { return _selectEffectOnGround; }
    }
    public virtual bool checkHitWhenTick
    {
        [Rva(0xe201e0)] get { return !_onlyCheckHitWhenStop && !_onlyCheckHitWhenReachTarget; }
    }
    public bool onlyCheckHitWhenStop
    {
        [Rva(0xe20330)] get { return _onlyCheckHitWhenStop; }
    }
    public bool limitedTimeUsedUp
    {
        [Rva(0xe202b0)] get { return m_limitedHitTimes>0 && m_limitedHitTimes<=m_currentHitTimes; }
    }
    public int currentHitTimes
    {
        [Rva(0xe20250)] get { return m_currentHitTimes; }
        [Rva(0xe204b0)] set { m_currentHitTimes = value; }
    }
    [Rva(0xe1f0a0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { throw new NoImpl(0xe1f0a0); }
    [Rva(0xe1f950)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_selector!=null && checkHitWhenTick && (_hitPasserby || hasReached) && m_periodicTimer.isValid){
        if(m_effectsWhenSelectPredict>0f && !m_effectsWhenSelectPredictPlayed && MathUtil.LE(m_periodicTimer.m_remainingTime-deltaTime,(FP)m_effectsWhenSelectPredict)){_PlayEffectsWhenSelect();m_effectsWhenSelectPredictPlayed=true;}
        if(m_periodicTimer.Update(deltaTime,_ignoreSmallEps)){DoOnTimerUpdated();if(limitedTimeUsedUp){m_periodicTimer.MarkInvalid();if(_stopWhenLimitedHitTimesUsedUp)Stop();}else m_periodicTimer.Next();}}
        if(_selectEffectOnGround && !hasReached && m_target is MountPoint mp && mp.isValid)projectile.UpdateTargetGroundPosZ(m_target,ref m_targetGroundPosZ); }
    [Rva(0xe1ecc0)] public virtual void DoOnTimerUpdated() { if(limitedTimeUsedUp)return;DoSelectTargetToHit(projectile.mapPosition);++m_currentHitTimes; }
    [Rva(0xe1f7c0)] public override void OnProjectileReached() { base.OnProjectileReached();if(_onlyCheckHitWhenReachTarget)DoSelectTargetToHit(projectile.mapPosition); }
    [Rva(0xe1f890)] public override void OnProjectileStop() { base.OnProjectileStop();if(!projectile.isEliminated && _onlyCheckHitWhenStop)DoSelectTargetToHit(projectile.mapPosition); }
    [Rva(0xe1eb80)] public virtual bool DealHitTarget(Entity target, bool force) { if((_exceptSource && target==source) || (_exceptTraceTarget && target==traceTarget))return false;return projectile.DealHitTarget(target,force); }
    [Rva(0xe1f000)] public virtual void GatherEffects(List<string> effects) { throw new NoImpl(0xe1f000); }
    [Rva(0xe1ed90)] public virtual void DoSelectTargetToHit(Vector2 inputPos) { if(m_effectsWhenSelectPredict<=0f){if(m_effectsWhenSelect!=null && m_effectsWhenSelect.Count>0)_PlayEffectsWhenSelect();}else m_effectsWhenSelectPredictPlayed=false;
        if(_playAudioWhenSelect)projectile.PlayBehaviourAudio(projectile.worldPosition);using var targets=_FindTargets_DISPOSE(inputPos);for(int i=0;i<targets.Count;i++)DealHitTarget(targets[i],false); }
    [Rva(0xe1fdc0)] public void _PlayEffectsWhenSelect() { throw new NoImpl(0xe1fdc0); }
    [Rva(0xe1fc30)] public virtual ReusableList<Entity> _FindTargets_DISPOSE(Vector2 inputPos) { var res=_selector.FindTargets_DISPOSE(inputPos);if(source!=null && res!=null && res.Count>0)source.OnProjectileSelectTargets(projectile,res.Count);return res; }
    [Rva(0xe20080)] public SelectorHitBehaviour() { throw new NoImpl(0xe20080); }
}
