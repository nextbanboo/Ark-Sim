using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class AdvancedCompoundToggleChecker : ToggleablePassiveBuffAbility.Checker
{
    public bool _isInitToggled;
    public bool _disableWhenAttack;
    public bool _disableWhenBlocked;
    public bool _disableWhenInAttackState;
    public bool _disableWhenInCombatState;
    public bool _disableWhenOutputHeal;
    public bool _disableWhenTakeDamage;
    public bool _disableWhenAppliedModifier;
    public bool _disableWhenAppliedDamageModifier;
    public bool _disableWhenMoving;
    public float _restoreDelay;
    public bool _disableDuringReborn;
    public float m_restoreDelay;

    public bool disableWhenAppliedModifier
    {
        [Rva(0xfeb370)] get { return _disableWhenAppliedModifier; }
    }
    public override float restoreDelay
    {
        [Rva(0xfeb3d0)] get { return m_restoreDelay; }
    }
    [Rva(0xfea1b0)] public override void LoadData(Blackboard blackboard) { m_restoreDelay=blackboard==null?0f:blackboard.GetFloatOrDefault("delay",_restoreDelay,false); }
    [Rva(0xfea260)] public override void OnAttached() { owner.eventPool.On((Entity.Event)0xe,_OnOutputDamage);owner.eventPool.On((Entity.Event)0xb,_OnOutputHeal);owner.eventPool.On((Entity.Event)0xc,_OnTakeDamage);owner.eventPool.On((Entity.Event)10,_OnAppliedModifier); }
    [Rva(0xfea4c0)] public override void OnDetached() { owner.eventPool.Remove((Entity.Event)0xe,_OnOutputDamage);owner.eventPool.Remove((Entity.Event)0xb,_OnOutputHeal);owner.eventPool.Remove((Entity.Event)0xc,_OnTakeDamage);owner.eventPool.Remove((Entity.Event)10,_OnAppliedModifier); }
    [Rva(0xfea150)] public override bool CheckInitialToggled() { return _isInitToggled; }
    [Rva(0xfea720)] public override void OnTick(FP deltaTime) { var u=owner as Unit;if(_disableDuringReborn&&(object)u!=null&&u.isInRebornState){if(toggled&&!SetToggledInternal(false,false))UpdateNextActiveTime();return;}if((object)u!=null&&(_disableWhenBlocked&&u.isInCombat||_disableWhenInAttackState&&u.isInAttackState||_disableWhenInCombatState&&u.isInCombatState||_disableWhenMoving&&u.isMovingBySelf)){if(!SetToggledInternal(false,false))UpdateNextActiveTime();return;}if(!toggled&&BattleController.fixedPlayTime>=nextActiveTime&&!SetToggledInternal(true,false))UpdateNextActiveTime(); }
    [Rva(0xfeaf20)] public void _OnOutputDamage(object arg) { if(owner.alive&&_disableWhenAttack&&!SetToggledInternal(false,false))UpdateNextActiveTime(); }
    [Rva(0xfeaff0)] public void _OnOutputHeal(object arg) { if(!owner.alive||!_disableWhenOutputHeal)return;var m=(Modifier)arg;if(m.isHeal&&!SetToggledInternal(false,false))UpdateNextActiveTime(); }
    [Rva(0xfeb200)] public void _OnTakeDamage(object arg) { if(owner.alive&&_disableWhenTakeDamage&&!SetToggledInternal(false,false))UpdateNextActiveTime(); }
    [Rva(0xfeacc0)] public void _OnAppliedModifier(object arg) { if(!owner.alive||!_disableWhenAppliedModifier)return;var m=(Modifier)arg;if(_disableWhenAppliedDamageModifier&&(!m.isDamage||m.realDelta==(FP)0))return;if(!SetToggledInternal(false,false))UpdateNextActiveTime(); }
    [Rva(0xfeb2d0)] public AdvancedCompoundToggleChecker() { _isInitToggled=true; }
}
