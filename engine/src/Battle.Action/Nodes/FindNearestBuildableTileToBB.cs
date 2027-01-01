using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FindNearestBuildableTileToBB : ActionNode
    {
        public const int MAX_BFS_COUNT = 100;
        public bool _checkBuildableType;
        public BuildableType _buildableType;
        public bool _checkBuildableMask;
        public AdvancedBuildableMask _advancedBuildableMask;
        public List<Tile> m_cachedTiles;
        public List<Tile> m_searchedTiles;

        public override SourceType allowedSource
        {
            [Rva(0x115fc60)] get { return SourceType.ALL; }
        }
        [Rva(0x115f1f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x115f1f0); }
        [Rva(0x115f4d0)] public void _BFSFromTile(Vector2 start, Blackboard blackboard) { throw new NoImpl(0x115f4d0); }
        [Rva(0x115fa30)] public bool _CheckTileValid(Tile tile, out bool searchEnd) { throw new NoImpl(0x115fa30); }
        [Rva(0x115fb60)] public FindNearestBuildableTileToBB() { throw new NoImpl(0x115fb60); }
    }
}
