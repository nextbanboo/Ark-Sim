using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FixedValueHeal : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _ignoreHealFree;
        public string _healValueKey;

        public override SourceType allowedSource
        {
            [Rva(0x119db00)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x119db60)] get { throw new NoImpl(0x119db60); }
        }
        [Rva(0x119d750)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;var s=GetActionTarget(ref snapshot,_sourceType);var v=blackboard.GetFpOrDefault(_healValueKey,(FP)0,true);var scale=blackboard.GetFpOrDefault("heal_scale",(FP)1f,false);var m=Modifier.NewHeal(v*scale,s,t,false);return t.ApplyModifier(ref m,_ignoreHealFree); }
        [Rva(0x119da10)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x119da70)] public FixedValueHeal() { throw new NoImpl(0x119da70); }
    }
}
