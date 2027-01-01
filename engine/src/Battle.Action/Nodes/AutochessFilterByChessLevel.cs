using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutochessFilterByChessLevel : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public int _levelToCompare;

        public override SourceType allowedSource
        {
            [Rva(0x10d9260)] get { return SourceType.ALL; }
        }
        [Rva(0x10d8fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d8fd0); }
        [Rva(0x10d91f0)] public AutochessFilterByChessLevel() { throw new NoImpl(0x10d91f0); }
    }
}
