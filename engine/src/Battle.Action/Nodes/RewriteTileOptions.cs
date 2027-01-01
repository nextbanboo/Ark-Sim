using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RewriteTileOptions : ActionNode
    {
        public bool _keepCurrentAdvancedBuildableMask;
        public AdvancedBuildableMask _advancedBuildableMask;
        public bool _keepCurrentPassableMask;
        public MotionMask _passableMask;
        public bool _keepCurrentBuildableType;
        public BuildableType _buildableType;
        public bool _keepCurrentObstacleLike;
        public bool _isObstacleLike;
        public bool _keepCurrentHeightType;
        public TileData.HeightType _heightType;
        public bool _keepCurrentOverlapHeight;
        public float _overlapHeight;
        public bool _restoreTileOptions;
        public bool _killLocatedIfNotBuildable;
        public bool _useOwnerRootTile;
        public bool _useTargetOldTile;

        public bool modifyAdvancedBuildableMask
        {
            [Rva(0x1204f00)] get { return _keepCurrentAdvancedBuildableMask == false; }
        }
        public bool modifyPassableMask
        {
            [Rva(0x12050e0)] get { return _keepCurrentPassableMask == false; }
        }
        public bool modifyBuildableType
        {
            [Rva(0x1204f60)] get { return _keepCurrentBuildableType == false; }
        }
        public bool modifyObstacleLike
        {
            [Rva(0x1205020)] get { return _keepCurrentObstacleLike == false; }
        }
        public bool modifyHeightType
        {
            [Rva(0x1204fc0)] get { return _keepCurrentHeightType == false; }
        }
        public bool modifyOverlapHeight
        {
            [Rva(0x1205080)] get { return _keepCurrentOverlapHeight == false; }
        }
        public bool restoreTileOptions
        {
            [Rva(0x1205140)] get { return _restoreTileOptions; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x1204ea0)] get { return SourceType.ALL; }
        }
        [Rva(0x1204b00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1204b00); }
        [Rva(0x1204e20)] public RewriteTileOptions() { throw new NoImpl(0x1204e20); }
    }
}
