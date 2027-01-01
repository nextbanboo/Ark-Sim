using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AlwaysNext : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x12077b0)] get { return SourceType.ALL; }
        }
        public override ExecuteCondition executeCondition
        {
            [Rva(0x1207810)] get { return ExecuteCondition.ALWAYS; }
        }
        [Rva(0x12076c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x1207750)] public AlwaysNext() {  }
    }
}
