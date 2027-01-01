using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RewriteDynamicBuffTileOptionsInRangeWhenSpecialMode : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public int[] _modes;
        public bool _exclude;
        public bool _keepCurrentAdvancedBuildableMask;
        public AdvancedBuildableMask _advancedBuildableMask;
        public bool _keepCurrentBuildableType;
        public BuildableType _buildableType;
        public bool _keepCurrentPassableMask;
        public MotionMask _passableMask;
        public bool _keepCurrentObstacleLike;
        public bool _isObstacleLike;
        public bool _killLocatedIfNotBuildable;

        public bool modifyAdvancedBuildableMask
        {
            [Rva(0x1203eb0)] get { return _keepCurrentAdvancedBuildableMask == false; }
        }
        public bool modifyPassableMask
        {
            [Rva(0x1203fd0)] get { return _keepCurrentPassableMask == false; }
        }
        public bool modifyBuildableType
        {
            [Rva(0x1203f10)] get { return _keepCurrentBuildableType == false; }
        }
        public bool modifyObstacleLike
        {
            [Rva(0x1203f70)] get { return _keepCurrentObstacleLike == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1203e50)] get { return SourceType.ALL; }
        }
        [Rva(0x12038e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12038e0); }
        [Rva(0x1203db0)] public RewriteDynamicBuffTileOptionsInRangeWhenSpecialMode() { throw new NoImpl(0x1203db0); }
    }
}
