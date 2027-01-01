using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AbilityRandomGroup : AbilityStandard
{
    public Category _category;
    public int _coolDownAbilityIndex;
    public bool _clearInternalCooldownWhenFinish;
    public SelectMethod _selectMethod;
    public bool _alsoInterruptCurrentSubAbility;
    public Ability[] _abilities;
    public AbstractAnimatedAbility.TimeMode _timeMode;
    public bool _updateCooldownAfterSubAbilitiesAttached;
    public bool _isConfigurableProb;
    public List<string> _probKeyList;
    public bool _diffFromLastOneIfNotFirst;
    public bool _selectAllAtLeastOnce;
    public ObjectPtr<Ability> m_lastCastAbilitySinceFirstAttack;
    public List<Ability> m_abilityGroupThisTime;
    public List<Ability> m_remainingAbilities;
    public int m_loopIndex;
    public int m_randomRangeNum;
    public FinishCallbackDelegate m_onSubAbilityFinishedCb;
    public List<AbilityWithWeight> m_probList;
    public FP m_cooldown;

    public FinishCallbackDelegate onSubAbilityFinishedCb
    {
        [Rva(0xfbd090)] get { return m_onSubAbilityFinishedCb??=_OnSubAbilityFinished; }
    }
    public bool isConfigurableProb
    {
        [Rva(0xfbcf60)] get { return _isConfigurableProb; }
    }
    public override Category category
    {
        [Rva(0xfbcdf0)] get { return _category; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfbd160)] get { throw new NoImpl(0xfbd160); }
    }
    public bool isRandom
    {
        [Rva(0xfbcfc0)] get { return _selectMethod == AbilityRandomGroup.SelectMethod.Random; }
    }
    public override FP cooldown
    {
        [Rva(0xfbce50)] get { if(_timeMode!=AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED)return m_cooldown;if(owner==null)return (FP)0;return owner.attackTime; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfbcd90)] get { return false; }
    }
    public bool needUpdateAttackTime
    {
        [Rva(0xfbd020)] get { throw new NoImpl(0xfbd020); }
    }
    [Rva(0xfbb350)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfbb480)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfbb3b0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfbb420)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfbbbf0)] public override void Reset() { base.Reset();m_loopIndex=0;if(blackboard!=null&&blackboard.Count!=0)m_randomRangeNum=blackboard.GetIntOrDefault("random_range_num",0,true);if(_abilities!=null&&_abilities.Length!=0)m_randomRangeNum=m_randomRangeNum==0?_abilities.Length:Math.Min(m_randomRangeNum,_abilities.Length); }
    [Rva(0xfbaec0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_loopIndex=0;if(_abilities==null||_abilities.Length==0)m_cooldown=(FP)0f;else{for(int i=0;i<_abilities.Length;i++){var child=_abilities[i];var o=options;o.signalId=string.Format("{0}.{1}",options.signalId,i+1);child.SetData(owner,o);}_UpdateCooldownFromSubAbility();if(_selectAllAtLeastOnce)m_remainingAbilities=new List<Ability>(_abilities);}if(!_isConfigurableProb||options.blackboard==null)return;m_probList.Clear();for(int i=0;i<_probKeyList.Count;i++){var key=string.IsNullOrEmpty(_probKeyList[i])?"prob":_probKeyList[i];m_probList.Add(new AbilityWithWeight{ability=_abilities[i],weightValue=options.blackboard.GetFloatOrDefault(key,1f,true)});} }
    [Rva(0xfbbd80)] public override void UpdateBlackboard(Blackboard extraBlackboard) { throw new NoImpl(0xfbbd80); }
    [Rva(0xfbc7d0)] public Ability _SelectAllAbilitiesAtLeastOnce() { if(_abilities==null||_abilities.Length==0||m_remainingAbilities==null||m_remainingAbilities.Count==0)return null;m_abilityGroupThisTime.Clear();for(int i=0;i<m_randomRangeNum;i++)if(m_remainingAbilities.Contains(_abilities[i]))m_abilityGroupThisTime.Add(_abilities[i]);if(m_abilityGroupThisTime.Count==0)return null;var a=BattleController.randomImp.Uniform(m_abilityGroupThisTime);m_remainingAbilities.Remove(a);if(m_remainingAbilities.Count==0)m_remainingAbilities.AddRange(_abilities);return a; }
    [Rva(0xfbc090)] public Ability _SelectAbilityDifferentFromLastOne() { if(_abilities==null||_abilities.Length==0)return null;if(firstAttack)m_lastCastAbilitySinceFirstAttack=(Ability)null;m_abilityGroupThisTime.Clear();for(int i=0;i<m_randomRangeNum;i++)if(m_lastCastAbilitySinceFirstAttack.Lock()==null||m_lastCastAbilitySinceFirstAttack.Lock()!=_abilities[i])m_abilityGroupThisTime.Add(_abilities[i]);if(m_abilityGroupThisTime.Count==0)return null;var a=BattleController.randomImp.Uniform(m_abilityGroupThisTime);m_lastCastAbilitySinceFirstAttack=a;return a; }
    [Rva(0xfbc5b0)] public Ability _SelectAbilityForRandom() { if(_abilities==null||_abilities.Length==0)return null;var a=_abilities[BattleController.randomImp.Range(0,m_randomRangeNum)];m_lastCastAbilitySinceFirstAttack=a;return a; }
    [Rva(0xfbc3a0)] public Ability _SelectAbilityForRandomWithConfigurableProb() { if(_abilities==null||_abilities.Length==0)return null;var a=BattleController.randomImp.UniformWithWeight(m_probList).ability;m_lastCastAbilitySinceFirstAttack=a;return a; }
    [Rva(0xfbaaa0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { RegisterFinishCallbackOnce(finishCb);if(_abilities!=null&&_abilities.Length!=0){var child=_GetAbilityInternal();if(child!=null&&child.isReady&&child.CastToTarget(target,onSubAbilityFinishedCb,firstAttack)){StartCastingInternal();ResetCooldown(true);return true;}ClearFinishCallbackOnce();}return false; }
    [Rva(0xfba900)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xfba900); }
    [Rva(0xfbbeb0)] public Ability _GetAbilityInternal() { if(_selectMethod==SelectMethod.Random){if(_isConfigurableProb)return _SelectAbilityForRandomWithConfigurableProb();if(_selectAllAtLeastOnce)return _SelectAllAbilitiesAtLeastOnce();if(_diffFromLastOneIfNotFirst)return _SelectAbilityDifferentFromLastOne();return _SelectAbilityForRandom();}if(_selectMethod==SelectMethod.Loop&&_abilities!=null&&_abilities.Length!=0){m_loopIndex=(m_loopIndex+1)%m_randomRangeNum;return _abilities[m_loopIndex];}return null; }
    [Rva(0xfbac30)] public override void DoAttach(Entity owner) { base.DoAttach(owner);for(int i=0;i<_abilities.Length;i++)_abilities[i].Attach(owner);if(_updateCooldownAfterSubAbilitiesAttached){_UpdateCooldownFromSubAbility();m_cooldownTimer.ResetButKeepPastTime(cooldown);}OnAttackTimeChanged(cooldown); }
    [Rva(0xfbade0)] public override void DoDetach() { base.DoDetach();for(int i=0;i<_abilities.Length;i++)_abilities[i].Detach(); }
    [Rva(0xfbb960)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfbb960); }
    [Rva(0xfbb8d0)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfbb8d0); }
    [Rva(0xfbb720)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(_alsoInterruptCurrentSubAbility&&reason==FinishReason.INTERRUPTED){foreach(var a in _abilities)a.InterruptIfNot();}if(_clearInternalCooldownWhenFinish)for(int i=0;i<_abilities.Length;i++)_abilities[i].ResetCooldown(false); }
    [Rva(0xfbb640)] public override void OnAttackTimeChanged(FP newValue) { if(_clearInternalCooldownWhenFinish&&_timeMode==AbstractAnimatedAbility.TimeMode.FROM_ATTACK_SPEED){m_cooldown=newValue;m_cooldownTimer.ResetButKeepProgress(newValue);} }
    [Rva(0xfbca80)] public void _UpdateCooldownFromSubAbility() { m_cooldown=_abilities==null||_abilities.Length==0?(FP)0f:_abilities[_coolDownAbilityIndex].cooldown; }
    [Rva(0xfbbfd0)] public void _OnSubAbilityFinished(Ability ability, FinishReason reason, bool resetCd) { FinishIfNot(reason,resetCd); }
    [Rva(0xfbb9f0)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xfbb9f0); }
    [Rva(0xfbb510)] public override bool InterruptIfNot() { if(m_lastCastAbilitySinceFirstAttack.Lock()!=null&&m_lastCastAbilitySinceFirstAttack.Lock().isCasting)m_lastCastAbilitySinceFirstAttack.Lock().InterruptIfNot();return FinishIfNot(FinishReason.INTERRUPTED,false); }
    [Rva(0xfbcba0)] public AbilityRandomGroup() { throw new NoImpl(0xfbcba0); }

    public enum SelectMethod
    {
        Random = 0,
        Loop = 1,
    }

    public partial struct AbilityWithWeight : IItemWithWeight
    {
        public Ability ability;

        public float weightValue { get; set; }
    }
}
