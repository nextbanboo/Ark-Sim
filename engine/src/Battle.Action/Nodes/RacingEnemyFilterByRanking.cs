using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyFilterByRanking : ActionNode
    {
        public ActionTargetType _targetType;
        public int _ranking;
        public bool _isReverseRanking;
        public CompareType _compareType;

        public override SourceType allowedSource
        {
            [Rva(0x11c1630)] get { return SourceType.ALL; }
        }
        [Rva(0x11c13b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c13b0); }
        [Rva(0x11c15c0)] public RacingEnemyFilterByRanking() { throw new NoImpl(0x11c15c0); }
    }
}
