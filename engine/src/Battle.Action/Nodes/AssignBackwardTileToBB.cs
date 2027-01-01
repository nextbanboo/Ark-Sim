using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBackwardTileToBB : ActionNode
    {
        public float _dist;
        public string _distanceCustomKey;
        public bool _checkPassable;

        public override SourceType allowedSource
        {
            [Rva(0x1254450)] get { return SourceType.ALL; }
        }
        [Rva(0x1253e70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1253e70); }
        [Rva(0x12540d0)] public bool _TryGetBackwardTargetGrid(DirectionCursor cursor, float maxDist, MotionMode motionMode, out GridPosition targetGrid) { throw new NoImpl(0x12540d0); }
        [Rva(0x12543e0)] public AssignBackwardTileToBB() { throw new NoImpl(0x12543e0); }
    }
}
