using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ReplacementSkill : NextAttackOrCombatSkill, Character.IReplacement
{
    public bool _cancelIfSearchTargetFailed;
    public bool _recoverSpIfTargetDead;
    public TargetSelector _rangeToShow;
    public bool m_isPreRegistered;

    public virtual ReplacementOnTickMode replacementOnTickMode
    {
        [Rva(0x9ed650)] get { return ReplacementOnTickMode.CAST; }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0x9eee60)] get { throw new NoImpl(0x9eee60); }
    }
    [Rva(0x9ee6c0)] public override void OnInit() { base.OnInit();m_isPreRegistered=false;if(_rangeToShow!=null)_rangeToShow.Reset(owner,ability,null); }
    [Rva(0x9ee190)] public override bool OnBeforeAttack(Ability oldAbility, bool isCombat) { if(m_isPreRegistered){if(owner!=null && owner.CheckIsCurrentReplacement(this) && oldAbility==ability){if(IsAvailable(owner.playerSide)){if(ReduceSp(data.spCost)){m_isPreRegistered=false;OnCastSucceed();return true;}OnCastFailedInSkillState();}_CancelPreRegistration();return false;}_CancelPreRegistration();}return base.OnBeforeAttack(oldAbility,isCombat); }
    [Rva(0x9ee7e0)] public override void OnOwnerFinish(Entity.FinishReason reason) { if (m_isPreRegistered) _CancelPreRegistration(); base.OnOwnerFinish(reason); }
    [Rva(0x9ede70)] public override bool CheckIfToModify(Ability atkOrCbt, bool isCombat) { return atkOrCbt!=ability; }
    [Rva(0x9edf40)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(owner!=null && owner.CheckIsCurrentReplacement(this))return false;if(!ReduceSp(data.spCost))return false;ApplyModification();return true; }
    [Rva(0x9ed8b0)] public override void ApplyModification() { Ability old=owner.hasAttack?owner.attack:(owner.hasCombat?owner.combat:null);owner.RegisterReplacement(this);if(old!=null)ability.UpdateCooldownToMatch(old,true);else ability.ResetCooldown(false); }
    [Rva(0x9edd30)] public override bool CancelAfterAttack(Ability atkOrCbt, bool isCombat, Ability.FinishReason reason) { bool result=atkOrCbt==ability;if(result)owner.UnregisterReplacement(this);ability.ResetCooldown(false);return result; }
    [Rva(0x9ee3a0)] public override void OnCastFinish(Ability ability, Ability.FinishReason reason, bool resetCd) { base.OnCastFinish(ability,reason,resetCd);if(_recoverSpIfTargetDead && (int)reason==3 && ability.CheckAtPreCastPhase()){int n=data.spCost;if(n!=0 && owner!=null && owner.CheckIsCurrentReplacement(this)){var m=Modifier.NewSp((FP)n,owner,owner);m.SetSharedFlag(4);owner.ApplyModifier(ref m,true);}} }
    [Rva(0x9ee870)] public bool TryHookSearchTarget(out bool isFound) { if (_trigger == null) { isFound = false; return false; }
        if (!_cancelIfSearchTargetFailed) { isFound = _trigger.Search(false); return true; }
        isFound = _trigger.Search(true);
        if (!isFound) { if (owner != null) owner.UnregisterReplacement(this); m_isPreRegistered = false; }
        return true; }
    [Rva(0x9edab0)] public override bool CanAutoCastOnTick() { switch(replacementOnTickMode){case ReplacementOnTickMode.DISABLED:return false;case ReplacementOnTickMode.PRE_REGISTER:if(m_isPreRegistered){if(owner!=null && owner.CheckIsCurrentReplacement(this))return false;m_isPreRegistered=false;}return owner!=null && IsAvailable(owner.playerSide) && CanPreRegisterReplacementOnTick();default:return true;} }
    [Rva(0x9ee050)] public override void OnAutoCastTriggeredOnTick() { if ((int)replacementOnTickMode == 2) { ApplyModification(); m_isPreRegistered = owner != null && owner.CheckIsCurrentReplacement(this); } else UseSkill(owner.playerSide); }
    [Rva(0x9edca0)] public virtual bool CanPreRegisterReplacementOnTick() { throw new NoImpl(0x9edca0); }
    [Rva(0x9eeb60)] public void _RecoverSp(int delta) { throw new NoImpl(0x9eeb60); }
    [Rva(0x9eea70)] public void _CancelPreRegistration() { throw new NoImpl(0x9eea70); }
    [Rva(0x9eedb0)] public ReplacementSkill() { throw new NoImpl(0x9eedb0); }

    public enum ReplacementOnTickMode
    {
        CAST = 0,
        DISABLED = 1,
        PRE_REGISTER = 2,
    }
}
