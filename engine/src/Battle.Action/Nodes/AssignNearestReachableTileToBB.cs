using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignNearestReachableTileToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public bool _checkOnSameTile;
        public string _excludedTileKey;

        public override SourceType allowedSource
        {
            [Rva(0x1256cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x12566b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12566b0); }
        [Rva(0x1256c20)] public AssignNearestReachableTileToBB() { throw new NoImpl(0x1256c20); }
    }
}
