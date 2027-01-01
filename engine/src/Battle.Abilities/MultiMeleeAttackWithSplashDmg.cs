using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MultiMeleeAttackWithSplashDmg : MultiMeleeAttack
{
    public float _splashAtkScale;
    public string _splashAtkScaleKey;
    public BuffData[] _activeBuffsToMainTarget;
    public BuffData[] _activeBuffsToSplashTarget;
    public FP m_atkScaleSplash;
    public List<Torappu.Battle.Action.ActionNode> m_actionsToSplashTargets;

    public TargetSelector splashSelector
    {
        [Rva(0xf82b80)] get { throw new NoImpl(0xf82b80); }
    }
    public FP atkScaleSplash
    {
        [Rva(0xf82b20)] get { return m_atkScaleSplash; }
    }
    public override bool useDynamicAttackType
    {
        [Rva(0xf82c00)] get { return true; }
    }
    [Rva(0xf81ae0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_atkScaleSplash=(FP)_splashAtkScale;if(blackboard!=null){m_atkScaleSplash=(FP)blackboard.GetFloatOrDefault(_splashAtkScaleKey,_splashAtkScale,false);m_atkScaleSplash=TSMath.Max(BattleUtil.MergeScale(m_atkScaleSplash,m_atkScale),(FP)0);}m_actionsToSplashTargets.Clear();if(extraDamageType!=0){m_actionsToSplashTargets.Add(CreateDamagetNodeToSplashTarget(extraDamageType,m_atkScaleSplash));m_actionsToSplashTargets.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());}m_actionsToSplashTargets.Add(CreateDamagetNodeToSplashTarget(damageType,m_atkScaleSplash));if(m_elementDamageType!=0&&m_epDamageRatio>(FP)0){m_actionsToSplashTargets.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());m_actionsToSplashTargets.Add(CreateElementDamageNode(m_elementDamageType,m_epDamageRatio));}if(_refreshInputTargetTrigger is not null)_refreshInputTargetTrigger.Reset(owner,this); }
    [Rva(0xf81960)] public override Torappu.Battle.Action.Nodes.ApplyDamage CreateDamageNode(DamageType damageType, FP atkScale) { var d=base.CreateDamageNode(damageType,atkScale);d.SetSharedFlag(Modifier.SharedFlagIndex.APPLY_TO_HAMMER_SUBCLASS_MAIN_TARGET);return d; }
    [Rva(0xf81a20)] public virtual Torappu.Battle.Action.Nodes.ApplyDamage CreateDamagetNodeToSplashTarget(DamageType damageType, FP atkScale) { var d=base.CreateDamageNode(damageType,atkScale);d.SetSharedFlag(Modifier.SharedFlagIndex.APPLY_TO_HAMMER_SUBCLASS_SPLASH_TARGET);return d; }
    [Rva(0xf82150)] public virtual IList<BuffData> GetActiveBuffsToMainTarget() { return _activeBuffsToMainTarget; }
    [Rva(0xf821b0)] public virtual IList<BuffData> GetActiveBuffsToSplashTarget() { return _activeBuffsToSplashTarget; }
    [Rva(0xf81f30)] public override void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xf81f30); }
    [Rva(0xf82350)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if (target != null && m_inputTarget.Value.isValid && target == m_inputTarget.Value.Lock()) base.OnCastOnTarget(target, GetEventActions((Event)4), GetActiveBuffsToMainTarget(), attachments); else base.OnCastOnTarget(target, m_actionsToSplashTargets, GetActiveBuffsToSplashTarget(), attachments); }
    [Rva(0xf820d0)] public IList<Torappu.Battle.Action.ActionNode> GetActionsToSplashTarget(Event ev) { throw new NoImpl(0xf820d0); }
    [Rva(0xf82210)] public virtual bool IsMainTarget(Entity target) { throw new NoImpl(0xf82210); }
    [Rva(0xf815a0)] public override bool CheckAnotherSpell(int spellCnt) { if(_refreshTimesOnCheckAnotherSpell&&blackboard!=null&&blackboard.TryGetInt("times",out int n))m_additionalTimes=Math.Max(0,n-1);if(_refreshInputTargetOnCheckSpell){var t=_refreshInputTargetTrigger;if(t==null&&owner is Unit u)t=u.attackTrigger;if(t!=null){t.Search(false);if(t.target==null){m_inputTarget=new KeyValuePair<Vector2,ObjectPtr<Entity>>(Vector2.zero,(Entity)null);if(!allowNoTarget)return false;}else m_inputTarget=new KeyValuePair<Vector2,ObjectPtr<Entity>>(t.target.mapPosition,t.target);}}return spellCnt<=m_additionalTimes; }
    [Rva(0xf82680)] public override bool UpdateTargets(bool updateInputPos) { if(_refreshInputTargetOnCheckSpell){var t=_refreshInputTargetTrigger;if(t==null&&owner is Unit u)t=u.attackTrigger;if(t!=null){t.Search(false);m_inputTarget=t.target==null?new KeyValuePair<Vector2,ObjectPtr<Entity>>(Vector2.zero,(Entity)null):new KeyValuePair<Vector2,ObjectPtr<Entity>>(t.target.mapPosition,t.target);}}return base.UpdateTargets(updateInputPos); }
    [Rva(0xf82950)] public MultiMeleeAttackWithSplashDmg() { throw new NoImpl(0xf82950); }
}
