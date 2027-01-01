using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetMassLevel : ActionNode
    {
        public ActionTargetType _target;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11fdd40)] get { return SourceType.ALL; }
        }
        [Rva(0x11fdb30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_target);if(x==null)return false;int v=blackboard.GetIntOrDefault("value",0,true);return MathUtil.CompareFP(x.attributes.GetValue(AttributeType.MASS_LEVEL),(FP)v,_condType); }
        [Rva(0x11fdce0)] public FilterByTargetMassLevel() { throw new NoImpl(0x11fdce0); }
    }
}
