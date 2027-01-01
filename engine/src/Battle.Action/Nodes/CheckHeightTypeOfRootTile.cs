using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHeightTypeOfRootTile : ActionNode
    {
        public ActionTargetType _targetType;
        public TileData.HeightType _heightType;

        public override SourceType allowedSource
        {
            [Rva(0x1223ce0)] get { return SourceType.ALL; }
        }
        [Rva(0x1223b00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1223b00); }
        [Rva(0x1223c70)] public CheckHeightTypeOfRootTile() { throw new NoImpl(0x1223c70); }
    }
}
