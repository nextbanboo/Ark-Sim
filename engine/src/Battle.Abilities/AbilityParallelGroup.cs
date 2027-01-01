using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilityParallelGroup : AbilityStandard
{
    public Ability[] _abilities;
    public Category m_category;
    public FP m_cooldown;
    public int m_remainingJobCnt;
    public int m_jobCntThisTime;
    public FinishCallbackDelegate m_onSubAbilityFinishedCb;
    public bool _alsoInterruptSubAbilities;
    public bool _useEscaptime;
    public bool _alsoCheckChildrenAffecting;
    public bool _finishAllAbilitiesIfOneFinish;
    public Ability _mainAbility;
    public AbstractAnimatedAbility.TimeMode _timeMode;
    public bool _updateCooldownAfterSubAbilitiesAttached;
    public FP m_escapeTime;

    public FinishCallbackDelegate onSubAbilityFinishedCb
    {
        [Rva(0xfba7d0)] get { return m_onSubAbilityFinishedCb??=_OnSubAbilityFinished; }
    }
    public bool finishAllAbilitiesIfOneFinish
    {
        [Rva(0xfba660)] get { return _finishAllAbilitiesIfOneFinish; }
    }
    public override bool isAffecting
    {
        [Rva(0xfba6c0)] get { if(!_alsoCheckChildrenAffecting)return m_isCasting;if(base.isAffecting)return true;foreach(var a in _abilities)if(a.isAffecting)return true;return false; }
    }
    public override FP cooldown
    {
        [Rva(0xfba4f0)] get { if(_timeMode!=AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED)return m_cooldown;if(owner==null)return (FP)0;return owner.attackTime; }
    }
    public override FP escapeTime
    {
        [Rva(0xfba600)] get { return m_escapeTime; }
    }
    public override Category category
    {
        [Rva(0xfba490)] get { return m_category; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfba8a0)] get { throw new NoImpl(0xfba8a0); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfba430)] get { return false; }
    }
    [Rva(0xfb9800)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfb98d0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfb9870)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfb97a0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfb9bd0)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfb9bd0); }
    [Rva(0xfb9b40)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfb9b40); }
    [Rva(0xfb94f0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if(!_useEscaptime)m_escapeTime=(FP)0;for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(_useEscaptime)m_escapeTime=TSMath.Max(m_escapeTime,child.escapeTime);var o=options;o.signalId=string.Format("{0}.{1}",options.signalId,i+1);child.SetData(owner,o);}_UpdateCooldownFromSubAbilities(); }
    [Rva(0xfb8ed0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { bool any=false;RegisterFinishCallbackOnce(finishCb);m_remainingJobCnt=0;for(int i=0;i<_abilities.Length;i++){int n=m_remainingJobCnt;m_remainingJobCnt=n+(_abilities[i].isReady?1:0);}m_jobCntThisTime=m_remainingJobCnt;for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(child.isReady){if(child.CastToTarget(target,onSubAbilityFinishedCb,firstAttack))any=true;else --m_remainingJobCnt;}}if(any){StartCastingInternal();ResetCooldown(true);}else ClearFinishCallbackOnce();return any; }
    [Rva(0xfb8c40)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { bool any=false;RegisterFinishCallbackOnce(finishCb);m_remainingJobCnt=0;for(int i=0;i<_abilities.Length;i++){int n=m_remainingJobCnt;m_remainingJobCnt=n+(_abilities[i].isReady?1:0);}m_jobCntThisTime=m_remainingJobCnt;for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(child.isReady){if(child.CastDirectly(onSubAbilityFinishedCb,firstAttack))any=true;else --m_remainingJobCnt;}}if(any){StartCastingInternal();ResetCooldown(true);}else ClearFinishCallbackOnce();return any; }
    [Rva(0xfb9260)] public override void DoAttach(Entity owner) { base.DoAttach(owner);for(int i=0;i<_abilities.Length;i++)_abilities[i].Attach(owner);if(_updateCooldownAfterSubAbilitiesAttached){_UpdateCooldownFromSubAbilities();m_cooldownTimer.ResetButKeepPastTime(cooldown);}OnAttackTimeChanged(cooldown); }
    [Rva(0xfb9410)] public override void DoDetach() { base.DoDetach();for(int i=0;i<_abilities.Length;i++)_abilities[i].Detach(); }
    [Rva(0xfb9a00)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);for(int i=0;i<_abilities.Length;i++){if(reason==FinishReason.INTERRUPTED&&_alsoInterruptSubAbilities)_abilities[i].InterruptIfNot();_abilities[i].ResetCooldown(false);} }
    [Rva(0xfb8ae0)] public override void Awake() { base.Awake();int mask=0;for(int i=0;i<_abilities.Length;i++)mask|=(int)_abilities[i].category;m_category=(Category)((mask&4)!=0?4:(mask&2)!=0?2:0); }
    [Rva(0xfb9fa0)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { if(_finishAllAbilitiesIfOneFinish&&(_mainAbility==null||_mainAbility==ability)){foreach(var a in _abilities)if(a.isCasting&&a!=ability)a.DoFinish(reason,resetCd);}if(--m_remainingJobCnt<1)FinishIfNot(reason,resetCd); }
    [Rva(0xfb9170)] public override bool CheckAtPreCastPhase() { throw new NoImpl(0xfb9170); }
    [Rva(0xfb9c60)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xfb9c60); }
    [Rva(0xfb9960)] public override void OnAttackTimeChanged(FP newValue) { if(_timeMode==AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED){m_cooldown=newValue;m_cooldownTimer.ResetButKeepProgress(newValue);} }
    [Rva(0xfba1a0)] public void _UpdateCooldownFromSubAbilities() { m_cooldown=(FP)0;for(int i=0;i<_abilities.Length;i++)if((_abilities[i].category&Category.ACTIVE)!=0)m_cooldown=TSMath.Max(m_cooldown,_abilities[i].cooldown); }
    [Rva(0xfb9e90)] public override void UpdateSelector() { throw new NoImpl(0xfb9e90); }
    [Rva(0xfb89a0)] public override void AssignBlackboard(string blackboardKey, FP value) { throw new NoImpl(0xfb89a0); }
    [Rva(0xfb8860)] public override void AssignBlackboard(string blackboardKey, string value) { throw new NoImpl(0xfb8860); }
    [Rva(0xfba360)] public AbilityParallelGroup() { throw new NoImpl(0xfba360); }
}
