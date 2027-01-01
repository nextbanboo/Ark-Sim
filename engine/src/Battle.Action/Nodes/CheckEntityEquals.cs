using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEntityEquals : ActionNode
    {
        public ActionTargetType _lhsType;
        public ActionTargetType _rhsType;

        public override SourceType allowedSource
        {
            [Rva(0x1223620)] get { return SourceType.ALL; }
        }
        [Rva(0x12234d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return GetActionTarget(ref snapshot,_lhsType)==GetActionTarget(ref snapshot,_rhsType); }
        [Rva(0x12235b0)] public CheckEntityEquals() { throw new NoImpl(0x12235b0); }
    }
}
