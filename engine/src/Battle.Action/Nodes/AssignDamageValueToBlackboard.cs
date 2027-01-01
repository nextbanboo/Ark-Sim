using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignDamageValueToBlackboard : ActionNode
    {
        public ActionTargetType _owner;
        public DamageType _damageType;
        public bool _assignValueWithoutCalculate;
        public string _scaleKey;
        public bool _assignRealDelta;

        public override SourceType allowedSource
        {
            [Rva(0x10e2250)] get { return SourceType.ALL; }
        }
        [Rva(0x10e1df0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var m=snapshot.modifier;var t=GetActionTarget(ref snapshot,_owner);if(t==null||m.isCancelled)return false;var scale=blackboard.GetFpOrDefault(_scaleKey,(FP)1f,true);var v=(_assignRealDelta?TSMath.Abs(m.realDelta):m.value)*scale;if(!_assignValueWithoutCalculate)v=BattleFormula.CalculateDamage(v,t,_damageType,FP.One,FP.Zero);if(MathUtil.LE(v,(FP)0))return false;blackboard.Assign("value",v);return true; }
        [Rva(0x10e21c0)] public AssignDamageValueToBlackboard() { throw new NoImpl(0x10e21c0); }
    }
}
