using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideDestroyCarpTile : ActionNode
    {
        public ActionTargetType _targetType;
        public Act49SidePrintingManager.Act49SideTileType _tileType;
        public Act49SidePrintingManager.Act49SideTileType _targetTileType;

        public override SourceType allowedSource
        {
            [Rva(0x10b7320)] get { return SourceType.ALL; }
        }
        [Rva(0x10b6fe0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b6fe0); }
        [Rva(0x10b72a0)] public Act49SideDestroyCarpTile() { throw new NoImpl(0x10b72a0); }
    }
}
