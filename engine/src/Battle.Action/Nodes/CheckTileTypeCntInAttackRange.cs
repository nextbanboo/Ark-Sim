using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileTypeCntInAttackRange : ActionNode
    {
        public TileData.HeightType _targetTileType;
        public CompareType _condType;
        public ActionTargetType m_sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1227e60)] get { return SourceType.ALL; }
        }
        [Rva(0x1227b30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1227b30); }
        [Rva(0x1227de0)] public CheckTileTypeCntInAttackRange() { throw new NoImpl(0x1227de0); }
    }
}
