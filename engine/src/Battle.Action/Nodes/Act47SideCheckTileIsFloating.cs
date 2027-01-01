using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act47SideCheckTileIsFloating : ActionNode
    {
        public ActionTargetType _targetType;
        public string _tileKeyCol;
        public string _tileKeyRow;

        public override SourceType allowedSource
        {
            [Rva(0x1095040)] get { return SourceType.ALL; }
        }
        [Rva(0x1094cc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1094cc0); }
        [Rva(0x1094f50)] public Act47SideCheckTileIsFloating() { throw new NoImpl(0x1094f50); }
    }
}
