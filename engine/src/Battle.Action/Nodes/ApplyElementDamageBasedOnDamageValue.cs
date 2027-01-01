using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ApplyElementDamageBasedOnDamageValue : ActionNode, IDamageOrHealSourceNode
    {
        public ElementType _elementType;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;

        public override SourceType allowedSource
        {
            [Rva(0x116b0d0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x116b130)] get { throw new NoImpl(0x116b130); }
        }
        [Rva(0x116ab70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var s=GetActionTarget(ref snapshot,_sourceType);var t=GetActionTarget(ref snapshot,_targetType);if(t==null||s==null||snapshot.modifier.isCancelled||snapshot.modifier.value<=(FP)0||!t.alive)return false;if(_filterDamageType){int mask=blackboard.GetIntOrDefault("damage_type",(int)_damageMask,false);if(!Misc.IndexBelongToBinaryMask((int)snapshot.modifier.damageType,mask))return false;}var ratio=blackboard.GetFpOrDefault("ep_damage_ratio",(FP)1,false);var ty=(ElementType)Convert.ToInt32(blackboard.GetIntOrDefault("element_type",Convert.ToInt32(_elementType),false));if((int)ty==0||(int)ty==6)return false;var v=BattleFormula.CalculateElementDamage(snapshot.modifier.value*ratio,t);var m=Modifier.NewElementDamageModifierAfterCalculate(v,s,t,ty);t.ApplyModifier(ref m,false);return true; }
        [Rva(0x116b000)] public void PreprocessForProjectile(Entity source) { throw new NoImpl(0x116b000); }
        [Rva(0x116b060)] public ApplyElementDamageBasedOnDamageValue() { throw new NoImpl(0x116b060); }
    }
}
