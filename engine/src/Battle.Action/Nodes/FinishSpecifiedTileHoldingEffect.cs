using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishSpecifiedTileHoldingEffect : ActionNode
    {
        public ActionTargetType _targetType;
        public string _effectKey;
        public string _tileKeyCol;
        public string _tileKeyRow;

        public override SourceType allowedSource
        {
            [Rva(0x11fede0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fe940)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11fe940); }
        [Rva(0x11feb60)] public Tile GetTargetTile(Blackboard blackboard, ref Context.Snapshot snapshot) { throw new NoImpl(0x11feb60); }
        [Rva(0x11fed30)] public FinishSpecifiedTileHoldingEffect() { throw new NoImpl(0x11fed30); }
    }
}
