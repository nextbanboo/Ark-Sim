using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignNearestReachableTileWithoutCharOnPath : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _filterBuildableMask;
        public AdvancedBuildableMask _buildableMask;

        public override SourceType allowedSource
        {
            [Rva(0x126bda0)] get { return SourceType.ALL; }
        }
        [Rva(0x126b9e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126b9e0); }
        [Rva(0x126bd30)] public AssignNearestReachableTileWithoutCharOnPath() { throw new NoImpl(0x126bd30); }
        [Rva(0x126bcc0)] public bool _Execute_b__5_0(Tile tile) { throw new NoImpl(0x126bcc0); }
    }
}
