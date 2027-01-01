using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilityFirstSucceedGroup : AbilityStandard
{
    public Category _category;
    public int _coolDownAbilityIndex;
    public bool _fixAffectingAbilityParam;
    public bool _alsoInterruptCurrentSubAbility;
    public bool _clearInternalCooldownWhenFinish;
    public bool _useEscaptime;
    public Ability[] _abilities;
    public AbstractAnimatedAbility.TimeMode _timeMode;
    public bool _updateCooldownAfterSubAbilitiesAttached;
    public FinishCallbackDelegate m_onSubAbilityFinishedCb;
    public FP m_cooldown;
    public FP m_escapeTime;
    public int m_affectingAbilityIndex;

    public FinishCallbackDelegate onSubAbilityFinishedCb
    {
        [Rva(0xfb8730)] get { return m_onSubAbilityFinishedCb??=_OnSubAbilityFinished; }
    }
    public override Category category
    {
        [Rva(0xfb84e0)] get { return _category; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfb8800)] get { throw new NoImpl(0xfb8800); }
    }
    public override FP cooldown
    {
        [Rva(0xfb8540)] get { return m_cooldown; }
    }
    public override FP escapeTime
    {
        [Rva(0xfb85a0)] get { return m_escapeTime; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfb8480)] get { return false; }
    }
    public override bool isAffecting
    {
        [Rva(0xfb8600)] get { return m_affectingAbilityIndex>=0?_abilities[m_affectingAbilityIndex].isAffecting:m_isCasting; }
    }
    public bool needUpdateAttackTime
    {
        [Rva(0xfb86c0)] get { throw new NoImpl(0xfb86c0); }
    }
    [Rva(0xfb7920)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfb7a50)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfb7980)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfb79f0)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfb7610)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if(_abilities==null||_abilities.Length==0)m_cooldown=(FP)0f;else{m_escapeTime=(FP)0;for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(_useEscaptime)m_escapeTime=TSMath.Max(m_escapeTime,child.escapeTime);var o=options;o.signalId=string.Format("{0}.{1}",options.signalId,i+1);child.SetData(owner,o);}_UpdateCooldownFromSubAbility();}m_affectingAbilityIndex=-1; }
    [Rva(0xfb7180)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { RegisterFinishCallbackOnce(finishCb); for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(child.isReady && child.CastToTarget(target,onSubAbilityFinishedCb,firstAttack)){_OnSubAbilityCasted(i);StartCastingInternal();ResetCooldown(true);return true;}}ClearFinishCallbackOnce();return false; }
    [Rva(0xfb6fe0)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { RegisterFinishCallbackOnce(finishCb); for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];if(child.isReady && child.CastDirectly(onSubAbilityFinishedCb,firstAttack)){_OnSubAbilityCasted(i);StartCastingInternal();ResetCooldown(true);return true;}}ClearFinishCallbackOnce();return false; }
    [Rva(0xfb7330)] public override void DoAttach(Entity owner) { base.DoAttach(owner);for(int i=0;i<_abilities.Length;i++)_abilities[i].Attach(owner);if(_updateCooldownAfterSubAbilitiesAttached){_UpdateCooldownFromSubAbility();m_cooldownTimer.ResetButKeepPastTime(cooldown);OnAttackTimeChanged(cooldown);}else OnAttackTimeChanged(_abilities[_coolDownAbilityIndex].cooldown); }
    [Rva(0xfb7530)] public override void DoDetach() { base.DoDetach();for(int i=0;i<_abilities.Length;i++)_abilities[i].Detach(); }
    [Rva(0xfb7e20)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfb7e20); }
    [Rva(0xfb7d90)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfb7d90); }
    [Rva(0xfb7bc0)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(reason==FinishReason.INTERRUPTED&&_alsoInterruptCurrentSubAbility)for(int i=0;i<_abilities.Length;i++)_abilities[i].InterruptIfNot();if(_clearInternalCooldownWhenFinish)for(int i=0;i<_abilities.Length;i++)_abilities[i].ResetCooldown(false); }
    [Rva(0xfb7ae0)] public override void OnAttackTimeChanged(FP newValue) { if(_clearInternalCooldownWhenFinish&&_timeMode==AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED){m_cooldown=newValue;m_cooldownTimer.ResetButKeepProgress(newValue);} }
    [Rva(0xfb8280)] public void _UpdateCooldownFromSubAbility() { m_cooldown=(_abilities==null||_abilities.Length==0)?(FP)0f:_abilities[_coolDownAbilityIndex].cooldown; }
    [Rva(0xfb81c0)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { FinishIfNot(reason,resetCd); }
    [Rva(0xfb80e0)] public void _OnSubAbilityCasted(int abilityIndex) { if(_fixAffectingAbilityParam){m_affectingAbilityIndex=abilityIndex;m_cooldown=_abilities[abilityIndex].cooldown;m_cooldownTimer.ResetButKeepProgress(m_cooldown);} }
    [Rva(0xfb7eb0)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xfb7eb0); }
    [Rva(0xfb83a0)] public AbilityFirstSucceedGroup() { throw new NoImpl(0xfb83a0); }
}
