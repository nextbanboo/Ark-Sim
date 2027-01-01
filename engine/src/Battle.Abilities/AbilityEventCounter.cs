using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilityEventCounter : AbilityStandard.Behaviour
{
    public AbilityStandard.Event _countEvent;
    public bool _useAnotherBBKey;
    public int _triggerTimeCount;
    public int _expendPerTrigger;
    public bool _resetAfterEnd;
    public bool _resetImmediatelyWhenProgressEnd;
    public bool _resetWhenAttackFinished;
    public bool _ignoreTriggerOnce;
    public bool _overrideRecoverCountLimit;
    public int _recoverCountLimit;
    public bool _forceAbilityWaitForPeriodWhenFinalCastEnd;
    public bool _persistRemainingCountToSharedBlackboard;
    public string _remainingCountSharedBBKey;
    public int m_eventCount;
    public int m_maxCount;
    public int m_originalMaxCount;
    public int m_maxAdditionCount;
    public bool m_readyToReset;
    public bool m_notCountNext;
    public bool m_notEmitSpareEffectNext;
    public bool m_triggerOnce;
    public bool m_ignoreCountEventUntilCastEnd;
    public int m_recoverCountLimitOverride;
    public int m_recoverCount;
    public EventCounterInfo m_eventInfo;

    public AbilityStandard.Event countEvent
    {
        [Rva(0x1065030)] get { return _countEvent; }
    }
    public Blackboard sharedBlackboard
    {
        [Rva(0x1065620)] get { return (owner as Character)?.sharedData?.blackboard; }
    }
    public bool canPersistRemainingCount
    {
        [Rva(0x1064f00)] get { return _persistRemainingCountToSharedBlackboard && !string.IsNullOrEmpty(_remainingCountSharedBBKey); }
    }
    public int maxCount
    {
        [Rva(0x10651b0)] get { int sum=unchecked(m_maxAdditionCount+m_maxCount);return sum<1?1:sum; }
    }
    public int remainingCount
    {
        [Rva(0x10655c0)] get { return maxCount-m_eventCount; }
    }
    public int progressCount
    {
        [Rva(0x10652e0)] get { return m_eventCount; }
    }
    public bool readyToReset
    {
        [Rva(0x1065490)] get { return m_readyToReset; }
    }
    public bool reachEnd
    {
        [Rva(0x1065340)] get { if(MathUtil.Equals(GetProgress(),FP.Zero))return true;return GetProgress() < (FP)(_expendPerTrigger/maxCount)-MathUtil.FP_LARGE_EPS; }
    }
    public int expendPerTrigger
    {
        [Rva(0x1065090)] get { return _expendPerTrigger; }
    }
    public bool notEmitSpareEffectNext
    {
        [Rva(0x1065220)] get { return m_notEmitSpareEffectNext; }
    }
    public int recoverCountLimit
    {
        [Rva(0x10654f0)] get { throw new NoImpl(0x10654f0); }
    }
    public int remainRecoverCnt
    {
        [Rva(0x1065560)] get { throw new NoImpl(0x1065560); }
    }
    public bool canRecoverCnt
    {
        [Rva(0x1064f70)] get { return m_eventCount>0 && recoverCountLimit-m_recoverCount>0 && !m_readyToReset; }
    }
    public bool ignoreTriggerOnce
    {
        [Rva(0x10650f0)] get { return _ignoreTriggerOnce; }
    }
    public int originalMaxCount
    {
        [Rva(0x1065280)] get { return m_originalMaxCount; }
    }
    public bool isNotCountNext
    {
        [Rva(0x1065150)] get { return m_notCountNext; }
    }
    [Rva(0x10647e0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);DoResetCount();m_maxCount=_triggerTimeCount;m_recoverCountLimitOverride=_recoverCountLimit;m_triggerOnce=false;if(blackboard!=null){m_maxCount=blackboard.GetIntOrDefault(_useAnotherBBKey?"another_trigger_time":"trigger_time",_triggerTimeCount,true);if(_overrideRecoverCountLimit)m_recoverCountLimitOverride=blackboard.GetIntOrDefault("ammo_recover_limit_count",_recoverCountLimit,true);}m_originalMaxCount=m_maxCount;if(canPersistRemainingCount){var b=sharedBlackboard;if(b!=null && b.TryGetInt(_remainingCountSharedBBKey,out int n) && n!=-1){int max=m_maxCount;m_eventCount=max-Mathf.Clamp(n,0,max);}}_SyncPersistedCountToSharedBlackboard();m_notEmitSpareEffectNext=false;m_ignoreCountEventUntilCastEnd=false; }
    [Rva(0x1064d60)] public void _TryRestoreRemainingCountFromSharedBlackboard() { throw new NoImpl(0x1064d60); }
    [Rva(0x1064cb0)] public void _SyncPersistedCountToSharedBlackboard() { if(canPersistRemainingCount){var b=sharedBlackboard;if(b!=null)b.Assign(_remainingCountSharedBBKey,remainingCount);} }
    [Rva(0x10642a0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);bool ignore=ev==_countEvent && m_ignoreCountEventUntilCastEnd;OnCountEvent(ev,m_eventCount,ignore || m_notCountNext || m_triggerOnce);if(!ignore && ev==_countEvent && (!m_triggerOnce || _ignoreTriggerOnce))DealCountEvent();if((int)ev==3 || (int)ev==1){m_notCountNext=false;m_notEmitSpareEffectNext=false;m_triggerOnce=false;m_ignoreCountEventUntilCastEnd=false;if(_resetAfterEnd && reachEnd){m_readyToReset=true;if(_forceAbilityWaitForPeriodWhenFinalCastEnd)ability.ResetCooldown(true);}}if(_resetWhenAttackFinished && (int)ev==6){m_notCountNext=false;m_notEmitSpareEffectNext=false;m_triggerOnce=false;if(reachEnd)m_readyToReset=true;} }
    [Rva(0x1064000)] public override void OnCastStart() { base.OnCastStart();m_ignoreCountEventUntilCastEnd=false; }
    [Rva(0x10638d0)] public virtual void DealCountEvent() { m_triggerOnce=true; _EmitSpareEffect(); m_eventCount=GetExpendCount()+m_eventCount; OnEventCountConsumed(GetConsumedCount()); _SyncPersistedCountToSharedBlackboard(); }
    [Rva(0x1063b70)] public virtual int GetExpendCount() { return m_notCountNext?0:_expendPerTrigger; }
    [Rva(0x1063b10)] public virtual int GetConsumedCount() { return _expendPerTrigger; }
    [Rva(0x1064a70)] public void _EmitSpareEffect() { if(CheckEmitSpareEffect()){BattleController.instance.CreateEffect("common_refresh_bullet_01",owner,null,1f);var p=owner!=null?owner.worldPosition:Vector3.zero;BattleController.PlayAudioAtPos("ON_TALENT_TRIGGER","SPARE_SHOT",p,owner);} }
    [Rva(0x1063710)] public virtual bool CheckEmitSpareEffect() { return m_notCountNext && !m_notEmitSpareEffectNext; }
    [Rva(0x10644a0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_resetImmediatelyWhenProgressEnd && reachEnd)m_readyToReset=true; }
    [Rva(0x1064070)] public virtual void OnCountEvent(AbilityStandard.Event ev, int triggerTimeCount, bool notCount) { }
    [Rva(0x1063d50)] public void IgnoreCountEventUntilCastEnd() { m_ignoreCountEventUntilCastEnd=true; }
    [Rva(0x1064760)] public bool ResetCount() { if(!m_readyToReset)return false;DoResetCount();_SyncPersistedCountToSharedBlackboard();return true; }
    [Rva(0x1063a80)] public void DoResetCount() { m_readyToReset=false;m_eventCount=0;m_recoverCount=0;OnCountReset(); }
    [Rva(0x1064100)] public virtual void OnCountReset() { }
    [Rva(0x1063be0)] public virtual FP GetProgress() { var v=(((FP)(maxCount-m_eventCount))*FP.One)/(FP)maxCount; return v>FP.One?FP.One:(v<FP.Zero?FP.Zero:v); }
    [Rva(0x10639b0)] public void DiscardRemainingCount(bool discardSoft, bool triggerConsumeEvent) { if(triggerConsumeEvent)OnEventCountConsumed(maxCount-m_eventCount);m_eventCount=maxCount;if(!discardSoft)m_readyToReset=true;_SyncPersistedCountToSharedBlackboard(); }
    [Rva(0x1063e80)] public void NotCountTimes(bool notCount) { if(ability.isAffecting)m_notCountNext=notCount; }
    [Rva(0x1063f40)] public void NotEmitSpareShotAudioNext(bool notEmit) { if(ability.isAffecting)m_notEmitSpareEffectNext=notEmit; }
    [Rva(0x1064610)] public int RecoverEventCount(int count, bool skipRecoverLimitCheck) { throw new NoImpl(0x1064610); }
    [Rva(0x1063780)] public void ConsumeEventCount(int count, bool triggerConsumeEvt) { throw new NoImpl(0x1063780); }
    [Rva(0x10649e0)] public void SetMaxAdditionCount(int count) { m_maxAdditionCount=count;_SyncPersistedCountToSharedBlackboard(); }
    [Rva(0x1063db0)] public void ManualTriggerCountEvent() { throw new NoImpl(0x1063db0); }
    [Rva(0x1064160)] public void OnEventCountConsumed(int count) { m_eventInfo.consumeCnt=count; m_eventInfo.entity=owner;BattleController.instance.eventPool.Emit((BattleEvent)53,m_eventInfo); }
    [Rva(0x1064530)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x1064530); }
    [Rva(0x1064e60)] public AbilityEventCounter() { throw new NoImpl(0x1064e60); }

    public partial struct EventCounterInfo
    {
        public ObjectPtr<Entity> entity;
        public int consumeCnt;

        [Rva(0x106ed80)] public EventCounterInfo(Entity entity, int consumeCnt) : this() { throw new NoImpl(0x106ed80); }
    }
}
