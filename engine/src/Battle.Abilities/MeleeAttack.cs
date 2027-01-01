using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MeleeAttack : AbstractBasicAttack
{
    public DamageType _damageType;
    public DamageType _extraDamageType;
    public bool _alwaysPutIncludeTargetFirst;
    public float m_buffProb;

    public override SourceApplyWay applyWay
    {
        [Rva(0xf80040)] get { return SourceApplyWay.MELEE; }
    }
    public override DamageType damageType
    {
        [Rva(0xf800a0)] get { return _damageType; }
    }
    public override DamageType extraDamageType
    {
        [Rva(0xf80100)] get { return _extraDamageType; }
    }
    [Rva(0xf7faf0)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return ev==Event.ON_SPELL_ON ? m_actions : null; }
    [Rva(0xf7f7e0)] public override bool CheckActiveBuffs(Entity target, IList<BuffData> buffs) { if(!MathUtil.GE(m_buffProb,1f) && !BattleController.randomImp.Dice(m_buffProb)) return false; return base.CheckActiveBuffs(target,buffs); }
    [Rva(0xf7fb70)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf7f9e0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options); if(blackboard!=null)m_buffProb=blackboard.GetFloatOrDefault("buff_prob",1f,false); }
    [Rva(0xf7fc30)] public override bool UpdateTargets(bool updateInputPos) { bool ok=base.UpdateTargets(updateInputPos); if(_alwaysPutIncludeTargetFirst){var target=m_inputTarget.Value.Lock(); if(target!=null && target.alive && m_castTargets.Contains(target) && m_castTargets.Count>1){m_castTargets.Remove(target); m_castTargets.Insert(0,target);}}return ok; }
    [Rva(0xf7fea0)] public MeleeAttack() { throw new NoImpl(0xf7fea0); }
}
