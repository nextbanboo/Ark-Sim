using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DynamicChangeUnitShadow : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _enableShadow;

        public override SourceType allowedSource
        {
            [Rva(0x126e110)] get { return SourceType.ALL; }
        }
        [Rva(0x126df40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126df40); }
        [Rva(0x126e0a0)] public DynamicChangeUnitShadow() { throw new NoImpl(0x126e0a0); }
    }
}
