using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RewriteTileOptionsInRange : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public AdvancedBuildableMask _advancedBuildableMask;
        public bool _nightMode;
        public bool _restoreTileOptions;
        public bool _buildableChange;
        public BuildableType _buildableType;

        public override SourceType allowedSource
        {
            [Rva(0x1204aa0)] get { return SourceType.ALL; }
        }
        [Rva(0x1204690)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1204690); }
        [Rva(0x1204a00)] public RewriteTileOptionsInRange() { throw new NoImpl(0x1204a00); }
    }
}
