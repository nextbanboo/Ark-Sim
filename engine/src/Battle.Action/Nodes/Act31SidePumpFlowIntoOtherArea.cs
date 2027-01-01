using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SidePumpFlowIntoOtherArea : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;

        public override SourceType allowedSource
        {
            [Rva(0x10adec0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ad9e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ad9e0); }
        [Rva(0x10ade30)] public Act31SidePumpFlowIntoOtherArea() { throw new NoImpl(0x10ade30); }
    }
}
