using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckManhattanDistance : ActionNode
    {
        public int _minDist;
        public int _maxDist;

        public override SourceType allowedSource
        {
            [Rva(0x12148a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12146b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(snapshot.source==null||snapshot.target==null)return false;int d=(snapshot.target.gridPosition-snapshot.source.gridPosition).manhattan;return d>=_minDist&&(_maxDist<0||d<=_maxDist); }
        [Rva(0x1214830)] public CheckManhattanDistance() { throw new NoImpl(0x1214830); }
    }
}
