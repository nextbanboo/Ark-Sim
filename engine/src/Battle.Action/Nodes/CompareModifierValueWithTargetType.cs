using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CompareModifierValueWithTargetType : ActionNode
    {
        public ActionTargetType _modifierTarget;
        public CompareType _condType;
        public Modifier.TargetType _targetType;
        public bool _ignoreEs;
        public bool _useMaxRatio;
        public float _ratio;

        public override SourceType allowedSource
        {
            [Rva(0x11b1330)] get { return SourceType.ALL; }
        }
        [Rva(0x11b0fc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b0fc0); }
        [Rva(0x11b12c0)] public CompareModifierValueWithTargetType() { throw new NoImpl(0x11b12c0); }
    }
}
