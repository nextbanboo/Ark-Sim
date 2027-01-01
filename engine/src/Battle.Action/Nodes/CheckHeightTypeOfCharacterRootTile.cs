using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHeightTypeOfCharacterRootTile : ActionNode
    {
        public ActionTargetType _targetType;
        public TileData.HeightType _heightType;
        public bool _isUnset;

        public override SourceType allowedSource
        {
            [Rva(0x1223aa0)] get { return (SourceType)0x3; }
        }
        [Rva(0x1223840)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1223840); }
        [Rva(0x1223a30)] public CheckHeightTypeOfCharacterRootTile() { throw new NoImpl(0x1223a30); }
    }
}
