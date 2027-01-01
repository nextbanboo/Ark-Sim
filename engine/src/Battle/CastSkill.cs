using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastSkill : BasicSkill
{
    public TargetTrigger _trigger;
    public bool _switchToState;
    public bool _uninterruptibleOnAbilityPredelay;
    public bool _canSwitchDuringBorn;
    public bool _canCastDuringBorn;
    public bool _checkHasTargetBeforeDoCast;
    public bool _useTriggerInManualMode;
    public bool _allowNoTarget;
    public bool _shouldCastLikeAttack;
    public bool _isRemoteControlled;
    public bool _hideRangeToShow;
    public bool _forceToShowRange;
    public bool _forceUseBaseShowRange;
    public TargetSelector _rangeToShow;
    public bool _recoverSpIfNoTarget;
    public bool _resetAbilityCooldownWhenCastEnd;
    public bool _onlyAvailableWhenTokenValid;
    public bool _hasUniStackColor;
    public bool _skipSpCheckInSkillState;
    public static int MIN_STACK_COUNT_TO_CHANGE_COLOR;
    public bool m_hideRangeToShow;
    public bool m_manualTriggerOnly;
    public ObjectPtr<Entity> m_explicitInputTarget;
    public bool m_hasExplicitInputTargetRequest;

    public bool NotHideRangeToShow
    {
        [Rva(0x9d3ea0)] get { return m_hideRangeToShow == false; }
    }
    public bool switchToState
    {
        [Rva(0x9d49a0)] get { return _switchToState; }
    }
    public bool manualTriggerOnly
    {
        [Rva(0x9d42a0)] get { return m_manualTriggerOnly; }
    }
    public override bool spEnough
    {
        [Rva(0x9d47a0)] get { return (_skipSpCheckInSkillState && owner!=null && owner.isInSkillState) || base.spEnough; }
    }
    public override bool forceToShowRange
    {
        [Rva(0x9d4080)] get { throw new NoImpl(0x9d4080); }
    }
    public override bool stateUninterruptible
    {
        [Rva(0x9d4890)] get { return _uninterruptibleOnAbilityPredelay && ability.isPredelay; }
    }
    public override bool shouldCastLikeAttack
    {
        [Rva(0x9d44c0)] get { return _shouldCastLikeAttack; }
    }
    public override bool shouldChangeToChargeColor
    {
        [Rva(0x9d4540)] get { throw new NoImpl(0x9d4540); }
    }
    public override bool isRemoteControlled
    {
        [Rva(0x9d4220)] get { return _isRemoteControlled; }
    }
    public override bool forceUseBaseShowRange
    {
        [Rva(0x9d4110)] get { return _forceUseBaseShowRange; }
    }
    public override bool canCastCheck
    {
        [Rva(0x9d3f20)] get { if(_trigger!=null && !_trigger.Search(false))return false;return !isInChant; }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0x9d4320)] get { throw new NoImpl(0x9d4320); }
    }
    public override bool isAvailableToShowStackCount
    {
        [Rva(0x9d4190)] get { throw new NoImpl(0x9d4190); }
    }
    [Rva(0x9d2930)] public override bool IsAvailable(PlayerSide operationSide) { return !isUsedUp && ability.isReady && base.IsAvailable(operationSide) && (!_onlyAvailableWhenTokenValid || _IsTokenValid()); }
    [Rva(0x9d3990)] public bool _IsTokenValid() {
        using (GenericListPool<Entity>.Get(out var tokens))
        {
            m_owner.FetchTokenOrHost(128, tokens, null);
            return tokens.Count > 0;
        }
    }
    [Rva(0x9d20e0)] public override bool CanTriggerWithReason(SkillTriggerReason triggerReason) { return base.CanTriggerWithReason(triggerReason) && (triggerReason!=SkillTriggerReason.Remote || !m_manualTriggerOnly); }
    [Rva(0x9d37a0)] public bool _CanOnlyBeTriggeredWhenManual() { return m_manualTriggerOnly; }
    [Rva(0x9d1fc0)] public override bool CanCastCheckBeforeStart() { return !_checkHasTargetBeforeDoCast || _trigger==null || _trigger.Search(false); }
    [Rva(0x9d2e70)] public override void OnInit() { base.OnInit();if(_trigger!=null) _trigger.Reset(owner,ability);if(_rangeToShow!=null) _rangeToShow.Reset(owner,ability,null);if(!m_ability.isAttached) ability.Attach(owner); }
    [Rva(0x9d1e50)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,externalBlackboard,modifier);if(_trigger!=null) _trigger.SetData(blackboard);m_hideRangeToShow=_hideRangeToShow; }
    [Rva(0x9d2210)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(!m_owner.alive || !spEnough){_ClearExplicitInputTargetRequest();return false;}bool requested=m_hasExplicitInputTargetRequest;Entity chosen=null;if(requested && m_explicitInputTarget!=(Entity)null && m_explicitInputTarget.isValid)chosen=m_explicitInputTarget.Lock();_ClearExplicitInputTargetRequest();if(_useTriggerInManualMode && _trigger!=null)_trigger.Search(true);bool ok;if(requested){if(chosen!=null)ok=ability.CastToTarget(chosen,finishCb,true);else ok=ability.allowNoTarget && ability.CastDirectly(finishCb,true);}else if(_checkHasTargetBeforeDoCast && _trigger!=null && _trigger.target==null)ok=false;else if(_trigger!=null && _trigger.target!=null)ok=ability.CastToTarget(_trigger.target,finishCb,true);else if(!_allowNoTarget && _trigger!=null && _trigger.target==null)ok=false;else ok=ability.CastDirectly(finishCb,true);if(ok){ReduceSp(data.spCost);return true;}BattleController.PlayAudioAtPos("ON_SKILL_FAILED",data.skillId,owner.worldPosition,owner);return false; }
    [Rva(0x9d2af0)] public override void OnCastFinish(Ability ability, Ability.FinishReason reason, bool resetCd) { base.OnCastFinish(ability,reason,resetCd); if (_recoverSpIfNoTarget && reason==Ability.FinishReason.TARGET_DEAD && ability.CheckAtPreCastPhase()) {int n=data.spCost;if(n!=0 && owner!=null){var m=Modifier.NewSp((FP)n,owner,owner);m.SetSharedFlag(4);owner.ApplyModifier(ref m,true);}} if (_resetAbilityCooldownWhenCastEnd) ability.ResetCooldown(false); }
    [Rva(0x9d3540)] public override bool UseSkill(PlayerSide operationSide) { if(!_switchToState) {if(!_canCastDuringBorn && owner.CheckIsBornState()) return false; if(!IsAvailable(operationSide)) return false; if(DoCast(null,operationSide)){OnCastSucceed();return true;} int n=m_behaviours?.Length??0;for(int i=0;i<n;i++)m_behaviours[i].OnCastFailed();return false;} if(!isInChant){cachedOperationSide=operationSide;if(!_canSwitchDuringBorn && owner.CheckIsBornState())return false;owner.SwitchToSkillState();return true;}if(m_chantBehavior!=null && m_chantBehavior.isInExtraChant)DoStartSkill();else owner.SwitchOutFromSkillState();return true; }
    [Rva(0x9d3300)] public bool UseAutoSkillToTarget(Entity inputTarget, PlayerSide operationSide) { throw new NoImpl(0x9d3300); }
    [Rva(0x9d2a60)] public override void OnCastFailedInSkillState() { if (m_hasExplicitInputTargetRequest) _ClearExplicitInputTargetRequest(); base.OnCastFailedInSkillState(); }
    [Rva(0x9d28b0)] public override void InterruptIfNot() { _ClearExplicitInputTargetRequest();base.InterruptIfNot(); }
    [Rva(0x9d38e0)] public void _ClearExplicitInputTargetRequest() { m_explicitInputTarget=(Entity)null; m_hasExplicitInputTargetRequest=false; }
    [Rva(0x9d30a0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(m_owner.alive && data.skillType==SkillType.AUTO && IsAvailable(PlayerSide.DEFAULT) && canCastCheck) UseSkill(owner.playerSide); }
    [Rva(0x9d3b50)] public void _RecoverSp(int delta) { throw new NoImpl(0x9d3b50); }
    [Rva(0x9d3820)] public bool _CheckIfSkillStateUninterruptible() { throw new NoImpl(0x9d3820); }
    [Rva(0x9d2820)] public void ForceHideRangeToShow(bool hide) { m_hideRangeToShow = hide; }
    [Rva(0x9d3220)] public void SetManualTriggerOnly(bool manual) { m_manualTriggerOnly = manual; }
    [Rva(0x9d3dd0)] public CastSkill() { throw new NoImpl(0x9d3dd0); }
    static CastSkill() { } // .cctor 0x9d3d90: static data is imported from original memory
}
