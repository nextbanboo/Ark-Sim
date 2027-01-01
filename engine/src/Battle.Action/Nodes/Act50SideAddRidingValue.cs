using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act50SideAddRidingValue : ActionNode
    {
        public ActionTargetType _targetType;
        public string _valueKey;
        public FP _value;
        public string _envSystemKey;
        public string _ridingFactorBBKey;
        public FP _ridingFactor;

        public override SourceType allowedSource
        {
            [Rva(0x10bf690)] get { return SourceType.ALL; }
        }
        [Rva(0x10bf340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10bf340); }
        [Rva(0x10bf580)] public Act50SideAddRidingValue() { throw new NoImpl(0x10bf580); }
    }
}
