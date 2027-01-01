using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfNot : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1219a70)] get { return SourceType.ALL; }
        }
        public override ExecuteCondition executeCondition
        {
            [Rva(0x1219ad0)] get { return ExecuteCondition.PREVIOUS_FAILED; }
        }
        [Rva(0x1219980)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x1219a10)] public IfNot() { throw new NoImpl(0x1219a10); }
    }
}
