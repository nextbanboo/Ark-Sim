using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutoChessFilterChess : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _filterGolden;

        public override SourceType allowedSource
        {
            [Rva(0x10d1690)] get { return SourceType.ALL; }
        }
        [Rva(0x10d1480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d1480); }
        [Rva(0x10d1630)] public AutoChessFilterChess() { throw new NoImpl(0x10d1630); }
    }
}
