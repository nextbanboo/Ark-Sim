using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ActiveAbilityWrapper : EasyToStartAbility
{
    public Ability[] _wrappedAbilities;
    public bool _isInfinity;
    public string _durationKey;
    public float _preDelay;
    public bool _enableUpdateCooldown;
    public FP m_lifeTime;

    public override FP cooldown
    {
        [Rva(0xfc2b70)] get { return m_lifeTime; }
    }
    public override Category category
    {
        [Rva(0xfc2b10)] get { return Category.ACTIVE; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfc2e20)] get { return SelectTargetSource.FROM_OWNER; }
    }
    public override bool isAffecting
    {
        [Rva(0xfc2bd0)] get { return base.isAffecting || !m_cooldownTimer.isReady; }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0xfc2d10)] get { throw new NoImpl(0xfc2d10); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfc2ab0)] get { return false; }
    }
    public override bool allowNoTarget
    {
        [Rva(0xfc2a50)] get { return true; }
    }
    public override FP preDelay
    {
        [Rva(0xfc2c80)] get { return (FP)_preDelay; }
    }
    [Rva(0xfc25b0)] public override void StopAffect() { base.StopAffect();if(owner!=null){for(int i=0,n=_wrappedAbilities?.Length??0;i<n;i++)_wrappedAbilities[i].Detach();}FinishIfNot((FinishReason)0,true);ResetCooldown(false); }
    [Rva(0xfc2180)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfc2250)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfc2760)] public override void UpdateCooldown(FP newPeriod, bool waitFirstPeriod, bool keepPassedTime) { throw new NoImpl(0xfc2760); }
    [Rva(0xfc21f0)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfc20a0)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfc1f20)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);for(int i=0,n=_wrappedAbilities?.Length??0;i<n;i++)_wrappedAbilities[i].SetData(owner,options);m_lifeTime=_GetLifeTime(); }
    [Rva(0xfc2100)] public override FP GetDuration() { return cooldown; }
    [Rva(0xfc23f0)] public override bool OnSpellStart() { var e=owner;if(e==null){FinishIfNot((FinishReason)2,false);return false;}for(int i=0,n=_wrappedAbilities?.Length??0;i<n;i++)_wrappedAbilities[i].Attach(e);m_lifeTime=_GetLifeTime();UpdateCooldown(true);OnEvent(Event.ON_SPELL_ON,false);return true; }
    [Rva(0xfc22e0)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);for(int i=0,n=_wrappedAbilities?.Length??0;i<n;i++)_wrappedAbilities[i].Detach(); }
    [Rva(0xfc2840)] public FP _GetLifeTime() { if(_isInfinity)return Consts.INFINITY_TIME;if(blackboard==null)return FP.Zero;return (FP)blackboard.GetFloatOrDefault(string.IsNullOrEmpty(_durationKey)?"duration":_durationKey,0f,true); }
    [Rva(0xfc29c0)] public ActiveAbilityWrapper() { throw new NoImpl(0xfc29c0); }
}
