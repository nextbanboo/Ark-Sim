using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilitySelectableGroup : AbilityStandard, IAlwaysTrigger
{
    public Category _category;
    public int _coolDownAbilityIndex;
    public bool _clearInternalCooldownWhenFinish;
    public bool _updateCooldownBySubAbilityCooldownDuringCasting;
    public bool _updateSubAbilitiesWhenExtendUpdated;
    public AbilityConfigs[] _abilityConfigs;
    public AbstractAnimatedAbility.TimeMode _timeMode;
    public bool _updateCooldownAfterSubAbilitiesAttached;
    public bool _selectAbilitySequentially;
    public bool _useSubAbilityEscapeTime;
    public int _escapeTimeAbilityIndex;
    public bool _firstAttackIfAbilityChanged;
    public bool _resetSubAbilities;
    public bool _resetSubAbilityCooldown;
    public bool _useCurAbCheckAtPreCastPhase;
    public bool _checkIAlwaysTriggerBySubAbility;
    public bool _finishByCbOnlyFromSubAbility;
    public int m_curAbilityIndex;
    public int m_lastAbilityIndex;
    public FP m_cooldown;

    public bool useSubAbilityEscapeTime
    {
        [Rva(0x10012f0)] get { return _useSubAbilityEscapeTime; }
    }
    public override FP escapeTime
    {
        [Rva(0x10010e0)] get { if(_useSubAbilityEscapeTime&&(_abilityConfigs?.Length??0)!=0&&_escapeTimeAbilityIndex<_abilityConfigs.Length){var c=_abilityConfigs[_escapeTimeAbilityIndex];if(c!=null&&c._ability!=null)return c._ability.escapeTime;}return (FP)0; }
    }
    public override Category category
    {
        [Rva(0x1001020)] get { return _category; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0x1001290)] get { throw new NoImpl(0x1001290); }
    }
    public override FP cooldown
    {
        [Rva(0x1001080)] get { return m_cooldown; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0x1000fc0)] get { return false; }
    }
    public bool needUpdateAttackTime
    {
        [Rva(0x1001220)] get { throw new NoImpl(0x1001220); }
    }
    public AbilityConfigs[] UBPGetConfigs
    {
        [Rva(0x1000f60)] get { return _abilityConfigs; }
    }
    [Rva(0xfff8a0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfff9d0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfff900)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfff970)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0x10004b0)] public override void Reset() { base.Reset();if(_resetSubAbilities)for(int i=0;i<_abilityConfigs.Length;i++)_abilityConfigs[i]._ability.DoReset(); }
    [Rva(0xfff5b0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if((_abilityConfigs?.Length??0)==0)m_cooldown=(FP)0;else{for(int i=0;i<_abilityConfigs.Length;i++){var c=_abilityConfigs[i];var o=options;o.signalId=string.Format("{0}.{1}",options.signalId,i+1);c._ability.SetData(owner,o);c._trigger.Reset(owner,c._ability);}_UpdateCooldownFromSubAbility();}if(_selectAbilitySequentially)m_curAbilityIndex=0; }
    [Rva(0xfff090)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { return _DoCastInternal(true,finishCb,firstAttack,target); }
    [Rva(0xffeff0)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xffeff0); }
    [Rva(0x10006f0)] public bool _DoCastInternal(bool isCastToTarget, FinishCallbackDelegate finishCb, bool firstAttack, Entity target) { RegisterFinishCallbackOnce(finishCb);if(_selectAbilitySequentially&&(_abilityConfigs?.Length??0)!=0&&m_curAbilityIndex<_abilityConfigs.Length){var c=_abilityConfigs[m_curAbilityIndex];bool ok=isCastToTarget?c.TryCastToTarget(_OnSubAbilityFinished,_IsFirstAttack(m_curAbilityIndex,firstAttack),target):c.TryCastDirectly(_OnSubAbilityFinished,_IsFirstAttack(m_curAbilityIndex,firstAttack));if(ok){m_lastAbilityIndex=m_curAbilityIndex;m_curAbilityIndex=(m_curAbilityIndex+1)%_abilityConfigs.Length;StartCastingInternal();ResetCooldown(true);return true;}}else{for(int i=0;i<_abilityConfigs.Length;i++){var c=_abilityConfigs[i];bool ok=isCastToTarget?c.TryCastToTarget(_OnSubAbilityFinished,_IsFirstAttack(i,firstAttack),target):c.TryCastDirectly(_OnSubAbilityFinished,_IsFirstAttack(i,firstAttack));if(ok){m_lastAbilityIndex=i;m_curAbilityIndex=i;StartCastingInternal();ResetCooldown(true);return true;}}}ClearFinishCallbackOnce();return false; }
    [Rva(0x10002b0)] public override void ResetCooldown(bool waitFirstPeriod) { base.ResetCooldown(waitFirstPeriod);if(_resetSubAbilityCooldown)foreach(var c in _abilityConfigs)c._ability.ResetCooldown(waitFirstPeriod);if(_updateCooldownBySubAbilityCooldownDuringCasting){m_cooldown=_abilityConfigs[m_curAbilityIndex]._ability.cooldown;m_cooldownTimer.ResetButKeepProgress(m_cooldown);} }
    [Rva(0xfff200)] public override void DoAttach(Entity owner) { base.DoAttach(owner);for(int i=0;i<_abilityConfigs.Length;i++){var c=_abilityConfigs[i];bool check=_checkIAlwaysTriggerBySubAbility;c._ability.Attach(owner);c.m_cachedAlwaysTrigger=check?c._ability as IAlwaysTrigger:null;}if(_selectAbilitySequentially)m_curAbilityIndex=0;m_lastAbilityIndex=-1;if(_updateCooldownAfterSubAbilitiesAttached){_UpdateCooldownFromSubAbility();m_cooldownTimer.ResetButKeepPastTime(cooldown);OnAttackTimeChanged(cooldown);}else OnAttackTimeChanged(_abilityConfigs[_coolDownAbilityIndex]._ability.cooldown); }
    [Rva(0xfff490)] public override void DoDetach() { base.DoDetach();for(int i=0;i<_abilityConfigs.Length;i++){var c=_abilityConfigs[i];c._ability.Detach();c.m_cachedAlwaysTrigger=null;}if(_selectAbilitySequentially)m_curAbilityIndex=0; }
    [Rva(0x1000020)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0x1000020); }
    [Rva(0xffff90)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xffff90); }
    [Rva(0xfffda0)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(_clearInternalCooldownWhenFinish)for(int i=0;i<_abilityConfigs.Length;i++)_abilityConfigs[i]._ability.ResetCooldown(false);if(reason==FinishReason.INTERRUPTED)for(int i=0;i<_abilityConfigs.Length;i++)_abilityConfigs[i]._ability.InterruptIfNot(); }
    [Rva(0xfffbf0)] public override void OnAttackTimeChanged(FP newValue) { if(_updateCooldownBySubAbilityCooldownDuringCasting&&isCasting){var c=_abilityConfigs[m_curAbilityIndex];c._ability.OnAttackTimeChanged(newValue);newValue=c._ability.cooldown;}else if(!_clearInternalCooldownWhenFinish||_timeMode!=AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED)return;m_cooldown=newValue;m_cooldownTimer.ResetButKeepProgress(newValue); }
    [Rva(0xfffa60)] public override void OnAbilityExtendUpdated(FP extend) { throw new NoImpl(0xfffa60); }
    [Rva(0x1000b80)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { if(_finishByCbOnlyFromSubAbility&&ability!=_abilityConfigs[m_curAbilityIndex]._ability)return;FinishIfNot(reason,resetCd); }
    [Rva(0xfff130)] public override bool CheckAtPreCastPhase() { return _useCurAbCheckAtPreCastPhase?_abilityConfigs[m_curAbilityIndex]._ability.CheckAtPreCastPhase():spellCnt==0; }
    [Rva(0x10000b0)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x10000b0); }
    [Rva(0x1000ab0)] public bool _IsFirstAttack(int currentAbilityIndex, bool isFirstAttack) { if(!_firstAttackIfAbilityChanged)return isFirstAttack;return isFirstAttack||_selectAbilitySequentially||m_lastAbilityIndex!=currentAbilityIndex; }
    [Rva(0x1000cd0)] public void _SyncCooldownOnCastStartByOption() { throw new NoImpl(0x1000cd0); }
    [Rva(0x1000dc0)] public void _UpdateCooldownFromSubAbility() { m_cooldown=(_abilityConfigs?.Length??0)==0?(FP)0:_abilityConfigs[_coolDownAbilityIndex]._ability.cooldown; }
    [Rva(0xffedd0)] public bool CanAlwaysTrigger() { throw new NoImpl(0xffedd0); }
    [Rva(0x1000590)] public override void UpdateSelector() { throw new NoImpl(0x1000590); }
    [Rva(0xffeab0)] public override void AssignBlackboard(string blackboardKey, FP value) { throw new NoImpl(0xffeab0); }
    [Rva(0xffec40)] public override void AssignBlackboard(string blackboardKey, string value) { throw new NoImpl(0xffec40); }
    [Rva(0x1000ef0)] public AbilitySelectableGroup() { throw new NoImpl(0x1000ef0); }

    public partial class AbilityConfigs
    {
        public Ability _ability;
        public TargetTrigger _trigger;
        public bool _alwaysUseTrigger;
        public bool _useInputTarget;
        public bool _checkInputTargetInTrigger;
        public IAlwaysTrigger m_cachedAlwaysTrigger;

        public Ability ability
        {
            [Rva(0x52e660)] get { return _ability; }
        }
        public TargetTrigger trigger
        {
            [Rva(0x523c50)] get { return _trigger; }
        }
        [Rva(0xffe710)] public bool TryCastToTarget(FinishCallbackDelegate finishCb, bool firstAttack, Entity inputTarget) { if(!_ability.isReady||!_trigger.Search(true))return false;var a=_ability;return a.CastToTarget(_GetTarget(inputTarget),finishCb,firstAttack); }
        [Rva(0xffe600)] public bool TryCastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { if(!_ability.isReady||(_alwaysUseTrigger&&!_trigger.Search(true)))return false;return _ability.CastDirectly(finishCb,firstAttack); }
        [Rva(0xffe550)] public void DoSetData(Entity owner, Options options) { throw new NoImpl(0xffe550); }
        [Rva(0xffe5e0)] public void Reset() { throw new NoImpl(0xffe5e0); }
        [Rva(0xffe480)] public void DoAttach(Entity owner, bool checkIAlwaysTriggerBySubAbility) { throw new NoImpl(0xffe480); }
        [Rva(0xffe510)] public void DoDetach() { throw new NoImpl(0xffe510); }
        [Rva(0xffe370)] public bool CanAlwaysTrigger() { throw new NoImpl(0xffe370); }
        [Rva(0xffe940)] public Entity _GetTarget(Entity inputTarget) { if(_useInputTarget&&inputTarget!=null&&inputTarget.alive)return inputTarget;if(_trigger!=null){var t=_trigger.target;if(t!=null&&t.alive)return t;}return null; }
        [Rva(0x52acc0)] public AbilityConfigs() { }
    }
}
