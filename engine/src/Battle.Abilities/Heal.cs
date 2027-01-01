using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class Heal : AbstractAnimatedAbility
{
    public bool _isCont;
    public bool _isHpRatio;
    public bool _hasNoActionNode;
    public bool _ignoreHealFree;
    public bool _applyEPHeal;
    public bool _applyHealScaleToEPHealScale;
    public float m_healScale;
    public Torappu.Battle.Action.Nodes.ApplyHeal m_healNode;
    public List<Torappu.Battle.Action.ActionNode> m_actions;
    public FP m_elementHealScale;
    public Torappu.Battle.Action.Nodes.ApplyElementHeal m_elementHealNode;

    public bool isCont
    {
        [Rva(0xf8e7a0)] get { return _isCont; }
    }
    public bool ignoreHealFree
    {
        [Rva(0xf8e740)] get { return _ignoreHealFree; }
    }
    public bool isHpRatio
    {
        [Rva(0xf8e800)] get { return _isHpRatio; }
    }
    public override SourceApplyWay applyWay
    {
        [Rva(0xf8e650)] get { return SourceApplyWay.NONE; }
    }
    public FP healScale
    {
        [Rva(0xf8e6b0)] get { return (FP)m_healScale; }
    }
    [Rva(0xf8e230)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return ev==Event.ON_SPELL_ON?m_actions:null; }
    [Rva(0xf8e2b0)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { return null; }
    [Rva(0xf8dc10)] public void ApplyHealScale(FP healScale, bool overwrite, bool createNewNode) { if (!overwrite) healScale = BattleUtil.MergeScale((FP)m_healScale, healScale); if (createNewNode) Torappu.Battle.Action.ActionUtil.ReplaceFirst(m_actions, m_healNode, NewHealNode(healScale)); else m_healNode.healScale = healScale; }
    [Rva(0xf8db50)] public void ApplyElementHealScale(FP elementHealScale, bool overwrite) { throw new NoImpl(0xf8db50); }
    [Rva(0xf8daa0)] public void ApplyElementHealScaleForElementHealNode(FP elementHealScale) { throw new NoImpl(0xf8daa0); }
    [Rva(0xf8ddc0)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if(blackboard!=null){m_healScale=blackboard.GetFloatOrDefault("heal_scale",1f,false);if(_applyEPHeal){m_elementHealScale=(FP)blackboard.GetFloatOrDefault("ep_heal_ratio",1f,false);if(_applyHealScaleToEPHealScale)m_elementHealScale=BattleUtil.MergeScale((FP)m_healScale,m_elementHealScale);}}m_actions.Clear();if(_hasNoActionNode)return;m_actions.Add(NewHealNode((FP)m_healScale));if(_applyEPHeal){m_actions.Add(new Torappu.Battle.Action.Nodes.AlwaysNext());m_elementHealNode=new Torappu.Battle.Action.Nodes.ApplyElementHeal(m_elementHealScale,_isCont,_ignoreHealFree);m_actions.Add(m_elementHealNode);} }
    [Rva(0xf8e440)] public virtual Torappu.Battle.Action.Nodes.ApplyHeal NewHealNode(FP healScale) { m_healNode=new Torappu.Battle.Action.Nodes.ApplyHeal(healScale,_isCont,_isHpRatio,_ignoreHealFree);return m_healNode; }
    [Rva(0xf8e340)] public virtual Torappu.Battle.Action.Nodes.ApplyElementHeal NewElementHealNode() { throw new NoImpl(0xf8e340); }
    [Rva(0xf8dd60)] public override bool CheckIsDamageOrHealSource() { return true; }
    [Rva(0xf8e1d0)] public override ActionPurposeMask GeneratePurposeMask() { return base.GeneratePurposeMask()|ActionPurposeMask.HEAL; }
    [Rva(0xf8e550)] public Heal() { throw new NoImpl(0xf8e550); }
}
