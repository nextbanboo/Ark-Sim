using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetSPType : ActionNode
    {
        public ActionTargetType _targetType;
        public SpType _spType;

        public override SourceType allowedSource
        {
            [Rva(0x122b910)] get { return SourceType.ALL; }
        }
        [Rva(0x122b7b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122b7b0); }
        [Rva(0x122b8b0)] public FilterByTargetSPType() { throw new NoImpl(0x122b8b0); }
    }
}
