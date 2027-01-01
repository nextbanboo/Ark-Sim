using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageByDistance : ActionNode, IDamageOrHealSourceNode
    {
        public const int MAX_DISTANCE = 4;
        public bool _isInit;
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public Modifier.SourceAttackType _attackType;
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x115c940)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x115c9a0)] get { throw new NoImpl(0x115c9a0); }
        }
        [Rva(0x115c3c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var e=GetActionTarget(ref snapshot,_targetType) as Enemy;if(e==null)return false;if(!blackboard.TryGetFP("dynamic",out var last))last=(FP)e.totalMoveDist;var dist=TSMath.Max((FP)0,(FP)e.totalMoveDist-last);var atk=dist*blackboard.GetFpOrDefault("value",(FP)1f,true);blackboard.Assign("dynamic",e.totalMoveDist);if(!_isInit&&!(dist>(FP)4)){var s=GetActionTarget(ref snapshot,_sourceType);var value=BattleFormula.CalculateDamage(atk,e,_damageType,(FP)1.0d,(FP)0);var m=Modifier.NewDamageModifierAfterCalculate(value,_damageType,SourceApplyWay.NONE,s,e,_attackType,atk);return e.ApplyModifier(ref m,false);}return true; }
        [Rva(0x115c860)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x115c8c0)] public DamageByDistance() { throw new NoImpl(0x115c8c0); }
    }
}
