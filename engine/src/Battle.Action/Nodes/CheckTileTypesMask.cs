using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileTypesMask : ActionNode
    {
        public ActionTargetType _targetType;
        public TileTypesMask _TileTypesMask;
        public bool _checkRootTile;
        public bool _checkOldTile;

        public override SourceType allowedSource
        {
            [Rva(0x12280f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1227ec0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1227ec0); }
        [Rva(0x1228080)] public CheckTileTypesMask() { throw new NoImpl(0x1228080); }
    }
}
