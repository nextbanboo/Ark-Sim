using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyHeal : ActionNode, IDamageOrHealSourceNode
    {
        public bool _isCont;
        public bool _isHpRatio;
        public bool _useBlackboardHealScale;
        public bool m_forceUseCacheAtk;
        public FP m_healScale;
        public bool m_ignoreHealFree;
        public FP m_cachedAtk;

        public override SourceType allowedSource
        {
            [Rva(0x1199400)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11994c0)] get { return ActionPurposeMask.HEAL; }
        }
        public FP healScale
        {
            [Rva(0x1199460)] get { return m_healScale; }
            [Rva(0x1199520)] set { m_healScale = value; }
        }
        [Rva(0x1198cc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.target==null||snapshot.source==null && m_cachedAtk<(FP)0)return false;var v=m_healScale;if(_useBlackboardHealScale && blackboard.TryGetFloat("heal_scale",out var f))v=(FP)f;if(_isHpRatio)v=snapshot.target.maxHp*v;else if(snapshot.source==null||m_forceUseCacheAtk)v=BattleFormula.CalculateHeal(m_cachedAtk,snapshot.target,v);else v=BattleFormula.CalculateHeal(snapshot.source,snapshot.target,v);var m=Modifier.NewHeal(v,snapshot.source,snapshot.target,_isCont);return snapshot.target.ApplyModifier(ref m,m_ignoreHealFree); }
        [Rva(0x1199170)] public ApplyHeal() { throw new NoImpl(0x1199170); }
        [Rva(0x1199210)] public ApplyHeal(FP healScale, bool isCont, bool isHpRatio, bool ignoreHealFree) { m_healScale=(FP)1f;m_cachedAtk=(FP)(-1);m_ignoreHealFree=ignoreHealFree;m_healScale=healScale;_isCont=isCont;_isHpRatio=isHpRatio; }
        [Rva(0x1199300)] public ApplyHeal(FP healScale, bool isCont, bool isHpRatio, bool ignoreHealFree, bool forceUseCacheAtk) { throw new NoImpl(0x1199300); }
        [Rva(0x1199080)] public void PreprocessForProjectile(Entity source) { m_cachedAtk=source!=null?source.atk:(FP)(-1); }
    }
}
