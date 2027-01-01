using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignFarthestForwardTileInAnchorRangeToBB : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _anchorUidKey;
        public bool _useCachedAnchor;
        public bool _useOwnerAsAnchor;
        public string _rowKey;
        public string _colKey;
        public List<Tile> m_tiles;

        public override SourceType allowedSource
        {
            [Rva(0x1255480)] get { return SourceType.ALL; }
        }
        [Rva(0x1254e00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1254e00); }
        [Rva(0x1255340)] public AssignFarthestForwardTileInAnchorRangeToBB() { throw new NoImpl(0x1255340); }
    }
}
