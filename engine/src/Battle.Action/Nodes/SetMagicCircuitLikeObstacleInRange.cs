using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetMagicCircuitLikeObstacleInRange : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isLikeObstacle;
        public string _rangeId;

        public override SourceType allowedSource
        {
            [Rva(0x11ad800)] get { return SourceType.ALL; }
        }
        [Rva(0x11ad4c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ad4c0); }
        [Rva(0x11ad790)] public SetMagicCircuitLikeObstacleInRange() { throw new NoImpl(0x11ad790); }
    }
}
