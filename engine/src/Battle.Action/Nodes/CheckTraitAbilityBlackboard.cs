using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTraitAbilityBlackboard : ActionNode
    {
        public string _leftBlackboardKey;
        public string _rightBlackboardKey;
        public float _rightValue;
        public CompareType _compareType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10eb5e0)] get { return SourceType.ALL; }
        }
        [Rva(0x10eb300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eb300); }
        [Rva(0x10eb580)] public CheckTraitAbilityBlackboard() { throw new NoImpl(0x10eb580); }
    }
}
