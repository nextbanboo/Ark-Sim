using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyDamage : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;
        public SourceApplyWay _applyWay;
        public Modifier.SourceAttackType _attackType;
        public bool _useDynamicAttackType;
        public string _modifierKey;
        public FP m_cachedAtk;
        public FP m_atkScale;
        public bool m_setSharedFlag;
        public int m_sharedFlag;

        public override SourceType allowedSource
        {
            [Rva(0x11535d0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1154e80)] get { return ActionPurposeMask.DAMAGE; }
        }
        public FP atkScale
        {
            [Rva(0x1154d60)] get { return m_atkScale; }
            [Rva(0x1154ee0)] set { m_atkScale = value; }
        }
        public FP cacheAtk
        {
            [Rva(0x1154dc0)] get { return m_cachedAtk; }
        }
        public DamageType damageType
        {
            [Rva(0x1154e20)] get { return _damageType; }
        }
        [Rva(0x11545f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.target==null || (snapshot.source==null && m_cachedAtk<(FP)0))return false;_SetAttackTypeByMainTarget(snapshot.target,snapshot.mainTarget);var mod=CreateDamageModifier(snapshot.source,snapshot.target);if(!string.IsNullOrEmpty(_modifierKey))mod.AddCustomKey(_modifierKey);BattleUtil.AddCustomKeyFromBlackboard(ref mod,blackboard,null);if(m_setSharedFlag)mod.SetSharedFlag(m_sharedFlag);return snapshot.target.ApplyModifier(ref mod,false); }
        [Rva(0x1154b30)] public ApplyDamage() { throw new NoImpl(0x1154b30); }
        [Rva(0x1154c00)] public ApplyDamage(DamageType damageType, SourceApplyWay applyWay, FP atkScale, Modifier.SourceAttackType attackType, bool useDynamicAttackType, string modifierKey) { _damageType=DamageType.PHYSICAL;_attackType=Modifier.SourceAttackType.NORMAL;_modifierKey=string.Empty;m_cachedAtk=(FP)(-1);_damageType=damageType;m_atkScale=atkScale;_applyWay=applyWay;_attackType=attackType;_useDynamicAttackType=useDynamicAttackType;_modifierKey=modifierKey; }
        [Rva(0x1154220)] public virtual Modifier CreateDamageModifier(Entity source, Entity target) { return source!=null ? BattleUtil.CalculateDamageBySource(source,target,_damageType,_applyWay,m_atkScale,_attackType):BattleUtil.CalculateDamageByAtkNoSource(TSMath.Max(m_cachedAtk,(FP)0),target,_damageType,_applyWay,m_atkScale,_attackType); }
        [Rva(0x11540f0)] public Modifier CreateDamageModifierWithMainTarget(Entity source, Entity target, Entity mainTarget) { _SetAttackTypeByMainTarget(target,mainTarget);return CreateDamageModifier(source,target); }
        [Rva(0x1154990)] public void SetSharedFlag(Modifier.SharedFlagIndex flagIndex) { m_setSharedFlag=true;m_sharedFlag|=1<<(int)flagIndex; }
        [Rva(0x1154a10)] public void _SetAttackTypeByMainTarget(Entity target, Entity mainTarget) { if(_useDynamicAttackType)_attackType=mainTarget!=null && target.Equals(mainTarget)?Modifier.SourceAttackType.NORMAL:Modifier.SourceAttackType.SPLASH; }
        [Rva(0x11548a0)] public void PreprocessForProjectile(Entity source) { m_cachedAtk=source!=null?source.atk:(FP)(-1); }
        [Rva(0x1154520)] public void DeliverPreprocessPara(ApplyDamage anotherNode) { throw new NoImpl(0x1154520); }
    }
}
