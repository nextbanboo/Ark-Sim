using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckRouteMotionMode : ActionNode
    {
        public ActionTargetType _targetType;
        public MotionMode _mode;

        public override SourceType allowedSource
        {
            [Rva(0x1224360)] get { return SourceType.ALL; }
        }
        [Rva(0x1224160)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1224160); }
        [Rva(0x12242f0)] public CheckRouteMotionMode() { throw new NoImpl(0x12242f0); }
    }
}
