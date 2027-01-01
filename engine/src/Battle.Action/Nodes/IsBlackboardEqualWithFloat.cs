using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsBlackboardEqualWithFloat : ActionNode
    {
        public string _var;
        public float _compareValue;

        public override SourceType allowedSource
        {
            [Rva(0x10ebf30)] get { return SourceType.ALL; }
        }
        [Rva(0x10ebdb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return !string.IsNullOrEmpty(_var) && blackboard.TryGetFloat(_var,out var a) && MathUtil.Equals(a,_compareValue); }
        [Rva(0x10ebed0)] public IsBlackboardEqualWithFloat() { throw new NoImpl(0x10ebed0); }
    }
}
