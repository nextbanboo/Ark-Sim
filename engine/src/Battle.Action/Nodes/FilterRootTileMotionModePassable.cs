using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterRootTileMotionModePassable : ActionNode
    {
        public ActionTargetType _targetType;
        public MotionMode _motionModeToCheck;

        public override SourceType allowedSource
        {
            [Rva(0x122c4d0)] get { return SourceType.ALL; }
        }
        [Rva(0x122c2f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122c2f0); }
        [Rva(0x122c460)] public FilterRootTileMotionModePassable() { throw new NoImpl(0x122c460); }
    }
}
