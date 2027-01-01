using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastSkillWithLimitTimes : CastSkill
{
    public Torappu.Battle.Abilities.AbilityEventCounter _progressSource;
    public bool _fetchFromMainAttack;
    public bool _fromMainRawAttack;
    public int _modeIndex;
    public int[] _extraModeIndex;
    public bool _useExtraModeProgress;
    public bool _finishSkillWithProgress;
    public bool _canDiscardRemainingCount;
    public bool _hideProgressOnAffect;
    public bool _isOverloadSkill;
    public bool _checkBulletProgressValid;
    public Torappu.Battle.Abilities.AbilityEventCounter m_progressSource;
    public Dictionary<int, Torappu.Battle.Abilities.AbilityEventCounter> m_extraProgressSources;
    public Dictionary<uint, int> m_eventCounterMaxCountModifier;
    public Dictionary<uint, float> m_eventCounterMaxCountPerCentModifier;
    public int m_discardCnt;
    public int m_maxDiscardCnt;

    public override bool isOverloadSkill
    {
        [Rva(0x9e2ff0)] get { return _isOverloadSkill; }
    }
    public bool fetchFromMainAttack
    {
        [Rva(0x9e2f00)] get { return _fetchFromMainAttack; }
    }
    public Torappu.Battle.Abilities.AbilityEventCounter currentProgressSource
    {
        [Rva(0x9e2da0)] get { if(m_progressSource==null)return null;if(_useExtraModeProgress && m_extraProgressSources.ContainsKey(owner.currentModeIndex))return m_extraProgressSources[owner.currentModeIndex];return m_progressSource; }
    }
    public override FP remainingProgress
    {
        [Rva(0x9e3640)] get { if(m_progressSource==null)return base.remainingProgress;if(_useExtraModeProgress)return MathUtil.Clamp01((FP)remainingCount*FP.One/(FP)maxCount);var c=m_progressSource;return MathUtil.Clamp01((FP)(c.maxCount-c.m_eventCount)*FP.One/(FP)Math.Max(1,c.m_maxAdditionCount+c.m_maxCount)); }
    }
    public int progressCount
    {
        [Rva(0x9e3300)] get { if(m_progressSource==null)return 0;int n=m_progressSource.progressCount;if(_useExtraModeProgress)foreach(var kv in m_extraProgressSources)n+=kv.Value.progressCount;return MathUtil.Min(maxCount,n); }
    }
    public int remainingCount
    {
        [Rva(0x9e3550)] get { if(m_progressSource==null)return 0;if(_useExtraModeProgress)return maxCount-progressCount;return m_progressSource.remainingCount; }
    }
    public int maxCount
    {
        [Rva(0x9e3050)] get { return m_progressSource==null?0:m_progressSource.maxCount; }
    }
    public int originalMaxCount
    {
        [Rva(0x9e3110)] get { throw new NoImpl(0x9e3110); }
    }
    public override bool hideProgressFlag
    {
        [Rva(0x9e2f60)] get { throw new NoImpl(0x9e2f60); }
    }
    public virtual bool canUseDiscardAbility
    {
        [Rva(0x9e2d40)] get { return false; }
    }
    public override bool showSpAsBulletMode
    {
        [Rva(0x9e3810)] get { throw new NoImpl(0x9e3810); }
    }
    public virtual bool bulletProgressValid
    {
        [Rva(0x9e2c70)] get { throw new NoImpl(0x9e2c70); }
    }
    public bool ownerIsInBulletMode
    {
        [Rva(0x9e31d0)] get { throw new NoImpl(0x9e31d0); }
    }
    [Rva(0x9e1120)] public override void OnInit() { base.OnInit();m_progressSource=null;m_extraProgressSources.Clear();m_eventCounterMaxCountModifier.Clear();m_eventCounterMaxCountPerCentModifier.Clear();_FetchCounterSource(); }
    [Rva(0x9e0780)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,externalBlackboard,modifier);m_maxDiscardCnt=blackboard.GetIntOrDefault("ammo_discard_limit_count",-1,true); }
    [Rva(0x9e2270)] public FP _GetProgress() { throw new NoImpl(0x9e2270); }
    [Rva(0x9e1ad0)] public void _FetchCounterSource() { if(m_progressSource!=null)return;m_progressSource=_progressSource;if(_fetchFromMainAttack && owner!=null && (owner.currentModeIndex==_modeIndex || (_extraModeIndex!=null && Array.IndexOf(_extraModeIndex,owner.currentModeIndex)>=0))){var a=(_fromMainRawAttack?owner.rawAttackWithoutReplacement:owner.attack) as AbilityStandard;if(a!=null)m_progressSource=a.GetComponentInChildren<Torappu.Battle.Abilities.AbilityEventCounter>();if(_useExtraModeProgress)_FetchExtraCounter();}_UpdateMaxAdditionCount(); }
    [Rva(0x9e26d0)] public void _UpdateMaxAdditionCount() { if(m_progressSource==null)return;int addition=0;foreach(var pair in m_eventCounterMaxCountModifier)addition+=pair.Value;float percent=0f;foreach(var pair in m_eventCounterMaxCountPerCentModifier)percent+=pair.Value;int original=m_progressSource!=null?m_progressSource.originalMaxCount:0;m_progressSource.SetMaxAdditionCount(MathUtil.RoundToInt((FP)(original*percent))+addition); }
    [Rva(0x9e1d80)] public void _FetchExtraCounter() { throw new NoImpl(0x9e1d80); }
    [Rva(0x9e23a0)] public bool _ResetExtraModeCount() { m_progressSource.DiscardRemainingCount(true,false);foreach(var kv in m_extraProgressSources)kv.Value.DiscardRemainingCount(true,false);if(!_ExtraModeCanReset())return false;foreach(var kv in m_extraProgressSources){kv.Value.DiscardRemainingCount(false,false);kv.Value.ResetCount();}m_extraProgressSources.Clear();m_progressSource.DiscardRemainingCount(false,false);m_progressSource.ResetCount();return true; }
    [Rva(0x9e1910)] public bool _ExtraModeCanReset() { foreach(var kv in m_extraProgressSources)if(kv.Value.readyToReset)return true;return m_progressSource.readyToReset; }
    [Rva(0x9e1210)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);_FetchCounterSource();if(!_finishSkillWithProgress || !MathUtil.Equals(remainingProgress,FP.Zero) || m_progressSource==null)return;if((!_useExtraModeProgress || !_ResetExtraModeCount()) && !m_progressSource.ResetCount())return;ability.StopAffect();ability.ResetCooldown(false);m_progressSource=null; }
    [Rva(0x9e0f40)] public override bool IsDiscardable() { return _canDiscardRemainingCount && isAffecting && m_progressSource!=null && !m_owner.inAbnormalState; }
    [Rva(0x9e1840)] public override bool UseSkill(PlayerSide operationSide) { if(_canDiscardRemainingCount && isAffecting)return DiscardRemainingCountInternal();m_discardCnt=0;return base.UseSkill(operationSide); }
    [Rva(0x9e0940)] public virtual bool DiscardRemainingCountInternal() { if((m_maxDiscardCnt>=1 && m_discardCnt>=m_maxDiscardCnt) || m_progressSource==null)return false;m_discardCnt++;if(canUseDiscardAbility)return UseDiscardAbility();OnDiscard();if(owner!=null && owner.alive && m_progressSource!=null){m_progressSource.IgnoreCountEventUntilCastEnd();m_progressSource.DiscardRemainingCount(false,false);if(_useExtraModeProgress)foreach(var pair in m_extraProgressSources){pair.Value.IgnoreCountEventUntilCastEnd();pair.Value.DiscardRemainingCount(false,false);}BattleController.PlayAudioAtPos("ON_SKILL_SPECIAL_POINT",data.skillId,owner.worldPosition,owner);}return true; }
    [Rva(0x9e17e0)] public virtual bool UseDiscardAbility() { return false; }
    [Rva(0x9e10c0)] public virtual void OnDiscard() { }
    [Rva(0x9e0e10)] public string GetCountProgress() { throw new NoImpl(0x9e0e10); }
    [Rva(0x9e1020)] public virtual void NotCountTimes(bool notCount) { throw new NoImpl(0x9e1020); }
    [Rva(0x9e1410)] public int RecoverEventCount(int count, bool skipRecoverLimitCheck) { throw new NoImpl(0x9e1410); }
    [Rva(0x9e0890)] public void ConsumeEventCount(int count, bool triggerConsumeEvent) { throw new NoImpl(0x9e0890); }
    [Rva(0x9e0d60)] public void DiscardRemainingCount(bool discardSoft, bool triggerConsumeEvent) { throw new NoImpl(0x9e0d60); }
    [Rva(0x9e1620)] public void SetMaxAdditionCount(Buff buff, int count) { throw new NoImpl(0x9e1620); }
    [Rva(0x9e14d0)] public void SetMaxAdditionCountPercent(Buff buff, float percent) { throw new NoImpl(0x9e14d0); }
    [Rva(0x9e2ad0)] public CastSkillWithLimitTimes() { throw new NoImpl(0x9e2ad0); }
}
