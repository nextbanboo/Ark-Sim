using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsBlackboardZero : ActionNode
    {
        public string _var;
        public bool _noVarShowWarning;

        public override SourceType allowedSource
        {
            [Rva(0x10ec3b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ec240)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return MathUtil.IsZero(blackboard.GetFpOrDefault(_var,(FP)0,_noVarShowWarning)); }
        [Rva(0x10ec350)] public IsBlackboardZero() { throw new NoImpl(0x10ec350); }
    }
}
