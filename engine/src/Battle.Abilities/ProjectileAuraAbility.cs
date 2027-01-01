using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProjectileAuraAbility : AbilityStandard
{
    public string[] _effects;
    public ProjectileValidator _projectileValidator;
    public HashSet<ObjectPtr<Projectile>> m_projectiles;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public List<ObjectPtr<Projectile>> m_invalidProjectiles;
    public Range m_range;

    public HashSet<ObjectPtr<Projectile>> projectiles
    {
        [Rva(0xfe2930)] get { return m_projectiles; }
    }
    public override FP cooldown
    {
        [Rva(0xfe28b0)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0xfe2850)] get { throw new NoImpl(0xfe2850); }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0xfe2a10)] get { throw new NoImpl(0xfe2a10); }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0xfe2990)] get { throw new NoImpl(0xfe2990); }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0xfe27f0)] get { return false; }
    }
    [Rva(0xfe15a0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0xfe1670)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xfe1610)] public override IList<BuffData> GetPassiveBuffs() { return null; }
    [Rva(0xfe1540)] public override IList<BuffData> GetActiveBuffs() { return null; }
    [Rva(0xfe1980)] public override IEnumerator OnWaitForPreDelay() { throw new NoImpl(0xfe1980); }
    [Rva(0xfe18f0)] public override IEnumerator OnWaitForPostDelay() { throw new NoImpl(0xfe18f0); }
    [Rva(0xfe1a10)] public override void Reset() { base.Reset();m_projectiles.Clear(); }
    [Rva(0xfe1230)] public override void DoSetData(Entity owner, Options options) { throw new NoImpl(0xfe1230); }
    [Rva(0xfe0e00)] public override void DoAttach(Entity owner) { base.DoAttach(owner);_ClearEffects();if(_effects.Length!=0){m_effects??=new();foreach(var fx in _effects)m_effects.Add(BattleController.instance.CreateEffect(fx,owner,owner,1f));} }
    [Rva(0xfe1040)] public override void DoDetach() { base.DoDetach();foreach(var p in m_projectiles)if(p.isValid)_DoProjectileExit(p.Lock());m_projectiles.Clear();_ClearEffects(); }
    [Rva(0xfe1490)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xfe1490); }
    [Rva(0xfe0d70)] public override void Awake() { base.Awake();m_range=GetComponent<Range>(); }
    [Rva(0xfe1700)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);_CheckProjectilesInAura();_CheckProjectileValid();for(int i=0;i<(m_behaviours?.Length??0);i++)if(m_behaviours[i] is ProjectileAuraBehaviour b)b.OnTick(deltaTime); }
    [Rva(0xfe2150)] public void _ClearEffects() { if(m_effects==null)return;for(int i=0;i<m_effects.Count;i++)if(m_effects[i].isValid)m_effects[i].Lock().FinishMe(false);m_effects.Clear(); }
    [Rva(0xfe1e10)] public void _CheckProjectilesInAura() { foreach(var p in BattleController.instance.objectManager.projectiles){if(!_projectileValidator.VerifyTarget(owner,p))continue;bool inside=m_range.CheckTargetIn(p);if(m_projectiles.Contains(p)){if(!inside){_DoProjectileExit(p);m_projectiles.Remove(p);}}else if(inside){_DoProjectileEnter(p);m_projectiles.Add(p);}} }
    [Rva(0xfe1aa0)] public void _CheckProjectileValid() { foreach(var p in m_projectiles)if(!p.isValid)m_invalidProjectiles.Add(p);foreach(var p in m_invalidProjectiles){_DoProjectileExit(p.Lock());m_projectiles.Remove(p);}m_invalidProjectiles.Clear(); }
    [Rva(0xfe2300)] public void _DoProjectileEnter(Projectile projectile) { if(projectile==null)return;for(int i=0;i<CollectionExtensions.SafeCount(m_behaviours);i++)if(m_behaviours[i] is ProjectileAuraBehaviour b&&b!=null)b.OnProjectileEnter(projectile); }
    [Rva(0xfe24f0)] public void _DoProjectileExit(Projectile projectile) { if(projectile==null)return;for(int i=0;i<CollectionExtensions.SafeCount(m_behaviours);i++)if(m_behaviours[i] is ProjectileAuraBehaviour b&&b!=null)b.OnProjectileExit(projectile); }
    [Rva(0xfe26e0)] public ProjectileAuraAbility() { throw new NoImpl(0xfe26e0); }

    public partial class ProjectileAuraBehaviour : Behaviour
    {
        [Rva(0xfe2b30)] public virtual void OnTick(FP deltaTime) { return; }
        [Rva(0xfe2a70)] public virtual void OnProjectileEnter(Projectile projectile) {  }
        [Rva(0xfe2ad0)] public virtual void OnProjectileExit(Projectile projectile) {  }
        [Rva(0xfe2b90)] public ProjectileAuraBehaviour() { throw new NoImpl(0xfe2b90); }
    }
}
