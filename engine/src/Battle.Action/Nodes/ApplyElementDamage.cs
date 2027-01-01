using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyElementDamage : ActionNode, IDamageOrHealSourceNode
    {
        public ElementType _elementDamageType;
        public ActionTargetType _sourceType;
        public bool _isFixedEpDamage;
        public bool _baseOnHostAtk;
        public bool _baseOnEnemyHostAtk;
        public string _fixedEpDamageKey;
        public float _fixedEpDamage;
        public bool _noSource;
        public bool _forceUseProjectileCachedAtk;
        public bool _multiplyWithBuffValidStackCnt;
        public string _buffKey;
        public ActionTargetType _buffSourceType;
        public ActionTargetType _targetType;
        public bool _isEnvElementDamage;
        public bool _loadElementTypeFromBb;
        public string _fixedEpDamageScale;
        public string _epDamageScale;
        public FP m_cachedAtkEp;
        public SideType m_cacheSideType;
        public FP m_epDamageRatio;
        public FP m_epDamageScale;

        public bool multiplyWithBuffValidStackCnt
        {
            [Rva(0x116c350)] get { return _multiplyWithBuffValidStackCnt; }
        }
        public bool isFixedEpDamage
        {
            [Rva(0x116c2f0)] get { return _isFixedEpDamage; }
        }
        public FP epDamageScale
        {
            [Rva(0x116c290)] get { return m_epDamageScale; }
            [Rva(0x116c410)] set { m_epDamageScale = value; }
        }
        public FP epDamageRatio
        {
            [Rva(0x116c230)] get { return m_epDamageRatio; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x116c1d0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x116c3b0)] get { return ActionPurposeMask.EP_DAMAGE; }
        }
        [Rva(0x116be00)] public bool _CheckNodeInvalid(Entity source, Entity target) { throw new NoImpl(0x116be00); }
        [Rva(0x116b6e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=_noSource?null:GetActionTarget(ref snapshot,_sourceType);var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;if(s==null && (m_cachedAtkEp<(FP)0||m_cacheSideType==t.side) && !_noSource)return false;Modifier m;if(!_isFixedEpDamage){m_epDamageRatio=blackboard.GetFpOrDefault(_epDamageScale,m_epDamageRatio,false);if(_multiplyWithBuffValidStackCnt && !string.IsNullOrEmpty(_buffKey)){var x=GetActionTarget(ref snapshot,_buffSourceType);if(x!=null)m_epDamageRatio=TSMath.Max((FP)0,m_epDamageRatio*(FP)x.GetBuffValidStackCount(_buffKey));}m=CreateElementDamageModifier(blackboard,s,t);}else{var f=blackboard.GetFpOrDefault(_fixedEpDamageKey,(FP)_fixedEpDamage,false);f=BattleFormula.CalculateElementDamage(TSMath.Max(f,(FP)0),t);var ty=_elementDamageType;if(_loadElementTypeFromBb)ty=(ElementType)Convert.ToInt32(blackboard.GetIntOrDefault("element_type",0,false));if(!string.IsNullOrEmpty(_fixedEpDamageScale)){m_epDamageScale=blackboard.GetFpOrDefault(_fixedEpDamageScale,m_epDamageScale,false);f=f*m_epDamageScale;}m=Modifier.NewElementDamageModifierAfterCalculate(f,s,t,ty);}if(_isEnvElementDamage)m.SetSharedFlag(14);return t.ApplyModifier(ref m,false); }
        [Rva(0x116c0d0)] public ApplyElementDamage() { throw new NoImpl(0x116c0d0); }
        [Rva(0x116bfa0)] public ApplyElementDamage(ElementType elementType, FP epDamageRatio) { _sourceType=ActionTargetType.SOURCE;_buffSourceType=ActionTargetType.BUFF_OWNER;_fixedEpDamageScale=string.Empty;_epDamageScale="ep_damage_ratio";m_cachedAtkEp=(FP)(-1);m_epDamageScale=(FP)1;_elementDamageType=elementType;m_epDamageRatio=epDamageRatio; }
        [Rva(0x116b190)] public virtual Modifier CreateElementDamageModifier(Blackboard blackboard, Entity source, Entity target) { var element=_elementDamageType;if(_loadElementTypeFromBb)element=(ElementType)Convert.ToInt32(blackboard.GetIntOrDefault("element_type",0,false));FP v;if(source==null || _forceUseProjectileCachedAtk){v=BattleFormula.CalculateElementDamage(TSMath.Max(m_cachedAtkEp,(FP)0),target,m_epDamageRatio*m_epDamageScale);source=null;}else{var atk=source.atk;if(_baseOnHostAtk){var c=source as Character;if(c==null||!c.TryGetAtkAsHostBased(out atk))atk=(FP)0;}v=_baseOnHostAtk || _baseOnEnemyHostAtk?BattleFormula.CalculateElementDamage(atk,target,m_epDamageRatio*m_epDamageScale):BattleFormula.CalculateElementDamage(source,target,m_epDamageRatio*m_epDamageScale);}return Modifier.NewElementDamageModifierAfterCalculate(v,source,target,element); }
        [Rva(0x116bcd0)] public void PreprocessForProjectile(Entity source) { m_cachedAtkEp=source!=null?source.atk:(FP)(-1);m_cacheSideType=source!=null?source.side:SideType.NONE; }
        [Rva(0x116b660)] public void DeliverPreprocessPara(ApplyElementDamage anotherNode) { throw new NoImpl(0x116b660); }
    }
}
