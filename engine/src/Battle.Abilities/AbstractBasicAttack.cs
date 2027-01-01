using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class AbstractBasicAttack : AbstractAnimatedAbility
{
    public float _atkScale;
    public string _atkScaleKey;
    public Modifier.SourceAttackType _attackType;
    public ElementType _elementDamageType;
    public float _epDamageRatio;
    public bool _useDynamicAttackType;
    public bool _deliveryParaWhenReplaceActionNode;
    public FP m_atkScale;
    public FP m_epDamageRatio;
    public List<Torappu.Battle.Action.ActionNode> m_actions;
    public ElementType m_elementDamageType;

    public bool hasEpDamage
    {
        [Rva(0xf6efd0)] get { return _elementDamageType != ElementType.NONE; }
    }
    public FP atkScale
    {
        [Rva(0xf6ee40)] get { return m_atkScale; }
    }
    public FP damageNodeAtkScale
    {
        [Rva(0xf6ef00)] get { throw new NoImpl(0xf6ef00); }
    }
    public ElementType elementDamageType
    {
        [Rva(0xf6ef70)] get { return m_elementDamageType; }
    }
    public override Modifier.SourceAttackType attackType
    {
        [Rva(0xf6eea0)] get { return _attackType; }
    }
    public override bool useDynamicAttackType
    {
        [Rva(0xf6f030)] get { return _useDynamicAttackType; }
    }
    public abstract DamageType damageType { get; }
    public abstract DamageType extraDamageType { get; }
    [Rva(0xf6dd10)] public void ApplyAtkScale(FP atkScale, bool overwrite, bool createNewNode) { if(!overwrite) atkScale=BattleUtil.MergeScale(m_atkScale,atkScale);var old=m_damageNode;if(createNewNode){var next=CreateDamageNode(damageType,atkScale);if(_deliveryParaWhenReplaceActionNode) next.DeliverPreprocessPara(old);Torappu.Battle.Action.ActionUtil.ReplaceFirst(m_actions,old,next);}else old.atkScale=atkScale; }
    [Rva(0xf6ebe0)] public void ReplaceDamageNode(DamageType damageType) { throw new NoImpl(0xf6ebe0); }
    [Rva(0xf6de60)] public void ApplyElementDamageScale(FP epDamageScale, bool createNewNode) { if(m_epDamageNode!=null){var old=m_epDamageNode;if(createNewNode){var next=CreateElementDamageNode(m_elementDamageType,old.epDamageRatio);next.epDamageScale=epDamageScale;if(_deliveryParaWhenReplaceActionNode)next.DeliverPreprocessPara(old);Torappu.Battle.Action.ActionUtil.ReplaceFirst(m_actions,old,next);}else old.epDamageScale=epDamageScale;} }
    [Rva(0xf6e050)] public void CreateAndReplaceDamageNode(float atkScale, IList<Torappu.Battle.Action.ActionNode> actionNodes) { throw new NoImpl(0xf6e050); }
    [Rva(0xf6e390)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_atkScale=(FP)_atkScale;m_epDamageRatio=(FP)_epDamageRatio;if(blackboard!=null){m_atkScale=BattleUtil.MergeScale(m_atkScale,(FP)blackboard.GetFloatOrDefault(_atkScaleKey,1f,false));m_epDamageRatio=(FP)blackboard.GetFloatOrDefault("ep_damage_ratio",_epDamageRatio,false);m_epDamageRatio=TSMath.Max(m_epDamageRatio,(FP)0);}m_actions.Clear();if(extraDamageType!=DamageType.NONE){m_actions.Add(CreateDamageNode(extraDamageType,m_atkScale));m_actions.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());}m_actions.Add(CreateDamageNode(damageType,m_atkScale));m_elementDamageType=_elementDamageType;if(m_elementDamageType!=ElementType.NONE&&m_epDamageRatio>(FP)0){m_actions.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());m_actions.Add(CreateElementDamageNode(m_elementDamageType,m_epDamageRatio));} }
    [Rva(0xf6dff0)] public override bool CheckIsDamageOrHealSource() { return true; }
    [Rva(0xf6e820)] public override ActionPurposeMask GeneratePurposeMask() { return base.GeneratePurposeMask() | ActionPurposeMask.DAMAGE; }
    [Rva(0xf6e900)] public override void OnCastStart() { FP hit=(FP)1f; if(owner!=null){if(damageType==DamageType.PHYSICAL) hit=owner.damageHitratePhysical; else if(damageType==DamageType.MAGICAL) hit=owner.damageHitrateMagical;} damageMissFlag=hit<(FP)1 && !BattleController.randomImp.Dice(hit); base.OnCastStart(); }
    [Rva(0xf6e880)] public override void OnCastEnd(FinishReason reason) { damageMissFlag=false; base.OnCastEnd(reason); }
    [Rva(0xf6ed00)] public AbstractBasicAttack() { throw new NoImpl(0xf6ed00); }
}
