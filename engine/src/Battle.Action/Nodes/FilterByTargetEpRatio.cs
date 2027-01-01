using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetEpRatio : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public float _epRatio;

        public override SourceType allowedSource
        {
            [Rva(0x11fd700)] get { return SourceType.ALL; }
        }
        [Rva(0x11fd3f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fd3f0); }
        [Rva(0x11fd6a0)] public FilterByTargetEpRatio() { throw new NoImpl(0x11fd6a0); }
    }
}
