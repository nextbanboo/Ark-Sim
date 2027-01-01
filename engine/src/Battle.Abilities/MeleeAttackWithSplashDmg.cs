using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MeleeAttackWithSplashDmg : MeleeAttack
{
    public float _splashAtkScale;
    public string _splashAtkScaleKey;
    public bool _interruptSpellIfInputTargetDead;
    public BuffData[] _activeBuffsToMainTarget;
    public BuffData[] _activeBuffsToSplashTarget;
    public FP m_atkScaleSplash;
    public List<Torappu.Battle.Action.ActionNode> m_actionsToSplashTargets;

    public TargetSelector splashSelector
    {
        [Rva(0xf7f700)] get { throw new NoImpl(0xf7f700); }
    }
    public override bool useDynamicAttackType
    {
        [Rva(0xf7f780)] get { return true; }
    }
    [Rva(0xf7eb30)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_atkScaleSplash=(FP)_splashAtkScale;if(blackboard!=null){m_atkScaleSplash=(FP)blackboard.GetFloatOrDefault(_splashAtkScaleKey,_splashAtkScale,false);m_atkScaleSplash=TSMath.Max(BattleUtil.MergeScale(m_atkScaleSplash,m_atkScale),(FP)0);}m_actionsToSplashTargets.Clear();if(extraDamageType!=0){m_actionsToSplashTargets.Add(CreateDamagetNodeToSplashTarget(extraDamageType,m_atkScaleSplash));m_actionsToSplashTargets.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());}m_actionsToSplashTargets.Add(CreateDamagetNodeToSplashTarget(damageType,m_atkScaleSplash));if(m_elementDamageType!=0&&m_epDamageRatio>(FP)0){m_actionsToSplashTargets.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());m_actionsToSplashTargets.Add(CreateElementDamageNode(m_elementDamageType,m_epDamageRatio));} }
    [Rva(0xf7e8c0)] public override Torappu.Battle.Action.Nodes.ApplyDamage CreateDamageNode(DamageType damageType, FP atkScale) { var d=base.CreateDamageNode(damageType,atkScale);d.SetSharedFlag(Modifier.SharedFlagIndex.APPLY_TO_HAMMER_SUBCLASS_MAIN_TARGET);return d; }
    [Rva(0xf7e980)] public virtual Torappu.Battle.Action.Nodes.ApplyDamage CreateDamagetNodeToSplashTarget(DamageType damageType, FP atkScale) { var d=base.CreateDamageNode(damageType,atkScale);d.SetSharedFlag(Modifier.SharedFlagIndex.APPLY_TO_HAMMER_SUBCLASS_SPLASH_TARGET);return d; }
    [Rva(0xf7f150)] public virtual IList<BuffData> GetActiveBuffsToMainTarget() { return _activeBuffsToMainTarget; }
    [Rva(0xf7f1b0)] public virtual IList<BuffData> GetActiveBuffsToSplashTarget() { return _activeBuffsToSplashTarget; }
    [Rva(0xf7ef30)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xf7ef30); }
    [Rva(0xf7ea40)] public override bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(_interruptSpellIfInputTargetDead&&!BattleUtil.ValidAndAlive(m_inputTarget.Value))return false;return base.DoCastOnTargets(actions,buffs,attachments); }
    [Rva(0xf7f2f0)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(target!=m_inputTarget.Value.Lock())base.OnCastOnTarget(target,m_actionsToSplashTargets,_activeBuffsToSplashTarget,attachments);else base.OnCastOnTarget(target,GetEventActions(Event.ON_SPELL_ON),_activeBuffsToMainTarget,attachments); }
    [Rva(0xf7f0d0)] public IList<Torappu.Battle.Action.ActionNode> GetActionsToSplashTarget(Event ev) { throw new NoImpl(0xf7f0d0); }
    [Rva(0xf7f210)] public virtual bool IsMainTarget(Entity target) { throw new NoImpl(0xf7f210); }
    [Rva(0xf7f5b0)] public MeleeAttackWithSplashDmg() { throw new NoImpl(0xf7f5b0); }
}
