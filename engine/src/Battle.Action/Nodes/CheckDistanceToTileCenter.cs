using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDistanceToTileCenter : ActionNode
    {
        public ActionTargetType _targetType;
        public float _distance;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x120d820)] get { return SourceType.ALL; }
        }
        [Rva(0x120d5d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120d5d0); }
        [Rva(0x120d7b0)] public CheckDistanceToTileCenter() { throw new NoImpl(0x120d7b0); }
    }
}
