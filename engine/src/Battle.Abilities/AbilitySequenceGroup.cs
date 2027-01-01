using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilitySequenceGroup : AbilityStandard
{
    public const int MAX_CASTING_TIME = 3600;
    public Ability[] _abilities;
    public bool _alwaysNext;
    public bool _forceNextIfCastFail;
    public bool _checkCanUseSubAbility;
    public bool _useLongestAbilityCooldown;
    public bool _fireCastStartEventWhenCast;
    public bool _stopMoveNextWhenNotCasting;
    public bool m_isCastDirectly;
    public ObjectPtr<Entity> m_cachedTarget;
    public Vector2 m_inputPos;
    public bool m_cachedFirstAttack;
    public Category m_category;
    public FP m_cooldown;
    public int m_currentIndex;
    public int m_remainingJobCnt;
    public FinishCallbackDelegate m_onSubAbilityFinishedCb;
    public bool _alsoInterruptCurrentSubAbility;
    public List<int> _interruptableSubAbilityIndice;
    public bool _alsoStopSubAbilityAffect;
    public bool _alsoResetSubAbilityCooldown;
    public bool _setDataExceptRedundance;
    public bool _interruptIfTargetDead;
    public bool _castToInputPosIfTargetInvalid;
    public AbstractAnimatedAbility.TimeMode _timeMode;
    public bool _updateCooldownAfterSubAbilitiesAttached;
    public bool _enableLoop;
    public AbilityLoopGroup[] _abilityLoopSettings;

    public FinishCallbackDelegate onSubAbilityFinishedCb
    {
        [Rva(0xfbf800)] get { return m_onSubAbilityFinishedCb??=_OnSubAbilityFinished; }
    }
    public bool alwaysNext
    {
        [Rva(0xfbf490)] get { return _alwaysNext; }
    }
    public override FP cooldown
    {
        [Rva(0xfbf550)] get { if(_timeMode!=AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED)return m_cooldown;if(owner==null)return (FP)0;return owner.attackTime; }
    }
    public override Category category
    {
        [Rva(0xfbf4f0)] get { return m_category; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfbf8d0)] get { throw new NoImpl(0xfbf8d0); }
    }
    public override bool isAffecting
    {
        [Rva(0xfbf6c0)] get { if(!m_cooldownTimer.isReady)return true;for(int i=0;i<_abilities.Length;i++)if(_abilities[i].isAffecting)return true;return false; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfbf430)] get { return false; }
    }
    public bool alsoInterruptCurrentSubAbility
    {
        [Rva(0xfbf3d0)] get { return _alsoInterruptCurrentSubAbility; }
    }
    public bool enableLoop
    {
        [Rva(0xfbf660)] get { return _enableLoop; }
    }
    [Rva(0xfbdf00)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfbdfd0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfbdf70)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfbdea0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfbe350)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfbe350); }
    [Rva(0xfbe2a0)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfbe2a0); }
    [Rva(0xfbda90)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);for(int i=0;i<_abilities.Length;i++){var a=_abilities[i];var o=options;o.signalId=string.Format("{0}.{1}",options.signalId,i+1);bool dup=false;if(_setDataExceptRedundance)for(int j=i-1;j>=0;j--)if(a==_abilities[j])dup=true;if(!dup)a.SetData(owner,o);}_UpdateCooldownFromSubAbilities();if(_enableLoop)foreach(var group in _abilityLoopSettings)if(group.validator!=null)group.validator.SetData(owner,blackboard,true); }
    [Rva(0xfbd500)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { RegisterFinishCallbackOnce(finishCb);m_currentIndex=0;if(_MoveToNextActiveAbility(out var a)){m_isCastDirectly=false;m_cachedTarget=target;m_inputPos=target!=null?target.mapPosition:GetCastDirectlyMapPosition();m_cachedFirstAttack=firstAttack;var ok=(!_castToInputPosIfTargetInvalid||m_cachedTarget.isValid)?a.CastToTarget(target,onSubAbilityFinishedCb,firstAttack):a.CastToInputPosition(m_inputPos,onSubAbilityFinishedCb,firstAttack);if(ok){StartCastingInternal();ResetCooldown(true);if(_fireCastStartEventWhenCast)_OnCastStart();return true;}}ClearFinishCallbackOnce();return false; }
    [Rva(0xfbd320)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { RegisterFinishCallbackOnce(finishCb);m_currentIndex=0;if(_MoveToNextActiveAbility(out var a)){m_isCastDirectly=true;m_cachedTarget=(Entity)null;m_inputPos=GetCastDirectlyMapPosition();m_cachedFirstAttack=firstAttack;var ok=a.CastDirectly(onSubAbilityFinishedCb,firstAttack);if(ok){StartCastingInternal();ResetCooldown(true);if(_fireCastStartEventWhenCast)_OnCastStart();return true;}}ClearFinishCallbackOnce();return false; }
    [Rva(0xfbd800)] public override void DoAttach(Entity owner) { base.DoAttach(owner);for(int i=0;i<_abilities.Length;i++)_abilities[i].Attach(owner);if(_updateCooldownAfterSubAbilitiesAttached){_UpdateCooldownFromSubAbilities();m_cooldownTimer.ResetButKeepPastTime(cooldown);}OnAttackTimeChanged(cooldown); }
    [Rva(0xfbd9b0)] public override void DoDetach() { base.DoDetach();for(int i=0;i<_abilities.Length;i++)_abilities[i].Detach(); }
    [Rva(0xfbe3e0)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xfbe3e0); }
    [Rva(0xfbe100)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(reason==FinishReason.INTERRUPTED&&_alsoInterruptCurrentSubAbility&&_interruptableSubAbilityIndice.Contains(m_currentIndex))_abilities[m_currentIndex].InterruptIfNot();for(int i=0;i<_abilities.Length;i++)_abilities[i].ResetCooldown(false); }
    [Rva(0xfbd1c0)] public override void Awake() { base.Awake();int mask=0;for(int i=0;i<_abilities.Length;i++)mask|=(int)_abilities[i].category;m_category=(Category)((mask&4)!=0?4:(mask&2)!=0?2:0); }
    [Rva(0xfbd7a0)] public override bool CheckAtPreCastPhase() { throw new NoImpl(0xfbd7a0); }
    [Rva(0xfbed10)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { if(!_alwaysNext&&reason!=FinishReason.NORMAL_EXIT){FinishIfNot(reason,resetCd);return;}if(_interruptIfTargetDead&&!BattleUtil.ValidAndAlive(m_cachedTarget)){FinishIfNot(FinishReason.TARGET_DEAD,resetCd);return;}if(!_LoopValid())m_currentIndex++;if(!_MoveToNextActiveAbility(out var next)){FinishIfNot(FinishReason.NORMAL_EXIT,resetCd);return;}if(!_checkCanUseSubAbility||owner.canUseAbility){bool ok=m_isCastDirectly?next.CastDirectly(onSubAbilityFinishedCb,m_cachedFirstAttack):(!_castToInputPosIfTargetInvalid||m_cachedTarget.isValid)?next.CastToTarget(m_cachedTarget.Lock(),onSubAbilityFinishedCb,m_cachedFirstAttack):next.CastToInputPosition(m_inputPos,onSubAbilityFinishedCb,firstAttack);if(ok)return;}if(!_forceNextIfCastFail)FinishIfNot(FinishReason.INTERRUPTED,resetCd);else _OnSubAbilityFinished(ability,reason,resetCd); }
    [Rva(0xfbe850)] public bool _LoopValid() { if(_enableLoop&&m_currentIndex<_abilities.Length&&(_abilities[m_currentIndex].category&Category.ACTIVE)!=0)foreach(var g in _abilityLoopSettings)if(m_currentIndex==g.loopIndex&&g.validator!=null&&g.validator.Validate(owner))return true;return false; }
    [Rva(0xfbea60)] public bool _MoveToNextActiveAbility(out Ability ability) { if(!_alwaysNext&&_stopMoveNextWhenNotCasting&&m_currentIndex!=0&&!isCasting){ability=null;return false;}while(m_currentIndex<_abilities.Length){if((_abilities[m_currentIndex].category&Category.ACTIVE)!=0){ability=_abilities[m_currentIndex];return true;}m_currentIndex++;}ability=null;return false; }
    [Rva(0xfbebf0)] public void _OnCastStart() { for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnCastStart();base.OnEvent(Event.ON_CAST_START,true); }
    [Rva(0xfbe720)] public override void StopAffect() { base.StopAffect();if(_alsoStopSubAbilityAffect)for(int i=0;i<_abilities.Length;i++)_abilities[i].StopAffect(); }
    [Rva(0xfbe5e0)] public override void ResetCooldown(bool waitFirstPeriod) { base.ResetCooldown(waitFirstPeriod);if(_alsoResetSubAbilityCooldown)for(int i=0;i<_abilities.Length;i++)_abilities[i].ResetCooldown(waitFirstPeriod); }
    [Rva(0xfbe060)] public override void OnAttackTimeChanged(FP newValue) { if(_timeMode==AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED){m_cooldown=newValue;m_cooldownTimer.ResetButKeepProgress(newValue);} }
    [Rva(0xfbf050)] public void _UpdateCooldownFromSubAbilities() { m_cooldown=(FP)0;for(int i=0;i<_abilities.Length;i++)if((_abilities[i].category&Category.ACTIVE)!=0){if(!_useLongestAbilityCooldown)m_cooldown=m_cooldown+_abilities[i].cooldown;else m_cooldown=m_cooldown>_abilities[i].cooldown?m_cooldown:_abilities[i].cooldown;} }
    [Rva(0xfbf2a0)] public AbilitySequenceGroup() { throw new NoImpl(0xfbf2a0); }
    [Rva(0xfbe830)] public bool _OnWaitForPostDelay_b__52_0() { return m_isCasting; }

    public partial class AbilityLoopGroup
    {
        public int loopIndex;
        public TargetValidator validator;

        [Rva(0x52acc0)] public AbilityLoopGroup() { }
    }
}
