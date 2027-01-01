using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterDeathReason : ActionNode
    {
        public ActionTargetType _source;
        public Entity.FinishReason _finishReason;

        public override SourceType allowedSource
        {
            [Rva(0x122bfa0)] get { return SourceType.ALL; }
        }
        [Rva(0x122be50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_source);return t!=null && t.finishReason==_finishReason; }
        [Rva(0x122bf40)] public FilterDeathReason() { throw new NoImpl(0x122bf40); }
    }
}
