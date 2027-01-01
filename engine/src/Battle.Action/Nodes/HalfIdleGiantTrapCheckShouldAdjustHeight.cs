using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleGiantTrapCheckShouldAdjustHeight : ActionNode
    {
        public ActionTargetType _sourceType;
        public BuildableType _targetBuildableType;
        public TileData.HeightType _targetHeightType;

        public override SourceType allowedSource
        {
            [Rva(0x118d380)] get { return SourceType.ALL; }
        }
        [Rva(0x118cf60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118cf60); }
        [Rva(0x118d300)] public HalfIdleGiantTrapCheckShouldAdjustHeight() { throw new NoImpl(0x118d300); }
    }
}
