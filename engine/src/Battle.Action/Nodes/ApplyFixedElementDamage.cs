using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyFixedElementDamage : ActionNode, IDamageOrHealSourceNode
    {
        public ElementType _elementType;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _damageValueKey;
        public string _damageScaleKey;
        public bool _allowNoSourceDamage;
        public bool _isEnvDamage;
        public bool _calculateDamage;

        public override SourceType allowedSource
        {
            [Rva(0x116c900)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x116c960)] get { throw new NoImpl(0x116c960); }
        }
        [Rva(0x116c480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var source=GetActionTarget(ref snapshot,_sourceType);var target=GetActionTarget(ref snapshot,_targetType);if(!_allowNoSourceDamage && source==null || target==null)return false;
            var type=(ElementType)blackboard.GetIntOrDefault("element_type",(int)_elementType,false);if((int)type==0 || (int)type==6)return false;var v=blackboard.GetFpOrDefault(_damageValueKey,(FP)0,false)*blackboard.GetFpOrDefault(_damageScaleKey,(FP)1,false);
            if(_calculateDamage)v=BattleFormula.CalculateElementDamage(v,target);var m=Modifier.NewElementDamageModifierAfterCalculate(v,source,target,type);if(_isEnvDamage)m.SetSharedFlag((Modifier.SharedFlagIndex)0xe);target.ApplyModifier(ref m,false);return true; }
        [Rva(0x116c840)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x116c8a0)] public ApplyFixedElementDamage() { throw new NoImpl(0x116c8a0); }
    }
}
