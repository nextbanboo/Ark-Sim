using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act38SideCheckFunLevelLost : ActionNode
    {
        public string _envSystemKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10b19a0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b17b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b17b0); }
        [Rva(0x10b1910)] public Act38SideCheckFunLevelLost() { throw new NoImpl(0x10b1910); }
    }
}
