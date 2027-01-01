using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act49SideCheckCharacterTileType : ActionNode
    {
        public ActionTargetType _targetType;
        public Act49SidePrintingManager.Act49SideTileType _tileType;
        public bool _checkAnyTile;

        public override SourceType allowedSource
        {
            [Rva(0x10b6cc0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b6a30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b6a30); }
        [Rva(0x10b6c50)] public Act49SideCheckCharacterTileType() { throw new NoImpl(0x10b6c50); }
    }
}
