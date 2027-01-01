using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class NextAttackOrCombatSkill : BasicSkill
{
    public TargetTrigger _trigger;

    public TargetTrigger trigger
    {
        [Rva(0x9ed070)] get { return _trigger; }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0x9ecf30)] get { throw new NoImpl(0x9ecf30); }
    }
    public abstract bool CheckIfToModify(Ability atkOrCbt, bool isCombat);
    public abstract void ApplyModification();
    public abstract bool CancelAfterAttack(Ability atkOrCbt, bool isCombat, Ability.FinishReason reason);
    [Rva(0x9ec570)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { base.AssignData(data,owner,externalBlackboard,modifier);if(_trigger!=null)_trigger.Reset(owner,ability); }
    [Rva(0x9ecb00)] public override bool OnBeforeAttack(Ability oldAbility, bool isCombat) { if(CheckIfToModify(oldAbility,isCombat) && data.skillType==SkillType.AUTO && IsAvailable(PlayerSide.DEFAULT) && (_trigger==null || _trigger.Search(true))){UseSkill(owner.playerSide);ability.ResetCooldown(false);}return true; }
    [Rva(0x9ece60)] public override bool UseSkill(PlayerSide operationSide) { return Cast(null,operationSide); }
    [Rva(0x9ec720)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { if(!ReduceSp(data.spCost))return false;ApplyModification();return true; }
    [Rva(0x9ec960)] public override void OnAfterAttack(Ability oldAbility, bool isCombat, Ability.FinishReason reason) { base.OnAfterAttack(oldAbility,isCombat,reason);if(CancelAfterAttack(oldAbility,isCombat,reason))UpdateSpRecovery(); }
    [Rva(0x9ecca0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(data.skillType==SkillType.AUTO && ability.isReadyIgnoreAttachAndCooldown && CanAutoCastOnTick() && trigger!=null && trigger.Search(false))OnAutoCastTriggeredOnTick(); }
    [Rva(0x9ec6c0)] public virtual bool CanAutoCastOnTick() { return true; }
    [Rva(0x9eca60)] public virtual void OnAutoCastTriggeredOnTick() { UseSkill(owner.playerSide); }
    [Rva(0x9ec810)] public virtual void DoTick() { throw new NoImpl(0x9ec810); }
    [Rva(0x9eced0)] public NextAttackOrCombatSkill() { throw new NoImpl(0x9eced0); }
}
