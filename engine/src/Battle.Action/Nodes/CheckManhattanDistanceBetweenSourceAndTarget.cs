using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckManhattanDistanceBetweenSourceAndTarget : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public int _minDist;
        public int _maxDist;

        public override SourceType allowedSource
        {
            [Rva(0x1214650)] get { return SourceType.ALL; }
        }
        [Rva(0x1214400)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1214400); }
        [Rva(0x12145e0)] public CheckManhattanDistanceBetweenSourceAndTarget() { throw new NoImpl(0x12145e0); }
    }
}
