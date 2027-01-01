using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetTilesEnableOverlap : ActionNode
    {
        public ActionTargetType _sourceType;
        public bool _isEnable;
        public bool _onlyRootTile;
        public bool _useOffset;
        public bool _allTilesExceptRootTile;
        public List<GridPosition> _offsets;

        public override SourceType allowedSource
        {
            [Rva(0x12059a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12054d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12054d0); }
        [Rva(0x1205930)] public SetTilesEnableOverlap() { throw new NoImpl(0x1205930); }
    }
}
