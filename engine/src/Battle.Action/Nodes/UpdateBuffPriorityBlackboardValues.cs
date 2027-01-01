using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateBuffPriorityBlackboardValues : ActionNode
    {
        public string[] _blackboardKeys;

        public override SourceType allowedSource
        {
            [Rva(0x1105030)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1104f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1104f00); }
        [Rva(0x1104fd0)] public UpdateBuffPriorityBlackboardValues() { throw new NoImpl(0x1104fd0); }
    }
}
