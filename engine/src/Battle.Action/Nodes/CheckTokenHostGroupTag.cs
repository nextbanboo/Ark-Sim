using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTokenHostGroupTag : ActionNode
    {
        public ActionTargetType _targetType;
        public string _filterTag;

        public override SourceType allowedSource
        {
            [Rva(0x1228790)] get { return SourceType.ALL; }
        }
        [Rva(0x12284b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12284b0); }
        [Rva(0x1228730)] public CheckTokenHostGroupTag() { throw new NoImpl(0x1228730); }
    }
}
