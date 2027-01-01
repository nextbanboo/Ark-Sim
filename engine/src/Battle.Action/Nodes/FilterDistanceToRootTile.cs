using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterDistanceToRootTile : ActionNode
    {
        public ActionTargetType _targetType;
        public float _distance;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x1287440)] get { return SourceType.ALL; }
        }
        [Rva(0x1287180)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1287180); }
        [Rva(0x12873d0)] public FilterDistanceToRootTile() { throw new NoImpl(0x12873d0); }
    }
}
