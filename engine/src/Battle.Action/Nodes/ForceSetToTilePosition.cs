using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceSetToTilePosition : ActionNode
    {
        public ActionTargetType _targetType;
        public string _colKey;
        public string _rowKey;
        public bool _useSnapshotTile;
        public bool _disableCurrentStillPull;
        public float _randomOffset;
        public string _randomOffsetKey;
        public float _randomOffsetInnerRange;
        public bool _findNearestPassableTile;
        public bool _releaseFromBlocker;
        public bool _checkTeleportImmune;

        public bool notUseSnapshotTile
        {
            [Rva(0x119ec20)] get { return _useSnapshotTile == false; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x119ebc0)] get { return SourceType.ALL; }
        }
        [Rva(0x119e480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119e480); }
        [Rva(0x119e8e0)] public void _SetTargetToTileWithRandom(Tile tile, Enemy target, float randomOffset) { throw new NoImpl(0x119e8e0); }
        [Rva(0x119eb20)] public ForceSetToTilePosition() { throw new NoImpl(0x119eb20); }
    }
}
