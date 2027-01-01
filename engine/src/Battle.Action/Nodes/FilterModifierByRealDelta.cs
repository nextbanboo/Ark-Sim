using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterModifierByRealDelta : ActionNode
    {
        public Modifier.TargetType _modifierTargetType;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11ba180)] get { return SourceType.ALL; }
        }
        [Rva(0x11b9ff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return snapshot.modifier.targetType==_modifierTargetType && MathUtil.CompareFP(snapshot.modifier.realDelta,(FP)0,_condType); }
        [Rva(0x11ba120)] public FilterModifierByRealDelta() { throw new NoImpl(0x11ba120); }
    }
}
