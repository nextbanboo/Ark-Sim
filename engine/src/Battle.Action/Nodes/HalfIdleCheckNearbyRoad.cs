using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleCheckNearbyRoad : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;

        public override SourceType allowedSource
        {
            [Rva(0x118a080)] get { return SourceType.ALL; }
        }
        [Rva(0x1189da0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1189da0); }
        [Rva(0x1189ff0)] public HalfIdleCheckNearbyRoad() { throw new NoImpl(0x1189ff0); }
    }
}
